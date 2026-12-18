using MaPhap.Core;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Đọc sheet PixelFX từ góc trái trên. Một bộ khung hình dùng lại cho mọi lần phát.</summary>
    public sealed class OriginEffect : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Sprite[] _frames;
        private float _start;
        private int _fps;
        private bool _loop;
        private Vector3 _position;

        public static OriginEffect Create(Transform parent, OriginSettings.Clip clip, float scale, bool loop = false)
        {
            var go = new GameObject("PixelFX " + clip.sheet.name);
            go.transform.SetParent(parent, false);
            go.transform.localScale = Vector3.one * scale;
            var fx = go.AddComponent<OriginEffect>();
            fx._renderer = go.AddComponent<SpriteRenderer>();
            fx._renderer.sortingOrder = loop ? 2 : 25;
            fx._loop = loop;
            fx._fps = clip.fps;
            fx._frames = new Sprite[clip.frames];
            Texture2D texture = clip.sheet.texture;
            int w = clip.size.x, h = clip.size.y, columns = texture.width / w;
            for (int i = 0; i < clip.frames; i++)
            {
                var rect = new Rect(i % columns * w, texture.height - (i / columns + 1) * h, w, h);
                fx._frames[i] = Sprite.Create(texture, rect, new Vector2(0.5f,0.5f), 32, 0, SpriteMeshType.FullRect);
            }
            go.SetActive(false);
            return fx;
        }

        public void Play(Vector3 at)
        {
            _position = transform.position = at;
            _start = Time.time;
            _renderer.sprite = _frames[0];
            gameObject.SetActive(true);
        }

        private void LateUpdate()
        {
            int frame = Mathf.FloorToInt((Time.time - _start) * _fps);
            if (!_loop && frame >= _frames.Length) { gameObject.SetActive(false); return; }
            transform.position = _position;
            _renderer.sprite = _frames[frame % _frames.Length];
        }

        private void OnDestroy()
        {
            if (_frames != null)
                foreach (Sprite frame in _frames) Destroy(frame);
        }
    }
}
