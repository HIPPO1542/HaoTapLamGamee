using System;
using System.Collections;
using System.Linq;
using MaPhap.Player;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Đổi động tác đúng lúc. Dùng khung hình giả nên không phụ thuộc file hình đang có.</summary>
    public class PlayerAnimatorPlayTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();
        private PlayerAnimator _anim;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return _rig.Load();
            foreach (var e in _rig.Enemies) e.enabled = false;
            _anim = _rig.Motor.GetComponent<PlayerAnimator>();
            var set = ScriptableObject.CreateInstance<PlayerAnimationSet>();
            set.Setup(((PlayerAnim[])Enum.GetValues(typeof(PlayerAnim))).Select(a => new PlayerAnimationSet.Clip
            {
                Anim = a, Fps = 12f,
                Frames = Enumerable.Range(0, 4).Select(i =>
                {
                    Sprite s = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f, 32f);
                    s.name = $"{a}_{i}";
                    return s;
                }).ToArray()
            }).ToArray());
            _anim.Setup(_rig.MyBody.Visual, set);
            yield return null;
        }

        private string Frame => _rig.MyBody.Visual.sprite.name;

        [UnityTest]
        public IEnumerator HurtReturnsToIdle()
        {
            yield return _rig.StandAt(0f);
            _rig.MyBody.ReceiveHit(10, false);
            Assert.AreEqual(PlayerState.Hurt, _rig.Motor.State);
            Assert.AreEqual(PlayerAnim.Hurt, _anim.Current);
            yield return new WaitForSeconds(.45f);
            Assert.AreEqual(PlayerState.Idle, _rig.Motor.State);
        }

        [UnityTest]
        public IEnumerator AttackStopsRunningUntilLastFrame()
        {
            yield return _rig.StandAt(0f);
            _rig.Input.MoveValue = Vector2.right;
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(_rig.Skill<MeleeStrikeSkill>().TryStrike());
            Assert.AreEqual(PlayerState.Attack, _rig.Motor.State);
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(0f, _rig.Motor.Velocity.x, .01f);
            yield return new WaitForSeconds(.4f);
            Assert.AreEqual(PlayerState.Run, _rig.Motor.State);
        }

        [UnityTest]
        public IEnumerator JumpFallsFasterAndShadowFindsClosestPlatform()
        {
            yield return _rig.StandAt(0f);
            var shadow = GameObject.Find("Bóng chân").GetComponent<SpriteRenderer>();
            Assert.IsTrue(shadow.enabled);
            float floor = shadow.transform.position.y;
            _rig.Motor.QueueJump();
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(PlayerState.Jump, _rig.Motor.State);
            float gravity = _rig.Body.gravityScale;
            yield return new WaitForSeconds(.48f);
            Assert.AreEqual(PlayerState.Fall, _rig.Motor.State);
            Assert.Greater(_rig.Body.gravityScale, gravity);
            Assert.IsTrue(shadow.enabled);
            Assert.AreEqual(floor, shadow.transform.position.y, .05f);
            Assert.Less(shadow.transform.localScale.x, 1f);
            var platform = new GameObject("Ledge").AddComponent<BoxCollider2D>();
            platform.transform.position = Vector2.up * (floor + .5f);
            yield return new WaitForFixedUpdate();
            yield return null;
            yield return null;
            Assert.AreEqual(floor + 1f, shadow.transform.position.y, .05f);
            UnityEngine.Object.Destroy(platform.gameObject);
        }

        [UnityTest]
        public IEnumerator HoldingAltitudeConsumesKiAndDashTakesPriority()
        {
            yield return _rig.StandAt(0f, 5f);
            _rig.Input.HoldAltitude = true;
            long before = _rig.Me.Ki;
            _rig.Motor.QueueJump();
            yield return new WaitForSeconds(.25f);
            float y = _rig.Body.position.y;
            yield return new WaitForSeconds(1.2f);
            Assert.AreEqual(PlayerState.Fly, _rig.Motor.State);
            Assert.AreEqual(y, _rig.Body.position.y, .02f);
            Assert.Less(_rig.Me.Ki, before);
            _rig.Motor.StartDash(Vector2.right, .1f);
            Assert.AreEqual(PlayerState.Dash, _rig.Motor.State);
            yield return new WaitForSeconds(.2f);
            Assert.AreEqual(PlayerState.Fly, _rig.Motor.State);
        }

        [UnityTest]
        public IEnumerator Locomotion_FollowsMovement()
        {
            yield return _rig.StandAt(0f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(PlayerAnim.Idle, _anim.Current);
            _rig.Input.MoveValue = Vector2.right;
            yield return new WaitForSeconds(0.2f);
            Assert.AreEqual(PlayerAnim.Run, _anim.Current);
            string first = Frame;
            yield return new WaitForSeconds(0.1f);
            Assert.AreNotEqual(first, Frame, "Chân phải đổi khung khi chạy");
            _rig.Input.MoveValue = Vector2.zero;
            _rig.Motor.SetFlying(true);
            _rig.Input.MoveValue = Vector2.up;
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(PlayerAnim.Rise, _anim.Current, "Lên thẳng");
            _rig.Input.MoveValue = Vector2.right;
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(PlayerAnim.Fly, _anim.Current, "Lao ngang");
            Assert.AreNotEqual(0f, _rig.Motor.GetComponent<FlightFx>().Tilt, "Nghiêng người");
            _rig.Input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(PlayerAnim.Hover, _anim.Current, "Thả phím thì lơ lửng");
            Assert.AreEqual(0f, _rig.Motor.GetComponent<FlightFx>().Tilt, 0.01f);
        }

        [UnityTest]
        public IEnumerator Strikes_PlayPunchKickFinisher_ThenIdle()
        {
            yield return _rig.StandAt(0f);
            var melee = _rig.Skill<MeleeStrikeSkill>();
            foreach (PlayerAnim expected in new[] { PlayerAnim.Punch, PlayerAnim.Kick, PlayerAnim.Finisher })
            {
                float end = Time.time + 1.5f;
                while (!melee.TryStrike() && Time.time < end) yield return null;
                Assert.AreEqual(expected, _anim.Current);
                Assert.AreEqual($"{expected}_0", Frame);
            }
            yield return new WaitForSeconds(0.6f);
            Assert.AreEqual(PlayerAnim.Idle, _anim.Current);
        }
    }
}
