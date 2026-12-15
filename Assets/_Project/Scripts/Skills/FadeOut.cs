using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Hình tạm thời mờ dần rồi tự hủy (tàn ảnh, tia sét), không đổi cỡ.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class FadeOut : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Color _color;
        private float _duration = 0.3f, _time;

        public static SpriteRenderer Spawn(string name, Sprite sprite, Vector3 position, Color color, float duration, int order)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            var f = go.AddComponent<FadeOut>();
            f._renderer = sr;
            f._color = color;
            f._duration = Mathf.Max(0.05f, duration);
            return sr;
        }

        private void Update()
        {
            _time += Time.deltaTime;
            if (_time >= _duration)
            {
                Destroy(gameObject);
                return;
            }
            Color c = _color;
            c.a *= 1f - _time / _duration;
            _renderer.color = c;
        }
    }
}
