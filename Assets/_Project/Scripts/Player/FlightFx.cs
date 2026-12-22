using MaPhap.Skills;
using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>
    /// Hình khi nhảy và bay: nhún người lúc chạm đất, nghiêng người theo hướng, nhấp nhô khi lơ lửng, luồng gió lúc cất cánh và đáp, cụm gió và vệt gió phía sau.
    /// Chỉ là hiển thị, không đụng vận tốc hay vị trí thật.
    /// </summary>
    [RequireComponent(typeof(PlayerMotor2D))]
    [DefaultExecutionOrder(200)] // sau PlayerAnimator và SkillFeedback
    public class FlightFx : MonoBehaviour
    {
        private const float BaseTilt = -12f, MaxTilt = 50f, TurnSpeed = 420f;
        private const float BobHeight = 0.07f, BobRate = 3.2f;
        private const float PuffSpeed = 3f, PuffEvery = 0.11f, StreakSpeed = 6f, HardLanding = 9f;
        private const float Feet = 0.72f;
        private const float StretchPerSpeed = 0.006f, MaxStretch = 0.07f, SquashPerSpeed = 0.011f, MaxSquash = 0.14f;
        private const float SpringRate = 26f, SpringDamping = 0.55f;

        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private Sprite[] _burst;
        [SerializeField] private Sprite[] _puff;
        [SerializeField] private Sprite[] _streak;

        private PlayerMotor2D _motor;
        private PlayerAnimator _animator;
        private Rigidbody2D _body;
        private SpriteRenderer _wind;
        private float _tilt, _bob, _nextPuff, _fallSpeed;
        private float _squash, _squashVelocity;
        private bool _wasGrounded = true;

        public float Tilt => _tilt;

        /// <summary>Tool Editor gán.</summary>
        public void Setup(SpriteRenderer visual, Sprite[] burst, Sprite[] puff, Sprite[] streak)
        {
            _visual = visual;
            _burst = burst;
            _puff = puff;
            _streak = streak;
        }

        private void Awake()
        {
            _motor = GetComponent<PlayerMotor2D>();
            _animator = GetComponent<PlayerAnimator>();
            _body = GetComponent<Rigidbody2D>();
            var go = new GameObject("FlyStreak");
            go.transform.SetParent(transform, false);
            _wind = go.AddComponent<SpriteRenderer>();
            _wind.sortingOrder = 9;
            _wind.enabled = false;
        }

        private void OnEnable() => _motor.TookOff += OnTookOff;

        private void OnDisable()
        {
            _motor.TookOff -= OnTookOff;
            _wind.enabled = false;
        }

        private void OnTookOff() =>
            StagedFx.Spawn("FlyBurst", _burst, FootPoint + new Vector2(0f, 0.55f), 1f, 9, 18f);

        private Vector2 FootPoint => (Vector2)transform.position + new Vector2(0f, -Feet);

        private void LateUpdate()
        {
            Vector2 v = _body.linearVelocity;
            bool flying = _motor.IsFlying;
            bool acting = _animator != null && _animator.Acting;

            // Bộ hình có luồng gió sẵn đã nằm ngang khi bay.
            bool integrated = _animator != null && _animator.IntegratedFlightTrail;
            float want = 0f;
            if (flying && !acting && _animator != null)
            {
                if (_animator.Current == PlayerAnim.Fly)
                    want = (integrated ? 0f : BaseTilt) + Mathf.Clamp(Mathf.Atan2(v.y, Mathf.Max(0.01f, Mathf.Abs(v.x))) * Mathf.Rad2Deg, -MaxTilt, MaxTilt) * 0.7f;
                else if (_animator.Current == PlayerAnim.Rise)
                    want = -Mathf.Abs(v.x) * 4f;
            }
            _tilt = Mathf.MoveTowards(_tilt, want, TurnSpeed * Time.deltaTime);
            if (_visual != null)
            {
                bool tilted = Mathf.Abs(_tilt) > 0.01f;
                if (tilted || _visual.transform.localRotation != Quaternion.identity && !acting)
                    _visual.transform.localRotation = Quaternion.Euler(0f, 0f, _motor.FacingRight ? _tilt : -_tilt);

                bool hover = flying && _animator != null && _animator.Current == PlayerAnim.Hover;
                _bob = Mathf.MoveTowards(_bob, hover ? 1f : 0f, 4f * Time.deltaTime);
                Vector3 p = _visual.transform.localPosition;
                Squash(v, flying);
                p.y = Mathf.Sin(Time.time * BobRate) * BobHeight * _bob + _squash * Feet; // co giãn mà chân vẫn chạm đất
                _visual.transform.localPosition = p;
                float scale = _animator != null ? _animator.DisplayScale : 1f;
                _visual.transform.localScale = new Vector3((1f - _squash * 0.7f) * scale, (1f + _squash) * scale, 1f);
            }

            float speed = v.magnitude;
            if (!integrated && flying && speed > PuffSpeed && Time.time >= _nextPuff)
            {
                _nextPuff = Time.time + PuffEvery;
                Vector2 back = v / speed;
                Vector2 at = (Vector2)transform.position - back * 0.75f + new Vector2(0f, Random.Range(-0.35f, 0.05f));
                StagedFx.Spawn("FlyPuff", _puff, at, 1f, 8, 13f, flip: v.x < 0f)?.Moving(-back * 0.8f);
            }
            UpdateStreak(!integrated && flying && !acting && speed > StreakSpeed, v);

            if (_motor.IsGrounded && !_wasGrounded && _fallSpeed > HardLanding)
                StagedFx.Spawn("LandDust", _burst, FootPoint + new Vector2(0f, 0.45f), 0.75f, 9, 22f);
            _wasGrounded = _motor.IsGrounded;
            _fallSpeed = _motor.IsGrounded ? 0f : Mathf.Max(0f, -v.y);
        }

        /// <summary>Đang lên xuống nhanh thì người vươn ra, chạm đất thì nhún xuống rồi bật lại.</summary>
        private void Squash(Vector2 v, bool flying)
        {
            if (_motor.IsGrounded && !_wasGrounded)
                _squash = -Mathf.Min(MaxSquash, _fallSpeed * SquashPerSpeed);
            float want = _motor.IsGrounded || flying ? 0f : Mathf.Min(MaxStretch, Mathf.Abs(v.y) * StretchPerSpeed);
            float dt = Mathf.Min(Time.deltaTime, 0.033f);
            _squashVelocity += ((want - _squash) * SpringRate * SpringRate - 2f * SpringDamping * SpringRate * _squashVelocity) * dt;
            _squash = Mathf.Clamp(_squash + _squashVelocity * dt, -MaxSquash, MaxSquash);
        }

        private void UpdateStreak(bool show, Vector2 v)
        {
            show = show && _streak != null && _streak.Length > 0;
            _wind.enabled = show;
            if (!show) return;
            _wind.sprite = _streak[(int)(Time.time * 16f) % _streak.Length];
            _wind.color = new Color(1f, 1f, 1f, Mathf.InverseLerp(StreakSpeed, StreakSpeed + 1.5f, v.magnitude) * 0.75f);
            Vector2 dir = v.normalized;
            _wind.transform.position = transform.position - (Vector3)(dir * 1.15f);
            _wind.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        }
    }
}
