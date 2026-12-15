using System.Collections;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Skills;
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
            Assert.AreEqual(2.5f, _rig.Me.CritMultiplierFloor);
            Assert.AreEqual(crit + 8, _rig.Me.ChiMang);
            Assert.AreEqual(System.Math.Round(giap * 0.85), _rig.Me.Giap, 1);
            var melee = _rig.Skill<MeleeStrikeSkill>();
            Assert.IsTrue(melee.TryStrike());
            Assert.AreEqual(0.6f / 1.2f, melee.CooldownRemaining, 0.01f, "+20% tốc đánh");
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
            _rig.MyStatus.ApplyBurn(30f, 0f, 0);
            _rig.MyStatus.ApplySlow(50, 30f);
            yield return Cast(ElementType.Moc);
            Assert.AreEqual(hp + System.Math.Round(max * 0.15), _rig.Me.Hp, 1);
            Assert.IsFalse(_rig.MyStatus.State.IsBurning(Time.time), "Xóa một hiệu ứng xấu");
            Assert.IsTrue(_rig.MyStatus.State.IsSlowed(Time.time), "Chỉ xóa một");
            yield return new WaitForSeconds(4.3f);
            Assert.AreEqual(hp + System.Math.Round(max * 0.15) + 4 * System.Math.Round(max * 0.02), _rig.Me.Hp, 2);
        }

        [UnityTest]
        public IEnumerator Thuy_ShieldAndReduction()
        {
            yield return Cast(ElementType.Thuy);
            long max = _rig.Me.MaxHp, hp = _rig.Me.Hp;
            Assert.AreEqual(System.Math.Round(max * 0.15), _rig.Me.Shield, 1);
            long shield = _rig.Me.Shield;
            _rig.MyBody.ReceiveHit(20, false, 100);
            Assert.AreEqual(shield - 16, _rig.Me.Shield, "20 giảm 20% còn 16, khiên đỡ");
            Assert.AreEqual(hp, _rig.Me.Hp);
            yield return new WaitForSeconds(5.2f);
            Assert.AreEqual(0, _rig.Me.Shield, "Hết giờ thì mất khiên");
            Assert.AreEqual(0, _rig.Me.DamageTakenPercent);
        }

        [UnityTest]
        public IEnumerator Hoa_TradesHpForKiAndDamage()
        {
            _rig.Element.Set(ElementType.Hoa);
            _rig.Me.TrySpendKi(_rig.Me.Ki - 20);
            long hp = _rig.Me.Hp, max = _rig.Me.MaxKi;
            int damage = _rig.Me.Bonus.DamagePercent;
            yield return Cast(ElementType.Hoa);
            Assert.AreEqual(hp - hp / 10, _rig.Me.Hp, 1);
            Assert.AreEqual(20 - 15 + System.Math.Round(max * 0.35), _rig.Me.Ki, 1);
            Assert.AreEqual(damage + 20, _rig.Me.Bonus.DamagePercent);
        }

        [UnityTest]
        public IEnumerator Tho_ShieldReflectsAndRestoresKi()
        {
            _rig.Element.Set(ElementType.Tho);
            long giap = _rig.Me.BaseGiap;
            yield return Cast(ElementType.Tho);
            Assert.AreEqual(System.Math.Round(_rig.Me.MaxHp * 0.2), _rig.Me.Shield, 1);
            Assert.AreEqual(System.Math.Round(giap * 1.58), _rig.Me.Giap, 1, "+8% hệ Thổ, +50% buff");
            EnemyController wolf = _rig.Enemies[0];
            long wolfHp = wolf.Stats.Hp, ki = _rig.Me.Ki;
            _rig.MyBody.ReceiveHit(30, false, 100, wolf.Stats);
            Assert.AreEqual(wolfHp - 5, wolf.Stats.Hp, "Dội lại 15% của 30 = 4,5, làm tròn lên");
            Assert.AreEqual(ki + System.Math.Max(1, _rig.Me.MaxKi / 100), _rig.Me.Ki);
        }
    }
}
