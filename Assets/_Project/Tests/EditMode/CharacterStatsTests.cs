using System;
using MaPhap.Stats;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class CharacterStatsTests
    {
        private static StatSettings Settings() => new StatSettings
        {
            BaseHp = 200, BaseKi = 100, BaseCongLuc = 10, BaseGiap = 0, BaseChiMang = 0,
        };

        private static readonly UpgradeCostSettings Costs = UpgradeCostSettings.Default;

        private static CharacterStats New() =>
            new CharacterStats(Settings(), Costs, StatCaps.DefaultTiers);

        [Test]
        public void StartsWithBaseStats_Full()
        {
            var s = new CharacterStats(StatSettings.Default);
            Assert.AreEqual(200, s.MaxHp);
            Assert.AreEqual(100, s.MaxKi);
            Assert.AreEqual(10, s.CongLuc);
            Assert.AreEqual(0, s.Giap);
            Assert.AreEqual(0, s.ChiMang);
            Assert.AreEqual(s.MaxHp, s.Hp);
            Assert.AreEqual(s.MaxKi, s.Ki);
            Assert.AreEqual(0, s.TinhLuc);
            Assert.AreEqual(0, s.TinhNang);
        }

        [Test]
        public void GainTinh_AddsBothEqually()
        {
            var s = New();
            s.GainTinh(150);
            Assert.AreEqual(150, s.TinhLuc);
            Assert.AreEqual(150, s.TinhNang);
        }

        [Test]
        public void UpgradeCosts_FollowRules()
        {
            Assert.AreEqual(1200, StatUpgradeRules.CostOne(StatType.Hp, 200, Costs), "HP: gốc + 1000");
            Assert.AreEqual(1000, StatUpgradeRules.CostOne(StatType.CongLuc, 10, Costs), "Công Lực: gốc × 100");
            Assert.AreEqual(500_000, StatUpgradeRules.CostOne(StatType.Giap, 0, Costs));
            Assert.AreEqual(700_000, StatUpgradeRules.CostOne(StatType.Giap, 2, Costs));
            Assert.AreEqual(50_000_000, StatUpgradeRules.CostOne(StatType.ChiMang, 0, Costs));
            Assert.AreEqual(250_000_000, StatUpgradeRules.CostOne(StatType.ChiMang, 1, Costs));
            // x10 HP từ 200: (1200 + 1220 + ... + 1380) = 12900
            Assert.AreEqual(12_900, StatUpgradeRules.CostMany(StatType.Hp, 200, 10, Costs));
        }

        [Test]
        public void Upgrade_SpendsTinhNang_NotTinhLuc()
        {
            var s = New();
            s.GainTinh(5000);
            Assert.IsTrue(s.TryUpgrade(StatType.Hp));
            Assert.AreEqual(220, s.MaxHp);
            Assert.AreEqual(220, s.Hp, "Cộng HP thì HP hiện tại cũng tăng");
            Assert.AreEqual(3800, s.TinhNang);
            Assert.AreEqual(5000, s.TinhLuc, "Tinh Lực không bị tiêu");

            Assert.IsTrue(s.TryUpgrade(StatType.CongLuc));
            Assert.AreEqual(11, s.CongLuc);
            Assert.AreEqual(2800, s.TinhNang);
        }

        [Test]
        public void Upgrade_FailsWithoutEnoughTinhNang_AndChangesNothing()
        {
            var s = New();
            s.GainTinh(1000);
            Assert.IsFalse(s.TryUpgrade(StatType.Hp, 10));
            Assert.AreEqual(200, s.MaxHp);
            Assert.AreEqual(1000, s.TinhNang);
        }

        [Test]
        public void Upgrade_StopsAtTierCap_UntilBreakthrough()
        {
            var caps = new[]
            {
                new StatCaps { MaxHp = 240, MaxKi = 100, MaxCongLuc = 10, MaxGiap = 0, MaxChiMang = 0 },
                new StatCaps { MaxHp = 1000, MaxKi = 1000, MaxCongLuc = 100, MaxGiap = 10, MaxChiMang = 5 },
            };
            var s = new CharacterStats(Settings(), Costs, caps);
            s.GainTinh(1_000_000);
            Assert.IsTrue(s.TryUpgrade(StatType.Hp, 2));
            Assert.IsFalse(s.TryUpgrade(StatType.Hp), "Đã chạm giới hạn mốc");
            Assert.IsFalse(s.TryUpgrade(StatType.CongLuc));
            s.SetCapTier(1);
            Assert.IsTrue(s.TryUpgrade(StatType.Hp));
            Assert.IsTrue(s.TryUpgrade(StatType.CongLuc));
        }

        [Test]
        public void Giap_SubtractsDirectly_MinimumOne()
        {
            Assert.AreEqual(70, DamageCalculator.ApplyGiap(100, 30));
            Assert.AreEqual(1, DamageCalculator.ApplyGiap(100, 500));
            Assert.AreEqual(0, DamageCalculator.ApplyGiap(0, 5));
        }

        [Test]
        public void Damage_RoundsUp()
        {
            Assert.AreEqual(12, DamageCalculator.RoundUp(11.1));
            Assert.AreEqual(12, DamageCalculator.RoundUp(12.0000001), "Sai số nhỏ không cộng thêm 1");
            Assert.AreEqual(2_000_000_000, DamageCalculator.RoundUp(2_000_000_000.0));
            Assert.AreEqual(13, DamageCalculator.ApplyCounter(11, 15)); // 12,65
        }

        [Test]
        public void DamageRoll_IsCongLucTimesPercent_WithinTenPercent()
        {
            var rng = new Random(1);
            for (int i = 0; i < 200; i++)
            {
                DamageRoll r = DamageCalculator.Roll(1000, 150f, 0, rng);
                Assert.IsFalse(r.Critical);
                Assert.That(r.Amount, Is.InRange(1350, 1650));
            }
        }

        [Test]
        public void DamageRoll_CritDoublesDamage()
        {
            var rng = new Random(2);
            int crits = 0;
            for (int i = 0; i < 1000; i++)
            {
                DamageRoll r = DamageCalculator.Roll(1000, 100f, 100, rng);
                Assert.IsTrue(r.Critical, "Chí Mạng 100% thì luôn chí mạng");
                Assert.That(r.Amount, Is.InRange(1800, 2200));
                crits++;
            }
            Assert.AreEqual(1000, crits);

            int some = 0;
            for (int i = 0; i < 10000; i++) if (DamageCalculator.Roll(10, 100f, 10, rng).Critical) some++;
            Assert.That(some, Is.InRange(800, 1200), "Chí Mạng 10% thì khoảng 10% đòn chí mạng");
        }

        [Test]
        public void SpendKi_FailsWhenNotEnough()
        {
            var s = New();
            Assert.IsTrue(s.TrySpendKi(95));
            Assert.IsFalse(s.TrySpendKi(6));
            Assert.AreEqual(5, s.Ki);
        }

        [Test]
        public void HpKi_RestoreOnlyThroughItemCalls()
        {
            var s = New();
            s.TakeDamage(100);
            s.TrySpendKi(50);
            Assert.AreEqual(100, s.Hp);
            Assert.AreEqual(50, s.Ki);
            s.Heal(30);         // vật phẩm hồi HP
            s.RestoreKi(1000);  // vật phẩm hồi KI, không vượt tối đa
            Assert.AreEqual(130, s.Hp);
            Assert.AreEqual(100, s.Ki);
        }
        [Test]
        public void TakeDamage_DiesAtZero_AndFiresEventOnce()
        {
            var s = New();
            int died = 0;
            s.Died += () => died++;
            Assert.AreEqual(150, s.TakeDamage(150));
            Assert.AreEqual(50, s.TakeDamage(999));
            Assert.IsTrue(s.IsDead);
            Assert.AreEqual(0, s.TakeDamage(10));
            Assert.AreEqual(1, died);
            Assert.IsFalse(s.TrySpendKi(1));
            s.RestoreAll();
            Assert.AreEqual(200, s.Hp);
        }
    }
}
