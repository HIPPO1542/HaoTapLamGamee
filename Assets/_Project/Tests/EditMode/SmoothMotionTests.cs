using MaPhap.Enemies;
using MaPhap.Player;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    /// <summary>Chuyển động mượt: camera không rung khi khung hình dài ngắn khác nhau, quái dừng êm, nhân vật quay đầu nhanh.</summary>
    public class SmoothMotionTests
    {
        [Test]
        public void Camera_KeepsConstantLag_WithUnevenFrames()
        {
            float[] frames = { 0.007f, 0.016f, 0.034f, 0.011f, 0.05f, 0.016f };
            float x = 0f, velocity = 0f, target = 0f, min = float.MaxValue, max = float.MinValue;
            for (int i = 0; i < 600; i++)
            {
                float dt = frames[i % frames.Length], before = target;
                target += 5f * dt;
                x = SmoothFollow.Step(x, ref velocity, before, target, 0.15f, dt);
                if (i < 200) continue;
                min = Mathf.Min(min, target - x);
                max = Mathf.Max(max, target - x);
            }
            Assert.AreEqual(0.75f, max, 0.01f, "trễ = tốc độ x thời gian làm mượt");
            Assert.Less(max - min, 0.005f, "nhân vật chạy đều không được rung trên màn hình");
        }

        [Test]
        public void Camera_SettlesOnTarget_WithoutOvershoot()
        {
            float x = 0f, velocity = 0f;
            for (int i = 0; i < 120; i++)
            {
                x = SmoothFollow.Step(x, ref velocity, 4f, 4f, 0.15f, 0.016f);
                Assert.LessOrEqual(x, 4.0001f);
            }
            Assert.AreEqual(4f, x, 0.001f);
        }

        [Test]
        public void Enemy_ArrivesExactly_AndNeverReverses()
        {
            const float dt = 0.02f, brake = 22f;
            float x = 0f, v = 0f;
            for (int i = 0; i < 200; i++)
            {
                v = EnemyRules.NextSpeed(v, EnemyRules.ArriveSpeed(3f - x, 4f, brake, dt), 16f, brake, dt);
                Assert.GreaterOrEqual(v, 0f);
                x += v * dt;
                Assert.Less(x, 3.06f, "không vượt quá chỗ dừng");
            }
            Assert.AreEqual(3f, x, 0.06f);
        }

        [Test]
        public void Enemy_SpeedsUpGradually()
        {
            float first = EnemyRules.NextSpeed(0f, 3.2f, 16f, 22f, 0.02f);
            Assert.Greater(first, 0f);
            Assert.Less(first, 1f);
        }

        [Test]
        public void Player_TurnsFasterThanItStarts_AndIsQuickAnyway()
        {
            MovementSettings s = MovementSettings.Default;
            float started = PlayerMovementLogic.Step(Vector2.zero, Vector2.right, true, false, false, s, 0.02f).x;
            float turned = PlayerMovementLogic.Step(new Vector2(5f, 0f), Vector2.left, true, false, false, s, 0.02f).x;
            Assert.Greater(5f - turned, started * 1.5f);
            Assert.Less(s.WalkSpeed / s.GroundAcceleration, 0.15f, "lấy đà không quá 0,15 giây, bấm là đi");
            Assert.Less(s.WalkSpeed / s.GroundBrake, 0.12f);
        }
    }
}
