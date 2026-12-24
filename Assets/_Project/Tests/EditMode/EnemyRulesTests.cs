using MaPhap.Combat;
using MaPhap.Enemies;
using MaPhap.Stats;
using MaPhap.World;
using NUnit.Framework;
using UnityEditor;

namespace MaPhap.Tests
{
    public class EnemyRulesTests
    {
        private static EnemyDefinition Load(string name) =>
            AssetDatabase.LoadAssetAtPath<EnemyDefinition>($"Assets/_Project/Data/Enemies/{name}.asset");

        [TestCase("Enemy_SoiXam", 350, 600, 15, 25, 15, 25)]
        [TestCase("Enemy_GauRung", 900, 1100, 35, 42, 20, 30)]
        public void RolledNumbers_StayInsideDocumentRanges(string asset, long hpMin, long hpMax, long clMin, long clMax, long goldMin, long goldMax)
        {
            EnemyDefinition d = Load(asset);
            Assert.IsNotNull(d, asset);
            Assert.AreEqual(5f, d.RespawnDelay);
            Assert.AreEqual(2f, d.SuperChance);
            Assert.AreEqual(75f, d.GoldChance);
            var rng = new System.Random(7);
            int drops = 0;
            const int n = 4000;
            for (int i = 0; i < n; i++)
            {
                StatSettings s = EnemyRules.RollStats(d, false, rng);
                Assert.That(s.BaseHp, Is.InRange(hpMin, hpMax));
                Assert.That(s.BaseCongLuc, Is.InRange(clMin, clMax));
                long gold = EnemyRules.RollGold(d, rng);
                if (gold == 0) continue;
                drops++;
                Assert.That(gold, Is.InRange(goldMin, goldMax));
            }
            Assert.AreEqual(0.75, drops / (double)n, 0.03);
        }

        [Test]
        public void SuperEnemy_HasFiveTimesHp_SameCongLuc()
        {
            EnemyDefinition d = Load("Enemy_SoiXam");
            StatSettings normal = EnemyRules.RollStats(d, false, new System.Random(3));
            StatSettings super = EnemyRules.RollStats(d, true, new System.Random(3));
            Assert.AreEqual(normal.BaseHp * 5, super.BaseHp);
            Assert.AreEqual(normal.BaseCongLuc, super.BaseCongLuc);
        }

        [Test]
        public void SuperChance_IsAboutTwoPercent()
        {
            var rng = new System.Random(11);
            int n = 0;
            for (int i = 0; i < 50_000; i++) if (EnemyRules.Chance(2f, rng)) n++;
            Assert.AreEqual(0.02, n / 50_000.0, 0.004);
        }

        [Test]
        public void States_PassiveUntilHit_ThenGiveUpWhenTargetFarOrDead()
        {
            Assert.AreEqual(EnemyState.Patrol, EnemyRules.Next(EnemyState.Patrol, true, 0.5f, 0f, 8f), "Không tự đánh");
            Assert.AreEqual(EnemyState.Chase, EnemyRules.Next(EnemyState.Chase, true, 7.9f, 5f, 8f));
            Assert.AreEqual(EnemyState.Return, EnemyRules.Next(EnemyState.Chase, true, 8.1f, 5f, 8f));
            Assert.AreEqual(EnemyState.Return, EnemyRules.Next(EnemyState.Chase, false, 1f, 5f, 8f));
            Assert.AreEqual(EnemyState.Return, EnemyRules.Next(EnemyState.Return, false, 0f, 5f, 8f));
            Assert.AreEqual(EnemyState.Patrol, EnemyRules.Next(EnemyState.Return, false, 0f, 0.1f, 8f));
        }

        [Test]
        public void Ledger_TopDamageWins_FirstKeepsTies()
        {
            var a = new CharacterStats(StatSettings.Default);
            var b = new CharacterStats(StatSettings.Default);
            var ledger = new DamageLedger();
            ledger.Add(a, 50);
            ledger.Add(b, 50);
            Assert.AreSame(a, ledger.Top);
            ledger.Add(b, 1);
            Assert.AreSame(b, ledger.Top);
            ledger.Add(null, 999);
            Assert.AreSame(b, ledger.Top);
            ledger.Clear();
            Assert.IsNull(ledger.Top);
        }

        [Test]
        public void LootRights_Owner15s_Public45s_ThenGone()
        {
            object owner = new object(), other = new object();
            var r = new LootRights(owner, 100f);
            Assert.IsTrue(r.CanPick(owner, 100f));
            Assert.IsFalse(r.CanPick(other, 114.9f));
            Assert.IsTrue(r.CanPick(other, 115f));
            Assert.IsTrue(r.CanPick(owner, 159.9f));
            Assert.IsTrue(r.Expired(160f));
            Assert.IsFalse(r.CanPick(owner, 160f));
        }

        [Test]
        public void Boss_SegmentsAndLastHit()
        {
            var a = new CharacterStats(StatSettings.Default);
            var b = new CharacterStats(StatSettings.Default);
            var ledger = new DamageLedger();
            int first = 0, second = 0;
            ledger.Earned += (actor, _) => { if (actor == a) first++; else second++; };
            ledger.AddBossHit(a, 5, 95, 100);
            ledger.AddBossHit(b, 25, 70, 100);
            Assert.AreEqual(1, first);
            Assert.AreEqual(3, second);
            ledger.AddBossHit(a, 5, 75, 100);
            Assert.AreEqual(3, ledger.Milestone);
            ledger.AddBossHit(a, 74, 1, 100);
            ledger.AddBossHit(b, 1, 0, 100);
            Assert.AreEqual(8, first);
            Assert.AreEqual(4, second);
            Assert.IsNull(ledger.Top);
            Assert.AreSame(b, ledger.LastHit);
            var rights = new LootRights(ledger.LastHit, 0, true);
            Assert.IsFalse(rights.CanPick(a, 29.9f));
            Assert.IsTrue(rights.CanPick(a, 30));
            ledger.Clear();
            Assert.AreEqual(0, ledger.Milestone);
            Assert.IsNull(ledger.LastHit);
            second = 0;
            ledger.AddBossHit(b, 100, 0, 100);
            Assert.AreEqual(10, second, "Đòn kết liễu vượt nhiều mốc vẫn được tính đủ");
            Assert.AreSame(b, ledger.LastHit);
        }

        [Test]
        public void ResetBase_RevivesWithNewStats()
        {
            var s = new CharacterStats(StatSettings.Default);
            s.TakeDamage(9999);
            Assert.IsTrue(s.IsDead);
            s.ResetBase(new StatSettings { BaseHp = 480, BaseCongLuc = 20 });
            Assert.IsFalse(s.IsDead);
            Assert.AreEqual(480, s.Hp);
            Assert.AreEqual(20, s.CongLuc);
        }
    }
}
