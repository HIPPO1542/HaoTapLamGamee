using UnityEngine;

namespace MaPhap.World
{
    /// <summary>
    /// Lớp nền parallax (L1–L5, FX). Factor 1 = đi theo camera hoàn toàn (trời), 0 = đứng yên trong thế giới.
    /// Mặt đất (L6) và vật gắn với đất KHÔNG dùng component này.
    /// </summary>
    [DefaultExecutionOrder(100)] // chạy sau CameraFollow2D
    public class ParallaxLayer : MonoBehaviour
    {
        [SerializeField] private Transform _camera;
        [SerializeField] private Vector2 _factor = new Vector2(0.5f, 0.5f);

        [Tooltip("Vị trí camera lúc lớp nền được đặt")]
        [SerializeField] private Vector3 _cameraStart;

        private Vector3 _startPosition;

        public Vector2 Factor => _factor;

        public static Vector3 ComputePosition(Vector3 start, Vector3 cameraStart, Vector3 cameraNow, Vector2 factor)
        {
            Vector3 delta = cameraNow - cameraStart;
            return new Vector3(start.x + delta.x * factor.x, start.y + delta.y * factor.y, start.z);
        }

        public void Setup(Transform cameraTransform, Vector2 factor)
        {
            _camera = cameraTransform;
            _cameraStart = cameraTransform.position;
            _factor = factor;
        }

        private void Start()
        {
            if (_camera == null && Camera.main != null) _camera = Camera.main.transform;
            _startPosition = transform.position;
        }

        private void LateUpdate()
        {
            if (_camera == null) return;
            transform.position = ComputePosition(_startPosition, _cameraStart, _camera.position, _factor);
        }
    }
}
