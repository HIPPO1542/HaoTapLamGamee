using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>Mỗi lệnh di chuyển giữ riêng trạng thái cất cánh và vượt vách.</summary>
    internal sealed class AutoFlight
    {
        internal enum WallStep { Clear, Climbing, Crossed, Failed }

        private readonly PlayerMotor2D _motor;
        private bool _requestedFlight, _climbing;
        private float _takeoffStep, _blocked, _wallX;

        internal AutoFlight(PlayerMotor2D motor) => _motor = motor;

        internal void Reset()
        {
            _requestedFlight = _climbing = false;
            _blocked = 0;
        }

        internal WallStep ClearWall(float dx, float delay = 0.12f)
        {
            bool stuck = _motor.State != PlayerState.Attack && Mathf.Abs(dx) > 0.25f && Mathf.Abs(_motor.AutoMove.x) > 0.2f &&
                Mathf.Abs(_motor.Velocity.x) < 0.3f;
            _blocked = stuck ? _blocked + Time.deltaTime : 0f;
            if (!_climbing)
            {
                if (_blocked <= delay) return WallStep.Clear;
                _climbing = true;
                _wallX = _motor.transform.position.x;
            }

            // Qua hẳn mép vách rồi mới trả hướng di chuyển cho lệnh đang chạy.
            if (Mathf.Abs(_motor.transform.position.x - _wallX) >= 0.9f || Mathf.Abs(dx) <= 0.1f)
            {
                Reset();
                return WallStep.Crossed;
            }
            return Fly(new Vector2(Mathf.Sign(dx) * 0.65f, 1f)) ? WallStep.Climbing : WallStep.Failed;
        }

        internal bool Fly(Vector2 direction)
        {
            // Dùng hai nhịp nhảy của motor. Không thử lại nếu motor từ chối bay vì KI hoặc khống chế.
            if (!_motor.IsFlying)
            {
                if (_requestedFlight) return Time.fixedTime == _takeoffStep;
                _takeoffStep = Time.fixedTime;
                _motor.QueueJump();
                _requestedFlight = !_motor.IsGrounded;
            }
            else _requestedFlight = true;
            _motor.AutoMove = Vector2.ClampMagnitude(direction, 1f);
            return true;
        }

        internal void Land()
        {
            if (_motor.IsFlying) _motor.SetFlying(false);
            _requestedFlight = false;
        }
    }
}
