using MaPhap.Player;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class PlayerMovementLogicTests
    {
        private static readonly MovementSettings S = MovementSettings.Default;
        private const float Dt = 0.02f;

        private static Vector2 Run(Vector2 v, Vector2 move, bool grounded, bool flying, int steps)
        {
            for (int i = 0; i < steps; i++) v = PlayerMovementLogic.Step(v, move, grounded, flying, false, S, Dt);
            return v;
        }

        [Test]
        public void Walk_ReachesWalkSpeed_AndNotMore()
        {
            Vector2 v = Run(Vector2.zero, Vector2.right, true, false, 100);
            Assert.AreEqual(S.WalkSpeed, v.x, 1e-4f);
        }

        [Test]
        public void Walk_StopsWhenNoInput()
        {
            Vector2 v = Run(new Vector2(S.WalkSpeed, 0f), Vector2.zero, true, false, 100);
            Assert.AreEqual(0f, v.x, 1e-4f);
        }

        [Test]
        public void Jump_OnlyWhenGrounded()
        {
            Vector2 onGround = PlayerMovementLogic.Step(Vector2.zero, Vector2.zero, true, false, true, S, Dt);
            Vector2 inAir = PlayerMovementLogic.Step(Vector2.zero, Vector2.zero, false, false, true, S, Dt);
            Assert.AreEqual(S.JumpVelocity, onGround.y, 1e-4f);
            Assert.AreEqual(0f, inAir.y, 1e-4f);
        }

        [Test]
        public void Fall_IsClampedToMaxFallSpeed()
        {
            Vector2 v = PlayerMovementLogic.Step(new Vector2(0f, -100f), Vector2.zero, false, false, false, S, Dt);
            Assert.AreEqual(-S.MaxFallSpeed, v.y, 1e-4f);
        }

        [Test]
        public void Fly_MovesUpWithInput_AndHoversWithout()
        {
            Vector2 up = Run(Vector2.zero, Vector2.up, false, true, 100);
            Assert.AreEqual(S.FlySpeed, up.y, 1e-4f);
            Vector2 hover = Run(up, Vector2.zero, false, true, 100);
            Assert.AreEqual(Vector2.zero, hover);
        }

        [Test]
        public void Fly_DiagonalSpeedIsNotFaster()
        {
            Vector2 v = Run(Vector2.zero, new Vector2(1f, 1f), false, true, 200);
            Assert.LessOrEqual(v.magnitude, S.FlySpeed + 1e-4f);
        }

        [Test]
        public void PressUp_StartsFlying_FromGroundOrAir()
        {
            Assert.IsTrue(PlayerMovementLogic.NextFlying(false, true, Vector2.up));
            Assert.IsTrue(PlayerMovementLogic.NextFlying(false, false, Vector2.up));
            Assert.IsFalse(PlayerMovementLogic.NextFlying(false, true, Vector2.right));
            Assert.IsFalse(PlayerMovementLogic.NextFlying(false, true, Vector2.down));
        }

        [Test]
        public void PressDown_OnGroundWhileFlying_Lands()
        {
            Assert.IsFalse(PlayerMovementLogic.NextFlying(true, true, Vector2.down));
            Assert.IsTrue(PlayerMovementLogic.NextFlying(true, false, Vector2.down), "Đang trên không thì vẫn bay");
            Assert.IsTrue(PlayerMovementLogic.NextFlying(true, true, Vector2.zero), "Chạm đất mà không bấm xuống thì vẫn bay");
        }

        [Test]
        public void Fly_JumpDoesNothing()
        {
            Vector2 v = PlayerMovementLogic.Step(Vector2.zero, Vector2.zero, true, true, true, S, Dt);
            Assert.AreEqual(Vector2.zero, v);
        }
    }
}
