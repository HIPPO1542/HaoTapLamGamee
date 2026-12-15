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

        private static VariantDefinition Variant(VariantType t) =>
            AssetDatabase.LoadAssetAtPath<VariantDefinition>($"Assets/_Project/Data/Variants/Variant_{t}.asset");

        [TestCase("Skill6_DiBien", 6, 16, 22, 14f)]
        [TestCase("Skill7_KhongChe", 7, 20, 28, 19f)]
        [TestCase("Skill8_LinhVuc", 8, 35, 49, 50f)]
        public void Slots6To8_CostPercentOfMaxKi(string file, int slot, int kiLevel1, int kiLevel7, float cooldown)
        {
            SkillDefinition def = Skill(file);
            Assert.AreEqual(slot, def.Slot);
            Assert.AreEqual(kiLevel1 * 100, def.GetKiCost(1, 10_000));
            Assert.AreEqual(kiLevel7 * 100, def.GetKiCost(7, 10_000), 50);
            Assert.AreEqual(cooldown, def.GetCooldown(1));
        }

        [TestCase(VariantType.Loi, "Thiên Lôi Giáng Thế", "Lôi Ngục Tê Liệt", 120)]
        [TestCase(VariantType.Phong, "Cuồng Phong Trảm", "Bão Tố Đẩy Lùi", 100)]
        [TestCase(VariantType.AmAnh, "Ám Hồn Thực Tâm", "Xiềng Xích Bóng Tối", 100)]
        [TestCase(VariantType.TrieuHoan, "Triệu Hồi Linh Thú", "Lồng Giam Hư Không", 100)]
        public void Variants_HaveNamesAndArt(VariantType t, string attack, string control, int kiPercent)
        {
            VariantDefinition v = Variant(t);
            Assert.AreEqual(attack, v.Attack.Name);
            Assert.AreEqual(control, v.Control.Name);
            Assert.AreEqual(kiPercent, v.KiCostPercent);
            Assert.IsTrue(v.AttackIcon != null && v.ControlIcon != null && v.AttackFx != null && v.ControlFx != null);
        }

        [TestCase(DomainType.KhongGian, "Hư Không Đoạn Tuyệt", 192f)]
        [TestCase(DomainType.TamLinh, "Huyễn Cảnh Mê Tâm", 224f)]
        [TestCase(DomainType.Quang, "Thánh Quang Thẩm Phán", 128f)]
        public void Domains_MatchTable(DomainType t, string name, float radius)
        {
            var d = AssetDatabase.LoadAssetAtPath<DomainDefinition>($"Assets/_Project/Data/Domains/Domain_{t}.asset");
            Assert.AreEqual(name, d.Trait.Name);
            Assert.AreEqual(radius, d.Trait.RadiusPixels);
            Assert.AreEqual(5f, d.Trait.Duration);
            Assert.AreEqual(0.6f, d.Trait.CastTime);
            Assert.IsNotNull(d.Icon);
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
