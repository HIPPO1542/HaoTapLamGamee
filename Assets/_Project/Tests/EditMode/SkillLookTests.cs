using System.Linq;
using MaPhap.Elements;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEditor;

namespace MaPhap.Tests
{
    public class SkillLookTests
    {
        [Test]
        public void AllSkillStampsAreDistinct()
        {
            var glyphs=Enumerable.Range(0,36).Select(i=>MaPhap.Placeholder.PlaceholderSkillIcons.Stamp(i).Pixels).ToArray();
            for(int i=0;i<glyphs.Length;i++)
            {
                Assert.AreEqual(32*32,glyphs[i].Length);
                Assert.AreEqual(0,glyphs[i][0].a);
                Assert.Greater(glyphs[i].Count(c=>c.a==255),900);
                Assert.Greater(glyphs[i].Distinct().Count(),8);
                for(int j=0;j<i;j++) Assert.IsFalse(glyphs[i].SequenceEqual(glyphs[j]),$"Trùng ô {i} và {j}");
            }
        }

        [Test]
        public void EveryLevel_LooksRicherThanTheOneBefore()
        {
            Assert.AreEqual(1f, SkillLook.Size(1), "Cấp 1 giữ nguyên hình đã duyệt");
            Assert.AreEqual(0, SkillLook.Motes(1));
            for (int level = 2; level <= SkillLevelRules.MaxLevel; level++)
            {
                Assert.Greater(SkillLook.Size(level), SkillLook.Size(level - 1));
                Assert.Greater(SkillLook.Motes(level), SkillLook.Motes(level - 1));
            }
        }

        [Test]
        public void BigChanges_AtLevels3_5_7()
        {
            int[] tiers = { 0, 0, 1, 1, 2, 2, 3 };
            for (int level = 1; level <= 7; level++) Assert.AreEqual(tiers[level - 1], SkillLook.Tier(level));
            Assert.AreEqual(0f, SkillLook.SpiritSize(4));
            Assert.Greater(SkillLook.SpiritSize(5), 0f);
            Assert.Greater(SkillLook.SpiritSize(7), SkillLook.SpiritSize(6));
        }

        [Test]
        public void EveryElement_HasHighLevelArt([Values] ElementType type)
        {
            var def = AssetDatabase.LoadAssetAtPath<ElementDefinition>($"Assets/_Project/Data/Elements/Element_{type}.asset");
            Assert.AreEqual(4, def.AwakenShot.Length);
            Assert.AreEqual(5, def.Spirit.Length);
            Assert.AreSame(def.ShotFrames, SkillLook.Shot(def, 4));
            Assert.AreSame(def.AwakenShot, SkillLook.Shot(def, 5));
        }

        [Test]
        public void EveryVariant_HasSpirit([Values] VariantType type)
        {
            var def = AssetDatabase.LoadAssetAtPath<VariantDefinition>($"Assets/_Project/Data/Variants/Variant_{type}.asset");
            Assert.AreEqual(5, def.Spirit.Length);
        }

        [Test]
        public void EveryDomain_HasSpirit([Values] DomainType type)
        {
            var def = AssetDatabase.LoadAssetAtPath<DomainDefinition>($"Assets/_Project/Data/Domains/Domain_{type}.asset");
            Assert.AreEqual(5, def.Spirit.Length);
        }
    }
}
