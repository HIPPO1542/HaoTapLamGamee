using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Phát một dải khung hình: một lượt rồi tự hủy (chớp nổ), hoặc lặp (đạn đang bay).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class FrameFx : MonoBehaviour
    {
        private static readonly Core.ScenePool<FrameFx> Bursts = new(64);
        private bool _pooled;
        private Material _original;
        private Sprite[] _frames;
        private SpriteRenderer _renderer;
        private float _fps, _time;
        private bool _loop;

        public static FrameFx Attach(SpriteRenderer renderer, Sprite[] frames, float fps, bool loop)
        {
            if (!renderer.TryGetComponent<FrameFx>(out var fx)) fx = renderer.gameObject.AddComponent<FrameFx>();
            fx._time = 0;
            fx.enabled = true;
            fx._renderer = renderer;
            fx._frames = frames;
            fx._fps = fps;
            fx._loop = loop;
            renderer.sprite = frames[0];
            return fx;
        }

        /// <summary>Chớp nổ tại chỗ. Chưa có dải khung hình thì dùng một hình phóng to rồi mờ dần.</summary>
        public static GameObject Burst(string name, Sprite[] frames, Sprite fallback, Color fallbackColor, Vector2 at, float scale, int order, float fps = 28f)
        {
            bool animated = frames != null && frames.Length > 0;
            if (!animated && fallback == null) return null;
            if (animated)
            {
                var fx = Bursts.Rent(name);
                var image = fx._renderer ? fx._renderer : fx.GetComponent<SpriteRenderer>();
                if (!fx._pooled) fx._original = image.sharedMaterial;
                fx._pooled = true;
                image.sharedMaterial = fx._original;
                image.sortingOrder = order;
                image.color = Color.white;
                fx.transform.SetPositionAndRotation(at, Quaternion.identity);
                fx.transform.localScale = Vector3.one * scale;
                Attach(image, frames, fps, false);
                return fx.gameObject;
            }
            var go = new GameObject(name);
            go.transform.position = at;
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order;
            sr.sprite = fallback;
            sr.color = fallbackColor;
            go.AddComponent<FadeAndGrow>();
            return go;
        }

        private void Update()
        {
            _time += Time.deltaTime;
            int i = (int)(_time * _fps);
            if (!_loop && i >= _frames.Length)
            {
                if (_pooled) Bursts.Return(this);
                else Destroy(gameObject);
                return;
            }
            var frame = _frames[i % _frames.Length];
            if (_renderer.sprite != frame) _renderer.sprite = frame;
        }
    }
}
