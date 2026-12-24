using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Hiệu ứng ngắn: phóng to rồi mờ dần, tự hủy.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class FadeAndGrow : MonoBehaviour
    {
        [SerializeField] private float _duration = 0.22f;
        [SerializeField] private float _startScale = 0.6f;
        [SerializeField] private float _endScale = 1.3f;

        private SpriteRenderer _renderer;
        private Color _baseColor;
        private float _baseScale = 1f;
        private float _time;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            _baseColor = _renderer.color;
            _baseScale = transform.localScale.x; // giữ cỡ riêng của hiệu ứng (đòn kết, nổ lớn)
            transform.localScale = Vector3.one * (_baseScale * _startScale);
        }

        private void Update()
        {
            _time += Time.deltaTime;
            float t = Mathf.Clamp01(_time / _duration);
            transform.localScale = Vector3.one * (_baseScale * Mathf.Lerp(_startScale, _endScale, t));
            Color c = _baseColor;
            c.a = _baseColor.a * (1f - t);
            _renderer.color = c;
            if (t >= 1f) Destroy(gameObject);
        }
    }
}
