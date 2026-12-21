using System.Collections;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Player;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Bấm chọn quái, bấm lần 2 để tự đánh bằng Chiêu 1, và phản hồi khi trúng đòn.</summary>
    public class AutoAttackPlayTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();
        private PlayerFocus _focus;
        private PlayerAutoAttack _auto;
        private FocusTarget _wolf;

        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return _rig.Load();
            _focus = _rig.Motor.GetComponent<PlayerFocus>();
            _auto = _rig.Motor.GetComponent<PlayerAutoAttack>();
            foreach (EnemyController e in _rig.Enemies) e.enabled = false; // đứng yên cho dễ kiểm
            _wolf = _rig.Enemies[0].GetComponent<FocusTarget>(); // x = 14
            yield return _rig.StandAt(9f);
        }

        private void ClickWolf() => _focus.ClickAt(_wolf.transform.position);

        [UnityTest]
        public IEnumerator FirstClickSelects_SecondClickRunsAndStrikesUntilDead()
        {
            ClickWolf();
            yield return new WaitForSeconds(0.5f);
            Assert.AreSame(_wolf, _focus.Current);
            Assert.IsFalse(_auto.Active, "Bấm lần 1 chỉ chọn");
            Assert.AreEqual(9f, _rig.Body.position.x, 0.05f);

            ClickWolf();
            Assert.IsTrue(_auto.Active);
            yield return new WaitForSeconds(3f);
            Assert.Greater(_rig.Hits.Count, 1, "Chạy tới rồi đánh liên tục");
            Assert.Less(_rig.Body.position.x, _wolf.transform.position.x, "Dừng trước mặt quái");

            _wolf.Damageable.Stats.TakeDamage(_wolf.Damageable.Stats.Hp - 1);
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(_wolf.Damageable.Stats.IsDead);
            Assert.IsFalse(_auto.Active, "Quái gục thì dừng");
            float x = _rig.Body.position.x;
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(x, _rig.Body.position.x, 0.05f);
        }

        [UnityTest]
        public IEnumerator MovingOrClickingElsewhere_StopsAuto()
        {
            ClickWolf();
            ClickWolf();
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(_auto.Active);
            _rig.Input.MoveValue = Vector2.left;
            yield return null;
            yield return null;
            Assert.IsFalse(_auto.Active, "Bấm phím di chuyển thì dừng");
            _rig.Input.MoveValue = Vector2.zero;

            ClickWolf();
            Assert.IsTrue(_auto.Active);
            _focus.ClickAt(new Vector2(9f, 7f));
            Assert.IsFalse(_auto.Active, "Bấm chỗ trống thì dừng");
            Assert.AreSame(_wolf, _focus.Current, "Vẫn giữ mục tiêu");
        }

        [UnityTest]
        public IEnumerator FliesToHighEnemyAndKeepsAttacking()
        {
            _wolf.transform.position += Vector3.up * 4.5f;
            Physics2D.SyncTransforms();
            ClickWolf();
            ClickWolf();
            yield return new WaitForSeconds(2.5f);
            Assert.IsTrue(_rig.Motor.IsFlying);
            Assert.Greater(_rig.Hits.FindAll(h => h.target == _wolf.Damageable).Count, 1);
            _rig.Input.MoveValue = Vector2.left;
            yield return null;
            yield return null;
            Assert.IsFalse(_auto.Active);
        }

        [UnityTest]
        public IEnumerator FliesOverWallBeforeStriking()
        {
            var wall = new GameObject("AttackWall");
            wall.transform.position = new Vector2(11.5f, 2.5f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(1, 5);
            Physics2D.SyncTransforms();
            ClickWolf();
            ClickWolf();
            bool flew = false;
            string trace = "";
            float next = Time.time;
            float until = Time.time + 4;
            while (_rig.Hits.Count == 0 && Time.time < until)
            {
                if (Time.time >= next)
                {
                    trace += $" {_rig.Body.position} {_rig.Motor.AutoMove} {_auto.Active}";
                    next += 0.35f;
                }
                flew |= _rig.Motor.IsFlying;
                yield return null;
            }
            Object.Destroy(wall);
            Assert.IsTrue(flew);
            Assert.Greater(_rig.Body.position.x, 12f);
            Assert.IsTrue(_rig.Hits.Exists(h => h.target == _wolf.Damageable), trace);
        }

        [UnityTest]
        public IEnumerator HighEnemyWithoutKiCancelsChase()
        {
            _wolf.transform.position += Vector3.up * 4;
            Physics2D.SyncTransforms();
            _rig.Me.TrySpendKi(_rig.Me.Ki);
            ClickWolf();
            ClickWolf();
            Assert.IsTrue(_auto.Active);
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(_auto.Active);
            Assert.AreEqual(Vector2.zero, _rig.Motor.AutoMove);
        }

        [UnityTest]
        public IEnumerator FromPlatform_DropsDownToTarget()
        {
            _rig.Enemies[0].transform.position = new Vector3(8f, _wolf.transform.position.y, 0f); // ngay dưới bục 1
            yield return _rig.StandAt(8f, 3.05f);
            ClickWolf();
            ClickWolf();
            yield return new WaitForSeconds(4f);
            Assert.Greater(_rig.Hits.Count, 0, "Đi khỏi bục, rơi xuống rồi quay lại đánh");
        }

        [UnityTest]
        public IEnumerator OutOfKi_StopsAuto()
        {
            yield return _rig.StandAt(_wolf.transform.position.x - 1f);
            ClickWolf();
            ClickWolf();
            _rig.Me.TrySpendKi(_rig.Me.Ki);
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(_auto.Active);
        }

        [UnityTest]
        public IEnumerator Hits_FlinchVisual_WithoutMovingEnemy()
        {
            var feedback = _rig.Motor.GetComponent<SkillFeedback>();
            yield return _rig.StandAt(_wolf.transform.position.x - 1f);
            Transform visual = _wolf.Damageable.Visual.transform;
            float x = _wolf.transform.position.x;
            Assert.IsTrue(_rig.Skill<MeleeStrikeSkill>().TryStrike());
            Assert.AreEqual(1, feedback.HitCount);
            Assert.IsTrue(_wolf.GetComponent<HitFlinch>().Playing, "Hình giật ra sau");
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(Vector3.zero, visual.localPosition);
            Assert.AreEqual(x, _wolf.transform.position.x, 1e-3f, "Vị trí thật không đổi");
        }

        [UnityTest]
        public IEnumerator ThoShield_PiecesDropAsShieldWears_ThenBreak()
        {
            _rig.Element.Set(ElementType.Tho);
            Assert.IsTrue(_rig.Skill<SupportSkill>().TryCast());
            var orbit = _rig.Motor.GetComponentInChildren<ShieldOrbit>();
            Assert.AreEqual(6, orbit.Visible);
            _rig.MyBody.ReceiveHit(_rig.Me.Shield / 2, false, 100);
            yield return null;
            Assert.That(orbit.Visible, Is.InRange(3, 4));
            long hp = _rig.Me.Hp;
            _rig.MyBody.ReceiveHit(_rig.Me.Shield, false, 100);
            yield return null;
            Assert.AreEqual(0, orbit.Visible, "Vỡ khiên");
            Assert.AreEqual(hp, _rig.Me.Hp, "Khiên đỡ hết, chưa mất máu");
        }

        [UnityTest]
        public IEnumerator KimDash_TurnsBackToStruckTarget()
        {
            _rig.Element.Set(ElementType.Kim);
            yield return _rig.StandAt(_wolf.transform.position.x - 2f);
            _rig.Input.MoveValue = Vector2.right;
            Assert.IsTrue(_rig.Skill<DashSkill>().TryCast());
            _rig.Input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.8f);
            Assert.Greater(_rig.Body.position.x, _wolf.transform.position.x);
            Assert.AreEqual(1, _rig.Hits.Count, "Một lần chém, một lần sát thương");
            Assert.IsFalse(_rig.Motor.FacingRight, "Quay lại nhìn con vừa chém");
        }
    }
}
