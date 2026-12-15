using System.Collections;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Ô 4: chiêu diện rộng của 5 hệ, thử trên cọc tập (x = 4) và Sói.</summary>
    public class Skill4PlayTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();
        private AreaSkill _skill;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return _rig.Load();
            _skill = _rig.Skill<AreaSkill>();
        }

        private IEnumerator CastAt(ElementType type, float x)
        {
            _rig.Element.Set(type);
            yield return _rig.StandAt(x);
            _rig.Input.Slot = 4;
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator Kim_EightTicksInFront()
        {
            yield return CastAt(ElementType.Kim, 3f);
            yield return new WaitForSeconds(2.2f);
            Assert.AreEqual(8, _rig.Hits.Count);
            Assert.AreEqual(_rig.Expected(60f), _rig.Hits[0].result.Dealt, 1);
            Assert.AreEqual(0, Object.FindObjectsByType<SkillZone>().Length, "Hết giờ thì vùng biến mất");
        }

        [UnityTest]
        public IEnumerator Moc_DamagesFoes_HealsSelf_Costs20PercentMoreKi()
        {
            _rig.Element.Set(ElementType.Moc);
            _rig.Me.TakeDamage(100, 100);
            long hp = _rig.Me.Hp, ki = _rig.Me.Ki;
            yield return CastAt(ElementType.Moc, 3f);
            Assert.AreEqual(14, ki - _rig.Me.Ki, "12 × 1,2");
            yield return new WaitForSeconds(5.2f);
            Assert.AreEqual(10, _rig.Hits.Count, "5 giây, mỗi 0,5 giây một nhịp");
            Assert.AreEqual(_rig.Expected(20f), _rig.Hits[0].result.Dealt, 1);
            Assert.AreEqual(hp + 10 * System.Math.Max(1, _rig.Me.MaxHp / 100), _rig.Me.Hp);
        }

        [UnityTest]
        public IEnumerator Thuy_SlowsThenFreezesAfterTwoSeconds()
        {
            StatusEffects dummy = SkillTestRig.Dummy.GetComponent<StatusEffects>();
            yield return CastAt(ElementType.Thuy, 3f);
            yield return new WaitForSeconds(0.7f);
            Assert.AreEqual(0.75f, dummy.MoveSpeedMultiplier, 1e-3f);
            Assert.IsTrue(dummy.CanAct);
            yield return new WaitForSeconds(1.6f);
            Assert.IsFalse(dummy.CanAct, "Đứng trong trận 2 giây thì đóng băng");
            yield return new WaitForSeconds(2f);
            Assert.AreEqual(8, _rig.Hits.Count);
        }

        [UnityTest]
        public IEnumerator Hoa_BurstAtTargetThenThreeTicks()
        {
            yield return CastAt(ElementType.Hoa, -1f); // cọc cách 5 ô: trong tầm ngắm 6 ô, ngoài bán kính nổ 4 ô
            Assert.AreEqual(1, _rig.Hits.Count, "Nổ ngay tại mục tiêu");
            Assert.AreEqual(_rig.Expected(350f), _rig.Hits[0].result.Dealt, 2);
            yield return new WaitForSeconds(1.8f);
            Assert.AreEqual(4, _rig.Hits.Count);
            Assert.AreEqual(_rig.Expected(30f), _rig.Hits[3].result.Dealt, 1);
        }

        [UnityTest]
        public IEnumerator Tho_PullsTauntsAndReducesDamage()
        {
            EnemyController wolf = _rig.Enemies[0];
            float wolfX = wolf.transform.position.x;
            _rig.MyStatus.ApplySlow(50, 10f);
            yield return CastAt(ElementType.Tho, wolfX - 3f);
            Assert.AreEqual(1f, _rig.MyStatus.MoveSpeedMultiplier, "Thổ dùng ô 4 thì hết chậm");
            Assert.AreEqual(1, _rig.Hits.Count);
            Assert.AreEqual(_rig.Expected(180f), _rig.Hits[0].result.Dealt, 1);
            Assert.AreSame(_rig.MyBody, wolf.Target, "Quái nhắm vào mình");
            Assert.AreEqual(-20, _rig.Me.DamageTakenPercent);
            yield return new WaitForSeconds(0.25f);
            Assert.Less(wolf.transform.position.x, wolfX - 1.2f, "Kéo 48 px");
            yield return new WaitForSeconds(3f);
            Assert.AreEqual(0, _rig.Me.DamageTakenPercent, "Hết sau 3 giây");
        }

        [UnityTest]
        public IEnumerator AreaHitsSeveralEnemies()
        {
            foreach (EnemyController e in _rig.Enemies.Take(2)) e.enabled = false;
            _rig.Enemies[0].transform.position = new Vector3(15f, _rig.Enemies[0].transform.position.y);
            _rig.Enemies[1].transform.position = new Vector3(17f, _rig.Enemies[1].transform.position.y);
            Physics2D.SyncTransforms();
            yield return CastAt(ElementType.Hoa, 14f);
            Assert.AreEqual(2, _rig.Hits.Select(h => h.target).Distinct().Count());
        }
    }
}
