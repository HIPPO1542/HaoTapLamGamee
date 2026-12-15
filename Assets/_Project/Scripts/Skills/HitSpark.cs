using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Chùm mảnh sáng văng ra từ chỗ trúng đòn rồi rơi và mờ dần (hình tạm).</summary>
    public class HitSpark : MonoBehaviour
    {
        private const float Duration = 0.4f, Gravity = 14f;

        private SpriteRenderer[] _bits;
        private Vector2[] _velocity;
        private float _time;

        /// <param name="dir">1 văng sang phải, -1 sang trái, 0 văng đều mọi phía.</param>
        public static void Spawn(Sprite pixel, Vector2 at, float dir, Color color, int count, float speed, float size = 0.11f)
        {
            if (pixel == null || count <= 0) return;
            var go = new GameObject("Hit_Spark");
            go.transform.position = at;
            var s = go.AddComponent<HitSpark>();
            s._bits = new SpriteRenderer[count];
            s._velocity = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                var bit = new GameObject("Bit");
                bit.transform.SetParent(go.transform, false);
                float scale = size * Random.Range(0.6f, 1.3f);
                bit.transform.localScale = new Vector3(scale / pixel.bounds.size.x, scale / pixel.bounds.size.y, 1f);
                var sr = bit.AddComponent<SpriteRenderer>();
                sr.sprite = pixel;
                sr.color = Color.Lerp(color, Color.white, Random.value * 0.6f);
                sr.sortingOrder = 23;
                s._bits[i] = sr;
                float angle = dir == 0f ? Random.Range(0f, 360f) : Random.Range(-35f, 75f);
                Vector2 v = Quaternion.Euler(0f, 0f, angle) * Vector2.right * (speed * Random.Range(0.45f, 1.1f));
                if (dir < 0f) v.x = -v.x;
                s._velocity[i] = v;
            }
        }

        private void Update()
        {
            _time += Time.deltaTime;
            if (_time >= Duration)
            {
                Destroy(gameObject);
                return;
            }
            float alpha = Mathf.Clamp01(2f * (1f - _time / Duration));
            for (int i = 0; i < _bits.Length; i++)
            {
                _velocity[i].y -= Gravity * Time.deltaTime;
                _bits[i].transform.localPosition += (Vector3)(_velocity[i] * Time.deltaTime);
                Color c = _bits[i].color;
                c.a = alpha;
                _bits[i].color = c;
            }
        }
    }
}
