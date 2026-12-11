using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Skills;
using MaPhap.Stats;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class ElementBalanceTests
    {
        [Test]
        public void FiveElements_DifferentDamageEffectAndBuff_ButBalancedScore()
        {
            var damages = new System.Collections.Generic.HashSet<int>();
            var effects = new System.Collections.Generic.HashSet<ElementEffectKind>();
            foreach (ElementType t in System.Enum.GetValues(typeof(ElementType)))
            {
                ElementCombat c = ElementPresets.Combat(t);
                StatBonus b = ElementPresets.Bonus(t);
                damages.Add(c.DamagePercent);
                effects.Add(c.Effect);
                float score = ElementBalance.Score(c, b);
                Assert.That(score, Is.InRange(ElementBalance.TargetScore * 0.97f, ElementBalance.TargetScore * 1.03f),
                    $"Hệ {t} lệch cân bằng: {score}");
            }
            Assert.AreEqual(5, damages.Count, "Mỗi hệ sát thương khác nhau");
            Assert.AreEqual(5, effects.Count, "Mỗi hệ hiệu ứng khác nhau");
        }

        [Test]
        public void StatBonus_RaisesTotal_KeepsBase_AndHpFollows()
        {
            var s = new CharacterStats(new StatSettings { BaseHp = 200, BaseKi = 100, BaseCongLuc = 10 });
            s.SetBonus(new StatBonus(30, 10, 5, 0, 3));
            Assert.AreEqual(260, s.MaxHp);
            Assert.AreEqual(260, s.Hp, "Đầy máu thì vẫn đầy máu sau khi nhận buff");
            Assert.AreEqual(110, s.MaxKi);
            Assert.AreEqual(11, s.CongLuc);
            Assert.AreEqual(3, s.ChiMang);
            Assert.AreEqual(200, s.GetBase(StatType.Hp));
            Assert.AreEqual(s.GetUpgradeCost(StatType.Hp), new CharacterStats(new StatSettings { BaseHp = 200 }).GetUpgradeCost(StatType.Hp),
                "Giá cộng điểm tính theo chỉ số gốc");

            s.SetBonus(StatBonus.None);
            Assert.AreEqual(200, s.MaxHp);
            Assert.AreEqual(200, s.Hp, "Bỏ buff thì HP bị kẹp về tối đa mới");
        }

        [Test]
        public void ArmorPierce_IgnoresPartOfGiap()
        {
            Assert.AreEqual(60, DamageCalculator.PiercedGiap(100, 40));
            Assert.AreEqual(0, DamageCalculator.PiercedGiap(100, 100));
            var s = new CharacterStats(new StatSettings { BaseHp = 1000, BaseGiap = 50 });
            Assert.AreEqual(50, s.TakeDamage(100));
            Assert.AreEqual(70, s.TakeDamage(100, 40), "Xuyên 40%: Giáp 50 còn 30");
        }

        [Test]
        public void Burn_SplitsOverTicks_NoStacking()
        {
            var st = new StatusEffectState();
            st.ApplyBurn(5, 2f, 0f);
            Assert.AreEqual(0, st.TickBurn(0.5f));
            Assert.AreEqual(2, st.TickBurn(1f));
            st.ApplyBurn(5, 2f, 1.2f); // đốt mới thay đốt cũ, không cộng dồn
            Assert.AreEqual(5, st.BurnRemaining);
            Assert.AreEqual(2, st.TickBurn(2.2f));
            Assert.AreEqual(3, st.TickBurn(3.2f));
            Assert.IsFalse(st.Burning);
        }

        [Test]
        public void SlowAndWeaken_Expire()
        {
            var st = new StatusEffectState();
            st.ApplySlow(30, 1.5f, 0f);
            st.ApplyWeaken(15, 2f, 0f);
            Assert.AreEqual(0.7f, st.MoveSpeedMultiplier(1f), 1e-5f);
            Assert.AreEqual(0.85f, st.OutgoingDamageMultiplier(1f), 1e-5f);
            Assert.AreEqual(1f, st.MoveSpeedMultiplier(1.6f));
            Assert.AreEqual(1f, st.OutgoingDamageMultiplier(2.1f));
        }

        [Test]
        public void PercentOf_RoundsAndMinOne()
        {
            Assert.AreEqual(2, ElementOnHit.PercentOf(11, 15));
            Assert.AreEqual(1, ElementOnHit.PercentOf(3, 15));
            Assert.AreEqual(0, ElementOnHit.PercentOf(0, 15));
        }
    }
}
