using MaPhap.Core;
using MaPhap.Elements;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class OriginTests
    {
        [TestCase(ElementType.Kim,6)]
        [TestCase(ElementType.Moc,6)]
        [TestCase(ElementType.Thuy,4)]
        [TestCase(ElementType.Hoa,3)]
        [TestCase(ElementType.Tho,6)]
        public void Training(ElementType element, int total)
        {
            var p = new OriginProfile { Element = element };
            var lore = VillageLore.For(element);
            Assert.IsFalse(p.Advance(Lesson.Report));
            foreach (Lesson step in new[]{Lesson.Elder,Lesson.Inspect,Lesson.Collect,Lesson.Mentor})
                Assert.IsTrue(p.Advance(step));
            Assert.IsFalse(p.Strike(lore,p.NextPost(lore),false));
            if (element == ElementType.Tho) Assert.IsFalse(p.Strike(lore,1,true));
            for (int i=0; i<total; i++)
            {
                Assert.IsTrue(p.Strike(lore,p.NextPost(lore),true));
                p = JsonUtility.FromJson<OriginProfile>(JsonUtility.ToJson(p));
            }
            Assert.AreEqual(-1,p.NextPost(lore));
            if (element == ElementType.Moc) Assert.IsTrue(p.Advance(Lesson.Valve));
            Assert.IsTrue(p.Advance(Lesson.Graduate));
            Assert.AreEqual(2,p.OpenSlots);
            Assert.IsFalse(p.Advance(Lesson.Graduate));
        }

        [Test]
        public void FruitCannotAccumulateBeyondCapacity()
        {
            var data = ScriptableObject.CreateInstance<OriginSettings>();
            try
            {
                var p = new OriginProfile();
                Assert.AreEqual(data.Capacity,p.Harvest(99999,data));
                Assert.AreEqual(0,p.Harvest(99999,data));
                Assert.AreEqual(1,p.Harvest(99999 + data.HarvestSeconds,data));
                p.Step = Lesson.Graduate;
                p.Advance(Lesson.Graduate);
                Assert.AreEqual(Lesson.Report,p.Step);
            }
            finally { Object.DestroyImmediate(data); }
        }

        [Test]
        public void CharacterNames()
        {
            Assert.AreEqual("Hào",OriginProfile.CleanName("  Hào "));
            Assert.IsNull(OriginProfile.CleanName("<b>Hào"));
            Assert.IsNull(OriginProfile.CleanName(" "));
        }
    }
}
