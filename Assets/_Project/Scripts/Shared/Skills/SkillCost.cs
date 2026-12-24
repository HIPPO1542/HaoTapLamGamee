using System;

namespace MaPhap.Skills
{
    public enum KiCostMode
    {
        /// <summary>Ô 1–5: số KI cố định theo cấp (cộng điểm KI = đánh được nhiều lần hơn).</summary>
        Fixed = 0,
        /// <summary>Ô 6–8: % KI tối đa, tăng theo hệ số cấp.</summary>
        PercentOfMaxKi = 1,
    }

    public static class SkillCost
    {
        public static long BaseCost(KiCostMode mode, long[] costs, float percentOfMax, int level, long maxKi)
        {
            level = SkillLevelRules.Clamp(level);
            if (mode == KiCostMode.PercentOfMaxKi)
            {
                double pct = percentOfMax * SkillLevelRules.KiPercentMultiplier(level);
                return Math.Max(1, (long)Math.Round(maxKi * pct / 100.0));
            }
            if (costs == null || costs.Length == 0) return 0;
            return costs[Math.Min(level, costs.Length) - 1];
        }

        public static long Adjust(long cost, int percent)
        {
            if (percent <= 0 || percent == 100 || cost <= 0) return cost;
            return Math.Max(1, (long)Math.Round(cost * percent / 100.0));
        }
    }
}
