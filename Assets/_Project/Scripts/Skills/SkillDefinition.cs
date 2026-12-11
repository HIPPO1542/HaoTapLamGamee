using System;
using UnityEngine;

namespace MaPhap.Skills
{
    public enum KiCostMode
    {
        /// <summary>Ô 1–5: số KI cố định theo cấp (cộng điểm KI = đánh được nhiều lần hơn).</summary>
        Fixed = 0,
        /// <summary>Ô 6–8: % KI tối đa, tăng theo hệ số cấp.</summary>
        PercentOfMaxKi = 1,
    }

    /// <summary>Dữ liệu một kỹ năng (phím 1–8), 7 cấp. Số liệu chỉnh trong Inspector, asset trong Data/.</summary>
    [CreateAssetMenu(menuName = "MaPhap/Skill Definition", fileName = "Skill")]
    public class SkillDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName = "Đấm/Đá";
        [Tooltip("Phím 1–8")]
        [SerializeField, Range(1, 8)] private int _slot = 1;

        [Header("Tiêu hao KI")]
        [SerializeField] private KiCostMode _kiCostMode = KiCostMode.Fixed;
        [Tooltip("Ô 1–5: KI tốn ở cấp 1 → 7")]
        [SerializeField] private long[] _kiCostByLevel = { 1, 2, 5, 12, 30, 75, 180 };
        [Tooltip("Ô 6–8: % KI tối đa ở cấp 1 (cấp cao nhân hệ số 100% → 140%)")]
        [SerializeField] private float _kiPercentOfMax;

        [Header("Cấp 1 (cấp cao nhân hệ số trong SkillLevelRules)")]
        [Tooltip("Giây")]
        [SerializeField] private float _cooldown = 0.6f;
        [Tooltip("% Công Lực")]
        [SerializeField] private float _damagePercent = 100f;

        [Header("Vùng đánh")]
        [Tooltip("Tầm đánh tính bằng pixel (32px = 1 unit), tính từ tâm nhân vật ra phía trước")]
        [SerializeField] private float _rangePixels = 48f;
        [Tooltip("Chiều cao vùng đánh (unit)")]
        [SerializeField] private float _hitHeight = 1.2f;
        [SerializeField, HideInInspector] private int _dataVersion;

        public const int CurrentDataVersion = 2;

        public string DisplayName => _displayName;
        public int Slot => _slot;
        public KiCostMode KiMode => _kiCostMode;
        /// <summary>KI tốn ở cấp 1.</summary>
        public long KiCost => GetKiCost(1, 0);
        /// <summary>Hồi chiêu cấp 1.</summary>
        public float Cooldown => _cooldown;
        public float RangePixels => _rangePixels;
        public float RangeUnits => _rangePixels / 32f;
        public float HitHeight => _hitHeight;
        /// <summary>% Công Lực cấp 1.</summary>
        public float DamagePercent => _damagePercent;
        public int DataVersion => _dataVersion;

        public long GetKiCost(int level, long maxKi)
        {
            level = SkillLevelRules.Clamp(level);
            if (_kiCostMode == KiCostMode.PercentOfMaxKi)
            {
                double pct = _kiPercentOfMax * SkillLevelRules.KiPercentMultiplier(level);
                return Math.Max(1, (long)Math.Round(maxKi * pct / 100.0));
            }
            if (_kiCostByLevel == null || _kiCostByLevel.Length == 0) return 0;
            return _kiCostByLevel[Math.Min(level, _kiCostByLevel.Length) - 1];
        }

        public float GetCooldown(int level) => _cooldown * SkillLevelRules.CooldownMultiplier(level);
        public float GetDamagePercent(int level) => _damagePercent * SkillLevelRules.DamageMultiplier(level);

        /// <summary>Tool Editor cập nhật asset cũ theo bảng số mới.</summary>
        public void SetupLevels(KiCostMode mode, long[] kiCostByLevel, float kiPercentOfMax, float cooldown, float damagePercent)
        {
            _kiCostMode = mode;
            _kiCostByLevel = kiCostByLevel;
            _kiPercentOfMax = kiPercentOfMax;
            _cooldown = cooldown;
            _damagePercent = damagePercent;
            _dataVersion = CurrentDataVersion;
        }
    }
}
