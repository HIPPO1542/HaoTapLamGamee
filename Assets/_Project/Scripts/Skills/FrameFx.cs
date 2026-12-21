using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Phát một dải khung hình: một lượt rồi tự hủy (chớp nổ), hoặc lặp (đạn đang bay).</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class FrameFx : MonoBehaviour
    {
        private Sprite[] _frames;
        private SpriteRenderer _renderer;
        private float _fps, _time;
        private bool _loop;

        public static FrameFx Attach(SpriteRenderer renderer, Sprite[] frames, float fps, bool loop)
        {
            var fx = renderer.gameObject.AddComponent<FrameFx>();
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
            var go = new GameObject(name);
            go.transform.position = at;
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order;
            if (animated)
            {
                Attach(sr, frames, fps, false);
                return go;
            }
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
                Destroy(gameObject);
                return;
            }
            _renderer.sprite = _frames[i % _frames.Length];
        }
    }
}
