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
        private Vector3 _velocity;

        public void Setup(Transform target, Vector2 boundsX, Vector2 limitsY)
        {
            _target = target;
            _boundsX = boundsX;
            _limitsY = limitsY;
        }

        /// <summary>Đổi người được theo (nhân vật mang từ map khác sang).</summary>
        public void SetTarget(Transform target) => _target = target;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Start()
        {
            if (_target != null) transform.position = Desired();
        }

        private void LateUpdate()
        {
            if (_target == null) return;
            transform.position = Vector3.SmoothDamp(transform.position, Desired(), ref _velocity, _smoothTime);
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
