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
    public class MeleeStrikeSkill : MonoBehaviour
    {
        [SerializeField] private SkillDefinition _skill;
        [Tooltip("Cấp kỹ năng 1–7 (trần theo đột phá)")]
        [SerializeField, Range(1, 7)] private int _level = 1;
        [SerializeField] private PlayerMotor2D _motor;
        [SerializeField] private CharacterStatsComponent _stats;
        [Tooltip("Hệ đang dùng: đổi sát thương, hiệu ứng lên mục tiêu và hình hiệu ứng")]
        [SerializeField] private PlayerElement _element;

        [Header("Hình (hình tạm, thay được)")]
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private Sprite _punchSprite;
        [SerializeField] private Sprite _kickSprite;
        [SerializeField] private float _poseDuration = 0.2f;
        [SerializeField] private Sprite _energySprite;
        [Tooltip("Màu năng lượng khi chưa có hệ")]
        [SerializeField] private Color _energyColor = new Color(1f, 0.85f, 0.5f);

        private readonly SkillCooldown _cooldown = new SkillCooldown();
        private readonly List<Collider2D> _overlaps = new List<Collider2D>();
        private readonly HashSet<Damageable> _hitThisStrike = new HashSet<Damageable>();
        private System.Random _rng = new System.Random();
        private Sprite _idleSprite;
        private readonly ComboCounter _combo = new ComboCounter(3);
        private readonly List<Damageable> _directHits = new List<Damageable>();
        private readonly List<Collider2D> _splash = new List<Collider2D>();
        private Coroutine _poseRoutine;
        private StatusEffects _myStatus;

        public SkillDefinition Definition => _skill;
        public int Level => _level;
        /// <summary>KI tốn ở cấp hiện tại.</summary>
        public long CurrentKiCost
        {
            get
            {
                if (_skill == null || _stats == null) return 0;
                long cost = _skill.GetKiCost(_level, _stats.Stats.MaxKi);
                int pct = _element != null && _element.Current != null ? _element.Current.Skill1.KiCostPercent : 100;
                if (pct <= 0 || pct == 100 || cost <= 0) return cost;
                return Math.Max(1, (long)Math.Round(cost * pct / 100.0));
            }
        }
        /// <summary>Đòn sẽ ra ở lần bấm tới: 1 đấm, 2 đá, 3 đòn kết.</summary>
        public int NextComboStep => _combo.Peek(Time.time) + 1;
        /// <summary>Hồi chiêu ở cấp hiện tại (chưa tính bị làm chậm).</summary>
        public float CurrentCooldown => _skill != null ? _skill.GetCooldown(_level) : 0f;
        public float CurrentDamagePercent => _skill != null ? _skill.GetDamagePercent(_level) : 0f;

        /// <summary>Đặt cấp, bị kẹp theo trần cấp của giai đoạn đột phá hiện tại. Trả về cấp thực tế.</summary>
        public int SetLevel(int level)
        {
            int tier = _stats != null ? _stats.Stats.CapTier : 0;
            int max = _skill != null ? SkillLevelRules.MaxLevelFor(_skill.Slot, tier) : SkillLevelRules.MaxLevel;
            _level = Mathf.Clamp(level, 1, Mathf.Max(1, max));
            return _level;
        }
        public float CooldownRemaining => _cooldown.Remaining(Time.time);
        public Color EnergyColor { get => _energyColor; set => _energyColor = value; }
        public PlayerElement Element => _element;

        /// <summary>Màu năng lượng thực tế: theo hệ đang dùng, không có hệ thì dùng màu mặc định.</summary>
        public Color CurrentEnergyColor => _element != null && _element.Current != null ? _element.Current.EnergyColor : _energyColor;

        public Sprite CurrentStrikeSprite =>
            _element != null && _element.Current != null && _element.Current.StrikeSprite != null ? _element.Current.StrikeSprite : _energySprite;

        public event Action<StrikeResult> Struck;

        /// <summary>Cố định nguồn ngẫu nhiên (test).</summary>
        public void SetRandom(System.Random rng) => _rng = rng;

        private void Awake()
        {
            if (_body != null) _idleSprite = _body.sprite;
            _myStatus = GetComponent<StatusEffects>();
        }

        private void Update()
        {
            if (_motor == null || _motor.Input == null) return;
            if (_myStatus != null && !_myStatus.CanAct) _combo.Reset(); // bị choáng/đóng băng thì về đòn 1
            if (_motor.Input.ConsumeAttack()) TryStrike();
        }

        /// <summary>Thực hiện chiêu nếu hết hồi chiêu và đủ KI. Bấm liên tiếp: đấm, đá, đòn kết.</summary>
        public bool TryStrike()
        {
            if (_skill == null || _stats == null) return false;
            StatusEffects myStatus = _myStatus;
            if (myStatus != null && !myStatus.CanAct) { _combo.Reset(); return false; } // đóng băng / choáng
            CharacterStats me = _stats.Stats;
            if (!_cooldown.IsReady(Time.time) || !me.TrySpendKi(CurrentKiCost)) return false;
            // Bị chậm tốc đánh thì hồi chiêu lâu hơn.
            float attackSpeed = myStatus != null ? Mathf.Max(0.1f, myStatus.AttackSpeedMultiplier) : 1f;
            float cd = _skill.GetCooldown(_level) / attackSpeed;
            _cooldown.Trigger(Time.time, cd);
            int step = _combo.Strike(Time.time, Time.time + cd, _skill.ComboWindow);
            bool finisher = _skill.ComboLength > 1 && step == _skill.ComboLength - 1;
            bool kick = step == 1;
            bool facingRight = _motor == null || _motor.FacingRight;
            float dir = facingRight ? 1f : -1f;

            MeleeHitbox.Compute(transform.position, facingRight, _skill.ComboRangePixels(step) / 32f, _skill.HitHeight,
                out Vector2 center, out Vector2 size);

            _overlaps.Clear();
            _hitThisStrike.Clear();
            _directHits.Clear();
            Physics2D.OverlapBox(center, size, 0f, ContactFilter2D.noFilter, _overlaps);

            ElementDefinition element = _element != null ? _element.Current : null;
            ElementCombat combat = element != null ? element.Combat : default;
            Skill1Trait trait = element != null ? element.Skill1 : Skill1Trait.Neutral;
            // Buff "% sát thương" của hệ nhân vào % Công Lực của chiêu; đòn kết 150%.
            float percent = _skill.GetDamagePercent(_level) * _skill.ComboPercent(step) / 100f * (100 + me.Bonus.DamagePercent) / 100f;
            if (combat.Effect != ElementEffectKind.None)
            {
                combat.ProcChance += SkillLevelRules.ProcChanceBonus(_level);
                if (finisher) combat.ProcChance += trait.FinisherProcBonus;
            }

            int hits = 0, procs = 0;
            long total = 0;
            foreach (Collider2D col in _overlaps)
            {
                Damageable target = col.GetComponentInParent<Damageable>();
                if (target == null || target.transform == transform || !_hitThisStrike.Add(target)) continue;
                if (target.Stats.IsDead) continue;
                total += HitTarget(me, element, combat, trait, target, percent, true, ref procs);
                hits++;
                _directHits.Add(target);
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
                        if (t == null || t.transform == transform || t.Stats.IsDead || !_hitThisStrike.Add(t)) continue;
                        total += HitTarget(me, element, combat, trait, t, percent * trait.SplashPercent / 100f, false, ref procs);
                        hits++;
                    }
                }
            }

            ShowPose(kick);
            SpawnEnergy(facingRight, kick, finisher);
            Struck?.Invoke(new StrikeResult(kick, hits, total, procs, step + 1));
            return true;
        }

        private long HitTarget(CharacterStats me, ElementDefinition element, ElementCombat combat, in Skill1Trait trait,
            Damageable target, float percent, bool canProc, ref int procs)
        {
            StatusEffects ts = target.GetComponent<StatusEffects>();
            // Tương khắc ngũ hành theo hệ mục tiêu (không áp lên Boss), nhân sau khi trừ Giáp.
            int counter = 0;
            if (element != null && ElementAffinity.TryGet(target, out ElementType targetType))
            {
                bool boss = ts != null && ts.IsBoss;
                counter = ElementCounter.DamagePercent(element.Type, targetType, boss);
                if (combat.Effect != ElementEffectKind.None)
                    combat.ProcChance += ElementCounter.ProcBonus(element.Type, targetType, boss);
            }
            DamageRoll roll = DamageCalculator.Roll(me.CongLuc, percent, me.ChiMang, _rng);
            long dealt = target.ReceiveHit(roll.Amount, roll.Critical, 0, me, counter);
            if (canProc && ElementOnHit.TryApply(combat, me, target, dealt, _rng)) procs++;
            // Mộc: hút máu (ngoại lệ luật hồi bằng vật phẩm, Hào duyệt).
            if (trait.LifeStealPercent > 0f && dealt > 0)
            {
                long heal = (long)Math.Round(dealt * trait.LifeStealPercent / 100.0);
                if (heal > 0) me.Heal(heal);
            }
            // Thủy: làm chậm nhẹ, không cộng dồn.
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
            rb.position += new Vector2(dir * pixels / 32f, 0f);
        }
        private void ShowPose(bool kick)
        {
            if (_body == null) return;
            Sprite pose = kick ? _kickSprite : _punchSprite;
            if (pose == null) return;
            if (_poseRoutine != null) StopCoroutine(_poseRoutine);
            _poseRoutine = StartCoroutine(PoseRoutine(pose));
        }

        private IEnumerator PoseRoutine(Sprite pose)
        {
            _body.sprite = pose;
            yield return new WaitForSeconds(_poseDuration);
            _body.sprite = _idleSprite;
            _poseRoutine = null;
        }

        private void SpawnEnergy(bool facingRight, bool kick, bool finisher)
        {
            Sprite sprite = CurrentStrikeSprite;
            if (sprite == null) return;
            float dir = facingRight ? 1f : -1f;
            // Nắm đấm ngang ngực, cú đá thấp hơn.
            Vector3 pos = transform.position + new Vector3(dir * _skill.RangeUnits * 0.75f, kick ? -0.3f : 0.05f, 0f);
            var go = new GameObject("Strike_Energy");
            go.transform.position = pos;
            if (finisher) go.transform.localScale = Vector3.one * 1.4f; // đòn kết to hơn
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            // Hình riêng của hệ đã có màu sẵn; hình chung (trắng) thì tô màu hệ.
            sr.color = sprite == _energySprite ? CurrentEnergyColor : Color.white;
            sr.sortingOrder = 20;
            go.AddComponent<FadeAndGrow>();
        }
    }
}
