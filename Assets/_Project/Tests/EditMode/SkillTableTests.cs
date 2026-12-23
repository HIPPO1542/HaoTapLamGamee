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

        [Test]
        public void All45Builds_HaveMatchingRuntimeAndRebuildData()
        {
            int count = 0;
            foreach (VariantType type in new[] { VariantType.Loi, VariantType.AmAnh, VariantType.TrieuHoan })
            {
                var data = Variant(type);
                var expected = VariantPresets.Factors(type);
                Assert.AreEqual(VariantPresets.Attack(type).Cooldown, data.Attack.Cooldown);
                Assert.AreEqual(VariantPresets.Control(type).Cooldown, data.Control.Cooldown);
                foreach (ElementType e in System.Enum.GetValues(typeof(ElementType)))
                foreach (DomainType d in System.Enum.GetValues(typeof(DomainType)))
                {
                    float factor = data.Factor(e, d);
                    Assert.AreEqual(expected[(int)e * 3 + (int)d], factor);
                    Assert.That(factor, Is.InRange(0.94f, 1.06f));
                    count++;
                }
            }
            Assert.AreEqual(45, count);
        }

        [Test]
        public void Hoa_MaxRank_MatchesCombatDesign()
        {
            var skill = Skill("Skill5_HoTro");
            var buff = Element(ElementType.Hoa).Skill5;
            Assert.AreEqual(4, buff.Duration);
            Assert.AreEqual(8, skill.GetCooldown(7));
            Assert.AreEqual(20, buff.At(7).DamagePercent);
            Assert.AreEqual(8, buff.At(7).TeamPercent);
            Assert.AreEqual(0, buff.At(7).KiRestorePercent);
            Assert.AreEqual(30, Element(ElementType.Hoa).Combat.Value1);
        }

        private static void AssertFixedKi(SkillDefinition def, int slot, float cooldown, params long[] ki)
        {
            Assert.IsNotNull(def);
            Assert.AreEqual(slot, def.Slot);
            for (int i = 0; i < 7; i++) Assert.AreEqual(ki[i], def.GetKiCost(i + 1, 0), $"Cấp {i + 1}");
            Assert.AreEqual(cooldown, def.GetCooldown(1), 1e-4f);
            Assert.AreEqual(cooldown * 0.8f, def.GetCooldown(7), 1e-3f);
        }

        [Test]
        public void Slot3_KiAndCooldown() => AssertFixedKi(Skill("Skill3_CoDong"), 3, 2f, 2, 6, 50, 240, 600, 1_000, 2_400);

        [Test]
        public void Slot4_KiAndCooldown() => AssertFixedKi(Skill("Skill4_ChuyenBiet"), 4, 5f, 3, 15, 120, 600, 1_500, 2_400, 6_000);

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
        public void Slot5_KiAndCooldown()
        {
            var skill = Skill("Skill5_HoTro");
            Assert.AreEqual(10f, skill.Cooldown);
            for (int level = 1; level <= 7; level++)
                Assert.AreEqual(25000, skill.GetKiCost(level, 500000));
        }

        [TestCase(ElementType.Kim, "Sát Ý Bộc Phát", 5f)]
        [TestCase(ElementType.Moc, "Kết Giới Mộc Linh", 4f)]
        [TestCase(ElementType.Thuy, "Thủy Giáp Hộ Thể", 5f)]
        [TestCase(ElementType.Hoa, "Cuồng Viêm Nội Tức", 4f)]
        [TestCase(ElementType.Tho, "Bất Hoại Kim Thân", 6f)]
        public void Slot5_MatchesTable(ElementType t, string name, float duration)
        {
            Assert.AreEqual(name, Element(t).Skill5.Name);
            Assert.AreEqual(duration, Element(t).Skill5.Duration);
            Assert.IsNotNull(Element(t).Skill5Icon);
        }

        /// <summary>Đối chiếu từng ô của bảng trong docs/BUFF_O_5.md với asset.</summary>
        [Test]
        public void Slot5_LevelTable_MatchesDocument()
        {
            void Row(ElementType t, System.Func<Skill5Level, float> pick, params float[] values)
            {
                Assert.AreEqual(7, Element(t).Skill5.Levels.Length);
                for (int i = 0; i < 7; i++) Assert.AreEqual(values[i], pick(Element(t).Skill5.At(i + 1)), 1e-4f, $"{t} cấp {i + 1}");
            }
            Row(ElementType.Kim, v => v.AttackSpeedPercent, 14, 15, 16, 17, 18, 19, 20);
            Row(ElementType.Kim, v => v.CritBonus, 3, 3.5f, 4, 4.5f, 5, 5.5f, 6);
            Row(ElementType.Kim, v => v.CritMultiplier, 2.05f, 2.05f, 2.1f, 2.1f, 2.15f, 2.15f, 2.2f);
            Row(ElementType.Kim, v => v.GiapPercent, -10, -10, -10, -10, -10, -10, -10);
            Row(ElementType.Kim, v => v.TeamPercent, 4, 5, 6, 7, 8, 9, 10);
            Row(ElementType.Moc, v => v.HealPercent, 6, 7, 8, 9, 10, 11, 12);
            Row(ElementType.Moc, v => v.HealPerSecondPercent, 1, 1, 1.25f, 1.5f, 1.5f, 1.75f, 2);
            Row(ElementType.Thuy, v => v.ShieldPercent, 8, 9, 10, 11, 12, 13, 14);
            Row(ElementType.Thuy, v => v.ReducePercent, 4, 5, 6, 7, 8, 9, 10);
            Row(ElementType.Thuy, v => v.MoveSpeedPercent, 8, 10, 12, 14, 16, 18, 20);
            Row(ElementType.Thuy, v => v.TeamPercent, 8, 10, 12, 14, 16, 18, 20);
            Row(ElementType.Hoa, v => v.DamagePercent, 14, 15, 16, 17, 18, 19, 20);
            Row(ElementType.Hoa, v => v.TeamPercent, 5, 5.5f, 6, 6.5f, 7, 7.5f, 8);
            Row(ElementType.Hoa, v => v.KiRestorePercent, 0, 0, 0, 0, 0, 0, 0);
            Row(ElementType.Tho, v => v.ShieldPercent, 13, 15, 17, 19, 21, 23, 25);
            Row(ElementType.Tho, v => v.GiapPercent, 22, 25, 28, 31, 34, 37, 40);
            Row(ElementType.Tho, v => v.ReflectPercent, 4, 5, 6, 7, 8, 9, 10);
            Row(ElementType.Tho, v => v.TeamPercent, 6, 7, 8, 9, 10, 11, 12);
            Assert.AreEqual(0.5f, Element(ElementType.Tho).Skill5.KiPercentPerBlock);
            Assert.AreEqual(3, Element(ElementType.Tho).Skill5.KiBlockLimit);
            Assert.AreEqual(2f, Element(ElementType.Hoa).Skill5.HpCostPercent);
        }

        private static VariantDefinition Variant(VariantType t) =>
            AssetDatabase.LoadAssetAtPath<VariantDefinition>($"Assets/_Project/Data/Variants/Variant_{t}.asset");

        [TestCase("Skill6_DiBien", 6, 4, 5.6f, 14f)]
        [TestCase("Skill7_KhongChe", 7, 5, 7f, 19f)]
        [TestCase("Skill8_LinhVuc", 8, 12, 16.8f, 50f)]
        public void Slots6To8_CostPercentOfMaxKi(string file, int slot, int kiLevel1, float kiLevel7, float cooldown)
        {
            SkillDefinition def = Skill(file);
            Assert.AreEqual(slot, def.Slot);
            Assert.AreEqual(kiLevel1 * 100, def.GetKiCost(1, 10_000));
            Assert.AreEqual(kiLevel7 * 100, def.GetKiCost(7, 10_000), 1);
            Assert.AreEqual(cooldown, def.GetCooldown(1));
        }

        [TestCase(VariantType.Loi, "Thiên Lôi Giáng Thế", "Lôi Ấn Bộc Phá", 120)]
        [TestCase(VariantType.Phong, "Cuồng Phong Trảm", "Bão Tố Đẩy Lùi", 100)]
        [TestCase(VariantType.AmAnh, "Ám Hồn Thực Tâm", "Xiềng Xích Bóng Tối", 100)]
        [TestCase(VariantType.TrieuHoan, "Triệu Hồi Linh Thú", "Linh Thú Hộ Chủ", 100)]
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
