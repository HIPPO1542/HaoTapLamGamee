using System;

namespace MaPhap.Stats
{
    /// <summary>Quy tắc cộng chỉ số bằng Tinh Năng: mỗi lần cộng bao nhiêu và tốn bao nhiêu.</summary>
    public static class StatUpgradeRules
    {
        /// <summary>Lượng tăng mỗi lần cộng: HP/KI +20, Công Lực +1, Giáp +1, Chí Mạng +1%.</summary>
        public static long Step(StatType type) => type == StatType.Hp || type == StatType.Ki ? 20 : 1;

        /// <summary>Giá Tinh Năng cho 1 lần cộng khi chỉ số gốc đang là <paramref name="currentBase"/>.</summary>
        public static long CostOne(StatType type, long currentBase, in UpgradeCostSettings c)
        {
            switch (type)
            {
                case StatType.Hp:
                case StatType.Ki:
                    return SatAdd(currentBase, c.HpKiCostOffset);
                case StatType.CongLuc:
                    return SatMul(Math.Max(1, currentBase), c.CongLucCostMultiplier);
                case StatType.Giap:
                    return SatAdd(c.GiapCostBase, SatMul(currentBase, c.GiapCostPerPoint));
                default:
                    long cost = c.ChiMangCostBase;
                    for (long i = 0; i < currentBase; i++) cost = SatMul(cost, c.ChiMangCostGrowth);
                    return cost;
            }
        }

        /// <summary>Tổng giá cho <paramref name="count"/> lần cộng liên tiếp (x1, x10, x100).</summary>
        public static long CostMany(StatType type, long currentBase, int count, in UpgradeCostSettings c)
        {
            long total = 0;
            long value = currentBase;
            long step = Step(type);
            for (int i = 0; i < count; i++)
            {
                total = SatAdd(total, CostOne(type, value, c));
                value += step;
            }
            return total;
        }

        private static long SatAdd(long a, long b) => b > 0 && a > long.MaxValue - b ? long.MaxValue : a + b;

        private static long SatMul(long a, long b)
        {
            if (a == 0 || b == 0) return 0;
            return a > long.MaxValue / b ? long.MaxValue : a * b;
        }
    }
}
