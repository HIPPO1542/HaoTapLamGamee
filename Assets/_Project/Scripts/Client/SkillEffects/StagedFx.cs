using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>
    /// Hiệu ứng ba nhịp: bật lên thật nhanh, giữ (lặp vài khung giữa), rồi tan gọn. Chỉ là hình, không tính sát thương.
    /// Chiêu phạm vi xếp nhiều cái cạnh nhau, mỗi cái trễ một chút để lan ra.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class StagedFx : MonoBehaviour
    {
        // Hiệu ứng gắn chủ chỉ trả về kho khi đã tách khỏi chủ.
        private static readonly Core.ScenePool<StagedFx> Pool = new(64);
        private bool _pooled;
        private Material _original;
        private const float PopTime = 0.09f;

        private Sprite[] _frames;
        private SpriteRenderer _renderer;
        private Vector3 _scale;
        private Vector2 _velocity;
        private float _fps, _hold, _delay, _time, _outro;
        private int _loopFrom, _loopTo;
        private bool _ending;
        private float _sustain = 1f;

        /// <param name="loopFrom">Khung đầu đoạn giữ.</param>
        /// <param name="loopTo">Khung cuối đoạn giữ. Các khung sau đó là lúc tan.</param>
        /// <param name="hold">Tổng thời gian từ lúc hiện tới lúc bắt đầu tan. 0 là phát một lượt.</param>
        public static StagedFx Spawn(string name, Sprite[] frames, Vector2 at, float scale, int order, float fps,
            int loopFrom = 0, int loopTo = -1, float hold = 0f, float delay = 0f, bool flip = false, Transform parent = null, float widthScale = 1f)
        {
            if (frames == null || frames.Length == 0 || frames[0] == null) return null;
            bool pooled = parent == null && (hold <= 0f || name.StartsWith("Skill8_", System.StringComparison.Ordinal));
            var fx = pooled ? Pool.Rent(name) : new GameObject(name).AddComponent<StagedFx>();
            var go = fx.gameObject;
            fx._pooled = pooled;
            fx._velocity = Vector2.zero;
            fx._ending = false;
            fx._time = fx._outro = 0;
            fx._sustain = 1f;
            go.transform.localScale = Vector3.one;
            go.transform.rotation = Quaternion.identity;
            go.transform.position = at;
            if (parent != null) go.transform.SetParent(parent, true);
            var sr = fx._renderer ? fx._renderer : go.GetComponent<SpriteRenderer>();
            if (!fx._renderer) fx._original = sr.sharedMaterial;
            else sr.sharedMaterial = fx._original;
            SkillLook.Tone(sr);
            sr.color = Color.white;
            sr.sortingOrder = order;
            sr.flipX = flip;
            sr.sprite = frames[0];
            fx._frames = frames;
            fx._renderer = sr;
            // Giữ nhịp xuất hiện rõ rồi hạ độ đậm khi vùng còn tác dụng.
            if (hold > 0f) fx._sustain = order < 0 ? 0.38f : 0.54f;
            if (order <= 4) sr.color = new Color(1, 1, 1, 0.8f);
            fx._scale = go.transform.localScale * scale;
            fx._scale.x *= widthScale;
            fx._fps = fps;
            fx._loopFrom = Mathf.Clamp(loopFrom, 0, frames.Length - 1);
            fx._loopTo = Mathf.Min(loopTo, frames.Length - 1);
            fx._hold = hold;
            fx._delay = delay;
            fx.Apply();
            return fx;
        }

        /// <summary>Vừa phát vừa bay, unit mỗi giây.</summary>
        public StagedFx Moving(Vector2 velocity)
        {
            _velocity = velocity;
            return this;
        }

        internal StagedFx Muted()
        {
            SkillLook.Tone(_renderer);
            _sustain = Mathf.Min(_sustain, 0.48f);
            return this;
        }

        public StagedFx Sustain(float opacity)
        {
            _sustain = Mathf.Clamp01(opacity);
            return this;
        }

        /// <summary>Tan ngay, không chờ hết giờ.</summary>
        public void End()
        {
            if (_ending) return;
            _ending = true;
            _outro = 0f;
        }

        internal void Recycle()
        {
            if (!_pooled || !gameObject.activeSelf) return;
            if (transform.parent) transform.SetParent(null, false);
            _renderer.sharedMaterial = _original;
            Pool.Return(this);
        }

        private void Update()
        {
            _time += Time.deltaTime;
            if (_time >= _delay && _velocity != Vector2.zero) transform.position += (Vector3)(_velocity * Time.deltaTime);
            Apply();
        }

        private void Apply()
        {
            float t = _time - _delay;
            if (_renderer.enabled != (t >= 0f)) _renderer.enabled = t >= 0f;
            if (t < 0f && !_ending) return;
            bool loops = _loopTo >= _loopFrom && _hold > 0f;
            if (loops && t >= _hold) End();

            int i;
            if (_ending)
            {
                _outro += Time.deltaTime;
                i = (loops ? _loopTo + 1 : 0) + (int)(_outro * _fps);
            }
            else
            {
                i = (int)(t * _fps);
                if (loops && i > _loopTo) i = _loopFrom + (i - _loopFrom) % (_loopTo - _loopFrom + 1);
            }
            if (i >= _frames.Length)
            {
                // Không có khung tan riêng: xẹp xuống nhanh.
                float left = loops && _loopTo == _frames.Length - 1 ? 1f - _outro / PopTime : 0f;
                if (left <= 0f)
                {
                    if (_pooled) Recycle();
                    else Destroy(gameObject);
                    return;
                }
                transform.localScale = new Vector3(_scale.x, _scale.y * left, 1f);
                return;
            }
            if (_renderer.sprite != _frames[i]) _renderer.sprite = _frames[i];
            if (t > PopTime + 0.2f + Time.deltaTime && !_ending) return;
            if (loops)
                _renderer.color = new Color(1, 1, 1, Mathf.Lerp(_renderer.sortingOrder <= 4 ? 0.8f : 1f, _sustain, (t - PopTime) / 0.2f));
            // Bật quá cỡ một nhịp rồi về đúng cỡ: nhìn có lực.
            float k = _ending ? 1f : t < PopTime ? Mathf.Lerp(0.55f, 1.05f, t / PopTime) : Mathf.Lerp(1.05f, 1f, (t - PopTime) / PopTime);
            transform.localScale = new Vector3(_scale.x * Mathf.Min(1f, k + 0.1f), _scale.y * k, 1f);
        }
    }
}
