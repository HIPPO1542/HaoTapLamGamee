using MaPhap.Stats;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class ShieldAndBuffStatTests
    {
        private static CharacterStats Make(long hp = 1000, long giap = 10)
        {
            var s = StatSettings.Default;
            s.BaseHp = hp;
            s.BaseGiap = giap;
            return new CharacterStats(s);
        }

        [Test]
        public void Shield_AbsorbsAfterGiap_ThenHp()
        {
            CharacterStats s = Make();
            s.SetShield(50);
            Assert.AreEqual(0, s.TakeDamage(40), "40 - 10 Giáp = 30, khiên đỡ hết");
            Assert.AreEqual(20, s.Shield);
            Assert.AreEqual(20, s.TakeDamage(50), "50 - 10 = 40, khiên đỡ 20");
            Assert.AreEqual(0, s.Shield);
            Assert.AreEqual(980, s.Hp);
        }

        [Test]
        public void DamageTakenPercent_AppliesAfterGiap()
        {
            CharacterStats s = Make();
            s.DamageTakenPercent = -20;
            Assert.AreEqual(80, s.TakeDamage(110));
        }

        [Test]
        public void Buff_AddsToElementBonus_AndCanBeRemoved()
        {
            CharacterStats s = Make(1000, 100);
            s.SetBonus(new StatBonus(0, 0, 0, 8, 0));
            s.SetBuff(new StatBonus(0, 0, 0, 50, 8));
            Assert.AreEqual(158, s.Giap);
            Assert.AreEqual(8, s.Bonus.ChiMangFlat);
            s.SetBonus(new StatBonus(0, 0, 0, 0, 0, 6)); // đổi hệ vẫn giữ buff
            Assert.AreEqual(150, s.Giap);
            s.SetBuff(StatBonus.None);
            Assert.AreEqual(100, s.Giap);
            Assert.AreEqual(6, s.Bonus.DamagePercent);
        }
    }
}
