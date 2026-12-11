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

        public StrikeResult(bool kick, int hits, long totalDamage, int procs = 0)
        {
            Procs = procs;
            Kick = kick;
            Hits = hits;
            TotalDamage = totalDamage;
        }
    }

    /// <summary>
    /// Chiêu 1: đấm/đá tay không bọc năng lượng nguyên tố (KHÔNG vũ khí, KHÔNG vệt chém).
    /// Bấm lần lượt: đấm, đá, đấm... Tốn KI, có hồi chiêu, đánh mọi mục tiêu trong vùng phía trước.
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
        private bool _nextIsKick;
        private Coroutine _poseRoutine;

        public SkillDefinition Definition => _skill;
        public int Level => _level;
        /// <summary>KI tốn ở cấp hiện tại.</summary>
        public long CurrentKiCost => _skill != null && _stats != null ? _skill.GetKiCost(_level, _stats.Stats.MaxKi) : 0;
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
        }

        private void Update()
        {
            if (_motor == null || _motor.Input == null) return;
            if (_motor.Input.ConsumeAttack()) TryStrike();
        }

        /// <summary>Thực hiện chiêu nếu hết hồi chiêu và đủ KI.</summary>
        public bool TryStrike()
        {
            if (_skill == null || _stats == null) return false;
            var myStatus = GetComponent<StatusEffects>();
            if (myStatus != null && !myStatus.CanAct) return false; // đóng băng / choáng
            CharacterStats me = _stats.Stats;
            if (!_cooldown.IsReady(Time.time) || !me.TrySpendKi(_skill.GetKiCost(_level, me.MaxKi))) return false;
            // Bị chậm tốc đánh thì hồi chiêu lâu hơn.
            float attackSpeed = myStatus != null ? Mathf.Max(0.1f, myStatus.AttackSpeedMultiplier) : 1f;
            _cooldown.Trigger(Time.time, _skill.GetCooldown(_level) / attackSpeed);

            bool kick = _nextIsKick;
            _nextIsKick = !_nextIsKick;
            bool facingRight = _motor == null || _motor.FacingRight;

            MeleeHitbox.Compute(transform.position, facingRight, _skill.RangeUnits, _skill.HitHeight,
                out Vector2 center, out Vector2 size);

            _overlaps.Clear();
            _hitThisStrike.Clear();
            ContactFilter2D filter = ContactFilter2D.noFilter;
            Physics2D.OverlapBox(center, size, 0f, filter, _overlaps);

            ElementDefinition element = _element != null ? _element.Current : null;
            ElementCombat combat = element != null ? element.Combat : default;
            // Buff "% sát thương" của hệ nhân vào % Công Lực của chiêu.
            float percent = _skill.GetDamagePercent(_level) * (100 + me.Bonus.DamagePercent) / 100f;
            if (combat.Effect != ElementEffectKind.None) combat.ProcChance += SkillLevelRules.ProcChanceBonus(_level);

            int hits = 0, procs = 0;
            long total = 0;
            foreach (Collider2D col in _overlaps)
            {
                Damageable target = col.GetComponentInParent<Damageable>();
                if (target == null || target.transform == transform || !_hitThisStrike.Add(target)) continue;
                if (target.Stats.IsDead) continue;
                // Tương khắc ngũ hành theo hệ mục tiêu (không áp lên Boss).
                float hitPercent = percent;
                ElementCombat hitCombat = combat;
                if (element != null && ElementAffinity.TryGet(target, out ElementType targetType))
                {
                    StatusEffects ts = target.GetComponent<StatusEffects>();
                    bool boss = ts != null && ts.IsBoss;
                    hitPercent = percent * (100 + ElementCounter.DamagePercent(element.Type, targetType, boss)) / 100f;
                    if (hitCombat.Effect != ElementEffectKind.None)
                        hitCombat.ProcChance += ElementCounter.ProcBonus(element.Type, targetType, boss);
                }
                DamageRoll roll = DamageCalculator.Roll(me.CongLuc, hitPercent, me.ChiMang, _rng);
                long dealt = target.ReceiveHit(roll.Amount, roll.Critical);
                if (ElementOnHit.TryApply(hitCombat, me, target, dealt, _rng)) procs++;
                total += dealt;
                hits++;
            }

            ShowPose(kick);
            SpawnEnergy(facingRight, kick);
            Struck?.Invoke(new StrikeResult(kick, hits, total, procs));
            return true;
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

        private void SpawnEnergy(bool facingRight, bool kick)
        {
            Sprite sprite = CurrentStrikeSprite;
            if (sprite == null) return;
            float dir = facingRight ? 1f : -1f;
            // Nắm đấm ngang ngực, cú đá thấp hơn.
            Vector3 pos = transform.position + new Vector3(dir * _skill.RangeUnits * 0.75f, kick ? -0.3f : 0.05f, 0f);
            var go = new GameObject("Strike_Energy");
            go.transform.position = pos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            // Hình riêng của hệ đã có màu sẵn; hình chung (trắng) thì tô màu hệ.
            sr.color = sprite == _energySprite ? CurrentEnergyColor : Color.white;
            sr.sortingOrder = 20;
            go.AddComponent<FadeAndGrow>();
        }
    }
}
