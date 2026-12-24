using UnityEngine;

namespace MaPhap.UI
{
    /// <summary>Bay lên rồi mờ dần, trở về kho.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class FloatingNumber : MonoBehaviour
    {
        private static readonly Core.ScenePool<FloatingNumber> Pool = new(96);
        private const float Duration = 0.9f, Rise = 1.1f;

        private TextMesh _label, _shadow;
        private Vector3 _start;
        private float _time;
        private int _fadeStep;

        public string Text => _label.text;

        internal static FloatingNumber Spawn(Vector3 at, string text, Color color, float size)
        {
            var fx = Pool.Rent("DamageNumber");
            fx.transform.position = at;
            fx.transform.localScale = Vector3.one;
            fx._start = at;
            fx._time = 0;
            fx._fadeStep = 0;
            if (!fx._label)
            {
                fx._shadow = World.WorldLabel.Create(fx.transform, text, new Vector3(0.04f, -0.04f), GameUiTheme.Underlay, 40);
                fx._label = World.WorldLabel.Create(fx.transform, text, Vector3.zero, color, 41);
            }
            else
            {
                fx._label.text = fx._shadow.text = text;
                fx._label.color = color;
                fx._shadow.color = GameUiTheme.Underlay;
            }
            fx._label.characterSize = fx._shadow.characterSize = size;
            return fx;
        }

        private void Update()
        {
            _time += Time.deltaTime;
            float t = _time / Duration;
            if (t >= 1f)
            {
                Pool.Return(this);
                return;
            }
            // Bung to rồi co về cỡ thường cho có lực.
            if (_time <= 0.14f + Time.deltaTime) transform.localScale = Vector3.one * (1f + (_label.characterSize > .1f ? .65f : .2f) * Mathf.Clamp01(1f - _time / 0.14f));
            transform.position = _start + new Vector3(0f, Rise * t * (2f - t), 0f);
            if (t <= 0.5f) return;
            // Đổi màu TextMesh làm Unity dựng lại chữ. Giữ vị trí mượt theo từng frame.
            int step = (int)((t - 0.5f) * 48);
            if (_fadeStep == step) return;
            _fadeStep = step;
            float alpha = 1f - step / 24f;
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
