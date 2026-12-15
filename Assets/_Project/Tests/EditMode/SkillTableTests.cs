using MaPhap.Elements;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEditor;

namespace MaPhap.Tests
{
    /// <summary>Asset kỹ năng ô 3–8 phải khớp bảng số liệu Hào duyệt 15/12.</summary>
    public class SkillTableTests
    {
        private static SkillDefinition Skill(string file) =>
            AssetDatabase.LoadAssetAtPath<SkillDefinition>($"Assets/_Project/Data/{file}.asset");

        private static ElementDefinition Element(ElementType t) =>
            AssetDatabase.LoadAssetAtPath<ElementDefinition>($"Assets/_Project/Data/Elements/Element_{t}.asset");

        private static void AssertFixedKi(SkillDefinition def, int slot, float cooldown, params long[] ki)
        {
            Assert.IsNotNull(def);
            Assert.AreEqual(slot, def.Slot);
            for (int i = 0; i < 7; i++) Assert.AreEqual(ki[i], def.GetKiCost(i + 1, 0), $"Cấp {i + 1}");
            Assert.AreEqual(cooldown, def.GetCooldown(1), 1e-4f);
            Assert.AreEqual(cooldown * 0.8f, def.GetCooldown(7), 1e-3f);
        }

        [Test]
        public void Slot3_KiAndCooldown() => AssertFixedKi(Skill("Skill3_CoDong"), 3, 6f, 6, 60, 530, 2_800, 7_300, 12_000, 34_000);

        [TestCase(ElementType.Kim, "Ảnh Kim Độn", 160f, 120f)]
        [TestCase(ElementType.Moc, "Lướt Dây Leo", 192f, 0f)]
        [TestCase(ElementType.Thuy, "Thủy Lưu Bộ", 144f, 0f)]
        [TestCase(ElementType.Hoa, "Hỏa Diệm Xung", 128f, 15f)]
        [TestCase(ElementType.Tho, "Địa Long Độn", 160f, 120f)]
        public void Slot3_MatchesTable(ElementType t, string name, float distance, float damage)
        {
            Skill3Trait s = Element(t).Skill3;
            Assert.AreEqual(name, s.Name);
            Assert.AreEqual(distance, s.DistancePixels);
            Assert.AreEqual(damage, s.DamagePercent);
            Assert.IsNotNull(Element(t).Skill3Icon);
        }
    }
}
