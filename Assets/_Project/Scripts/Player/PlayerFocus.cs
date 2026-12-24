using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Skills;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace MaPhap.Player
{
    /// <summary>
    /// Chọn mục tiêu: tự chọn con gần nhất, Tab đổi con kế, bấm chuột (hoặc chạm) vào con nào thì chọn con đó,
    /// bấm vào nó lần nữa thì tự chạy tới đánh bằng Chiêu 1 (<see cref="PlayerAutoAttack"/>),
    /// Con người chơi tự chọn được giữ tới khi nó chết hoặc đi xa; con máy tự chọn thì đánh trúng con khác sẽ chuyển sang con đó.
    /// Ô 2 bắn về phía con đang chọn khi nó ở phía trước; Chiêu 1 không đổi.
    /// </summary>
    public class PlayerFocus : MonoBehaviour
    {
        [Tooltip("Tự chọn và Tab trong khoảng này (unit)")]
        [SerializeField] private float _acquireRange = 9f;
        [Tooltip("Xa hơn khoảng này thì bỏ chọn (unit)")]
        [SerializeField] private float _loseRange = 12f;
        [SerializeField] private float _clickPadding = 0.3f;
        public const string MarkerName = "FocusMarker";
        private const float SwitchMargin = 1f;
        [Tooltip("Dấu tam giác nhỏ trên đầu mục tiêu (hình tạm, thay được)")]
        [SerializeField] private SpriteRenderer _marker;

        private readonly List<FocusTarget> _candidates = new List<FocusTarget>();
        private readonly List<Damageable> _hitThisFrame = new List<Damageable>();
        private ActiveSkill[] _skills;
        private InputAction _next;
        private PlayerMotor2D _motor;

        private enum Source { Nearest, Struck, Chosen } // Chosen: người chơi bấm, Tab hoặc nút "Đổi"

        private Source _source;
        private PlayerAutoAttack _auto;
        private PlayerPointMove _walk;
        internal void StopWalking() => _walk?.Stop();
        private FocusTarget _clicked;

        public FocusTarget Current { get; private set; }
        public Damageable Chosen => _source == Source.Chosen && Current != null ? Current.Damageable : null;
        public SpriteRenderer Marker => _marker;

        /// <summary>Tool Editor gán dấu tam giác.</summary>
        public void Setup(SpriteRenderer marker) => _marker = marker;

        private void Awake()
        {
            _motor = GetComponent<PlayerMotor2D>();
            _skills = GetComponents<ActiveSkill>();
            _auto = GetComponent<PlayerAutoAttack>();
            _walk = new PlayerPointMove(GetComponent<PlayerMotor2D>(), _auto);
            _next = new InputAction("NextTarget", InputActionType.Button);
            _next.AddBinding("<Keyboard>/tab");
        }

        private void OnEnable()
        {
            _next.Enable();
            foreach (ActiveSkill s in _skills) s.DirectHit += OnDirectHit;
        }

        private void OnDisable()
        {
            StopWalking();
            _next.Disable();
            foreach (ActiveSkill s in _skills) s.DirectHit -= OnDirectHit;
        }

        private void OnDestroy() => _next.Dispose();

        private void OnDirectHit(Damageable target) => _hitThisFrame.Add(target);

        private void Update()
        {
            if (_motor && _motor.IsRemote) return;
            _walk.Tick();
            if (_next.WasPressedThisFrame()) FocusNext();
            Pointer pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame || Camera.main == null) return;
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return; // đang bấm nút giao diện
            ClickAt(Camera.main.ScreenToWorldPoint(pointer.position.ReadValue()));
        }

        /// <summary>Bấm lần 1 vào quái: chọn. Bấm lần 2 vào đúng con đó: tự đánh. Bấm chỗ trống: thôi tự đánh và chạy đến điểm bấm.</summary>
        public void ClickAt(Vector2 point)
        {
            if (!_walk.AcceptClick()) return;
            FocusTarget hit = PickAt(point);
            if (hit != null && hit == _clicked && hit == Current)
            {
                if (_auto != null) _auto.Begin(hit);
                return;
            }
            if (_auto != null) _auto.Stop();
            if (hit == null)
            {
                _walk.Begin(point);
                _source = Source.Nearest;
                _clicked = null; // Giữ khung thông tin, bỏ khóa và quay lại tự chọn.
            }
            else if (Focus(hit)) _clicked = hit;
        }

        private void LateUpdate()
        {
            SwitchToStruckTarget();
            if (Current != null && (Current.gameObject.scene != gameObject.scene || !Current.Alive || DistanceTo(Current) > _loseRange)) Current = null;
            if (Current == null)
            {
                _source = Source.Nearest;
                _clicked = null;
            }
            if (_source == Source.Nearest)
            {
                FocusTarget near = Nearest();
                // Gần hơn hẳn mới đổi, để dấu chọn không nhảy qua lại giữa hai con.
                if (Current == null || (near != null && DistanceTo(near) < DistanceTo(Current) - SwitchMargin)) Current = near;
            }

            if (_marker == null || (_motor && _motor.IsRemote)) return;
            _marker.enabled = Current != null;
            bool auto = _auto != null && _auto.Active;
            _marker.color = auto ? UI.GameUiTheme.Warning : Chosen != null ? UI.GameUiTheme.Gold : UI.GameUiTheme.Ivory; // đỏ = đang tự đánh
            if (Current != null)
                _marker.transform.position = Current.MarkerPosition + new Vector3(0f, Mathf.Sin(Time.time * 6f) * 0.05f, 0f);
        }

        /// <summary>Người chơi đã tự chọn, hoặc con đang chọn cũng trúng đòn, thì giữ nguyên.</summary>
        private void SwitchToStruckTarget()
        {
            if (_hitThisFrame.Count == 0) return;
            bool auto = _auto != null && _auto.Active; // đang tự đánh thì không đổi sang con trúng lây
            if (!auto && _source != Source.Chosen && (Current == null || !_hitThisFrame.Contains(Current.Damageable)))
            {
                foreach (Damageable d in _hitThisFrame)
                {
                    FocusTarget t = d != null ? d.GetComponent<FocusTarget>() : null;
                    if (t == null || !t.Alive) continue;
                    Current = t;
                    _source = Source.Struck;
                    break;
                }
            }
            _hitThisFrame.Clear();
        }

        public bool Focus(FocusTarget target)
        {
            if (target == null || target.gameObject.scene != gameObject.scene || !target.Alive || DistanceTo(target) > _loseRange) return false;
            Current = target;
            _source = Source.Chosen;
            return true;
        }

        /// <summary>Chọn con ở điểm bấm (tọa độ thế giới). Bấm chỗ trống thì giữ mục tiêu cũ.</summary>
        public bool FocusAt(Vector2 point) => Focus(PickAt(point));

        private FocusTarget PickAt(Vector2 point)
        {
            FocusTarget best = null;
            float bestDistance = float.MaxValue;
            foreach (FocusTarget t in FocusTarget.Active)
            {
                if (t.gameObject.scene != gameObject.scene || !t.Alive || !t.Contains(point, _clickPadding)) continue;
                float d = Vector2.Distance(point, t.transform.position);
                if (d >= bestDistance) continue;
                best = t;
                bestDistance = d;
            }
            return best;
        }

        /// <summary>Đổi sang con kế bên phải, hết thì quay lại con ngoài cùng bên trái.</summary>
        public void FocusNext()
        {
            _candidates.Clear();
            foreach (FocusTarget t in FocusTarget.Active)
                if (t.gameObject.scene == gameObject.scene && t.Alive && DistanceTo(t) <= _acquireRange) _candidates.Add(t);
            if (_candidates.Count == 0) return;
            _candidates.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            Current = _candidates[(_candidates.IndexOf(Current) + 1) % _candidates.Count];
            _source = Source.Chosen;
        }

        private FocusTarget Nearest()
        {
            FocusTarget best = null;
            float bestDistance = _acquireRange;
            foreach (FocusTarget t in FocusTarget.Active)
            {
                if (t.gameObject.scene != gameObject.scene || !t.Alive || t.Damageable.GrowingBeast) continue;
                float d = DistanceTo(t);
                if (d > bestDistance) continue;
                best = t;
                bestDistance = d;
            }
            return best;
        }

        private float DistanceTo(FocusTarget t) => Vector2.Distance(transform.position, t.transform.position);
    }
}
