using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Skills;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class ComboCounterTests
    {
        [Test]
        public void Steps_1_2_3_ThenLoop_AndWindowExpires()
        {
            var c = new ComboCounter(3);
            Assert.AreEqual(0, c.Strike(0f, 0.6f, 1f));
            Assert.AreEqual(1, c.Strike(0.7f, 1.3f, 1f));
            Assert.AreEqual(2, c.Strike(1.4f, 2.0f, 1f));
            Assert.AreEqual(0, c.Strike(2.1f, 2.7f, 1f), "Sau đòn kết quay về đòn 1");
            Assert.AreEqual(1, c.Peek(3.7f), "Vẫn trong 1 giây sau hồi chiêu");
            Assert.AreEqual(0, c.Peek(3.71f), "Quá cửa sổ thì về đòn 1");
            c.Reset();
            Assert.AreEqual(0, c.Peek(2.8f));
        }

        [Test]
        public void Skill1Traits_MatchApprovedTable()
        {
            Assert.AreEqual(85, ElementPresets.Skill1(ElementType.Kim).KiCostPercent);
            Assert.AreEqual(10, ElementPresets.Skill1(ElementType.Kim).FinisherProcBonus);
            Assert.AreEqual(3f, ElementPresets.Skill1(ElementType.Moc).LifeStealPercent);
            Assert.AreEqual(10, ElementPresets.Skill1(ElementType.Thuy).HitSlowPercent);
            Assert.AreEqual(1f, ElementPresets.Skill1(ElementType.Thuy).HitSlowDuration);
            Assert.AreEqual(24f, ElementPresets.Skill1(ElementType.Hoa).SplashPixels);
            Assert.AreEqual(50f, ElementPresets.Skill1(ElementType.Hoa).SplashPercent);
            Assert.AreEqual(2f, ElementPresets.Skill1(ElementType.Tho).FinisherKnockbackMultiplier);
            Assert.AreEqual(100, ElementPresets.Skill1(ElementType.Tho).KiCostPercent);
        }

        [Test]
        public void LightSlow_DoesNotOverrideStrongerSlow()
        {
            var s = new StatusEffectState();
            s.ApplySlow(10, 1f, 0f);
            Assert.AreEqual(0.9f, s.MoveSpeedMultiplier(0.5f), 1e-4f);
            Assert.AreEqual(1f, s.MoveSpeedMultiplier(1.1f));
            s.ApplyFreeze(1.5f, 35, 2.5f, 2f);
            s.ApplySlow(10, 1f, 3.6f);
            Assert.AreEqual(0.65f, s.MoveSpeedMultiplier(3.7f), 1e-4f, "Chậm 35% sau băng không bị thay bằng 10%");
        }
    }
}