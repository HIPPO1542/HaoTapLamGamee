using MaPhap.Combat;
using MaPhap.Skills;
using MaPhap.Stats;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class SkillLevelTests
    {
        [Test]
        public void Multipliers_Level1To7()
        {
            Assert.AreEqual(1f, SkillLevelRules.DamageMultiplier(1));
            Assert.AreEqual(2.25f, SkillLevelRules.DamageMultiplier(7), 1e-5f);
            Assert.AreEqual(0.8f, SkillLevelRules.CooldownMultiplier(7), 1e-5f);
            Assert.AreEqual(1.4f, SkillLevelRules.KiPercentMultiplier(7), 1e-5f);
            Assert.AreEqual(5, SkillLevelRules.ProcChanceBonus(5));
            Assert.AreEqual(2.25f, SkillLevelRules.DamageMultiplier(99), 1e-5f, "Kẹp ở cấp 7");
        }

        [Test]
        public void LevelCaps_ByBreakthrough()
        {
            Assert.AreEqual(4, SkillLevelRules.MaxLevelFor(1, 0));
            Assert.AreEqual(0, SkillLevelRules.MaxLevelFor(6, 0), "Ô 6 chưa mở");
            Assert.AreEqual(0, SkillLevelRules.MaxLevelFor(8, 1), "Ô 8 chưa mở ở Đột phá lần 1");
            Assert.AreEqual(6, SkillLevelRules.MaxLevelFor(5, 1));
            Assert.AreEqual(5, SkillLevelRules.MaxLevelFor(7, 1));
            Assert.AreEqual(7, SkillLevelRules.MaxLevelFor(8, 2));
        }

        [Test]
        public void KiCost_FixedForSlot1_PercentForSlot6To8()
        {
            var s = ScriptableObject.CreateInstance<SkillDefinition>();
            Assert.AreEqual(2, s.GetKiCost(1, 999_999), "Ô 1 tốn KI cố định, không phụ thuộc KI tối đa");
            Assert.AreEqual(700, s.GetKiCost(4, 999_999));
            Assert.AreEqual(8_400, s.GetKiCost(7, 999_999));
            Assert.AreEqual(0.48f, s.GetCooldown(7), 1e-4f);
            Assert.AreEqual(225f, s.GetDamagePercent(7), 1e-3f);

            s.SetupLevels(KiCostMode.PercentOfMaxKi, null, 16f, 14f, 100f);
            Assert.AreEqual(1600, s.GetKiCost(1, 10_000), "Ô 6: 16% KI tối đa");
            Assert.AreEqual(2240, s.GetKiCost(7, 10_000), "Cấp 7: 16% × 140%");
            Object.DestroyImmediate(s);
        }

        [Test]
        public void HardControl_HasSixSecondImmunity()
        {
            var st = new StatusEffectState();
            Assert.IsTrue(st.ApplyStun(1.2f, 2.5f, 0f));
            Assert.IsFalse(st.ApplyStun(1.2f, 2.5f, 3f), "Trong 6 giây không choáng lại được");
            Assert.IsTrue(st.ApplyStun(1.2f, 2.5f, 6.1f));
            Assert.IsTrue(st.ApplyFreeze(1.5f, 35, 2.5f, 0f));
            Assert.IsFalse(st.ApplyFreeze(1.5f, 35, 2.5f, 5f));
        }

        [Test]
        public void Poison_AlsoReducesKiRestore()
        {
            var s = new CharacterStats(new StatSettings { BaseHp = 200, BaseKi = 200 });
            s.TrySpendKi(150);
            s.HealReductionPercent = 30;
            s.RestoreKi(100);
            Assert.AreEqual(120, s.Ki);
        }
    }
}
