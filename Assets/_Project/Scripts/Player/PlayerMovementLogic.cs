using UnityEngine;

namespace MaPhap.Player
{
    public enum PlayerState { Idle, Run, Jump, Fall, Fly, Dash, Attack, Hurt }

    /// <summary>Tính vận tốc mới, không phụ thuộc MonoBehaviour (dễ test, sau này dùng được ở server).</summary>
    public static class PlayerMovementLogic
    {
        public static PlayerState Locomotion(Vector2 velocity, bool grounded, bool flying)
        {
            if (flying) return PlayerState.Fly;
            if (!grounded) return velocity.y > 0f ? PlayerState.Jump : PlayerState.Fall;
            return Mathf.Abs(velocity.x) > 0.2f ? PlayerState.Run : PlayerState.Idle;
        }

        // Tính cả gia tốc Rigidbody2D sẽ cộng ở cuối bước, tránh vượt tốc độ rơi tối đa.
        public static float GravityScale(float vy, bool grounded, in MovementSettings s, float gravityY, float dt)
        {
            if (grounded || vy >= 0f) return s.GravityScale;
            float gravity = s.GravityScale * Mathf.Max(1f, s.FallGravityMultiplier);
            float step = -gravityY * dt;
            return step > 0f ? Mathf.Clamp((s.MaxFallSpeed + vy) / step, 0f, gravity) : gravity;
        }

        public const float FlyInputThreshold = 0.5f;

        /// <summary>
        /// Nhảy 2 lần là bay: đang trên không mà bấm nhảy thì cất cánh.
        /// Đang bay mà chạm đất (không bấm lên) thì đáp; lơ lửng quá lâu thì rơi.
        /// </summary>
        /// <param name="idleTime">Số giây đã lơ lửng (không di chuyển, không ra chiêu).</param>
        public static bool NextFlying(bool flying, bool grounded, Vector2 move, bool jumpPressed, float idleTime, in MovementSettings s)
        {
            if (!flying) return jumpPressed && !grounded;
            if (grounded && move.y <= FlyInputThreshold) return false;
            return idleTime < s.HoverTime;
        }

        /// <summary>KI tốn cho một giây bay: theo % KI tối đa để mốc sức mạnh nào cũng bay được lâu như nhau.</summary>
        public static long FlyKiPerSecond(long maxKi, in MovementSettings s) =>
            s.KiDrainPerSecond > 0 ? s.KiDrainPerSecond :
            s.FlyKiPercentPerSecond <= 0f ? 0 : System.Math.Max(1, (long)System.Math.Round(maxKi * (double)s.FlyKiPercentPerSecond / 100.0));

        /// <param name="velocity">Vận tốc hiện tại (trọng lực đã do Rigidbody2D cộng vào).</param>
        /// <param name="move">Input -1..1 mỗi trục.</param>
        public static Vector2 Step(Vector2 velocity, Vector2 move, bool grounded, bool flying, bool jumpPressed,
            in MovementSettings s, float dt)
        {
            move = Vector2.ClampMagnitude(move, 1f);

            if (flying)
            {
                Vector2 target = move * s.FlySpeed;
                float rate = move.sqrMagnitude > 0.0001f ? s.FlyAcceleration : s.FlyBrake;
                if (Vector2.Dot(velocity,target)<0f) rate *= Mathf.Max(1f,s.TurnBoost);
                return Vector2.MoveTowards(velocity, target, rate * dt);
            }

            float want = move.x * s.WalkSpeed;
            float accel = !grounded ? s.AirAcceleration
                : Mathf.Abs(want) < 0.01f && s.GroundBrake > 0f ? s.GroundBrake : s.GroundAcceleration;
            if (want * velocity.x < 0f) accel *= Mathf.Max(1f, s.TurnBoost); // quay đầu dứt khoát, không trôi ngược
            float vx = Mathf.MoveTowards(velocity.x, want, accel * dt);
            float vy = velocity.y;

            if (jumpPressed && grounded)
                vy = s.JumpVelocity;

            vy = Mathf.Max(vy, -s.MaxFallSpeed);
            return new Vector2(vx, vy);
        }
    }
}
