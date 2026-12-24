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
        private const float LandDuration = 0.1f, HoverSpeed = 1.5f;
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
        private PlayerAnimationSet.Clip _action;
        private Sprite[] _actionFrames;
        private bool _crossNext;
        private float _stateTime, _landUntil, _groundedAt;
        private bool _wasGrounded = true;

        public PlayerAnim Current => _state;
        internal SpriteRenderer Visual => _visual;
        internal int AirPoseIndex => AirFrame(8);
        internal float PoseTime => _stateTime;
        internal float ActionProgress => _action == null ? 0f : Mathf.Clamp01(_stateTime * _action.Fps / _action.Frames.Length);
        public float DisplayScale => _set != null ? _set.DisplayScale : 1f;
        public bool IntegratedFlightTrail => _set != null && _set.IntegratedFlightTrail;
        /// <summary>Đang diễn động tác chiêu hoặc trúng đòn.</summary>
        public bool Acting => _motor != null && _motor.ActionState.HasValue;

        /// <summary>Có bộ khung hình thì tư thế tạm một hình của chiêu không dùng nữa.</summary>
        public bool Ready => _set != null && _set.Get(PlayerAnim.Idle) != null;

        /// <summary>Tool Editor gán tham chiếu.</summary>
        public void Setup(SpriteRenderer visual, PlayerAnimationSet set)
        {
            _visual = visual;
            _set = set == null ? null : set.Equipped;
        }

        private void Awake()
        {
            if (_set != null) _set = _set.Equipped;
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
            _motor.ActionState = null;
            _crossNext = false;
            foreach (ActiveSkill s in _skills) s.Used -= OnUsed;
            if (_melee != null) _melee.Struck -= OnStruck;
            if (_me != null) _me.Damaged -= OnDamaged;
        }

        private void OnUsed(ActiveSkill skill)
        {
            if (skill != _melee) Act(PlayerAnim.Cast, skill); // ô 1 chờ OnStruck mới biết đấm, đá hay đòn kết
        }

        private void OnStruck(StrikeResult r)
        {
#if UNITY_EDITOR
            // Tự đánh khi tắt hồi chiêu có thể gửi một đòn mỗi khung hình.
            if (_melee.PreviewNoCooldown && Acting && _set.AlternateHands &&
                _state is PlayerAnim.Punch or PlayerAnim.Kick or PlayerAnim.Finisher && ActionProgress < .8f)
                return;
#endif
            Act(r.Step >= 3 ? PlayerAnim.Finisher : r.Kick ? PlayerAnim.Kick : PlayerAnim.Punch, _melee);
        }

        private void OnDamaged(long dealt, bool critical)
        {
            if (!Acting) Act(PlayerAnim.Hurt); // đang ra đòn thì không bị ngắt hình
        }

        private void Act(PlayerAnim anim, ActiveSkill skill = null)
        {
            if (!Ready || !_visual) return;
            // Chốt dáng lúc ra đòn để đổi hệ giữa chiêu không đổi hình hoặc thời lượng.
            var element = skill != null ? skill.CurrentElement : null;
            var clip = element != null ? _set.Skill(element.Type, anim, skill.Definition.Slot) : null;
            clip ??= _set.Get(anim);
            if (clip?.Frames == null || clip.Frames.Length == 0 || clip.Fps <= 0f) return;
            _action = clip;
            _actionFrames = clip.Frames;
            // Đổi tay cả khi đánh lẻ. Thời lượng khóa di chuyển vẫn theo clip của bước combo thật.
            if (_set.AlternateHands && anim is PlayerAnim.Punch or PlayerAnim.Finisher)
            {
                var hand = _crossNext ? PlayerAnim.Finisher : PlayerAnim.Punch;
                var visual = element ? _set.Skill(element.Type, hand, 1) : null;
                visual ??= _set.Get(hand);
                if (visual?.Frames?.Length > 0) _actionFrames = visual.Frames;
                _crossNext = !_crossNext;
            }
            _motor.ActionState = anim == PlayerAnim.Hurt ? PlayerState.Hurt : PlayerState.Attack;
            _state = anim;
            _stateTime = 0f;
            Apply();
        }

        private void LateUpdate()
        {
            if (!Ready || !_visual)
            {
                _motor.ActionState = null;
                return;
            }
            bool frozen = _status != null && !_status.CanAct;
            if (!frozen) _stateTime += Time.deltaTime;

            if (_motor.IsGrounded && !_wasGrounded) _landUntil = Time.time + LandDuration;
            _wasGrounded = _motor.IsGrounded;
            if (_motor.IsGrounded) _groundedAt = Time.time;

            // Lướt ưu tiên vận tốc của ô 3 nhưng vẫn phát đủ dáng riêng của hệ.
            if (Acting && _stateTime * _action.Fps >= _action.Frames.Length)
                _motor.ActionState = null;
            if (!Acting)
            {
                PlayerAnim next = Locomotion();
                if (next != _state)
                {
                    _state = next;
                    _stateTime = 0f;
                }
                // Guồng chân theo tốc độ thật để chân không trượt lúc lấy đà, bị chậm hay được tăng tốc.
                if (_state == PlayerAnim.Run && !frozen && _stateTime > 0f)
                    _stateTime += Time.deltaTime * (Mathf.Clamp(Mathf.Abs(_body.linearVelocity.x) / RunSpeed, 0.5f, 1.4f) - 1f);
            }
            Apply();
        }

        private PlayerAnim Locomotion()
        {
            switch (_motor.State)
            {
                case PlayerState.Dash: return _set.Get(PlayerAnim.Fly) != null ? PlayerAnim.Fly : PlayerAnim.Air;
                case PlayerState.Fly: return Flight(_motor.Velocity);
                case PlayerState.Jump: return PlayerAnim.Air;
                case PlayerState.Fall:
                    // Qua khe nhỏ giữa hai nền thì giữ nhịp chân.
                    return _state == PlayerAnim.Run && Time.time - _groundedAt < AirGrace ? PlayerAnim.Run : PlayerAnim.Air;
                case PlayerState.Run: return PlayerAnim.Run;
                default: return Time.time < _landUntil ? PlayerAnim.Air : PlayerAnim.Idle;
            }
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
            PlayerAnimationSet.Clip clip = Acting ? _action : _set.Get(_state) ?? _set.Get(PlayerAnim.Idle);
            if (clip == null || clip.Frames == null || clip.Frames.Length == 0 || _visual == null) return;
            var frames = Acting ? _actionFrames : clip.Frames;
            int n = frames.Length, i;
            if (_state == PlayerAnim.Air) i = Mathf.Min(n - 1, AirFrame(n));
            else if (Acting) i = Mathf.Min(n - 1, (int)(ActionProgress * n));
            else i = (int)(_stateTime * clip.Fps) % n;
            if (frames[i] != null && _visual.sprite != frames[i]) _visual.sprite = frames[i];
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
