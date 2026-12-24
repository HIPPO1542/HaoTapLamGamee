using System;

namespace MaPhap.Skills
{
    /// <summary>
    /// Quy tắc 7 cấp kỹ năng (tài liệu kỹ năng của Hào, Bảng 4 và Bảng 7).
    /// Nâng cấp không tăng thời gian khống chế cứng.
    /// </summary>
    public static class SkillLevelRules
    {
        public const int MaxLevel = 7;

        // Chỉ số [cấp - 1]
        private static readonly float[] DamageMultipliers = { 1.00f, 1.15f, 1.30f, 1.50f, 1.70f, 1.95f, 2.25f };
        private static readonly float[] KiPercentMultipliers = { 1.00f, 1.05f, 1.10f, 1.15f, 1.22f, 1.30f, 1.40f };
        private static readonly float[] CooldownMultipliers = { 1.00f, 0.97f, 0.94f, 0.90f, 0.87f, 0.84f, 0.80f };
        private static readonly float[] RangeMultipliers = { 1.00f, 1.05f, 1.05f, 1.05f, 1.05f, 1.15f, 1.15f };
        private static readonly int[] ProcBonus = { 0, 0, 2, 2, 5, 5, 5 };

        public static int Clamp(int level) => Math.Max(1, Math.Min(MaxLevel, level));

        /// <summary>Hệ số sát thương/hiệu quả: cấp 1 = 100%, cấp 7 = 225%.</summary>
        public static float DamageMultiplier(int level) => DamageMultipliers[Clamp(level) - 1];

        /// <summary>Hệ số tiêu hao KI cho kỹ năng tốn theo % KI tối đa (ô 6–8): cấp 7 = 140%.</summary>
        public static float KiPercentMultiplier(int level) => KiPercentMultipliers[Clamp(level) - 1];

        /// <summary>Hệ số hồi chiêu: cấp 7 = 80% (trần).</summary>
        public static float CooldownMultiplier(int level) => CooldownMultipliers[Clamp(level) - 1];

        /// <summary>Hệ số tầm: cấp 2 +5%, cấp 6 thêm +10%.</summary>
        public static float RangeMultiplier(int level) => RangeMultipliers[Clamp(level) - 1];

        /// <summary>Điểm % cơ hội gây hiệu ứng nguyên tố cộng thêm: cấp 3 +2, cấp 5 +5 (tổng).</summary>
        public static int ProcChanceBonus(int level) => ProcBonus[Clamp(level) - 1];

        /// <summary>
        /// Cấp tối đa của một ô theo giai đoạn: 0 = khởi đầu, 1 = đột phá lần 1, 2 = đột phá lần 2.
        /// Trả 0 nếu ô chưa mở.
        /// </summary>
        public static int MaxLevelFor(int slot, int breakthroughTier)
        {
            if (slot <= 5) return breakthroughTier <= 0 ? 4 : breakthroughTier == 1 ? 6 : 7;
            if (slot <= 7) return breakthroughTier <= 0 ? 0 : breakthroughTier == 1 ? 5 : 7;
            return breakthroughTier >= 2 ? 7 : 0;
        }
    }
}
