using MaPhap.Combat;
using MaPhap.Skills;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>
    /// Tự đánh: chạy tới con đã chọn rồi đánh liên tục bằng Chiêu 1 tới khi nó gục.
    /// Bấm phím di chuyển, đổi mục tiêu, hết KI, bị gục hoặc kẹt đường thì dừng.
    /// </summary>
    [RequireComponent(typeof(PlayerMotor2D), typeof(PlayerFocus), typeof(MeleeStrikeSkill))]
    public class PlayerAutoAttack : MonoBehaviour
    {
        [Tooltip("Chạy bấy nhiêu giây mà không đánh được thì thôi")]
        [SerializeField] private float _giveUpAfter = 5f;
        [Tooltip("Vào sâu trong tầm đánh thêm bao nhiêu rồi mới dừng (unit)")]
        [SerializeField] private float _reachMargin = 0.2f;

        private PlayerMotor2D _motor;
        private PlayerFocus _focus;
        private MeleeStrikeSkill _strike;
        private CharacterStatsComponent _stats;
        private float _lastProgress;
        private float _walkDir = 1f;
        private bool _dropping;

        public FocusTarget Target { get; private set; }
        public bool Active => Target != null;

        private void Awake()
        {
            _motor = GetComponent<PlayerMotor2D>();
            _focus = GetComponent<PlayerFocus>();
            _strike = GetComponent<MeleeStrikeSkill>();
            _stats = GetComponent<CharacterStatsComponent>();
        }

        private void OnDisable() => Stop();

        public void Begin(FocusTarget target)
        {
            if (target == null || !target.Alive || _stats.Stats.IsDead) return;
            Target = target;
            _dropping = false;
            _lastProgress = Time.time;
        }

        public void Stop()
        {
            Target = null;
            if (_motor != null) _motor.AutoMove = Vector2.zero;
        }

        private void Update()
        {
            if (!Active) return;
            bool steering = _motor.Input != null && _motor.Input.Move.sqrMagnitude > 0.01f;
            if (steering || !Target.Alive || _focus.Current != Target || _stats.Stats.IsDead || Time.time - _lastProgress > _giveUpAfter)
            {
                Stop();
                return;
            }
            if (_motor.IsDashing) return;

            Vector2 to = Target.transform.position - transform.position;
            bool right = Mathf.Abs(to.x) > 0.15f ? to.x > 0f : _motor.FacingRight;
            if (_strike.Reaches(Target.Bounds, right, _reachMargin))
            {
                _motor.AutoMove = Vector2.zero;
                _motor.Face(right);
                if (_strike.CooldownRemaining > 0f) return;
                bool outOfKi = _stats.Stats.Ki < _strike.CurrentKiCost;
                if (_strike.TryStrike()) _lastProgress = Time.time;
                else if (outOfKi) Stop(); // TryStrike đã báo "Không đủ KI"
                return;
            }
            // Đứng trên bục mà mục tiêu ở dưới: giữ một hướng cho tới khi rơi khỏi bục, không quay đi quay lại.
            bool dropping = to.y < -0.9f && _motor.IsGrounded;
            if (!dropping || !_dropping) _walkDir = right ? 1f : -1f;
            _dropping = dropping;
            _motor.AutoMove = _motor.IsFlying ? Vector2.ClampMagnitude(to * 2f, 1f) : new Vector2(_walkDir, 0f);
        }
    }
}
