using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>Tính vận tốc mới, không phụ thuộc MonoBehaviour (dễ test, sau này dùng được ở server).</summary>
    public static class PlayerMovementLogic
    {
        public const float FlyInputThreshold = 0.5f;

        /// <summary>
        /// Bấm lên (W/↑) khi chưa bay thì cất cánh. Đang bay mà chạm đất và bấm xuống (S/↓) thì đáp, tắt bay.
        /// </summary>
        public static bool NextFlying(bool flying, bool grounded, Vector2 move)
        {
            if (!flying) return move.y > FlyInputThreshold;
            return !(grounded && move.y < -FlyInputThreshold);
        }

        /// <param name="velocity">Vận tốc hiện tại (trọng lực đã do Rigidbody2D cộng vào).</param>
        /// <param name="move">Input -1..1 mỗi trục.</param>
        public static Vector2 Step(Vector2 velocity, Vector2 move, bool grounded, bool flying, bool jumpPressed,
            in MovementSettings s, float dt)
        {
            move = Vector2.ClampMagnitude(move, 1f);

            if (flying)
            {
                Vector2 target = move * s.FlySpeed;
                return Vector2.MoveTowards(velocity, target, s.FlyAcceleration * dt);
            }

            float accel = grounded ? s.GroundAcceleration : s.AirAcceleration;
            float vx = Mathf.MoveTowards(velocity.x, move.x * s.WalkSpeed, accel * dt);
            float vy = velocity.y;

            if (jumpPressed && grounded)
                vy = s.JumpVelocity;

            vy = Mathf.Max(vy, -s.MaxFallSpeed);
            return new Vector2(vx, vy);
        }
    }
}
