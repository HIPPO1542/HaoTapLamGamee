using MaPhap.Elements;
using MaPhap.Skills;
using MaPhap.Stats;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Tests
{
    public class Skill2RulesTests
    {
        private static ElementDefinition Element(ElementType t) =>
            AssetDatabase.LoadAssetAtPath<ElementDefinition>($"Assets/_Project/Data/Elements/Element_{t}.asset");

        [TestCase(ElementType.Kim, "Xuyên Tâm Chỉ", 300f, 1, 320f)]
        [TestCase(ElementType.Moc, "Độc Châm Liên Xạ", 90f, 3, 224f)]
        [TestCase(ElementType.Thuy, "Thủy Tiễn Xoáy", 280f, 1, 288f)]
        [TestCase(ElementType.Hoa, "Hỏa Cầu Nén", 340f, 1, 256f)]
        [TestCase(ElementType.Tho, "Phi Thạch Kích", 200f, 1, 192f)]
        public void Assets_MatchApprovedTable(ElementType t, string name, float percent, int count, float range)
        {
            ElementDefinition e = Element(t);
            Assert.AreEqual(name, e.Skill2.Name);
            Assert.AreEqual(percent, e.Skill2.DamagePercent);
            Assert.AreEqual(count, e.Skill2.Count);
            Assert.AreEqual(range, e.Skill2.RangePixels);
            Assert.IsNotNull(e.Skill2Sprite, "Phải có hình đạn");
        }

        [Test]
        public void Skill2Asset_KiAndCooldownByLevel()
        {
            var def = AssetDatabase.LoadAssetAtPath<SkillDefinition>("Assets/_Project/Data/Skill2_TamXa.asset");
            Assert.AreEqual(2, def.Slot);
            long[] ki = { 5, 50, 440, 2_300, 6_100, 10_000, 28_000 };
            for (int i = 0; i < 7; i++) Assert.AreEqual(ki[i], def.GetKiCost(i + 1, 999));
            Assert.AreEqual(3.5f, def.GetCooldown(1), 1e-4f);
            Assert.AreEqual(2.8f, def.GetCooldown(7), 1e-4f);
        }

        [Test]
        public void Roll_FlatAndCritMultiplier()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                DamageRoll r = DamageCalculator.Roll(10, 200f, 100, new System.Random(seed), 300, 2.5f);
                Assert.IsTrue(r.Critical);
                Assert.That(r.Amount, Is.InRange(720, 880)); // (20 + 300) ±10% × 2,5
            }
        }

        [Test]
        public void RangeGrowsAtLevel2And6()
        {
            Assert.AreEqual(1f, SkillLevelRules.RangeMultiplier(1));
            Assert.AreEqual(1.05f, SkillLevelRules.RangeMultiplier(2));
            Assert.AreEqual(1.15f, SkillLevelRules.RangeMultiplier(6));
        }

        [Test]
        public void Unlocks_OnlySlot1ByDefault()
        {
            var go = new GameObject("unlocks");
            var u = go.AddComponent<SkillUnlocks>();
            int changed = 0;
            u.Changed += () => changed++;
            Assert.IsTrue(u.IsUnlocked(1));
            for (int i = 2; i <= 8; i++) Assert.IsFalse(u.IsUnlocked(i));
            u.Set(2, true);
            u.Set(2, true);
            Assert.IsTrue(u.IsUnlocked(2));
            Assert.AreEqual(1, changed);
            Assert.IsFalse(u.IsUnlocked(0));
            Assert.IsFalse(u.IsUnlocked(9));
            Object.DestroyImmediate(go);
        }
    }
}
