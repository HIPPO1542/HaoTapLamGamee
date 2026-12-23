using System;
using MaPhap.Skills;
using MaPhap.Stats;

namespace MaPhap.Server.Combat
{
    public static class SkillDamage
    {
        public static DamageRoll Roll(CharacterStats me, in SkillHitSpec spec, Random rng)
        {
            float critMultiplier = spec.CritMultiplier > 0f ? spec.CritMultiplier : DamageCalculator.CriticalMultiplier;
            critMultiplier = Math.Max(critMultiplier, me.CritMultiplierFloor); // Sát Ý Bộc Phát
            return DamageCalculator.Roll(me.CongLuc, spec.Percent, me.CritChance + spec.CritBonus, rng, spec.Flat, critMultiplier);
        }
    }
}
