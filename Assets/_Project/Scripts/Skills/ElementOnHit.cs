using System;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Stats;

namespace MaPhap.Skills
{
    /// <summary>Đòn trúng có <see cref="ElementCombat.ProcChance"/>% cơ hội gây hiệu ứng hệ lên mục tiêu.</summary>
    public static class ElementOnHit
    {
        /// <summary>X% của giá trị, làm tròn, tối thiểu 1 nếu giá trị và % dương.</summary>
        public static long PercentOf(long value, float percent)
        {
            if (value <= 0 || percent <= 0f) return 0;
            return Math.Max(1, (long)Math.Round(value * percent / 100.0));
        }

        public static bool RollProc(int chancePercent, Random rng) =>
            chancePercent > 0 && rng.NextDouble() * 100.0 < chancePercent;

        /// <summary>Gieo cơ hội và áp hiệu ứng. Trả về true nếu hiệu ứng được gây.</summary>
        public static bool TryApply(in ElementCombat c, CharacterStats attacker, Damageable target, long dealt, Random rng)
        {
            if (dealt <= 0 || target == null || c.Effect == ElementEffectKind.None) return false;
            if (!RollProc(c.ProcChance, rng)) return false;
            return Apply(c, attacker, target);
        }

        /// <summary>Áp hiệu ứng ngay (không gieo cơ hội).</summary>
        public static bool Apply(in ElementCombat c, CharacterStats attacker, Damageable target)
        {
            var status = target != null ? target.GetComponent<StatusEffects>() : null;
            if (status == null) return false;
            long congLuc = attacker != null ? attacker.CongLuc : 0;
            switch (c.Effect)
            {
                case ElementEffectKind.Bleed:
                    status.ApplyBleed(c.Duration, (int)c.Value1, PercentOf(congLuc, c.Value2));
                    return true;
                case ElementEffectKind.Poison:
                    status.ApplyPoison(c.Duration, (int)c.Value1, (int)c.Value2);
                    return true;
                case ElementEffectKind.Freeze:
                    status.ApplyFreeze(c.Duration, (int)c.Value1, c.AfterDuration);
                    return true;
                case ElementEffectKind.Burn:
                    status.ApplyBurn(c.Duration, c.Value1, PercentOf(congLuc, c.Value2));
                    return true;
                case ElementEffectKind.Stun:
                    status.ApplyStun(c.Duration, c.AfterDuration);
                    return true;
            }
            return false;
        }
    }
}
