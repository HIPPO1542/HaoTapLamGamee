using System;
using System.Collections;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Skills
{
    public readonly struct StrikeResult
    {
        public readonly bool Kick;
        public readonly int Hits;
        public readonly long TotalDamage;
        /// <summary>Số mục tiêu bị dính hiệu ứng hệ.</summary>
        public readonly int Procs;

        /// <summary>Đòn thứ mấy trong chuỗi: 1 đấm, 2 đá, 3 đòn kết.</summary>
        public readonly int Step;

        public StrikeResult(bool kick, int hits, long totalDamage, int procs = 0, int step = 1)
        {
            Step = step;
            Procs = procs;
            Kick = kick;
            Hits = hits;
            TotalDamage = totalDamage;
        }
    }

    /// <summary>
    /// Chiêu 1: đấm/đá tay không bọc năng lượng nguyên tố (KHÔNG vũ khí, KHÔNG vệt chém).
    /// Chuỗi 3 đòn đấm, đá, đòn kết (100/100/150%), nối trong 1 giây sau hồi chiêu. Tốn KI mỗi đòn.
    /// </summary>
    public class MeleeStrikeSkill : ActiveSkill
    {
        [SerializeField] private Sprite _punchSprite;
        [SerializeField] private Sprite _kickSprite;
        [SerializeField] private Sprite _energySprite;
        [Tooltip("Màu năng lượng khi chưa có hệ")]
        [SerializeField] private Color _energyColor = new Color(1f, 0.85f, 0.5f);

        private readonly List<Collider2D> _overlaps = new List<Collider2D>();
        private readonly HashSet<Damageable> _hitThisStrike = new HashSet<Damageable>();
        private readonly ComboCounter _combo = new ComboCounter(3);
        private readonly List<Damageable> _directHits = new List<Damageable>();
        private readonly List<Collider2D> _splash = new List<Collider2D>();

        protected override int KiCostPercent => CurrentElement != null ? CurrentElement.Skill1.KiCostPercent : 100;
        /// <summary>Đòn sẽ ra ở lần bấm tới: 1 đấm, 2 đá, 3 đòn kết.</summary>
        public int NextComboStep => _combo.Peek(Time.time) + 1;
        /// <summary>Đòn vừa ra: 1 đấm, 2 đá, 3 đòn kết.</summary>
        public int LastStep { get; private set; } = 1;
        public float CurrentDamagePercent => _skill != null ? _skill.GetDamagePercent(_level) : 0f;

        public Color EnergyColor { get => _energyColor; set => _energyColor = value; }

        /// <summary>Màu năng lượng thực tế: theo hệ đang dùng, không có hệ thì dùng màu mặc định.</summary>
        public Color CurrentEnergyColor => _element != null && _element.Current != null ? _element.Current.EnergyColor : _energyColor;

        public Sprite CurrentStrikeSprite =>
            _element != null && _element.Current != null && _element.Current.StrikeSprite != null ? _element.Current.StrikeSprite : _energySprite;

        public event Action<StrikeResult> Struck;

        protected override void Update()
        {
            if (_motor == null || _motor.Input == null) return;
            if (_myStatus != null && !_myStatus.CanAct) _combo.Reset(); // bị choáng/đóng băng thì về đòn 1
            if (!_motor.Input.ConsumeAttack()) return;
            FaceFocus();
            TryStrike();
        }

        /// <summary>Quay về hướng đó thì đòn đấm (tầm ngắn nhất của chuỗi) có chạm tới khung này không.</summary>
        public bool Reaches(Bounds target, bool facingRight, float margin = 0f)
        {
            MeleeHitbox.Compute(transform.position, facingRight, _skill.ComboRangePixels(0) / 32f - margin, _skill.HitHeight,
                out Vector2 center, out Vector2 size);
            return Mathf.Abs(target.center.x - center.x) < target.extents.x + size.x * 0.5f
                && Mathf.Abs(target.center.y - center.y) < target.extents.y + size.y * 0.5f;
        }

        /// <summary>Con đang chọn ở sau lưng và với tới được thì quay lại đánh, khỏi đấm vào chỗ trống.</summary>
        private void FaceFocus()
        {
            if (_focus == null || _focus.Current == null || !CanAct || Mathf.Abs(_motor.Input.Move.x) > 0.01f) return;
            float dx = _focus.Current.transform.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.15f && Reaches(_focus.Current.Bounds, dx > 0f)) _motor.Face(dx > 0f);
        }

        /// <summary>Thực hiện chiêu nếu hết hồi chiêu và đủ KI. Bấm liên tiếp: đấm, đá, đòn kết.</summary>
        public bool TryStrike()
        {
            if (!CanAct) { _combo.Reset(); return false; } // đóng băng / choáng
            if (!TryBegin(out float cd)) return false;
            CharacterStats me = _stats.Stats;
            int step = _combo.Strike(Time.time, Time.time + cd, _skill.ComboWindow);
            bool finisher = _skill.ComboLength > 1 && step == _skill.ComboLength - 1;
            LastStep = step + 1;
            bool kick = step == 1;
            bool facingRight = _motor == null || _motor.FacingRight;
            float dir = facingRight ? 1f : -1f;

            MeleeHitbox.Compute(transform.position, facingRight, _skill.ComboRangePixels(step) / 32f, _skill.HitHeight,
                out Vector2 center, out Vector2 size);

            _overlaps.Clear();
            _hitThisStrike.Clear();
            _directHits.Clear();
            Physics2D.OverlapBox(center, size, 0f, ContactFilter2D.noFilter, _overlaps);

            ElementDefinition element = CurrentElement;
            Skill1Trait trait = element != null ? element.Skill1 : Skill1Trait.Neutral;
            // Buff "% sát thương" của hệ nhân vào % Công Lực của chiêu; đòn kết 150%.
            float percent = _skill.GetDamagePercent(_level) * _skill.ComboPercent(step) / 100f * (100 + me.Bonus.DamagePercent) / 100f;
            int procBonus = SkillLevelRules.ProcChanceBonus(_level) + (finisher ? trait.FinisherProcBonus : 0);

            int hits = 0, procs = 0;
            long total = 0;
            foreach (Collider2D col in _overlaps)
            {
                Damageable target = col.GetComponentInParent<Damageable>();
                if (!SkillTargets.Allows(CastTarget, target) || !SkillTargets.IsFoe(target) || !_hitThisStrike.Add(target)) continue;
                total += HitTarget(me, element, procBonus, trait, target, percent, true, ref procs);
                hits++;
                _directHits.Add(target);
                RaiseDirectHit(target);
                if (finisher) Knockback(target, dir, _skill.FinisherKnockbackPixels * Mathf.Max(1f, trait.FinisherKnockbackMultiplier));
            }

            // Hỏa: lan thêm phía sau mỗi mục tiêu trúng trực tiếp.
            if (trait.SplashPixels > 0f && trait.SplashPercent > 0f)
            {
                float w = trait.SplashPixels / 32f;
                foreach (Damageable main in _directHits)
                {
                    Vector2 c = (Vector2)main.transform.position + new Vector2(dir * w * 0.5f, 0f);
                    _splash.Clear();
                    Physics2D.OverlapBox(c, new Vector2(w, _skill.HitHeight), 0f, ContactFilter2D.noFilter, _splash);
                    foreach (Collider2D col in _splash)
                    {
                        Damageable t = col.GetComponentInParent<Damageable>();
                        if (!SkillTargets.IsFoe(t) || !_hitThisStrike.Add(t)) continue;
                        total += HitTarget(me, element, procBonus, trait, t, percent * trait.SplashPercent / 100f, false, ref procs);
                        hits++;
                    }
                }
            }

            ShowPose(kick ? _kickSprite : _punchSprite);
            SpawnEnergy(facingRight, kick, finisher);
            Struck?.Invoke(new StrikeResult(kick, hits, total, procs, step + 1));
            return true;
        }

        private long HitTarget(CharacterStats me, ElementDefinition element, int procBonus, in Skill1Trait trait,
            Damageable target, float percent, bool canProc, ref int procs)
        {
            var spec = new SkillHitSpec { Percent = percent, ProcBonus = procBonus, CanProc = canProc };
            SkillHitResult r = SkillHit.Deal(me, element, target, spec, _rng);
            if (r.Proc) procs++;
            RaiseHit(target, r);
            long dealt = r.Dealt;
            // Mộc: hút máu (ngoại lệ luật hồi bằng vật phẩm, Hào duyệt).
            if (trait.LifeStealPercent > 0f && dealt > 0)
            {
                long heal = (long)Math.Round(dealt * trait.LifeStealPercent / 100.0);
                if (heal > 0) me.Heal(heal);
            }
            // Thủy: làm chậm nhẹ, không cộng dồn.
            StatusEffects ts = target.GetComponent<StatusEffects>();
            if (trait.HitSlowPercent > 0 && ts != null) ts.ApplySlow(trait.HitSlowPercent, trait.HitSlowDuration);
            return dealt;
        }

        /// <summary>Đẩy lùi mục tiêu có Rigidbody2D (cọc tập không có nên đứng yên). Không đẩy Boss.</summary>
        private static void Knockback(Damageable target, float dir, float pixels)
        {
            if (pixels <= 0f) return;
            StatusEffects ts = target.GetComponent<StatusEffects>();
            if (ts != null && ts.IsBoss) return;
            Rigidbody2D rb = target.GetComponent<Rigidbody2D>();
            if (rb == null || rb.bodyType == RigidbodyType2D.Static) return;
            float room = pixels / 32f;
            foreach (RaycastHit2D hit in Physics2D.RaycastAll(rb.position, new Vector2(dir, 0f), room + 0.5f))
                if (!hit.collider.isTrigger && !hit.collider.usedByEffector && hit.collider.GetComponentInParent<Damageable>() == null)
                    room = Mathf.Min(room, Mathf.Max(0f, hit.distance - 0.5f)); // dừng trước tường
            rb.position += new Vector2(dir * room, 0f);
        }

        private void SpawnEnergy(bool facingRight, bool kick, bool finisher)
        {
            Sprite sprite = CurrentStrikeSprite;
            if (sprite == null) return;
            float dir = facingRight ? 1f : -1f;
            // Nắm đấm ngang ngực, cú đá thấp hơn.
            Vector3 pos = transform.position + new Vector3(dir * _skill.RangeUnits * 0.75f, kick ? -0.3f : 0.05f, 0f);
            // Hình riêng của hệ đã có màu sẵn; hình chung (trắng) thì tô màu hệ.
            Sprite[] frames = _element != null && _element.Current != null ? _element.Current.HitFrames : null;
            ElementDefinition element = CurrentElement;
            SkillLook.Impact("Strike_Energy", frames, sprite, sprite == _energySprite ? CurrentEnergyColor : Color.white, pos,
                finisher ? 1.08f : kick ? 0.8f : 0.68f, 18, _level, finisher && element != null ? element.Skill2Sprite : null);
            int tier = SkillLook.Tier(_level);
            if (element == null || tier < 1) return;
            // Khí của hệ xộc theo nắm đấm, cú đá rồi tắt ngay trước mặt.
            Sprite[] surge = SkillLook.Shot(element, _level);
            if (surge.Length > 0 && (finisher || tier >= 2))
            {
                SpriteRenderer sr = FadeOut.Spawn("Strike_Surge", surge[0], pos, Color.white, finisher ? 0.24f : 0.15f, 17);
                sr.flipX = !facingRight;
                sr.transform.localScale = Vector3.one * ((finisher ? 0.9f : 0.5f) * SkillLook.Size(_level) * SkillLook.ShotFit(surge));
                FrameFx.Attach(sr, surge, 20f, true);
                sr.gameObject.AddComponent<Drift>().Velocity = new Vector2(dir * (finisher ? 6f : 4f), 0f);
            }
            if (finisher && tier >= 3)
                SkillLook.Spirit(element.Spirit, transform.position + new Vector3(-dir * 0.5f, 0f, 0f), _level, !facingRight, 0.25f, 0.6f);
        }
    }
}
