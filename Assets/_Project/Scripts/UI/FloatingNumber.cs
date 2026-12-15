using UnityEngine;

namespace MaPhap.UI
{
    /// <summary>Bay lên rồi mờ dần, tự hủy.</summary>
    public class FloatingNumber : MonoBehaviour
    {
        private const float Duration = 0.9f, Rise = 1.1f;

        private TextMesh _label, _shadow;
        private Vector3 _start;
        private float _time;

        public string Text => _label.text;

        public void Setup(TextMesh label, TextMesh shadow)
        {
            _label = label;
            _shadow = shadow;
            _start = transform.position;
        }

        private void Update()
        {
            _time += Time.deltaTime;
            float t = _time / Duration;
            if (t >= 1f)
            {
                Destroy(gameObject);
                return;
            }
            // Bung to rồi co về cỡ thường cho có lực.
            transform.localScale = Vector3.one * (1f + 0.7f * Mathf.Clamp01(1f - _time / 0.14f));
            transform.position = _start + new Vector3(0f, Rise * t * (2f - t), 0f);
            float alpha = t < 0.5f ? 1f : (1f - t) * 2f;
            SetAlpha(_label, alpha);
            SetAlpha(_shadow, alpha);
        }

        private static void SetAlpha(TextMesh mesh, float alpha)
        {
            Color c = mesh.color;
            c.a = alpha;
            mesh.color = c;
        }
    }
}
