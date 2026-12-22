using MaPhap.Combat;
using UnityEngine;

namespace MaPhap.Enemies
{
    public enum EnemyAnim { Idle, Move, Attack, Hurt, Die }

    /// <summary>Đổi khung hình quái theo trạng thái. Chỉ là hiển thị, thời điểm trúng đòn vẫn do EnemyController quyết định.</summary>
    [RequireComponent(typeof(EnemyController))]
    public class EnemyAnimator : MonoBehaviour
    {
        private const float HurtTime = 0.24f, FollowThrough = 0.35f, DieFps = 9f, LieTime = 0.45f, BlinkTime = 0.35f;

        [SerializeField] private SpriteRenderer _visual;

        private EnemyController _enemy;
        private Damageable _me;
        private StatusEffects _status;
        private Rigidbody2D _body;
        private float _time, _hurtUntil;
        private bool _hitLanded;

        public EnemyAnim Current { get; private set; }

        /// <summary>Tool Editor gán.</summary>
        public void Setup(SpriteRenderer visual) => _visual = visual;

        private void Awake()
        {
            _enemy = GetComponent<EnemyController>();
            _me = GetComponent<Damageable>();
            _status = GetComponent<StatusEffects>();
            _body = GetComponent<Rigidbody2D>();
            _time = Random.value; // cả bầy không thở cùng nhịp
        }

        private void OnEnable() => _me.Damaged += OnDamaged;
        private void OnDisable() => _me.Damaged -= OnDamaged;

        private void OnDamaged(long dealt, bool critical) => _hurtUntil = Time.time + HurtTime;

        private void LateUpdate()
        {
            EnemyDefinition d = _enemy.Definition;
            if (_visual == null || d == null || d.IdleFrames.Length == 0 || _enemy.NotYetBack) return;

            EnemyAnim next = Pick(d);
            if (next != Current)
            {
                Current = next;
                _time = 0f;
            }
            if (next == EnemyAnim.Die || _status == null || _status.CanAct) _time += Time.deltaTime;
            if (_enemy.IsFlying && next == EnemyAnim.Move)
            {
                Show(d.MoveFrames, (int)(_time * 20f) % d.MoveFrames.Length);
                return;
            }

            switch (Current)
            {
                case EnemyAnim.Die:
                    Show(d.DieFrames, (int)(_time * DieFps));
                    float lying = _time - d.DieFrames.Length / DieFps - LieTime;
                    _visual.enabled = lying < 0f || lying < BlinkTime && (int)(lying * 16f) % 2 == 1;
                    break;
                case EnemyAnim.Attack:
                    Show(d.AttackFrames, AttackFrame(d));
                    break;
                case EnemyAnim.Hurt:
                    Show(d.HurtFrames, (int)((1f - (_hurtUntil - Time.time) / HurtTime) * d.HurtFrames.Length));
                    break;
                case EnemyAnim.Move:
                    // Bước chân theo tốc độ thật: đi tuần chậm, đuổi thì nhanh.
                    _time += Time.deltaTime * (Mathf.Clamp(Mathf.Abs(_body.linearVelocity.x) / 3f, 0.45f, 1.3f) - 1f);
                    Show(d.MoveFrames, (int)(_time * 12f) % d.MoveFrames.Length);
                    break;
                default:
                    Show(d.IdleFrames, (int)(_time * 5f) % d.IdleFrames.Length);
                    break;
            }
        }

        private EnemyAnim Pick(EnemyDefinition d)
        {
            if (_enemy.State == EnemyState.Dead && d.DieFrames.Length > 0) return EnemyAnim.Die;
            if (d.AttackFrames.Length > 0)
            {
                float t = Time.time - _enemy.AttackStartedAt;
                if (_enemy.WindingUp) _hitLanded = true;
                else if (t < d.Windup) _hitLanded = false; // bị ngắt đòn
                if (_enemy.WindingUp || _hitLanded && t < d.Windup + FollowThrough) return EnemyAnim.Attack;
            }
            if (Time.time < _hurtUntil && d.HurtFrames.Length > 0) return EnemyAnim.Hurt;
            if (_enemy.IsFlying) return EnemyAnim.Move;
            return d.MoveFrames.Length > 0 && Mathf.Abs(_body.linearVelocity.x) > 0.1f ? EnemyAnim.Move : EnemyAnim.Idle;
        }

        /// <summary>Hai khung đầu là lấy đà, khung thứ ba đúng lúc trúng đòn.</summary>
        private int AttackFrame(EnemyDefinition d)
        {
            float t = Time.time - _enemy.AttackStartedAt;
            int windup = Mathf.Min(2, d.AttackFrames.Length - 1), rest = d.AttackFrames.Length - windup;
            return t < d.Windup ? (int)(t / d.Windup * windup) : windup + (int)((t - d.Windup) / FollowThrough * rest);
        }

        private void Show(Sprite[] frames, int i) => _visual.sprite = frames[Mathf.Clamp(i, 0, frames.Length - 1)];
    }
}
