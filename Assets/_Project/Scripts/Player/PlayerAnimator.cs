using MaPhap.Combat;
using MaPhap.Skills;
using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>
    /// Đổi khung hình nhân vật theo trạng thái (đứng, chạy, nhảy, bay) và theo chiêu vừa ra.
    /// Chỉ là hiển thị: không đụng tới thời điểm gây sát thương hay hồi chiêu.
    /// </summary>
    [RequireComponent(typeof(PlayerMotor2D))]
    public class PlayerAnimator : MonoBehaviour
    {
        private const float RunThreshold = 0.2f, LandDuration = 0.1f, HoverSpeed = 1.5f;
        private const float AirGrace = 0.07f, RunSpeed = 5f; // hụt chân một chút khi qua mép đất thì vẫn chạy; tốc độ ứng với nhịp chạy gốc

        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private PlayerAnimationSet _set;

        private PlayerMotor2D _motor;
        private Rigidbody2D _body;
        private StatusEffects _status;
        private Damageable _me;
        private ActiveSkill[] _skills;
        private MeleeStrikeSkill _melee;
        private PlayerAnim _state;
        private float _stateTime, _landUntil, _groundedAt;
        private bool _acting, _wasGrounded = true;
        private bool _runRight;
        private float _braceUntil;

        public PlayerAnim Current => _state;
        /// <summary>Đang diễn động tác chiêu hoặc trúng đòn.</summary>
        public bool Acting => _acting;

        /// <summary>Có bộ khung hình thì tư thế tạm một hình của chiêu không dùng nữa.</summary>
        public bool Ready => _set != null && _set.Get(PlayerAnim.Idle) != null;

        /// <summary>Tool Editor gán tham chiếu.</summary>
        public void Setup(SpriteRenderer visual, PlayerAnimationSet set)
        {
            _visual = visual;
            _set = set;
        }

        private void Awake()
        {
            _motor = GetComponent<PlayerMotor2D>();
            _body = GetComponent<Rigidbody2D>();
            _status = GetComponent<StatusEffects>();
            _me = GetComponent<Damageable>();
            _skills = GetComponents<ActiveSkill>();
            _melee = GetComponent<MeleeStrikeSkill>();
        }

        private void OnEnable()
        {
            foreach (ActiveSkill s in _skills) s.Used += OnUsed;
            if (_melee != null) _melee.Struck += OnStruck;
            if (_me != null) _me.Damaged += OnDamaged;
        }

        private void OnDisable()
        {
            foreach (ActiveSkill s in _skills) s.Used -= OnUsed;
            if (_melee != null) _melee.Struck -= OnStruck;
            if (_me != null) _me.Damaged -= OnDamaged;
        }

        private void OnUsed(ActiveSkill skill)
        {
            if (skill != _melee) Act(PlayerAnim.Cast); // ô 1 chờ OnStruck mới biết đấm, đá hay đòn kết
        }

        private void OnStruck(StrikeResult r) =>
            Act(r.Step >= 3 ? PlayerAnim.Finisher : r.Kick ? PlayerAnim.Kick : PlayerAnim.Punch);

        private void OnDamaged(long dealt, bool critical)
        {
            if (!_acting) Act(PlayerAnim.Hurt); // đang ra đòn thì không bị ngắt hình
        }

        private void Act(PlayerAnim anim)
        {
            if (_set == null || _set.Get(anim) == null) return;
            _acting = true;
            _state = anim;
            _stateTime = 0f;
            Apply();
        }

        private void LateUpdate()
        {
            if (!Ready || _visual == null) return;
            bool frozen = _status != null && !_status.CanAct;
            if (!frozen) _stateTime += Time.deltaTime;

            if (_motor.IsGrounded && !_wasGrounded) _landUntil = Time.time + LandDuration;
            _wasGrounded = _motor.IsGrounded;
            if (_motor.IsGrounded) _groundedAt = Time.time;

            if (_acting)
            {
                PlayerAnimationSet.Clip clip = _set.Get(_state);
                if (clip == null || _stateTime * clip.Fps >= clip.Frames.Length) _acting = false;
            }
            if (!_acting)
            {
                PlayerAnim next = Locomotion();
                if (next != _state)
                {
                    _braceUntil = _state==PlayerAnim.Run && next==PlayerAnim.Idle ? Time.time+0.055f : 0;
                    _runRight = _motor.FacingRight;
                    _state = next;
                    _stateTime = 0f;
                }
                if(_state==PlayerAnim.Run && _motor.FacingRight!=_runRight)
                {
                    _runRight=_motor.FacingRight;
                    _stateTime=0;
                    _braceUntil=Time.time+0.045f;
                }
                // Guồng chân theo tốc độ thật để chân không trượt lúc lấy đà, bị chậm hay được tăng tốc.
                if (_state == PlayerAnim.Run && !frozen && _stateTime > 0f)
                    _stateTime += Time.deltaTime * (Mathf.Clamp(Mathf.Abs(_body.linearVelocity.x) / RunSpeed, 0.5f, 1.4f) - 1f);
            }
            Apply();
        }

        private PlayerAnim Locomotion()
        {
            if (_motor.IsDashing && _set.Get(PlayerAnim.Fly) != null) return PlayerAnim.Fly;
            if (_motor.IsFlying) return Flight(_body.linearVelocity);
            bool slipped = _state == PlayerAnim.Run && _body.linearVelocity.y < 0.1f && Time.time - _groundedAt < AirGrace;
            if (!_motor.IsGrounded && !slipped) return PlayerAnim.Air;
            if (Mathf.Abs(_body.linearVelocity.x) > RunThreshold) return PlayerAnim.Run;
            return Time.time < _landUntil ? PlayerAnim.Air : PlayerAnim.Idle;
        }

        /// <summary>Dáng bay theo hướng: gần đứng yên thì lơ lửng, lên thẳng thì vươn người, còn lại thì lao đi.</summary>
        private PlayerAnim Flight(Vector2 v)
        {
            PlayerAnim pose = v.sqrMagnitude < HoverSpeed * HoverSpeed ? PlayerAnim.Hover
                : v.y > Mathf.Abs(v.x) * 1.3f ? PlayerAnim.Rise : PlayerAnim.Fly;
            return _set.Get(pose) != null ? pose : PlayerAnim.Fly;
        }

        private void Apply()
        {
            PlayerAnimationSet.Clip clip = _set.Get(_state) ?? _set.Get(PlayerAnim.Idle);
            if (clip == null || clip.Frames == null || clip.Frames.Length == 0 || _visual == null) return;
            int n = clip.Frames.Length, i;
            if (_state == PlayerAnim.Air) i = Mathf.Min(n - 1, AirFrame(n));
            else if (_acting) i = Mathf.Min(n - 1, (int)(_stateTime * clip.Fps));
            else i = (int)(_stateTime * clip.Fps) % n;
            if (!_acting && Time.time<_braceUntil && _set.Get(PlayerAnim.Air) is { Frames: { Length: 8 } } landing)
            {
                _visual.sprite=landing.Frames[7];
                return;
            }
            if (clip.Frames[i] != null && _visual.sprite != clip.Frames[i]) _visual.sprite = clip.Frames[i];
        }

        /// <summary>0 bật nhảy, 1 đang lên, 2 đang rơi, 3 chạm đất.</summary>
        private int AirFrame(int frames)
        {
            if (frames==8)
            {
                if (_motor.IsGrounded) return _landUntil-Time.time > LandDuration*0.5f ? 6 : 7;
                float speed=_body.linearVelocity.y;
                if (speed<=0) return speed < -4 ? 5 : 4;
                return _stateTime < 0.08f ? (int)(_stateTime*25) : speed>4 ? 2 : 3;
            }
            if (_motor.IsGrounded) return 3;
            float vy = _body.linearVelocity.y;
            return vy <= 0f ? 2 : _stateTime < 0.08f ? 0 : 1;
        }
    }
}
