using System.Linq;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Tests
{
    public class OriginCampaignTests
    {
        private OriginSettings _data;
        private OriginProfile _p;
        private OriginCampaign Q => _p.Quests;
        private OriginBag Bag => _p.Inventory;

        [SetUp]
        public void Begin()
        {
            _data = AssetDatabase.LoadAssetAtPath<OriginSettings>("Assets/_Project/Data/OriginSettings.asset");
            _p = new OriginProfile { Name = "Mây", Step = Lesson.Complete };
        }

        [TestCase(ElementType.Kim,"Dê Thiết Giáp","Lợn Máy Đồng","Ưng Sư","Bạch Hổ Kim Giáp")]
        [TestCase(ElementType.Moc,"Gấu Trúc Đỏ","Thụ Nhân Rêu","Kỳ Đà Hoa","Báo Sừng Cổ Thụ")]
        [TestCase(ElementType.Thuy,"Rái Cá Vỏ Ốc","Rùa San Hô","Tôm Hùm Tím","Giao Long Bích Hải")]
        [TestCase(ElementType.Hoa,"Cáo Bờm Lửa","Trâu Dung Nham","Hỏa Tích","Song Đầu Hỏa Khuyển")]
        [TestCase(ElementType.Tho,"Tê Tê Ngọc","Tê Giác Đá","Bọ Cạp Vàng","Voi Ma Mút Cổ")]
        public void CampaignFromOldProfile(ElementType type,string forest,string road,string elite,string boss)
        {
            _p = JsonUtility.FromJson<OriginProfile>("{\"Name\":\"Mây\",\"Step\":11}");
            _p.Element = type;
            var hunt = _data.Targets(type);
            void Exists(string map,EnemyDefinition form,string name)
            {
                Assert.AreEqual(name,form.DisplayName);
                var level = Resources.Load<GameObject>(RegionalMap.Path(type,map));
                Assert.IsTrue(level.GetComponentsInChildren<EnemyController>().Any(e=>e.Definition==form),name);
            }
            Exists("Map_BiaRung",hunt.forest,forest);
            Exists("Map_DuongMon",hunt.road,road);
            Exists("Map_HangSoi",hunt.elite,elite);
            Exists("Map_HangSoi",hunt.boss,boss);
            Assert.AreEqual(3,_p.OpenSlots);
            Assert.IsFalse(Q.Record("Map_BiaRung",_data.Targets((ElementType)(((int)type+1)%5)).forest,hunt,_data));
            Assert.IsFalse(Q.Record("Map_DuongMon",hunt.forest,hunt,_data));
            for (int i=1;i<=50;i++)
            {
                Assert.IsTrue(Q.Record("Map_BiaRung",hunt.forest,hunt,_data));
                Assert.AreEqual(i/5,Q.Fangs(_data));
                Assert.AreEqual(i==50,Q.Ready(Bag,_data));
            }
            Assert.IsFalse(Q.Record("Map_BiaRung",hunt.forest,hunt,_data));
            _p.LastVillage = ((int)type+1)%5+1;
            Assert.IsFalse(Q.Report(_p,_data));
            _p.LastVillage = 0;
            Assert.IsTrue(Q.Report(_p,_data));
            Assert.AreEqual(4,_p.OpenSlots);
            Q.Outfit(_p,_data);
            Q.Practice(_p,_data,2,89);
            Assert.IsTrue(Q.Report(_p,_data));
            Assert.AreEqual(5,_p.OpenSlots);
            Assert.AreEqual(1,Bag.Counts[22]);
            Assert.IsFalse(Q.Record("Map_BiaRung",hunt.road,hunt,_data));
            for (int i=0;i<80;i++) Assert.IsTrue(Q.Record("Map_DuongMon",hunt.road,hunt,_data));
            Assert.IsTrue(Q.Report(_p,_data));
            Assert.IsTrue(Q.UseCapsule(_p,-1));
            Assert.IsFalse(Q.UseCapsule(_p,-1));
            Assert.AreEqual(35,Bag.Size);
            Assert.IsFalse(Q.Record("Map_HangSoi",hunt.boss,hunt,_data));
            Assert.IsFalse(Q.AcceptDen(14999999,_data));
            Assert.IsTrue(Q.AcceptDen(15000000,_data));
            Assert.IsFalse(Q.Record("Map_TanTich",hunt.boss,hunt,_data));
            Assert.IsTrue(Q.Record("Map_HangSoi",hunt.boss,hunt,_data));
            Assert.IsFalse(Q.Record("Map_HangSoi",hunt.boss,hunt,_data));
            _p = JsonUtility.FromJson<OriginProfile>(JsonUtility.ToJson(_p));
            Assert.IsFalse(_p.CanEnterClusterTwo);
            Assert.IsFalse(Q.Report(_p,_data));
            for (int i=0;i<5;i++) Assert.IsTrue(Q.Record("Map_HangSoi",hunt.elite,hunt,_data));
            Assert.IsFalse(_p.CanEnterClusterTwo);
            Assert.IsTrue(Q.Report(_p,_data));
            Assert.IsTrue(_p.CanEnterClusterTwo);
            Assert.IsFalse(Q.Report(_p,_data));
            Assert.AreEqual(2,_p.Crystals);
        }

        [Test]
        public void PracticeReplacesOnlyMissingGearAndRequiresRetryAfterFailure()
        {
            var hunt = _data.Targets(_p.Element);
            Q.Forest = 50;
            Q.Report(_p,_data);
            Bag.Worn[0] = true;
            Bag.Counts[1] = 1;
            Q.Outfit(_p,_data);
            Q.Outfit(_p,_data);
            Assert.AreEqual(12,Bag.BoundMask);
            Assert.AreEqual(0,Bag.Used(_p));
            Q.Practice(_p,_data,0,0);
            Assert.AreEqual(2,Q.Stones);
            Q.Practice(_p,_data,3,90);
            Assert.AreEqual(0,Q.Stones);
            for (int i=0;i<9;i++) Q.Record("Map_BiaRung",hunt.forest,hunt,_data);
            Q.Practice(_p,_data,3,0);
            Assert.IsFalse(Bag.ReadyForForge);
            Assert.IsTrue(Q.Record("Map_BiaRung",hunt.forest,hunt,_data));
            Assert.IsFalse(Q.Record("Map_BiaRung",hunt.forest,hunt,_data));
            Assert.AreEqual(2,Q.Stones);
            Q.Practice(_p,_data,3,0);
            Assert.IsTrue(Bag.ReadyForForge);
            Bag.Counts[3]++;
            Assert.IsTrue(Bag.Change(_p,3,false));
            Assert.IsFalse(Q.Retrying);
            Assert.IsFalse(Q.Record("Map_BiaRung",hunt.forest,hunt,_data));
            Assert.IsTrue(Bag.Change(_p,3,true,false));
            Assert.IsFalse(Bag.ReadyForForge);
            Assert.IsTrue(Bag.Change(_p,3,false));
            Assert.IsTrue(Bag.Change(_p,3,true,true));
            Assert.IsTrue(Bag.ReadyForForge);
            Bag.Counts[0] = 29;
            Assert.IsFalse(Q.Report(_p,_data));
            Assert.AreEqual(0,_p.Crystals);
            Bag.Counts[0]--;
            Assert.IsTrue(Q.Report(_p,_data));
        }

        [Test]
        public void ExistingUpgradeCountsButOrbDoesNot()
        {
            Q.Stage = Chapter.Forge;
            Bag.Worn = new[] { true,true,true,true,true };
            Bag.UpgradedMask = 16;
            Assert.IsFalse(Q.Report(_p,_data));
            Bag.UpgradedMask = 1;
            Assert.IsTrue(Q.Report(_p,_data));
        }

        [Test]
        public void CaravanNeedsActivationAndEachBridgePaysOnceEvenAfterDen()
        {
            Q.Stage = Chapter.Finished;
            var hunt = _data.Targets(_p.Element);
            Assert.IsTrue(Q.Inspect(2));
            Assert.IsFalse(Q.Inspect(2));
            Q.Inspect(1);
            Q.Inspect(0);
            Assert.AreEqual(0,Q.ReportSide(999999,_data));
            Assert.AreEqual(900000,Q.ReportSide(1000000,_data));
            Assert.AreEqual(0,Q.ReportSide(15000000,_data));
            for (int post=0;post<3;post++)
            {
                Assert.IsFalse(Q.Record("Map_DuongMon",hunt.road,hunt,_data));
                Assert.IsFalse(Q.Inspect(post+1));
                Assert.IsTrue(Q.Inspect(post));
                Assert.IsFalse(Q.Inspect(post));
                for (int i=0;i<10;i++) Assert.IsTrue(Q.Record("Map_DuongMon",hunt.road,hunt,_data));
                Assert.AreEqual(post+1,Q.Posts);
            }
            Assert.AreEqual(0,Q.ReportSide(3999999,_data));
            Assert.AreEqual(1500000,Q.ReportSide(4000000,_data));
            Assert.IsTrue(Q.Inspect(1));
            Assert.IsTrue(Q.Inspect(0));
            Assert.AreEqual(0,Q.ReportSide(8999999,_data));
            Assert.AreEqual(2500000,Q.ReportSide(9000000,_data));
            Assert.AreEqual(0,Q.ReportSide(15000000,_data));
            Assert.IsFalse(Q.SideOpen);
        }

        [Test]
        public void CapsuleAtMaximumOnlyGivesOneBoundStone()
        {
            Bag.AdditionalSlots = 50;
            Q.Capsule = true;
            Assert.IsFalse(Q.UseCapsule(_p,23));
            Assert.IsTrue(Q.UseCapsule(_p,OriginBag.BoundAttack));
            Assert.IsFalse(Q.UseCapsule(_p,OriginBag.BoundAttack));
            _p = JsonUtility.FromJson<OriginProfile>(JsonUtility.ToJson(_p));
            Assert.AreEqual(1,Bag.Count(_p,OriginBag.BoundAttack));
            Assert.AreEqual(0,Bag.Counts[23]);
            Assert.AreEqual(80,Bag.Size);
        }
    }
}
