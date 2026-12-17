using System;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Stats;

namespace MaPhap.Skills
{
    /// <summary>Thông số một lần trúng đòn của kỹ năng.</summary>
    public struct SkillHitSpec
    {
        /// <summary>% Công Lực, đã nhân cấp và buff.</summary>
        public float Percent;
        /// <summary>Sát thương cộng thẳng trước dao động (Thổ ô 2: theo Giáp).</summary>
        public long Flat;
        /// <summary>Điểm % chí mạng cộng thêm cho riêng chiêu này.</summary>
        public int CritBonus;
        /// <summary>0 = dùng mặc định (×2).</summary>
        public float CritMultiplier;
        /// <summary>Điểm % cơ hội hiệu ứng cộng thêm (cấp kỹ năng, đòn kết).</summary>
        public int ProcBonus;
        /// <summary>Đòn này có được gieo hiệu ứng hệ không.</summary>
        public bool CanProc;
        /// <summary>% Giáp bị bỏ qua (100 = sát thương chuẩn).</summary>
        public int GiapIgnorePercent;
    }

    public readonly struct SkillHitResult
    {
        public readonly long Dealt;
        public readonly bool Critical;
        public readonly bool Proc;

        public SkillHitResult(long dealt, bool critical, bool proc)
        {
            Dealt = dealt;
            Critical = critical;
            Proc = proc;
        }
    }

    /// <summary>Gây sát thương kỹ năng lên một mục tiêu: khắc hệ, chí mạng, Giáp, hiệu ứng hệ. Dùng chung cho mọi ô.</summary>
    public static class SkillHit
    {
        public static SkillHitResult Deal(CharacterStats me, ElementDefinition element, Damageable target, in SkillHitSpec spec, Random rng)
        {
            ElementCombat combat = element != null ? element.Combat : default;
            int counter = 0, proc = spec.ProcBonus;
            // Tương khắc ngũ hành theo hệ mục tiêu (không áp lên Boss), nhân sau khi trừ Giáp.
            if (element != null && ElementAffinity.TryGet(target, out ElementType targetType))
            {
                var status = target.GetComponent<StatusEffects>();
                bool boss = status != null && status.IsBoss;
                counter = ElementCounter.DamagePercent(element.Type, targetType, boss);
                proc += ElementCounter.ProcBonus(element.Type, targetType, boss);
            }
            if (combat.Effect != ElementEffectKind.None) combat.ProcChance += proc;

            float critMultiplier = spec.CritMultiplier > 0f ? spec.CritMultiplier : DamageCalculator.CriticalMultiplier;
            critMultiplier = Math.Max(critMultiplier, me.CritMultiplierFloor); // Sát Ý Bộc Phát
            DamageRoll roll = DamageCalculator.Roll(me.CongLuc, spec.Percent, me.CritChance + spec.CritBonus, rng, spec.Flat, critMultiplier);
            long dealt = target.ReceiveHit(roll.Amount, roll.Critical, spec.GiapIgnorePercent, me, counter);
            bool applied = spec.CanProc && ElementOnHit.TryApply(combat, me, target, dealt, rng);
            return new SkillHitResult(dealt, roll.Critical, applied);
        }
    }
}
