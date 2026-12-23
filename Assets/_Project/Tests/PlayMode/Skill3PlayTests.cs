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
    /// <summary>Ô 3: chiêu cơ động của 5 hệ.</summary>
    public class Skill3PlayTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();
        private DashSkill _skill;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return _rig.Load();
            _skill = _rig.Skill<DashSkill>();
        }

        [UnityTest]
        public IEnumerator Dash_TravelsTableDistance_CostsKi([Values] ElementType type)
        {
            _rig.Element.Set(type);
            yield return _rig.StandAt(-8f); // không có ai trong tầm
            long ki = _rig.Me.Ki;
            float x0 = _rig.Body.position.x;
            _rig.Input.Slot = 3; // bấm phím 3
            yield return new WaitForSeconds(0.6f);
            float expected = _rig.Element.Current.Skill3.DistancePixels / 32f;
            Assert.AreEqual(expected, _rig.Body.position.x - x0, 0.2f);
            Assert.AreEqual(2, ki - _rig.Me.Ki);
            Assert.AreEqual(2f, _skill.CooldownRemaining, 0.8f);
            Assert.IsFalse(_skill.TryCast(), "Đang hồi chiêu");
            Assert.IsTrue(_rig.Motor.IsGrounded, "Lướt xong vẫn đứng trên đất");
        }

        [UnityTest]
        public IEnumerator Dash_ShowsElementFromFirstFrame_ThenCleansUp([Values] ElementType type)
        {
            _rig.Element.Set(type);
            yield return _rig.StandAt(-8f);
            Assert.IsTrue(_skill.TryCast());
            var wake = GameObject.Find("Skill3_Wake").GetComponent<SpriteRenderer>();
            Assert.AreSame(_rig.Element.Current.DashFrames[0], wake.sprite);
            Assert.AreEqual(3, _rig.Element.Current.DashFrames.Length);
            Assert.Greater(wake.bounds.size.x, 0.5f);
            yield return new WaitForSeconds(0.07f);
            Assert.IsTrue(wake != null && wake.enabled && wake.color.a > 0);
            Assert.LessOrEqual(wake.bounds.size.x, 3.61f);
            yield return new WaitForSeconds(0.6f);
            // Hiệu ứng đã hết phải tắt, kể cả khi được giữ lại để tái sử dụng.
            Assert.IsTrue(wake == null || !wake.gameObject.activeSelf);
            Assert.IsNull(GameObject.Find("Skill3_Wake"));
        }

        [UnityTest]
        public IEnumerator Kim_PassesThrough_ThenAfterImageHitsOnce()
        {
            _rig.Element.Set(ElementType.Kim);
            yield return _rig.StandAt(2f);
            _rig.Input.MoveValue = Vector2.right;
            Assert.IsTrue(_skill.TryCast());
            _rig.Input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.25f);
            Assert.Greater(_rig.Body.position.x, 6f, "Lướt xuyên qua cọc tập");
            Assert.AreEqual(0, _rig.Hits.Count, "Tàn ảnh chém sau 0,3 giây");
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(1, _rig.Hits.Count);
            Assert.AreEqual(_rig.Expected(120f), _rig.Hits[0].result.Dealt, 1);
        }

        [UnityTest]
        public IEnumerator Moc_FollowsInput_AndLeapsBack()
        {
            _rig.Element.Set(ElementType.Moc);
            yield return _rig.StandAt(-2f);
            _rig.Input.MoveValue = Vector2.down;
            Assert.IsTrue(_skill.TryCast());
            _rig.Input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(-5f, _rig.Body.position.x, 0.2f, "Bật lùi 96 px");
            Assert.IsTrue(_rig.Motor.FacingRight, "Bật lùi vẫn quay mặt về trước");

            yield return new WaitForSeconds(5.8f);
            float y0 = _rig.Body.position.y, x0 = _rig.Body.position.x;
            _rig.Input.MoveValue = Vector2.up;
            Assert.IsTrue(_skill.TryCast());
            _rig.Input.MoveValue = Vector2.zero;
            while (_rig.Motor.IsDashing) yield return new WaitForFixedUpdate();
            Assert.AreEqual(y0 + 6f, _rig.Body.position.y, 0.3f, "Kéo lên 192 px");
            Assert.AreEqual(x0, _rig.Body.position.x, 0.1f);
        }

        [UnityTest]
        public IEnumerator Thuy_OnlyLocksPreviouslySlowedTarget([Values] bool slow)
        {
            _rig.Element.Set(ElementType.Thuy);
            yield return _rig.StandAt(1f);
            var status = SkillTestRig.Dummy.GetComponent<StatusEffects>();
            if (slow) status.ApplySlow(35, 2f);
            Assert.IsTrue(_skill.TryCast());
            Assert.IsTrue(status.State.IsSlowed(Time.time));
            Assert.AreEqual(slow, status.State.SkillsLocked(Time.time));
            Assert.IsTrue(status.CanAct);
            yield return new WaitForSeconds(0.8f);
            Assert.IsFalse(status.State.SkillsLocked(Time.time));
            if (slow) Assert.IsFalse(status.TryWaterLock());
        }

        [UnityTest]
        public IEnumerator Thuy_IgnoresSlowWhileDashing()
        {
            _rig.Element.Set(ElementType.Thuy);
            yield return _rig.StandAt(-8f);
            _rig.MyStatus.ApplySlow(50, 10f);
            Assert.AreEqual(0.5f, _rig.MyStatus.MoveSpeedMultiplier);
            Assert.IsTrue(_skill.TryCast());
            Assert.AreEqual(1f, _rig.MyStatus.MoveSpeedMultiplier);
            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(1f, _rig.MyStatus.MoveSpeedMultiplier, "Thêm 0,5 giây sau khi lướt");
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(0.5f, _rig.MyStatus.MoveSpeedMultiplier);
        }

        [UnityTest]
        public IEnumerator FireDash_BurnStaysOnInitialEnemies()
        {
            _rig.Element.Set(ElementType.Hoa);
            yield return _rig.StandAt(12f);
            var first = _rig.Enemies[0];
            var late = _rig.Enemies[1];
            first.enabled = late.enabled = false;
            first.transform.position = new Vector3(14f, 0.75f);
            late.transform.position = new Vector3(19f, 0.75f);
            Physics2D.SyncTransforms();
            _rig.Input.MoveValue = Vector2.right;
            Assert.IsTrue(_skill.TryCast());
            _rig.Input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.34f);
            Assert.IsEmpty(Object.FindObjectsByType<SkillZone>());
            first.transform.position = new Vector3(19f, 0.75f);
            late.transform.position = new Vector3(14f, 0.75f);
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(2.3f);
            Assert.AreEqual(4, _rig.Hits.Count);
            foreach (var hit in _rig.Hits) Assert.AreSame(first.gameObject, hit.target.gameObject);
        }

        [UnityTest]
        public IEnumerator Hoa_TrailBurnsFourTimes()
        {
            _rig.Element.Set(ElementType.Hoa);
            yield return _rig.StandAt(2f);
            _rig.Input.MoveValue = Vector2.right;
            Assert.IsTrue(_skill.TryCast());
            _rig.Input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(2.6f);
            Assert.AreEqual(4, _rig.Hits.Count, "2 giây, mỗi 0,5 giây một nhịp");
            Assert.AreEqual(_rig.Expected(15f), _rig.Hits[0].result.Dealt, 1);
            Assert.AreEqual(0, Object.FindObjectsByType<SkillZone>().Length);
        }

        [UnityTest]
        public IEnumerator Tho_RushesToTarget_HitsAndKnocksBack()
        {
            _rig.Element.Set(ElementType.Tho);
            EnemyController wolf = _rig.Enemies[0];
            wolf.enabled = false;
            wolf.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            float wolfX = wolf.transform.position.x;
            yield return _rig.StandAt(wolfX - 4f);
            _rig.Input.MoveValue = Vector2.right;
            Assert.IsTrue(_skill.TryCast());
            _rig.Input.MoveValue = Vector2.zero;
            while (_rig.Motor.IsDashing) yield return new WaitForFixedUpdate();
            yield return null;
            Assert.AreEqual(wolfX - 0.6f, _rig.Body.position.x, 0.2f, "Trồi lên ngay trước mặt Sói");
            Assert.AreEqual(1, _rig.Hits.Count);
            Assert.AreEqual(_rig.Expected(120f), _rig.Hits[0].result.Dealt, 1);
            wolf.enabled = true; // đẩy lùi chạy trong FixedUpdate của quái
            wolf.Push(24f / 32f, 0.15f);
            yield return new WaitForSeconds(0.2f);
            Assert.Greater(wolf.transform.position.x, wolfX + 0.4f);
        }

        [UnityTest]
        public IEnumerator ShootAtMediumRange_WithoutMoving([Values] ElementType type)
        {
            _rig.Element.Set(type);
            yield return _rig.StandAt(-1f);
            _rig.Me.PayHp(80);
            long hp = _rig.Me.Hp;
            Assert.IsTrue(_skill.TryCast());
            Assert.AreEqual(1, _rig.Hits.Count);
            Assert.AreSame(SkillTestRig.Dummy, _rig.Hits[0].target);
            Assert.IsFalse(_rig.Motor.IsDashing);
            var status = SkillTestRig.Dummy.GetComponent<StatusEffects>();
            if (type == ElementType.Moc) Assert.Greater(_rig.Me.Hp, hp);
            if (type == ElementType.Kim) Assert.AreEqual(15, status.GiapReducePercent);
            if (type == ElementType.Thuy) Assert.AreEqual(0.65f, status.MoveSpeedMultiplier, 0.001f);
        }

        [UnityTest]
        public IEnumerator Thuy_EnablesFireBurst()
        {
            yield return _rig.StandAt(-1f);
            _rig.Element.Set(ElementType.Hoa);
            SkillTestRig.Dummy.GetComponent<StatusEffects>().ApplySlow(35, 2f);
            Assert.IsTrue(_skill.TryCast());
            Assert.AreEqual(_rig.Expected(165f * 1.25f), _rig.Hits[0].result.Dealt, 1);
        }

        [UnityTest]
        public IEnumerator Wall_StopsDash()
        {
            _rig.Element.Set(ElementType.Moc);
            yield return _rig.StandAt(-8f);
            _rig.Input.MoveValue = Vector2.left;
            yield return null;
            Assert.IsTrue(_skill.TryCast());
            _rig.Input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.5f);
            Assert.GreaterOrEqual(_rig.Body.position.x, -10f);
        }
    }
}
