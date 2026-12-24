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
            Assert.AreEqual(System.Math.Round(max * 0.12), ki - _rig.Me.Ki, 1);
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
        public IEnumerator KhongGian_WeakensOnlyInside([Values] bool boss)
        {
            yield return _rig.StandAt(1f);
            var dummy = SkillTestRig.Dummy;
            var status = dummy.GetComponent<StatusEffects>();
            status.IsBoss = boss;
            yield return Open(DomainType.KhongGian);
            Assert.AreEqual(boss ? 1f : 0.6f, status.MoveSpeedMultiplier, 0.001f);
            Assert.AreEqual(1f, _rig.MyStatus.MoveSpeedMultiplier);
            Assert.AreEqual(boss ? 100 : 70, _rig.MyBody.ReceiveHit(100, false, 100, dummy.Stats));
            var original = dummy.transform.position;
            dummy.transform.position = Zone.Center + Vector2.right * 7f;
            Assert.AreEqual(1f, status.MoveSpeedMultiplier);
            dummy.transform.position = original;
            yield return new WaitForSeconds(5.1f);
            Assert.AreEqual(1f, status.MoveSpeedMultiplier);
        }

        [UnityTest]
        public IEnumerator TamLinh_StopsOnceOnEntry([Values] bool boss)
        {
            yield return _rig.StandAt(1f);
            var status = SkillTestRig.Dummy.GetComponent<StatusEffects>();
            status.IsBoss = boss;
            yield return Open(DomainType.TamLinh);
            Assert.AreEqual(boss, status.CanAct);
            yield return new WaitForSeconds(0.35f);
            Assert.AreEqual(boss, status.CanAct);
            yield return new WaitForSeconds(1.8f);
            Assert.IsTrue(status.CanAct);
        }

        [UnityTest]
        public IEnumerator Quang_DrainsCurrentOnceEvenAfterReentry([Values] bool boss)
        {
            yield return _rig.StandAt(-3f);
            var dummy = SkillTestRig.Dummy;
            dummy.GetComponent<StatusEffects>().IsBoss = boss;
            dummy.Stats.ResetBase(new MaPhap.Stats.StatSettings { BaseHp = 2000, BaseKi = 1000 });
            dummy.Stats.PayHp(1000);
            dummy.Stats.DrainKi(500);
            yield return Open(DomainType.Quang);
            Assert.AreEqual(1000, dummy.Stats.Hp);
            for (int i = 0; i < 2; i++)
            {
                dummy.transform.position = Zone.Center + Vector2.right;
                Physics2D.SyncTransforms();
                yield return null;
                yield return null;
                Assert.AreEqual(boss ? 1000 : 500, dummy.Stats.Hp);
                Assert.AreEqual(boss ? 500 : 250, dummy.Stats.Ki);
                dummy.transform.position = Zone.Center + Vector2.right * 7f;
                Physics2D.SyncTransforms();
                yield return null;
            }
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
