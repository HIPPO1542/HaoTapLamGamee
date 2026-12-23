using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Camera bám theo nhân vật, giới hạn trong biên của map.</summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector2 _offset = new Vector2(0f, 2f);
        [SerializeField] private float _smoothTime = 0.15f;
        [Tooltip("Biên trái/phải của map (unit thế giới)")]
        [SerializeField] private Vector2 _boundsX = new Vector2(-10f, 70f);
        [Tooltip("Tâm camera thấp nhất/cao nhất")]
        [SerializeField] private Vector2 _limitsY = new Vector2(4f, 20f);

        private Camera _camera;
        private bool _allowsHdr;
        private Vector2 _velocity;
        private Vector3 _lastDesired;
        private bool _following;
        private Rect _view;

        public void Setup(Transform target, Vector2 boundsX, Vector2 limitsY)
        {
            _target = target;
            _boundsX = boundsX;
            _limitsY = limitsY;
        }

        internal void SetRightEdge(float right)
        {
            _boundsX.y = right;
            // Chừa một ô dưới chân cho thanh chiêu ở bờ suối.
            _limitsY.x = 3f;
            _following = false;
        }

        /// <summary>Đổi người được theo (nhân vật mang từ map khác sang).</summary>
        public void SetTarget(Transform target)
        {
            _target = target;
            _velocity = Vector2.zero;
            _following = false;
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            // Sprite và HUD dùng màu SDR. Giữ kích thước đích vẽ và nhịp camera.
            _allowsHdr = _camera.allowHDR;
            ApplyDetail();
        }

        private void OnEnable() => Core.CombatDetail.Changed += ApplyDetail;
        private void OnDisable() => Core.CombatDetail.Changed -= ApplyDetail;

        private void ApplyDetail()
        {
            _camera.allowHDR = _allowsHdr && !Core.CombatDetail.Low;
        }

        private void Start()
        {
            if (_target != null) transform.position = Desired();
        }

        private void LateUpdate()
        {
            if (_target == null) return;
            Vector3 want = Desired(), p = transform.position;
            // Sau chuyển cảnh hoặc đổi kích thước cửa sổ, bỏ vận tốc từ khung cũ.
            if (!_following || _view != _camera.pixelRect)
            {
                _view = _camera.pixelRect;
                _velocity = Vector2.zero;
                _lastDesired = want;
                p = want;
            }
            _following = true;
            p.x = SmoothFollow.Step(p.x, ref _velocity.x, _lastDesired.x, want.x, _smoothTime, Time.deltaTime);
            p.y = SmoothFollow.Step(p.y, ref _velocity.y, _lastDesired.y, want.y, _smoothTime, Time.deltaTime);
            _lastDesired = want;
            transform.position = p;
        }

        private Vector3 Desired()
        {
            Vector3 p = _target.position + (Vector3)_offset;
            float halfWidth = _camera.orthographicSize * _camera.aspect;
            float minX = _boundsX.x + halfWidth;
            float maxX = _boundsX.y - halfWidth;
            p.x = minX > maxX ? (_boundsX.x + _boundsX.y) * 0.5f : Mathf.Clamp(p.x, minX, maxX);
            p.y = Mathf.Clamp(p.y, _limitsY.x, _limitsY.y);
            p.z = transform.position.z;
            return p;
        }
    }
}
