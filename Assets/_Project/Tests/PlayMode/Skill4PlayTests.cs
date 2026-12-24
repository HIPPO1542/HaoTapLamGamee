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
        public IEnumerator Hoa_AmplifiesBurstDuringBossChannel()
        {
            var boss = _rig.Enemies[0];
            var definition = Object.Instantiate(boss.Definition);
            definition.SetupRank(EnemyRank.Boss, 1f, 0f, 10f, 0.5f, 2f);
            boss.Setup(definition, null, boss.GetComponent<Collider2D>(), boss.Nameplate);
            boss.Spawn(false);
            boss.Stats.ResetBase(new MaPhap.Stats.StatSettings { BaseHp = 10000, BaseKi = 100 });
            boss.Stats.PayHp(3500);
            yield return CastAt(ElementType.Hoa, boss.transform.position.x - 3f);
            Assert.IsTrue(boss.Healing);
            Assert.AreEqual(_rig.Expected(350f * 1.4f), _rig.Hits[0].result.Dealt, 2);
            Object.Destroy(definition);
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
            Assert.AreEqual(4, ki - _rig.Me.Ki, "3 × 1,2");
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
            Assert.AreEqual(wolfX, wolf.transform.position.x, 1f, "Không đẩy mục tiêu chính khỏi tâm vùng");
            yield return new WaitForSeconds(3f);
            Assert.AreEqual(0, _rig.Me.DamageTakenPercent, "Hết sau 3 giây");
        }

        [UnityTest]
        public IEnumerator Tho_TauntsAwayFromAlly_ThenReturns()
        {
            var wolf = _rig.Enemies[0];
            yield return _rig.StandAt(wolf.transform.position.x - 5f);
            var ally = Object.Instantiate(_rig.Motor, _rig.Motor.transform.position + Vector3.right, Quaternion.identity);
            ally.SetInput(new SkillTestRig.TestInput());
            yield return null;
            var body = ally.GetComponent<Damageable>();
            wolf.GetComponent<Damageable>().ReceiveHit(1, false, 100, body.Stats);
            Assert.AreSame(body, wolf.Target);
            _rig.Element.Set(ElementType.Tho);
            Assert.IsTrue(_rig.Skill<DashSkill>().TryCast());
            Assert.AreSame(_rig.MyBody, wolf.Target);
            yield return new WaitForSeconds(2.15f);
            Assert.AreSame(body, wolf.Target);
        }

        [UnityTest]
        public IEnumerator MediumRange_RotateThreeFourThree([Values] ElementType type)
        {
            yield return _rig.StandAt(-1f);
            _rig.Element.Set(type);
            var shot = _rig.Skill<DashSkill>();
            Assert.IsTrue(shot.TryCast());
            Assert.IsFalse(shot.TryCast());
            _rig.Hits.Clear();
            Assert.IsTrue(_skill.TryCast());
            yield return new WaitForSeconds(0.65f);
            Assert.IsTrue(_rig.Hits.Any(h => h.target == SkillTestRig.Dummy && h.result.Dealt > 0));
            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(shot.TryCast());
            Assert.IsFalse(_rig.Motor.IsDashing);
            Assert.AreEqual(-1f, _rig.Body.position.x, 0.1f);
        }

        [UnityTest]
        public IEnumerator OriginalTargetsOnly([Values(ElementType.Kim, ElementType.Moc, ElementType.Thuy, ElementType.Hoa)] ElementType type)
        {
            yield return _rig.StandAt(11f);
            _rig.Element.Set(type);
            var wolves = _rig.Enemies.Take(3).ToArray();
            foreach (var wolf in wolves)
            {
                wolf.enabled = false;
                wolf.Stats.ResetBase(new MaPhap.Stats.StatSettings { BaseHp = 100000 });
            }
            var center = wolves[0].transform.position;
            wolves[1].transform.position = center + Vector3.right * 0.8f;
            Physics2D.SyncTransforms();
            Assert.IsTrue(_rig.Motor.GetComponent<MaPhap.Player.PlayerFocus>().Focus(wolves[0].GetComponent<FocusTarget>()));
            Assert.IsTrue(_skill.TryCast());
            Assert.IsEmpty(Object.FindObjectsByType<SkillZone>());
            _rig.Hits.Clear();
            wolves[1].transform.position = center + Vector3.right * 8f;
            wolves[2].transform.position = center + Vector3.right * 0.8f;
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(0.65f);
            Assert.IsTrue(_rig.Hits.Any(h => h.target.gameObject == wolves[0].gameObject));
            Assert.IsTrue(_rig.Hits.Any(h => h.target.gameObject == wolves[1].gameObject));
            Assert.IsFalse(_rig.Hits.Any(h => h.target.gameObject == wolves[2].gameObject));
        }

        [UnityTest]
        public IEnumerator Moc_HealingFollowsInitialAllies([Values(4, 5)] int slot)
        {
            yield return _rig.StandAt(2f);
            _rig.Element.Set(ElementType.Moc);
            var first = Object.Instantiate(_rig.Motor, new Vector3(3f, 0.75f), Quaternion.identity);
            var late = Object.Instantiate(_rig.Motor, new Vector3(-5f, 0.75f), Quaternion.identity);
            first.SetInput(new SkillTestRig.TestInput());
            late.SetInput(new SkillTestRig.TestInput());
            // Cùng đội từ trước lúc tung chiêu. Chỉ vị trí thay đổi giữa các nhịp.
            _rig.Skill<SupportSkill>().SetParty(7);
            first.GetComponent<SupportSkill>().SetParty(7);
            late.GetComponent<SupportSkill>().SetParty(7);
            yield return null;
            var a = first.GetComponent<Damageable>().Stats;
            var b = late.GetComponent<Damageable>().Stats;
            a.PayHp(150);
            b.PayHp(150);
            Assert.IsTrue(slot == 4 ? _skill.TryCast() : _rig.Skill<SupportSkill>().TryCast());
            Assert.IsEmpty(Object.FindObjectsByType<SkillZone>());
            long hpA = a.Hp, hpB = b.Hp;
            first.GetComponent<Rigidbody2D>().position = new Vector2(-5f, 0.75f);
            late.GetComponent<Rigidbody2D>().position = new Vector2(3f, 0.75f);
            yield return new WaitForSeconds(1.2f);
            Assert.Greater(a.Hp, hpA);
            Assert.AreEqual(hpB, b.Hp);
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
