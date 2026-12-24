using System;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Stats;

namespace MaPhap.Skills
{
    /// <summary>Gây sát thương kỹ năng lên một mục tiêu: khắc hệ, chí mạng, Giáp, hiệu ứng hệ. Dùng chung cho mọi ô.</summary>
    public static class SkillHit
    {
        public static SkillHitResult Deal(CharacterStats me, ElementDefinition element, Damageable target, in SkillHitSpec spec, Random rng)
        {
            ElementCombat combat = element != null ? element.Combat : default;
            int counter = 0, proc = spec.ProcBonus;
            // Tương khắc ngũ hành theo hệ mục tiêu, nhân sau khi trừ Giáp.
            if (element != null && ElementAffinity.TryGet(target, out ElementType targetType))
            {
                var status = target.GetComponent<StatusEffects>();
                bool boss = status != null && status.IsBoss;
                counter = ElementCounter.DamagePercent(element.Type, targetType, element.CounterStrength(boss, target.TryGetComponent<PlayerElement>(out _)));
            }
            if (combat.Effect != ElementEffectKind.None) combat.ProcChance += proc;

            DamageRoll roll = Server.Combat.SkillDamage.Roll(me, spec, rng);
            long dealt = target.ReceiveHit(roll.Amount + spec.NonCritical, roll.Critical, spec.GiapIgnorePercent, me, counter, spec.PiercePercent, spec.ShieldPower);
            bool applied = spec.CanProc && ElementOnHit.TryApply(combat, me, target, dealt, rng);
            return new SkillHitResult(dealt, roll.Critical, applied);
        }
    }
}
