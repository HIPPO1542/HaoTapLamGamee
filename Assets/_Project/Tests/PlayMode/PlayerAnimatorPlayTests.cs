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
