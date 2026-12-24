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
        public void FallOnlyAcceleratesAfterApexAndRespectsSpeedLimit()
        {
            Assert.AreEqual(S.GravityScale, PlayerMovementLogic.GravityScale(2f, false, S, -10f, Dt));
            Assert.AreEqual(S.GravityScale, PlayerMovementLogic.GravityScale(-2f, true, S, -10f, Dt));
            Assert.AreEqual(S.GravityScale * S.FallGravityMultiplier,
                PlayerMovementLogic.GravityScale(-2f, false, S, -10f, Dt));
            float v = -S.MaxFallSpeed + .1f;
            float scale = PlayerMovementLogic.GravityScale(v, false, S, -10f, Dt);
            Assert.AreEqual(-S.MaxFallSpeed, v - 10f * scale * Dt, .0001f);
        }

        [Test]
        public void GroundInputTakesOneTickAndKiCanBeFixed()
        {
            var v = Run(Vector2.zero, Vector2.right, true, false, 1);
            Assert.AreEqual(S.WalkSpeed, v.x);
            Assert.AreEqual(-S.WalkSpeed, Run(v, Vector2.left, true, false, 1).x);
            Assert.AreEqual(0f, Run(v, Vector2.zero, true, false, 1).x);
            var settings = S;
            settings.KiDrainPerSecond = 7;
            Assert.AreEqual(7, PlayerMovementLogic.FlyKiPerSecond(500000, settings));
        }

        [Test]
        public void RunAndFlightRespondWithinShortInputBursts()
        {
            var walk=Run(Vector2.zero,Vector2.right,true,false,4);
            Assert.AreEqual(S.WalkSpeed,walk.x,0.001f);
            Assert.AreEqual(Vector2.zero,Run(walk,Vector2.zero,true,false,3));
            var fly=Run(Vector2.zero,Vector2.right,false,true,7);
            Assert.AreEqual(S.FlySpeed,fly.x,0.001f);
            Assert.Less(Run(fly,Vector2.left,false,true,4).x,0);
            Assert.AreEqual(Vector2.zero,Run(fly,Vector2.zero,false,true,7));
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

        private static bool Next(bool flying, bool grounded, Vector2 move, bool jump = false, float idle = 0f) =>
            PlayerMovementLogic.NextFlying(flying, grounded, move, jump, idle, S);

        [Test]
        public void JumpInAir_StartsFlying_HoldingUpDoesNot()
        {
            Assert.IsTrue(Next(false, false, Vector2.zero, jump: true));
            Assert.IsFalse(Next(false, true, Vector2.zero, jump: true), "Lần bấm trên đất chỉ là nhảy");
            Assert.IsFalse(Next(false, true, Vector2.up));
            Assert.IsFalse(Next(false, false, Vector2.up));
        }

        [Test]
        public void Flying_LandsOnGround_AndFallsAfterHoverTime()
        {
            Assert.IsFalse(Next(true, true, Vector2.zero), "Chạm đất thì đáp");
            Assert.IsFalse(Next(true, true, Vector2.down));
            Assert.IsTrue(Next(true, true, Vector2.up), "Đang bấm lên thì bay tiếp");
            Assert.IsTrue(Next(true, false, Vector2.zero, idle: S.HoverTime * 0.9f));
            Assert.IsFalse(Next(true, false, Vector2.zero, idle: S.HoverTime), "Lơ lửng quá lâu thì rơi");
        }

        [Test]
        public void FlyKi_IsOnePercentOfMaxKi_AtLeastOne()
        {
            Assert.AreEqual(1, PlayerMovementLogic.FlyKiPerSecond(100, S));
            Assert.AreEqual(1, PlayerMovementLogic.FlyKiPerSecond(20, S));
            Assert.AreEqual(5_000, PlayerMovementLogic.FlyKiPerSecond(500_000, S));
        }

        [Test]
        public void Fly_JumpDoesNothing()
        {
            Vector2 v = PlayerMovementLogic.Step(Vector2.zero, Vector2.zero, true, true, true, S, Dt);
            Assert.AreEqual(Vector2.zero, v);
        }
    }
}
