using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Stats;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class StatusEffectTests
    {
        [Test]
        public void Lock_StopsSkillsWithoutStoppingMovement()
        {
            var status = new StatusEffectState();
            Assert.IsTrue(status.LockSkills(0.85f, 1));
            Assert.IsTrue(status.CanMove(1.1f));
            Assert.IsTrue(status.SkillsLocked(1.1f));
            Assert.IsFalse(status.SkillsLocked(1.86f));
        }

        [Test]
        public void ChainedControl_LastsHalf()
        {
            var s = new StatusEffectState();
            Assert.IsTrue(s.ApplyStun(1.2f, 0f, 0f));
            Assert.IsTrue(s.ApplyParalyze(1.2f, 30, 3f, 2f), "Khống chế kiểu khác vẫn dính");
            Assert.IsTrue(s.IsParalyzed(2.5f));
            Assert.IsFalse(s.IsParalyzed(2.7f), "Nối trong 6 giây thì còn một nửa");
            Assert.IsTrue(s.ApplyRoot(1.8f, 10f));
            Assert.IsTrue(s.IsRooted(11.7f), "Đã qua 6 giây thì đủ thời gian");
            Assert.IsTrue(s.CanAct(11f));
            Assert.IsFalse(s.CanMove(11f));
        }

        [Test]
        public void Lightning_WeakensDefenseAndRemovesExtraShield()
        {
            var stats = new CharacterStats(new StatSettings { BaseHp = 1000 });
            var lightning = VariantPresets.Control(VariantType.Loi);
            stats.DamageTakenPercent = -40;
            stats.SetShield(170);
            Assert.AreEqual(0, stats.TakeDamage(100, 100, 0, lightning.PiercePercent, lightning.ShieldPower));
            Assert.AreEqual(51, stats.Shield);
            Assert.AreEqual(40, stats.TakeDamage(100, 100, 0, lightning.PiercePercent, lightning.ShieldPower));
            Assert.AreEqual(0, stats.Shield);
        }

        [Test]
        public void Presets_MatchHaoTable()
        {
            Assert.AreEqual(6, ElementPresets.Bonus(ElementType.Kim).DamagePercent);
            Assert.AreEqual(10, ElementPresets.Bonus(ElementType.Moc).HpPercent);
            Assert.AreEqual(10, ElementPresets.Bonus(ElementType.Thuy).KiPercent);
            Assert.AreEqual(4, ElementPresets.Bonus(ElementType.Hoa).DamagePercent);
            Assert.AreEqual(5, ElementPresets.Bonus(ElementType.Hoa).KiPercent);
            Assert.AreEqual(5, ElementPresets.Bonus(ElementType.Tho).HpPercent);
            Assert.AreEqual(8, ElementPresets.Bonus(ElementType.Tho).GiapPercent);
            Assert.AreEqual(4f, ElementPresets.Combat(ElementType.Kim).Duration);
            Assert.AreEqual(1.5f, ElementPresets.Combat(ElementType.Thuy).Duration);
            Assert.AreEqual(1.2f, ElementPresets.Combat(ElementType.Tho).Duration);
        }

        [Test]
        public void Bleed_TicksEachSecondFor4s_AndRaisesCritTaken()
        {
            var s = new StatusEffectState();
            s.ApplyBleed(4f, 25, 7, 0f);
            Assert.AreEqual(1.25f, s.CritTakenMultiplier(0.5f), 1e-5f);
            long total = 0;
            for (float t = 0.1f; t < 6f; t += 0.1f) total += s.Tick(t).Physical;
            Assert.AreEqual(28, total, "4 lần × 7");
            Assert.AreEqual(1f, s.CritTakenMultiplier(4.1f));
        }

        [Test]
        public void Poison_ReducesGiapAndHealing()
        {
            var s = new StatusEffectState();
            s.ApplyPoison(4f, 25, 30, 0f);
            Assert.AreEqual(25, s.GiapReducePercent(1f));
            Assert.AreEqual(30, s.HealReducePercent(1f));
            Assert.AreEqual(0, s.GiapReducePercent(4.1f));

            var st = new CharacterStats(new StatSettings { BaseHp = 1000, BaseGiap = 40 });
            Assert.AreEqual(70, st.TakeDamage(100, 25), "Giáp 40 bị giảm 25% còn 30");
            st.HealReductionPercent = 30;
            long hp = st.Hp;
            st.Heal(100);
            Assert.AreEqual(hp + 70, st.Hp);
        }

        [Test]
        public void Freeze_ThenSlow35()
        {
            var s = new StatusEffectState();
            s.ApplyFreeze(1.5f, 35, 2.5f, 0f);
            Assert.IsFalse(s.CanAct(1f));
            Assert.AreEqual(0f, s.MoveSpeedMultiplier(1f));
            Assert.IsTrue(s.CanAct(1.6f));
            Assert.AreEqual(0.65f, s.MoveSpeedMultiplier(2f), 1e-5f);
            Assert.AreEqual(0.65f, s.AttackSpeedMultiplier(2f), 1e-5f);
            Assert.AreEqual(1f, s.MoveSpeedMultiplier(4.1f));
        }

        [Test]
        public void Burn_RefreshesWithoutStacking()
        {
            var s = new StatusEffectState();
            long tick = MaPhap.Skills.ElementOnHit.PercentOf(1000, ElementPresets.Combat(ElementType.Hoa).Value1);
            s.ApplyBurn(4f, tick, 0f);
            Assert.AreEqual(300, s.Tick(1f).True);
            s.ApplyBurn(4f, tick, 1.5f);
            Assert.AreEqual(1200, s.Tick(6f).True);
        }

        [Test]
        public void MixedControl_ThirdIsQuarterThenImmune()
        {
            var s = new StatusEffectState();
            s.ApplyRoot(1, 0);
            s.ApplyFreeze(1, 0, 0, 1);
            Assert.IsTrue(s.ApplyStun(1, 0, 2));
            Assert.IsFalse(s.IsStunned(2.3f));
            Assert.IsFalse(s.ApplyParalyze(1, 0, 0, 3));
            Assert.IsTrue(s.ApplyParalyze(1, 0, 0, 6));
        }

        [Test]
        public void Stun_ThenNoFly()
        {
            var s = new StatusEffectState();
            s.ApplyStun(1.2f, 2.5f, 0f);
            Assert.IsFalse(s.CanAct(1f));
            Assert.IsFalse(s.CanFly(1f));
            Assert.IsTrue(s.CanAct(1.3f));
            Assert.IsFalse(s.CanFly(3.6f));
            Assert.IsTrue(s.CanFly(3.8f));
        }

        [Test]
        public void StatBonus_DamageAndGiap()
        {
            var st = new CharacterStats(new StatSettings { BaseHp = 200, BaseGiap = 100 });
            st.SetBonus(new StatBonus(5, 0, 0, 8, 0));
            Assert.AreEqual(210, st.MaxHp);
            Assert.AreEqual(108, st.Giap);
            Assert.AreEqual(100, st.GetBase(StatType.Giap));
        }
    }
}
