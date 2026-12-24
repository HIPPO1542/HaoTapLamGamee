using System.Collections;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Ô 5: buff, khiên, hồi máu của 5 hệ.</summary>
    public class Skill5PlayTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();
        private SupportSkill _skill;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return _rig.Load();
            _skill = _rig.Skill<SupportSkill>();
        }

        [UnityTest]
        public IEnumerator Hoa_UsesCurrentHealthAndCannotKillCaster()
        {
            _rig.Element.Set(ElementType.Hoa);
            _rig.Me.PayHp(_rig.Me.Hp - 1);
            long ki = _rig.Me.Ki;
            Assert.IsTrue(_skill.TryCast());
            Assert.AreEqual(1, _rig.Me.Hp);
            Assert.AreEqual(ki - _skill.CurrentKiCost, _rig.Me.Ki);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Hoa_PartialHealth_AtFullScale()
        {
            _rig.Element.Set(ElementType.Hoa);
            _rig.Me.ResetBase(new MaPhap.Stats.StatSettings { BaseHp = 500000, BaseKi = 500000 });
            _rig.Me.PayHp(_rig.Me.Hp - 100000);
            long ki = _rig.Me.Ki;
            long cost = (long)System.Math.Round(_rig.Me.MaxKi * 0.05);
            Assert.IsTrue(_skill.TryCast());
            Assert.AreEqual(98000, _rig.Me.Hp);
            Assert.AreEqual(ki - cost, _rig.Me.Ki);
            yield return null;
        }

        private IEnumerator Cast(ElementType type)
        {
            _rig.Element.Set(type);
            _rig.Input.Slot = 5;
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator Kim_CritAttackSpeedAndGiap_ThenExpires()
        {
            _rig.Element.Set(ElementType.Kim);
            long giap = _rig.Me.Giap, crit = _rig.Me.ChiMang;
            yield return Cast(ElementType.Kim);
            Assert.AreEqual(2.05f, _rig.Me.CritMultiplierFloor);
            Assert.AreEqual(crit + 3, _rig.Me.ChiMang);
            Assert.AreEqual(System.Math.Round(giap * 0.9), _rig.Me.Giap, 1);
            var melee = _rig.Skill<MeleeStrikeSkill>();
            Assert.IsTrue(melee.TryStrike());
            Assert.AreEqual(0.6f / 1.14f, melee.CooldownRemaining, 0.01f, "+14% tốc đánh");
            StringAssert.Contains("Sát Ý Bộc Phát", Object.FindAnyObjectByType<HudController>().BuffText);
            yield return new WaitForSeconds(5.2f);
            Assert.AreEqual(crit, _rig.Me.ChiMang);
            Assert.AreEqual(giap, _rig.Me.Giap);
            Assert.AreEqual("", Object.FindAnyObjectByType<HudController>().BuffText);
        }

        [UnityTest]
        public IEnumerator Moc_HealsNowAndOverTime_CleansesOne()
        {
            _rig.Element.Set(ElementType.Moc);
            _rig.Me.TakeDamage(150, 100);
            long hp = _rig.Me.Hp, max = _rig.Me.MaxHp;
            _rig.MyStatus.ApplyBurn(30f, 0);
            _rig.MyStatus.ApplySlow(50, 30f);
            yield return Cast(ElementType.Moc);
            Assert.AreEqual(hp + System.Math.Round(max * 0.06), _rig.Me.Hp, 1);
            Assert.IsFalse(_rig.MyStatus.State.IsBurning(Time.time), "Xóa một hiệu ứng xấu");
            Assert.IsTrue(_rig.MyStatus.State.IsSlowed(Time.time), "Chỉ xóa một");
            yield return new WaitForSeconds(4.3f);
            Assert.AreEqual(hp + System.Math.Round(max * 0.06) + 4 * System.Math.Round(max * 0.01), _rig.Me.Hp, 2);
        }

        [UnityTest]
        public IEnumerator Thuy_ShieldAndReduction()
        {
            _rig.MyStatus.ApplySlow(50, 30f);
            yield return Cast(ElementType.Thuy);
            Assert.IsFalse(_rig.MyStatus.State.IsSlowed(Time.time), "Xóa chậm");
            Assert.AreEqual(1.08f, _rig.MyBody.GetComponent<CombatBuffs>().MoveSpeedMultiplier, 1e-4f);
            long max = _rig.Me.MaxHp, hp = _rig.Me.Hp;
            Assert.AreEqual(System.Math.Round(max * 0.08), _rig.Me.Shield, 1);
            long shield = _rig.Me.Shield;
            _rig.MyBody.ReceiveHit(10, false, 100);
            Assert.AreEqual(shield - 10, _rig.Me.Shield, "10 giảm 4% còn 9,6, làm tròn lên, khiên đỡ");
            Assert.AreEqual(hp, _rig.Me.Hp);
            yield return new WaitForSeconds(5.2f);
            Assert.AreEqual(0, _rig.Me.Shield, "Hết giờ thì mất khiên");
            Assert.AreEqual(0, _rig.Me.DamageTakenPercent);
        }

        [UnityTest]
        public IEnumerator Hoa_PaysCurrentHpAndKi()
        {
            _rig.Element.Set(ElementType.Hoa);
            _rig.Me.TrySpendKi(_rig.Me.Ki - 20);
            long hp = _rig.Me.Hp, max = _rig.Me.MaxKi;
            float damage = _rig.Me.Bonus.DamagePercent;
            yield return Cast(ElementType.Hoa);
            Assert.AreEqual(hp - hp / 50, _rig.Me.Hp, 1);
            Assert.AreEqual(20 - System.Math.Round(max * 0.05), _rig.Me.Ki, 1);
            Assert.AreEqual(damage + 14, _rig.Me.Bonus.DamagePercent);
            Assert.AreEqual(1f, _rig.MyStatus.IncomingFactor());
            yield return new WaitForSeconds(4.1f);
            Assert.AreEqual(1.03f, _rig.MyStatus.IncomingFactor(), 0.0001f);
            yield return new WaitForSeconds(3f);
            Assert.AreEqual(1f, _rig.MyStatus.IncomingFactor());
        }

        [UnityTest]
        public IEnumerator Tho_ShieldReflectsAndRestoresKi()
        {
            _rig.Element.Set(ElementType.Tho);
            long giap = _rig.Me.BaseGiap;
            yield return Cast(ElementType.Tho);
            Assert.AreEqual(System.Math.Round(_rig.Me.MaxHp * 0.13), _rig.Me.Shield, 1);
            Assert.AreEqual(System.Math.Round(giap * 1.30), _rig.Me.Giap, 1, "+8% hệ Thổ, +22% buff");
            EnemyController wolf = _rig.Enemies[0];
            long wolfHp = wolf.Stats.Hp, ki = _rig.Me.Ki;
            _rig.MyBody.ReceiveHit(30, false, 100, wolf.Stats);
            Assert.AreEqual(wolfHp - 2, wolf.Stats.Hp, "Dội lại 4% của 30 = 1,2, làm tròn lên");
            Assert.AreEqual(ki + 1, _rig.Me.Ki, "0,5% của 100 KI, ít nhất 1");
            wolf.GetComponent<StatusEffects>().IsBoss = true;
            wolfHp = wolf.Stats.Hp;
            _rig.MyBody.ReceiveHit(30, false, 100, wolf.Stats);
            Assert.AreEqual(wolfHp, wolf.Stats.Hp, "Boss miễn sát thương phản");
        }

        [UnityTest]
        public IEnumerator KiFromShield_OncePerSecond_ThreeTimes()
        {
            _rig.Element.Set(ElementType.Tho);
            CombatBuffs buffs = _rig.MyBody.GetComponent<CombatBuffs>();
            CharacterStats wolf = _rig.Enemies[0].Stats;
            _rig.Me.TrySpendKi(50);
            buffs.Apply(new CombatBuff { Name = "Thử", Duration = 6f, Shield = 1_000, KiPercentPerBlock = 2f, KiBlocksLeft = 3 });
            long ki = _rig.Me.Ki;
            _rig.MyBody.ReceiveHit(5, false, 100, _rig.Me);
            Assert.AreEqual(ki, _rig.Me.Ki, "Tự gây thì không hồi");
            for (int i = 0; i < 5; i++) _rig.MyBody.ReceiveHit(5, false, 100, wolf);
            Assert.AreEqual(ki + 2, _rig.Me.Ki, "Nhiều đòn cùng lúc chỉ hồi một lần");
            for (int i = 0; i < 3; i++)
            {
                yield return new WaitForSeconds(1.05f);
                _rig.MyBody.ReceiveHit(5, false, 100, wolf);
            }
            Assert.AreEqual(ki + 6, _rig.Me.Ki, "Tối đa ba lần mỗi lần dùng");
        }

        [UnityTest]
        public IEnumerator SameSkillBuffs_KeepStrongestOfEachStat()
        {
            CombatBuffs buffs = _rig.MyBody.GetComponent<CombatBuffs>();
            long crit = _rig.Me.ChiMang;
            buffs.Apply(new CombatBuff { Name = "A", Group = "A", Duration = 5f, AttackSpeedPercent = 20, Bonus = new StatBonus(0, 0, 0, -10, 6) });
            buffs.Apply(new CombatBuff { Name = "Đội · A", Group = "A", Duration = 5f, AttackSpeedPercent = 10 });
            Assert.AreEqual(1.2f, buffs.AttackSpeedMultiplier, 1e-4f, "Không cộng cột đồng đội");
            buffs.Apply(new CombatBuff { Name = "Đội · A", Group = "A", Duration = 5f, AttackSpeedPercent = 4 });
            buffs.Apply(new CombatBuff { Name = "B", Duration = 5f, AttackSpeedPercent = 5 });
            Assert.AreEqual(1.25f, buffs.AttackSpeedMultiplier, 1e-4f, "Chiêu khác thì cộng");
            Assert.AreEqual(crit + 6, _rig.Me.ChiMang);
            buffs.Remove("A");
            Assert.AreEqual(1.15f, buffs.AttackSpeedMultiplier, 1e-4f, "Bản yếu không thay bản mạnh còn hạn");
            yield return null;
        }

        [UnityTest]
        public IEnumerator Moc_SecondBarrier_OnlyRefreshesTicks()
        {
            _rig.Element.Set(ElementType.Moc);
            _rig.Me.TakeDamage(150, 100);
            yield return Cast(ElementType.Moc);
            var receiver = _rig.MyBody.GetComponent<HealReceiver>();
            int ticks = 0;
            yield return new WaitForSeconds(1.5f);
            long hp = _rig.Me.Hp;
            Assert.IsFalse(receiver.Receive(0.5f, 4f, (p, i) => { ticks++; Assert.AreEqual(1f, p, "Giữ nhịp hồi mạnh hơn"); }), "Trong 4 giây không hồi ngay thêm");
            yield return new WaitForSeconds(3f);
            Assert.AreEqual(hp, _rig.Me.Hp, "Nhịp cũ đã dừng, không chạy song song");
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual(4, ticks);
            Assert.IsTrue(receiver.Receive(1f, 4f, (p, i) => { }), "Qua 4 giây thì được hồi ngay lại");
        }
    }
}
