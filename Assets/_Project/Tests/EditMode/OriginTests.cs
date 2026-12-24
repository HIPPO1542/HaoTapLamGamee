using MaPhap.Core;
using MaPhap.Elements;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class OriginTests
    {
        [TestCase("Map_TanTich", 1_000_000L, 20_000_000L)]
        [TestCase("Map_W12", 15_000_000L, 150_000_000L)]
        public void HiddenGateUsesInclusivePowerOnly(string map, long min, long max)
        {
            var p = new OriginProfile { Map = map, Step = Lesson.Complete, Mq06TurnedIn = true };
            p.Tl = min - 1;
            Assert.AreEqual("Map_Lang", OriginRoute.Resume(p));
            p.Tl = min;
            Assert.AreEqual(map, OriginRoute.Resume(p));
            p.Tl = max;
            Assert.AreEqual(map, OriginRoute.Resume(p));
            Assert.IsNull(MaPhap.World.HiddenMaps.Denial(map, max, 9));
            Assert.IsNotNull(MaPhap.World.HiddenMaps.Denial(map, max, 12));
            p.Tl++;
            Assert.AreEqual("Map_Lang", OriginRoute.Resume(p));
            Assert.IsNull(MaPhap.World.HiddenMaps.Denial("Map_HangSoi", long.MaxValue));
        }

        [Test]
        public void HuntWindowsUseVietnamTime()
        {
            foreach (int hour in new[] { 4, 12, 20 })
            {
                long start = 86400L + (hour - 7) * 3600L;
                Assert.AreEqual(0, MaPhap.World.BossHunt.Window(start - 1));
                long window = MaPhap.World.BossHunt.Window(start);
                Assert.Greater(window, 0);
                Assert.AreEqual(window, MaPhap.World.BossHunt.Window(start + 3599));
                Assert.AreEqual(0, MaPhap.World.BossHunt.Window(start + 3600));
            }
            for (int i = 1; i < 2000; i++)
            {
                var pick = MaPhap.World.BossHunt.Pick(i);
                Assert.AreEqual(pick.id, MaPhap.World.BossHunt.Pick(i).id);
                string key = pick.id.Substring(pick.id.LastIndexOf('/') + 1);
                Assert.IsNull(MaPhap.World.HiddenMaps.Find(key));
                Assert.IsFalse(MaPhap.World.WorldAtlas.Safe(MaPhap.World.WorldAtlas.Number(key)));
                Assert.IsFalse(key is "Map_Nha" or "Map_Lang");
            }
        }

        [Test]
        public void HiddenGemsPersistAndStack()
        {
            var p = new OriginProfile();
            int used = p.Inventory.Used(p);
            for (int i=OriginBag.FirstGem; i<=OriginBag.LastGem; ++i)
                Assert.IsTrue(p.Inventory.GiveDrop(p, i));
            var copy = JsonUtility.FromJson<OriginProfile>(JsonUtility.ToJson(p));
            Assert.AreEqual(used + 9, copy.Inventory.Used(copy));
            Assert.AreEqual(1, copy.Inventory.Count(copy, OriginBag.LastGem));
        }

        [Test]
        public void FiveRoutesHaveDistinctLocationsUntilTheSharedTown()
        {
            var ids = new System.Collections.Generic.HashSet<string>();
            var titles = new System.Collections.Generic.HashSet<string>();
            for (int i=0; i<5; i++)
            {
                var p = new OriginProfile { Element=(ElementType)i, Step=Lesson.Complete, Tl=1_000_000 };
                foreach (var map in new[] { "Map_Nha","Map_Lang","Map_CanhDong","Map_BiaRung",
                    "Map_DuongMon","Map_HangSoi","Map_TanTich" })
                {
                    p.Map = map;
                    Assert.AreEqual(map,OriginRoute.Resume(p));
                    Assert.IsTrue(ids.Add(OriginRoute.Id(p,map)));
                    Assert.IsTrue(titles.Add(OriginRoute.Name(p.Local,map)));
                }
                Assert.AreEqual("C2/ThacBac",OriginRoute.Id(p,OriginRoute.Town));
                p.AtStation = true;
                Assert.AreEqual("Transit/VanMon",OriginRoute.Id(p,"Map_Lang"));
            }
            Assert.AreEqual(35,ids.Count);
        }

        [Test]
        public void OldSaveReturnsToHomeWithoutGrantingAccessToClusterTwo()
        {
            var p = new OriginProfile { Element=ElementType.Hoa, Map=OriginRoute.Town,
                Step=Lesson.Complete, Tl=15000000, LastVillage=3 };
            Assert.AreEqual("Map_Lang",OriginRoute.Resume(p));
            Assert.AreEqual(ElementType.Thuy,p.Local);
            p.Mq06TurnedIn = true;
            Assert.AreEqual(OriginRoute.Town,OriginRoute.Resume(p));
            p.Map = "Map_Nha";
            Assert.AreEqual("Map_Nha",OriginRoute.Resume(p));
            Assert.AreEqual(ElementType.Hoa,p.Local);
            string key = OriginRoute.RestoreChest(p.Element,"Map_Lang/Ruong_Lang");
            Assert.AreEqual("C1/Hoa/Map_Lang/Ruong_Lang",key);
            Assert.AreEqual(key,OriginRoute.RestoreChest(p.Element,key));
            p.LastVillage = 2;
            p.Map = "Map_HangSoi";
            p.Step = Lesson.Return;
            Assert.AreEqual("Map_HangSoi",OriginRoute.Resume(p));
            Assert.IsFalse(p.CanEnterClusterTwo);
            Assert.AreEqual(p.Element,p.Local);
        }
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
