using MaPhap.Stats;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class TinhGainTests
    {
        private static CharacterStats Make(long hp, long giap = 0) =>
            new CharacterStats(new StatSettings { BaseHp = hp, BaseKi = 100, BaseCongLuc = 10, BaseGiap = giap });

        [Test]
        public void Counter_AppliedAfterGiap()
        {
            Assert.AreEqual(56, Make(1000, 50).TakeDamage(100, 0, 12), "(100 - 50) × 1,12");
            Assert.AreEqual(45, Make(1000, 50).TakeDamage(100, 0, -10), "(100 - 50) × 0,9");
            Assert.AreEqual(1, Make(1000, 50).TakeDamage(10, 0, -10), "Tối thiểu 1");
        }

        [Test]
        public void SpendingTinhNang_NeverReducesTinhLuc()
        {
            CharacterStats s = Make(200);
            s.GainTinh(5000);
            Assert.IsTrue(s.TryUpgrade(StatType.Hp));
            Assert.AreEqual(5000, s.TinhLuc);
            Assert.AreEqual(3800, s.TinhNang);
        }

        [Test]
        public void ReachingOneBillionTinhLuc_DoesNotOpenCapsByItself()
        {
            CharacterStats s = Make(200);
            s.GainTinh(2_000_000_000);
            Assert.AreEqual(60_000, s.CurrentCaps.MaxHp, "Phải đột phá mới mở trần");
            s.SetCapTier(1);
            Assert.AreEqual(200_000, s.CurrentCaps.MaxHp);
            StringAssert.Contains("Tinh Vân", s.StageName);
        }
    }
}