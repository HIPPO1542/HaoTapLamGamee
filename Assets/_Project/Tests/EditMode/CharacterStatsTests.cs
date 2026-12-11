using MaPhap.Stats;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class CharacterStatsTests
    {
        private static StatSettings Settings(float delay = 0f) => new StatSettings
        {
            MaxHp = 100, MaxKi = 50, CongLuc = 10, Giap = 0, KiRegenPerSecond = 5f, KiRegenDelay = delay,
        };

        [Test]
        public void StartsFull()
        {
            var s = new CharacterStats(StatSettings.Default);
            Assert.AreEqual(s.MaxHp, s.Hp);
            Assert.AreEqual(s.MaxKi, s.Ki);
            Assert.AreEqual(10, s.CongLuc);
            Assert.AreEqual(2, s.Giap);
        }

        [Test]
        public void SpendKi_FailsWhenNotEnough()
        {
            var s = new CharacterStats(Settings());
            Assert.IsTrue(s.TrySpendKi(45));
            Assert.AreEqual(5, s.Ki);
            Assert.IsFalse(s.TrySpendKi(6));
            Assert.AreEqual(5, s.Ki);
        }

        [Test]
        public void KiRegen_PerSecond_AndCapsAtMax()
        {
            var s = new CharacterStats(Settings());
            s.TrySpendKi(20);
            for (int i = 0; i < 50; i++) s.Tick(0.02f); // 1 giây
            Assert.AreEqual(35, s.Ki);
            for (int i = 0; i < 500; i++) s.Tick(0.02f);
            Assert.AreEqual(50, s.Ki);
        }

        [Test]
        public void KiRegen_WaitsForDelayAfterSpending()
        {
            var s = new CharacterStats(Settings(delay: 0.5f));
            s.TrySpendKi(10);
            s.Tick(0.25f);
            Assert.AreEqual(40, s.Ki, "Đang chờ, chưa hồi");
            s.Tick(0.5f); // hết chờ sau 0.25s, dư 0.25s -> 1.25 KI -> hồi 1
            Assert.AreEqual(41, s.Ki);
        }

        [Test]
        public void Armor_ReducesDamage_MinimumOne()
        {
            Assert.AreEqual(50, CharacterStats.ApplyArmor(100, 100));
            Assert.AreEqual(100, CharacterStats.ApplyArmor(100, 0));
            Assert.AreEqual(1, CharacterStats.ApplyArmor(1, 1000));
            Assert.AreEqual(0, CharacterStats.ApplyArmor(0, 10));
        }

        [Test]
        public void TakeDamage_DiesAtZero_AndFiresEventOnce()
        {
            var s = new CharacterStats(Settings());
            int died = 0;
            s.Died += () => died++;
            Assert.AreEqual(60, s.TakeDamage(60));
            Assert.AreEqual(40, s.Hp);
            Assert.AreEqual(40, s.TakeDamage(999));
            Assert.IsTrue(s.IsDead);
            Assert.AreEqual(0, s.TakeDamage(10));
            Assert.AreEqual(1, died);
            Assert.IsFalse(s.TrySpendKi(1), "Chết rồi không dùng KI được");
        }

        [Test]
        public void Events_ReportCurrentAndMax()
        {
            var s = new CharacterStats(Settings());
            long hp = -1, maxHp = -1, ki = -1;
            s.HpChanged += (c, m) => { hp = c; maxHp = m; };
            s.KiChanged += (c, m) => ki = c;
            s.TakeDamage(30);
            s.TrySpendKi(7);
            Assert.AreEqual(70, hp);
            Assert.AreEqual(100, maxHp);
            Assert.AreEqual(43, ki);
        }

        [Test]
        public void Heal_And_RestoreAll()
        {
            var s = new CharacterStats(Settings());
            s.TakeDamage(50);
            s.Heal(20);
            Assert.AreEqual(70, s.Hp);
            s.Heal(1000);
            Assert.AreEqual(100, s.Hp);
            s.TakeDamage(1000);
            s.Heal(10);
            Assert.AreEqual(0, s.Hp, "Chết rồi không hồi máu bằng Heal");
            s.RestoreAll();
            Assert.AreEqual(100, s.Hp);
            Assert.AreEqual(50, s.Ki);
        }
    }
}
