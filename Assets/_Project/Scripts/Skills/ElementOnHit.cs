using System;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Stats;

namespace MaPhap.Skills
{
    /// <summary>Áp hiệu ứng hệ sau khi đòn trúng (Kim xuyên giáp được tính trước, lúc trừ Giáp).</summary>
    public static class ElementOnHit
    {
        /// <summary>X% của giá trị, làm tròn, tối thiểu 1 nếu có gây sát thương.</summary>
        public static long PercentOf(long value, int percent)
        {
            if (value <= 0 || percent <= 0) return 0;
            return Math.Max(1, (long)Math.Round(value * percent / 100.0));
        }

        public static void Apply(in ElementCombat combat, CharacterStats attacker, Damageable target, long dealt)
        {
            if (dealt <= 0 || target == null) return;
            switch (combat.Effect)
            {
                case ElementEffectKind.Lifesteal:
                    attacker?.Heal(PercentOf(dealt, combat.EffectPercent));
                    break;
                case ElementEffectKind.Burn:
                case ElementEffectKind.Slow:
                case ElementEffectKind.Weaken:
                    var status = target.GetComponent<StatusEffects>();
                    if (status == null) return;
                    if (combat.Effect == ElementEffectKind.Burn)
                        status.ApplyBurn(PercentOf(dealt, combat.EffectPercent), combat.EffectDuration);
                    else if (combat.Effect == ElementEffectKind.Slow)
                        status.ApplySlow(combat.EffectPercent, combat.EffectDuration);
                    else
                        status.ApplyWeaken(combat.EffectPercent, combat.EffectDuration);
                    break;
            }
        }
    }
}
