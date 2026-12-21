using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Player;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public sealed class OriginBagTests
    {
        private OriginSettings _data;
        private PlayerWallet _wallet;

        [SetUp]
        public void SetUp()
        {
            _data = ScriptableObject.CreateInstance<OriginSettings>();
            _wallet = new GameObject("Ví thử").AddComponent<PlayerWallet>();
        }

        [TearDown]
        public void CleanUp()
        {
            Object.DestroyImmediate(_data);
            Object.DestroyImmediate(_wallet.gameObject);
        }

        [Test]
        public void SaleChecksOwnershipAndSplitsBoundGearFromDuplicates()
        {
            var p=new OriginProfile { Element=ElementType.Moc,Potions=2,Fruits=1 };
            var bag=p.Inventory;
            bag.Counts[6]=2;
            bag.StoredMask=bag.BoundMask=bag.UpgradedMask=4;
            bag.Counts[28]=1;
            bag.BoundStones[0]=1;
            string Sell(int id,bool special=false) => bag.Sell(p,_data,_wallet,id,special,100);
            Assert.IsNotNull(Sell(6,true));
            Assert.IsNotNull(Sell(28));
            Assert.IsNotNull(Sell(OriginBag.Fruit));
            Assert.IsNotNull(Sell(OriginBag.BoundArmor));
            Assert.IsNotNull(Sell(-1));
            p.LastVillage=1;
            Assert.IsNotNull(Sell(OriginBag.Potion));
            p.LastVillage=0;
            p.CombatUntil=101;
            Assert.IsNotNull(Sell(6));
            p.CombatUntil=0;
            Assert.AreEqual(0,_wallet.Gold);
            Assert.IsNull(Sell(6));
            Assert.IsNotNull(Sell(6));
            Assert.AreEqual(1,bag.Counts[6]);
            Assert.AreEqual(600,_wallet.Gold);
            Assert.IsTrue(bag.Change(p,6,true,true));
            Assert.IsTrue(bag.Upgraded(2));
            Assert.IsNull(Sell(OriginBag.Potion));
            Assert.AreEqual(1,p.Potions);
            Assert.AreEqual(620,_wallet.Gold);
            Assert.AreEqual(1,p.Fruits);
        }

        [TestCase(ElementType.Kim)]
        [TestCase(ElementType.Moc)]
        [TestCase(ElementType.Thuy)]
        [TestCase(ElementType.Hoa)]
        [TestCase(ElementType.Tho)]
        public void BothCountersSellOnlyAtHome(ElementType origin)
        {
            _wallet.Add(10000000);
            for (int village=0;village<5;village++)
            {
                var p = new OriginProfile { Element=origin, LastVillage=village+1, Crystals=100 };
                var bag = p.Inventory;
                long start = _wallet.Gold;
                for (int id=0;id<=OriginBag.Hammer;id++)
                {
                    bool allowed = origin==p.Local && (id>=20 || id/4==village);
                    Assert.AreEqual(allowed,bag.Buy(p,_data,_wallet,id,id<20,false,100)==null,$"{village}/{id}");
                    Assert.AreEqual(allowed ? 1 : 0,bag.Count(p,id));
                    if (id>=OriginBag.Guard)
                        Assert.AreEqual(allowed,bag.Buy(p,_data,_wallet,id,false,true,100)==null);
                }
                if (origin!=p.Local)
                {
                    Assert.AreEqual(start,_wallet.Gold);
                    Assert.AreEqual(100,p.Crystals);
                    Assert.AreEqual(0,bag.Used(p));
                }
                else
                {
                    Assert.AreEqual(start-509100,_wallet.Gold);
                    Assert.AreEqual(83,p.Crystals);
                    Assert.AreEqual(13,bag.Used(p));
                }
            }
        }

        [Test]
        public void ChecksBeforeChargingAndMidnightReset()
        {
            var p = new OriginProfile();
            var bag = p.Inventory;
            string Buy(int id,long now=61199) => bag.Buy(p,_data,_wallet,id,false,false,now);
            Assert.IsNotNull(Buy(OriginBag.Potion));
            Assert.AreEqual(0,p.Potions);
            _wallet.Add(2000000);
            bag.Counts[0]=30;
            Assert.IsNotNull(Buy(OriginBag.Hammer));
            Assert.AreEqual(2000000,_wallet.Gold);
            bag.Counts[0]=0;
            p.CombatUntil=61200;
            Assert.IsNotNull(Buy(OriginBag.Hammer));
            p.CombatUntil=0;
            Assert.IsNull(Buy(OriginBag.Hammer));
            Assert.IsNull(Buy(OriginBag.Hammer));
            Assert.IsNotNull(Buy(OriginBag.Hammer));
            Assert.AreEqual(1400000,_wallet.Gold);
            var saved = JsonUtility.FromJson<OriginProfile>(JsonUtility.ToJson(p));
            Assert.AreEqual(2,saved.Inventory.BoughtToday(OriginBag.Hammer,61199));
            Assert.IsNull(Buy(OriginBag.Hammer,61200));
            Assert.AreEqual(1100000,_wallet.Gold);
            Assert.AreEqual(3,bag.Counts[OriginBag.Hammer]);
        }

        [Test]
        public void OldProfileUsesHomeAndEmptyBag()
        {
            var p = JsonUtility.FromJson<OriginProfile>("{\"Name\":\"Hào\",\"Element\":3,\"Potions\":2}");
            Assert.AreEqual(ElementType.Hoa,p.Local);
            Assert.AreEqual(1,p.Inventory.Used(p));
        }
    }
}
