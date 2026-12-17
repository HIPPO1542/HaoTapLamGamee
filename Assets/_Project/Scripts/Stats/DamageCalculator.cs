using System;

namespace MaPhap.Stats
{
    public readonly struct DamageRoll
    {
        public readonly long Amount;
        public readonly bool Critical;

        public DamageRoll(long amount, bool critical)
        {
            Amount = amount;
            Critical = critical;
        }
    }

    /// <summary>
    /// Sát thương của một đòn (trước Giáp): Công Lực × % chiêu, dao động ±10%, chí mạng ×2.
    /// Giáp của mục tiêu trừ thẳng ở CharacterStats.TakeDamage. Sau này server tính bằng cùng hàm.
    /// </summary>
    public static class DamageCalculator
    {
        public const float Variance = 0.10f;
        public const long CriticalMultiplier = 2;

        /// <summary>Có phần lẻ thì làm tròn lên. Phần lẻ do sai số dấu phẩy động (số rất lớn) thì bỏ.</summary>
        public static long RoundUp(double value)
        {
            double nearest = Math.Round(value);
            double error = Math.Max(1e-6, Math.Abs(value) * 5e-7);
            return (long)(Math.Abs(value - nearest) <= error ? nearest : Math.Ceiling(value));
        }

        /// <param name="skillPercent">% Công Lực của chiêu (chiêu 1 = 100).</param>
        /// <param name="chiMangPercent">Tỉ lệ chí mạng 0..100.</param>
        /// <param name="flat">Sát thương cộng thẳng trước dao động.</param>
        /// <param name="critMultiplier">Hệ số chí mạng (mặc định 2).</param>
        public static DamageRoll Roll(long congLuc, float skillPercent, double chiMangPercent, Random rng,
            long flat = 0, float critMultiplier = CriticalMultiplier)
        {
            double baseDamage = congLuc * (skillPercent / 100.0) + Math.Max(0, flat);
            double variance = 1.0 + (rng.NextDouble() * 2.0 - 1.0) * Variance;
            long amount = Math.Max(1, RoundUp(baseDamage * variance));
            bool crit = chiMangPercent > 0 && rng.NextDouble() * 100.0 < chiMangPercent;
            if (crit) amount = RoundUp(amount * (double)critMultiplier);
            return new DamageRoll(amount, crit);
        }

        /// <summary>Giáp còn lại sau khi bị xuyên một phần (làm tròn xuống).</summary>
        public static long PiercedGiap(long giap, int ignorePercent)
        {
            if (giap <= 0) return 0;
            int p = Math.Max(0, Math.Min(100, ignorePercent));
            return giap - giap * p / 100;
        }

        /// <summary>Sát thương thực nhận sau khi trừ thẳng Giáp, tối thiểu 1.</summary>
        public static long ApplyGiap(long rawDamage, long giap)
        {
            if (rawDamage <= 0) return 0;
            return Math.Max(1, rawDamage - Math.Max(0, giap));
        }

        /// <summary>Nhân hệ số khắc hệ sau khi đã trừ Giáp: max(1, (sát thương - Giáp) × hệ số).</summary>
        public static long ApplyCounter(long damageAfterGiap, int counterPercent)
        {
            if (damageAfterGiap <= 0 || counterPercent == 0) return damageAfterGiap;
            return Math.Max(1, RoundUp(damageAfterGiap * (100 + counterPercent) / 100.0));
        }
    }
}
