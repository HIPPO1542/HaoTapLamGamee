using MaPhap.Combat;
using MaPhap.Input;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>Di chuyển nhân vật: đi, nhảy, bay. Logic tính vận tốc nằm ở PlayerMovementLogic.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class PlayerMotor2D : MonoBehaviour
    {
        [SerializeField] private PlayerMovementConfig _config;
        [SerializeField] private PlayerInputReader _inputReader;
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private float _groundCheckDistance = 0.05f;

        private Rigidbody2D _body;
        private StatusEffects _status;
        private CombatBuffs _buffs;
        private CharacterStatsComponent _stats;
        internal static CharacterStatsComponent Local { get; set; }
        private static int _activePlayers;
        internal static bool Crowded => _activePlayers >= 5;
        internal bool IsRemote => Local && _stats != Local;
        private bool _far;
        private bool FarFromLocal
        {
            get
            {
                if (!IsRemote) return false;
                var camera = Camera.main;
                if (!camera) return false;
                float half = camera.orthographicSize * camera.aspect;
                float distance = Mathf.Abs(Local.transform.position.x - transform.position.x);
                return _far = distance > half * (_far ? 0.5f : 0.6f);
            }
        }
        internal bool ReduceParticles => IsRemote && Core.CombatDetail.Level < 2 && (Crowded || FarFromLocal);
        internal bool LightFx => ReduceParticles && (Core.CombatDetail.Low || FarFromLocal);

        private void OnEnable() => _activePlayers++;
        private void OnDisable() => _activePlayers--;

        private IPlayerInput _input;
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[4];
        private ContactFilter2D _groundFilter;
        private bool _jumpQueued;
        private Collider2D _collider;
        private float _hoverIdle;
        private float _flyPaidFor;
        private int _dashSteps;
        private bool _dashEnding;
        private Vector2 _dashVelocity;
        private const float StepDown = 0.3f;
        private Vector2 _groundNormal = Vector2.up;
        private float _groundGap;
        private bool _followGround;

        internal PlayerState? ActionState { get; set; }
        public PlayerState State => IsDashing ? PlayerState.Dash :
            ActionState ?? PlayerMovementLogic.Locomotion(Velocity, IsGrounded, IsFlying);
        internal float DashRange(float pixels) => Settings.DashDistance > 0f ? Settings.DashDistance : pixels / 32f;
        public bool IsGrounded { get; private set; }
        public bool IsFlying { get; private set; }
        public bool FacingRight { get; private set; } = true;
        public IPlayerInput Input => _input;
        /// <summary>Vừa cất cánh (cho hình hiệu ứng).</summary>
        public event System.Action TookOff;
        /// <summary>Hướng tự đi (tự đánh). Người chơi bấm phím di chuyển thì phím được ưu tiên.</summary>
        public Vector2 AutoMove { get; set; }
        internal float TerrainSpeed { get; set; } = 1f;
        internal int JumpSequence { get; private set; }

        private Vector2 MoveInput => _input != null && _input.Move.sqrMagnitude > 0.0001f ? _input.Move : AutoMove;

        public Vector2 Velocity => _body.linearVelocity;

        /// <summary>Tự đánh gặp vách thì nhảy lên.</summary>
        public void QueueJump() => _jumpQueued = true;

        /// <summary>Quay mặt.</summary>
        public void Face(bool right)
        {
            FacingRight = right;
            if (_visual != null) _visual.flipX = !right;
        }

        private bool IsDead => _stats != null && _stats.Stats.IsDead;
        private MovementSettings Settings => _config != null ? _config.Settings : MovementSettings.Default;

        /// <summary>Thay nguồn input (dùng cho test, AI hoặc mạng).</summary>
        public void SetInput(IPlayerInput input) => _input = input;

        public void SetFlying(bool flying)
        {
            IsFlying = flying;
            _hoverIdle = 0f;
            if (_body != null)
                _body.gravityScale = flying ? 0f : Settings.GravityScale;
        }

        /// <summary>Ra chiêu khi đang bay thì tiếp tục lơ lửng, không bị rơi giữa lúc đánh.</summary>
        public void KeepHovering() => _hoverIdle = 0f;

        public bool IsDashing => _dashSteps > 0;

        /// <summary>Lướt thẳng một quãng (ô 3), bỏ qua trọng lực và phím di chuyển. Đụng tường thì bị chặn lại.</summary>
        public void StartDash(Vector2 delta, float duration)
        {
            _dashSteps = Mathf.Max(1, Mathf.RoundToInt(duration / Time.fixedDeltaTime));
            _dashVelocity = delta / (_dashSteps * Time.fixedDeltaTime);
        }

        private void Awake()
        {
            _collider = GetComponent<Collider2D>();
            _body = GetComponent<Rigidbody2D>();
            _body.freezeRotation = true;
            _status = GetComponent<StatusEffects>();
            _buffs = GetComponent<CombatBuffs>();
            _stats = GetComponent<CharacterStatsComponent>();
            if (_input == null) _input = _inputReader;

            // Chỉ coi là đất khi mặt tiếp xúc hướng lên (không tính tường).
            _groundFilter = new ContactFilter2D { useTriggers = false };
            _groundFilter.SetNormalAngle(45f, 135f);
            SetFlying(false);
        }

        private void Update()
        {
            if (_input == null) return;
            if (_input.ConsumeJump()) { _jumpQueued = true; JumpSequence++; }
            if (IsDead || IsDashing || State == PlayerState.Attack) return;

            float x = MoveInput.x;
            if (x > 0.01f) FacingRight = true;
            else if (x < -0.01f) FacingRight = false;
            if (_visual != null) _visual.flipX = !FacingRight;
        }

        private void FixedUpdate()
        {
            if (_dashSteps > 0)
            {
                if (!IsDead && (_status == null || _status.CanMove))
                {
                    _dashSteps--;
                    _dashEnding = true;
                    _jumpQueued = false;
                    KeepHovering();
                    _followGround = false;
                    _body.gravityScale = 0f;
                    _body.linearVelocity = _dashVelocity;
                    return;
                }
                _dashSteps = 0; // bị khống chế hay gục thì đứt lướt
            }
            if (_dashEnding)
            {
                _dashEnding = false;
                _body.linearVelocity = Vector2.zero;
                _body.gravityScale = IsFlying ? 0f : Settings.GravityScale;
            }
            IsGrounded = CheckGrounded();

            Vector2 move = MoveInput;
            // Giữ tốc độ ngang khi vừa chạy vừa giữ phím nhảy. Lệnh tự đi giữ nguyên hướng.
            if (!IsFlying && (IsGrounded || !_jumpQueued) && _input is PlayerInputReader reader &&
                reader.KeyboardMove && Mathf.Abs(move.x)>0.5f && Mathf.Abs(move.y)>0.5f)
                move = new Vector2(Mathf.Sign(move.x),0);
            bool canFly = true;
            if (_status != null)
            {
                // Đóng băng/choáng: đứng yên, không nhảy. Bị chậm: đi chậm. Choáng xong: mất bay một lúc.
                if (!_status.CanMove) _jumpQueued = false;
                move *= _status.MoveSpeedMultiplier * _status.MoveDirection;
                canFly = _status.CanFly;
            }
            if (IsDead) // gục: rơi xuống, không điều khiển được
            {
                move = Vector2.zero;
                _jumpQueued = false;
                canFly = false;
            }
            bool attacking = ActionState == PlayerState.Attack && !IsDead;
            if (attacking)
            {
                move = Vector2.zero;
                _jumpQueued = false;
            }
            bool holding = IsFlying && (attacking || _input?.HoldAltitude == true);
            _hoverIdle = holding || move.sqrMagnitude > 0.01f ? 0f : _hoverIdle + Time.fixedDeltaTime;
            bool nextFlying = canFly && PlayerMovementLogic.NextFlying(IsFlying, IsGrounded, move, _jumpQueued, _hoverIdle, Settings);
            if (nextFlying && !PayFlight()) // hết KI thì rơi, không cất cánh được
            {
                nextFlying = false;
                CombatText.Show(transform.position + new Vector3(0f, 0.9f, 0f), "Hết KI, không bay được", CombatText.Notice);
            }
            bool takeoff = nextFlying && !IsFlying;
            if (nextFlying != IsFlying) SetFlying(nextFlying);
            MovementSettings settings = Settings;
            settings.WalkSpeed *= TerrainSpeed;
            if (_buffs != null)
            {
                settings.WalkSpeed *= _buffs.MoveSpeedMultiplier;
                settings.FlySpeed *= _buffs.MoveSpeedMultiplier;
            }
            _body.linearVelocity = PlayerMovementLogic.Step(_body.linearVelocity, move, IsGrounded, IsFlying,
                _jumpQueued, settings, Time.fixedDeltaTime);
            if (attacking)
                _body.linearVelocity = IsFlying ? Vector2.zero : new Vector2(0f, _body.linearVelocity.y);
            if (_jumpQueued && IsGrounded && !IsFlying) IsGrounded = false;
            FollowSlope(IsGrounded && !IsFlying, settings);
            if (takeoff)
            {
                Vector2 v = _body.linearVelocity;
                // Bấm lần hai khi đang chạy ngang thì giữ độ cao vừa chọn.
                bool levelFlight = Mathf.Abs(move.x)>0.01f && Mathf.Abs(move.y)<0.01f;
                _body.linearVelocity = new Vector2(v.x, levelFlight ? 0f : Mathf.Max(v.y,settings.TakeoffVelocity));
                TookOff?.Invoke();
            }
            _jumpQueued = false;
        }

        /// <summary>Đi trên dốc: bước theo mặt dốc, đứng yên không trượt, xuống dốc không bị nảy.</summary>
        private void FollowSlope(bool walking, in MovementSettings settings)
        {
            _followGround = walking;
            bool sloped = walking && (_groundNormal.y < 0.999f || _groundGap > _groundCheckDistance);
            _body.gravityScale = IsFlying || sloped ? 0f : PlayerMovementLogic.GravityScale(
                _body.linearVelocity.y, IsGrounded, settings, Physics2D.gravity.y, Time.fixedDeltaTime);
            if (!sloped) return;
            float vx = _body.linearVelocity.x;
            float down = Mathf.Min(Mathf.Max(0f, _groundGap - 0.02f) / Time.fixedDeltaTime, 6f);
            _body.linearVelocity = new Vector2(vx, -_groundNormal.x / _groundNormal.y * vx - down);
        }

        /// <summary>Trả trước KI cho từng giây bay. False nếu không đủ KI.</summary>
        private bool PayFlight()
        {
            if (IsFlying)
            {
                _flyPaidFor -= Time.fixedDeltaTime;
                if (_flyPaidFor > 0f) return true;
            }
            if (_stats != null && !_stats.Stats.TrySpendKi(PlayerMovementLogic.FlyKiPerSecond(_stats.Stats.MaxKi, Settings))) return false;
            _flyPaidFor = 1f;
            return true;
        }

        private bool CheckGrounded()
        {
            if (!_followGround && _body.linearVelocity.y > 0.1f) return false; // đang đi lên: chưa đứng trên gì cả
            int count = _body.Cast(Vector2.down, _groundFilter, _hits, _followGround ? StepDown : _groundCheckDistance);
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                Collider2D ground = _hits[i].collider;
                // Bục một chiều: chỉ tính khi chân đã ở trên mặt bục, không tính lúc đang bay xuyên qua.
                if (ground.usedByEffector && _collider != null && _collider.bounds.min.y < ground.bounds.max.y - 0.1f) continue;
                if (found && _hits[i].distance >= _groundGap) continue;
                found = true;
                _groundGap = _hits[i].distance;
                _groundNormal = _hits[i].normal;
            }
            return found;
        }
    }
}
