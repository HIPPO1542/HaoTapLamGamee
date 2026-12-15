using System.Collections;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Ô 8: 3 Lĩnh Vực.</summary>
    public class DomainSkillPlayTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();
        private DomainSkill _skill;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return _rig.Load();
            _skill = _rig.Skill<DomainSkill>();
        }

        private static SkillZone Zone => Object.FindAnyObjectByType<SkillZone>();

        private IEnumerator Open(DomainType t)
        {
            _rig.Motor.GetComponent<PlayerDomain>().Select((int)t);
            _rig.Input.Slot = 8; // phím 8
            yield return null;
            yield return null;
            while (Zone == null && _skill.CooldownRemaining > 49f) yield return null;
        }

        [UnityTest]
        public IEnumerator CastTime_ThenOpens_AndLastsFiveSeconds()
        {
            long max = _rig.Me.MaxKi, ki = _rig.Me.Ki;
            _rig.Motor.GetComponent<PlayerDomain>().Select((int)DomainType.KhongGian);
            Assert.IsTrue(_skill.TryCast());
            Assert.AreEqual(System.Math.Round(max * 0.35), ki - _rig.Me.Ki, 1);
            yield return new WaitForSeconds(0.4f);
            Assert.IsNull(Zone, "Đang vận chiêu 0,6 giây");
            yield return new WaitForSeconds(0.35f);
            Assert.IsNotNull(Zone);
            Assert.AreEqual(6f, Zone.Radius, 1e-3f);
            yield return new WaitForSeconds(5f);
            Assert.IsNull(Zone);
        }

        [UnityTest]
        public IEnumerator StunWhileCasting_CancelsDomain()
        {
            Assert.IsTrue(_skill.TryCast());
            yield return new WaitForSeconds(0.2f);
            _rig.MyStatus.ApplyStun(0.2f, 0f);
            yield return new WaitForSeconds(0.8f);
            Assert.IsNull(Zone);
        }

        [UnityTest]
        public IEnumerator KhongGian_SpeedsCooldowns_BlocksFoeDashAndProjectiles()
        {
            yield return Open(DomainType.KhongGian);
            Vector2 at = Zone.Center;
            Assert.IsTrue(DomainField.BlocksDash(at, false), "Địch không lướt được");
            Assert.IsFalse(DomainField.BlocksDash(at, true), "Mình vẫn lướt được");
            Assert.AreEqual(35, DomainField.ProjectileReducePercent(at, false));
            Assert.AreEqual(0, DomainField.ProjectileReducePercent(at + new Vector2(7f, 0f), false), "Ngoài vùng");
            float before = _skill.CooldownRemaining, t0 = Time.time;
            yield return new WaitForSeconds(2f);
            Assert.AreEqual((Time.time - t0) * 1.15f, before - _skill.CooldownRemaining, 0.05f, "+15% tốc độ hồi chiêu");
        }

        [UnityTest]
        public IEnumerator TamLinh_ReversesMovement_AndCutsGiap()
        {
            EnemyController wolf = _rig.Enemies[0];
            wolf.Stats.ResetBase(new MaPhap.Stats.StatSettings { BaseHp = 100_000, BaseKi = 1_000 });
            yield return _rig.StandAt(wolf.transform.position.x - 4f);
            yield return Open(DomainType.TamLinh);
            var status = wolf.GetComponent<StatusEffects>();
            Assert.AreEqual(20, status.GiapReducePercent);
            wolf.Taunt(_rig.MyBody, 1f);
            float x = wolf.transform.position.x;
            yield return new WaitForSeconds(0.8f);
            Assert.Greater(wolf.transform.position.x, x + 0.5f, "Đuổi mà lại đi ngược ra xa");
            float far = wolf.transform.position.x;
            yield return new WaitForSeconds(1.6f);
            Assert.Less(wolf.transform.position.x, far, "Hết 1,5 giây thì đi đúng hướng lại");
            Assert.Less(wolf.Stats.Ki, 1_000, "Mất KI mỗi giây");
            yield return new WaitForSeconds(3.2f);
            Assert.AreEqual(0, status.GiapReducePercent);
        }

        [UnityTest]
        public IEnumerator Quang_HealsCleansesAndDealsTrueDamage()
        {
            yield return _rig.StandAt(2f);
            _rig.Me.TakeDamage(100, 100);
            long hp = _rig.Me.Hp;
            _rig.MyStatus.ApplySlow(50, 30f);
            yield return Open(DomainType.Quang);
            yield return new WaitForSeconds(1.2f);
            Assert.IsTrue(_rig.MyStatus.State.IsSlowed(Time.time));
            yield return new WaitForSeconds(1f);
            Assert.IsFalse(_rig.MyStatus.State.IsSlowed(Time.time), "Mỗi 2 giây xóa 1 hiệu ứng xấu");
            yield return new WaitForSeconds(3.2f);
            Assert.AreEqual(5, _rig.Hits.Count);
            Assert.AreEqual(_rig.Expected(80f), _rig.Hits[0].result.Dealt, 1);
            Assert.AreEqual(hp + 5 * (_rig.Me.MaxHp * 3 / 100), _rig.Me.Hp, 2);
        }

        [UnityTest]
        public IEnumerator NewDomain_ReplacesOldOne()
        {
            yield return Open(DomainType.KhongGian);
            SkillZone second = SkillZone.Circle(_skill, "Other", _rig.Body.position, 4f, 3f, 1f, null);
            DomainField.Open(second, new DomainTrait { Name = "Khác" }, true, null);
            yield return null;
            yield return null;
            Assert.AreEqual(1, Object.FindObjectsByType<SkillZone>().Length);
            Assert.AreEqual(1f, _rig.Motor.GetComponent<CombatBuffs>().CooldownSpeedMultiplier, "Mất luôn buff của vùng cũ");
        }
    }
}
