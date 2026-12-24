using MaPhap.Combat;
using MaPhap.Elements;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class CombatTuningTests
    {
        [Test]
        public void Channel_ThresholdsBreakAndReset()
        {
            var c = new BossChannel();
            var rules = CombatTuning.Current;
            Assert.AreEqual(1.35f, rules.BossAttack);
            Assert.IsFalse(c.Begin(rules, 6501, 10000, 0));
            Assert.IsTrue(c.Begin(rules, 6500, 10000, 0));
            Assert.IsFalse(c.Break(rules, 5851, 10000));
            Assert.IsTrue(c.Break(rules, 5850, 10000));
            Assert.AreEqual(0, c.Complete(rules, 10000, 3f));
            Assert.IsFalse(c.Begin(rules, 3001, 10000, 3));
            Assert.IsTrue(c.Begin(rules, 3000, 10000, 3));
            c.Chill(4);
            c.Chill(5);
            Assert.AreEqual(0, c.Complete(rules, 10000, 5.49f));
            Assert.AreEqual(600, c.Complete(rules, 10000, 5.5f));
            Assert.IsFalse(c.Begin(rules, 100, 10000, 6));
            c.Reset();
            Assert.IsTrue(c.Begin(rules, 100, 10000, 7));
            Assert.AreEqual(800, c.Complete(rules, 10000, 9.5f));
            Assert.AreEqual(0, c.Complete(rules, 10000, 10));
        }

        [Test]
        public void Roles_KeepWoodAndScaleByStage()
        {
            var rules = CombatTuning.Current;
            for (int stage = -1; stage <= 2; stage++)
            {
                Assert.AreEqual(1f, rules.Damage(ElementType.Moc, stage));
                Assert.AreEqual(1f, rules.Taken(ElementType.Moc, stage));
            }
            Assert.AreEqual(1.1f, rules.Damage(ElementType.Hoa, 0));
            Assert.AreEqual(1.018f, rules.Damage(ElementType.Thuy, 1));
            Assert.AreEqual(1.003f, rules.Damage(ElementType.Kim, 2));
            Assert.AreEqual(0.997f, rules.Taken(ElementType.Tho, 2), 0.00001f);
        }
    }
}
