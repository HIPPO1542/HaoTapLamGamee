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

        [Test]
        public void Slot4_KiAndCooldown() => AssertFixedKi(Skill("Skill4_ChuyenBiet"), 4, 11f, 12, 130, 1_100, 5_500, 15_000, 25_000, 67_000);

        [TestCase(ElementType.Kim, "Loạn Vũ Kim Châm", 0f, 2f, 480f)]
        [TestCase(ElementType.Moc, "Vùng Bào Tử Sinh Mệnh", 96f, 5f, 200f)]
        [TestCase(ElementType.Thuy, "Hàn Băng Trận", 112f, 4f, 200f)]
        [TestCase(ElementType.Hoa, "Liệt Hỏa Bạo Oanh", 128f, 1.5f, 440f)]
        [TestCase(ElementType.Tho, "Địa Chấn Khiêu Khích", 112f, 3f, 180f)]
        public void Slot4_MatchesTable(ElementType t, string name, float radius, float duration, float totalDamage)
        {
            Skill4Trait s = Element(t).Skill4;
            Assert.AreEqual(name, s.Name);
            Assert.AreEqual(radius, s.RadiusPixels);
            Assert.AreEqual(duration, s.Duration);
            float ticks = s.Interval > 0f ? s.Duration / s.Interval : 0f;
            Assert.AreEqual(totalDamage, s.BurstPercent + s.TickPercent * ticks, 1e-3f);
            Assert.IsNotNull(Element(t).Skill4Icon);
            Assert.IsNotNull(Element(t).Skill4Fx);
        }

        [Test]
        public void Slot5_KiAndCooldown() => AssertFixedKi(Skill("Skill5_HoTro"), 5, 16f, 15, 160, 1_300, 6_900, 18_000, 31_000, 84_000);

        [TestCase(ElementType.Kim, "Sát Ý Bộc Phát", 5f)]
        [TestCase(ElementType.Moc, "Kết Giới Mộc Linh", 4f)]
        [TestCase(ElementType.Thuy, "Thủy Giáp Hộ Thể", 5f)]
        [TestCase(ElementType.Hoa, "Cuồng Viêm Nội Tức", 6f)]
        [TestCase(ElementType.Tho, "Bất Hoại Kim Thân", 6f)]
        public void Slot5_MatchesTable(ElementType t, string name, float duration)
        {
            Assert.AreEqual(name, Element(t).Skill5.Name);
            Assert.AreEqual(duration, Element(t).Skill5.Duration);
            Assert.IsNotNull(Element(t).Skill5Icon);
        }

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
