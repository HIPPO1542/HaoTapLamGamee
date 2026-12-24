using System.Linq;
using MaPhap.World;
using MaPhap.Core;
using MaPhap.Stats;
using UnityEngine;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public sealed class BeastTests
    {
        [Test]
        public void GateOnlyWhileObjectivesRemain()
        {
            var p=new OriginProfile {Map="Map_W12",Step=Lesson.Complete,Mq06TurnedIn=true,Tl=200000000};
            Assert.AreEqual("Map_Lang",OriginRoute.Resume(p));
            p.Pass.Cave=true;
            Assert.AreEqual(p.Map,OriginRoute.Resume(p));
            Assert.IsNotNull(HiddenMaps.Denial(p.Map,14999999,profile:p));
            p.Pass.Crabs=10; p.Pass.Bats=39; p.Pass.Leader=true;
            Assert.IsNull(HiddenMaps.Denial(p.Map,p.Tl,11,p));
            Assert.IsNotNull(HiddenMaps.Denial(p.Map,p.Tl,12,p));
            p.Pass.Bats++;
            Assert.AreEqual("Map_Lang",OriginRoute.Resume(p));
            p.Map="Map_TanTich";
            Assert.AreEqual("Map_Lang",OriginRoute.Resume(p));
            p.Pass.Paper=true;
            Assert.AreEqual(p.Map,OriginRoute.Resume(p));
            p.Pass.Rubbing=true;
            Assert.AreEqual("Map_Lang",OriginRoute.Resume(p));
        }

        [Test]
        public void ThresholdsAndTenthLethalHit()
        {
            var pop=new BeastPopulation();
            pop.Tick(90000);
            var s=pop.Slots[0];
            long max=s.Hp;
            s.Hit(max/5,90000);
            Assert.AreEqual(0,s.Count);
            s.Hit(max/10,90000);
            pop.Tick(90007);
            s.Hit(max/10,90007);
            Assert.AreEqual(1,s.Count);
            pop.Tick(90015);
            Assert.IsFalse(s.Locked);
            for(int i=0;i<8;i++)
            {
                s.Hit(max/10,90015+i*9);
                pop.Tick(90024+i*9);
            }
            Assert.AreEqual(9,s.Count);
            s.Hit(0,90088);
            Assert.IsTrue(s.Waiting);
            Assert.AreEqual(0,s.Count);
            var old=s.Zone;
            pop.Tick(90387);
            Assert.IsTrue(s.Waiting);
            pop.Tick(90388);
            Assert.IsFalse(s.Waiting);
            Assert.AreNotEqual(old,s.Zone);
        }

        [Test]
        public void NightCrossesMidnightOnlyOncePerWave()
        {
            long start=86400+16*3600;
            var pop=new BeastPopulation();
            pop.Tick(start-1);
            for(int i=0;i<8;i++)
            {
                long t=start+900*i;
                pop.Tick(t);
                pop.Tick(t);
                Assert.AreEqual(2,pop.Slots.Count(s=>s.Awake && s.Until==t+1800));
                pop=JsonUtility.FromJson<BeastPopulation>(JsonUtility.ToJson(pop));
            }
            var last=pop.Slots.First(s=>s.Awake && s.Until==start+8100);
            pop.Tick(start+7200);
            Assert.AreEqual(2,pop.Slots.Count(s=>s.Awake));
            pop.Tick(start+8100);
            Assert.IsTrue(last.Waiting);
            pop.Tick(start+8400);
            Assert.IsFalse(last.Waiting);
        }

        [Test]
        public void AllSpawnLocationsAreLegal()
        {
            var pop=new BeastPopulation();
            pop.Tick(86400);
            var live=pop.Slots.Where(x=>!x.Waiting).ToArray();
            Assert.AreEqual(50,pop.Slots.Length);
            Assert.IsTrue(live.Length>0 && live.All(x=>BeastPopulation.Eligible(x.Map) && x.Zone is >=1 and <=10));
            Assert.IsTrue(live.GroupBy(x=>x.Map).All(g=>g.Count()<=2));
            Assert.AreEqual(live.Length,live.Select(x=>(x.Map,x.Zone)).Distinct().Count());
            for(int i=1;i<=500;i++)
            {
                var id=BossHunt.Pick(i).id;
                Assert.IsFalse(id.StartsWith("C5/"));
                Assert.That(BossHunt.Zone(i),Is.InRange(1,10));
            }
        }

        [Test]
        public void OffersKeepStatsAndMovesThroughReloadAndReplacement()
        {
            var p=new OriginProfile();
            var h=p.Pass;
            h.Award(p,1,true,true);
            var offered=h.Offers[0];
            Assert.AreEqual(-1,offered.Skill);
            var copy=JsonUtility.FromJson<OriginProfile>(JsonUtility.ToJson(p));
            h=copy.Pass;
            h.Decide(copy,true);
            var pet=h.Pet;
            CollectionAssert.AreEqual(offered.Base,pet.Base);
            pet.TL=150000000;
            pet.Learn(new System.Random(20));
            Assert.That(pet.Skill,Is.InRange(0,7));
            Assert.AreEqual(-1,pet.Passive);
            int skill=pet.Skill;
            pet.TL=10000000000;
            pet.Learn(new System.Random(30));
            Assert.AreEqual(skill,pet.Skill);
            Assert.That(pet.Passive,Is.InRange(0,9));
            Assert.AreEqual(9,pet.Link);
            h.Store(2,1,4);
            Assert.IsTrue(h.Swap(2,1));
            h.Award(copy,2,false,false);
            h.Decide(copy,true);
            Assert.AreEqual(0,h.Pet.TL);
            Assert.IsTrue(h.Swap(2,1));
            Assert.AreEqual(4,h.Pet.Plus[2]);
        }

        [Test]
        public void DuelTuningHasIndependentLimits()
        {
            var rules=CompanionRules.Data;
            Assert.AreEqual(45,rules.transfer[9]*rules.pkShare/100);
            Assert.AreEqual(60,rules.pkDamage);
            Assert.AreEqual(50,rules.pkHeal);
            Assert.AreEqual(60,rules.pkShield);
            Assert.AreEqual(50,rules.pkControl);
            Assert.AreEqual(50,rules.pkTrait);
        }

        [Test]
        public void FusionCannotHealOrStack()
        {
            var stats=new CharacterStats(StatSettings.Default);
            stats.PayHp(100);
            stats.DrainKi(50);
            stats.SetCompanion(60,30,2);
            Assert.AreEqual(130,stats.Hp);
            Assert.AreEqual(65,stats.Ki);
            stats.SetCompanion(60,30,2);
            Assert.AreEqual(260,stats.MaxHp);
            Assert.AreEqual(100,stats.UnfusedHp);
            stats.SetCompanion();
            Assert.AreEqual(100,stats.Hp);
            Assert.AreEqual(50,stats.Ki);
        }
    }
}
