using System;
using System.Collections;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>
    /// Khung chung cho mọi ô kỹ năng: cấp, khóa/mở ô, tốn KI, hồi chiêu, bị choáng/đóng băng thì không dùng được.
    /// Mỗi ô kế thừa và chỉ viết phần riêng của chiêu.
    /// </summary>
    public abstract class ActiveSkill : MonoBehaviour
    {
        [SerializeField] protected SkillDefinition _skill;
        [Tooltip("Cấp kỹ năng 1–7 (trần theo đột phá)")]
        [SerializeField, Range(1, 7)] protected int _level = 1;
        [SerializeField] protected PlayerMotor2D _motor;
        [SerializeField] protected CharacterStatsComponent _stats;
        [Tooltip("Hệ đang dùng: đổi sát thương, hiệu ứng lên mục tiêu và hình hiệu ứng")]
        [SerializeField] protected PlayerElement _element;
        [Tooltip("Để trống = luôn mở")]
        [SerializeField] protected SkillUnlocks _unlocks;

        [Header("Hình (hình tạm, thay được)")]
        [SerializeField] protected SpriteRenderer _body;
        [SerializeField] protected float _poseDuration = 0.2f;

        protected readonly SkillCooldown _cooldown = new SkillCooldown();
        protected System.Random _rng = new System.Random();
        protected StatusEffects _myStatus;
        private Sprite _idleSprite;
        private Coroutine _poseRoutine;

        /// <summary>Chiêu trúng trực tiếp một mục tiêu (không gồm phần lan và sát thương theo giây).</summary>
        public event Action<Damageable> DirectHit;
        protected void RaiseDirectHit(Damageable target) => DirectHit?.Invoke(target);

        public SkillDefinition Definition => _skill;
        public int Level => _level;
        public PlayerElement Element => _element;
        public ElementDefinition CurrentElement => _element != null ? _element.Current : null;
        public bool Unlocked => _unlocks == null || _skill == null || _unlocks.IsUnlocked(_skill.Slot);
        /// <summary>Hồi chiêu ở cấp hiện tại (chưa tính bị làm chậm).</summary>
        public float CurrentCooldown => _skill != null ? _skill.GetCooldown(_level) : 0f;
        public float CooldownRemaining => _cooldown.Remaining(Time.time);

        /// <summary>% KI so với bảng chung theo hệ (Kim 85 ở ô 1–2).</summary>
        protected virtual int KiCostPercent => 100;

        /// <summary>KI tốn ở cấp hiện tại.</summary>
        public long CurrentKiCost
        {
            get
            {
                if (_skill == null || _stats == null) return 0;
                long cost = _skill.GetKiCost(_level, _stats.Stats.MaxKi);
                int pct = KiCostPercent;
                if (pct <= 0 || pct == 100 || cost <= 0) return cost;
                return Math.Max(1, (long)Math.Round(cost * pct / 100.0));
            }
        }

        /// <summary>Cố định nguồn ngẫu nhiên (test).</summary>
        public void SetRandom(System.Random rng) => _rng = rng;

        /// <summary>Đặt cấp, bị kẹp theo trần cấp của giai đoạn đột phá hiện tại. Trả về cấp thực tế.</summary>
        public int SetLevel(int level)
        {
            int tier = _stats != null ? _stats.Stats.CapTier : 0;
            int max = _skill != null ? SkillLevelRules.MaxLevelFor(_skill.Slot, tier) : SkillLevelRules.MaxLevel;
            _level = Mathf.Clamp(level, 1, Mathf.Max(1, max));
            return _level;
        }

        protected virtual void Awake()
        {
            if (_body != null) _idleSprite = _body.sprite;
            _myStatus = GetComponent<StatusEffects>();
        }

        /// <summary>Không bị choáng hay đóng băng.</summary>
        protected bool CanAct => _myStatus == null || _myStatus.CanAct;

        /// <summary>Kiểm mọi điều kiện, trừ KI và bắt đầu hồi chiêu. <paramref name="cooldown"/> = hồi chiêu thực tế.</summary>
        protected bool TryBegin(out float cooldown)
        {
            cooldown = 0f;
            if (_skill == null || _stats == null || !Unlocked || !CanAct) return false;
            if (!_cooldown.IsReady(Time.time) || !_stats.Stats.TrySpendKi(CurrentKiCost)) return false;
            // Bị chậm tốc đánh thì hồi chiêu lâu hơn.
            float attackSpeed = _myStatus != null ? Mathf.Max(0.1f, _myStatus.AttackSpeedMultiplier) : 1f;
            cooldown = _skill.GetCooldown(_level) / attackSpeed;
            _cooldown.Trigger(Time.time, cooldown);
            if (_motor != null) _motor.KeepHovering();
            return true;
        }

        protected void ShowPose(Sprite pose)
        {
            if (_body == null || pose == null) return;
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
    }
}
