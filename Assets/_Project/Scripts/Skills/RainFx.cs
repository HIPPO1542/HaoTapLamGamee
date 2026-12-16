using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Mưa đá lạnh của ô 4 hệ Thủy: mây đen ập tới, hạt mưa trút thẳng xuống ngay dưới mây, chạm đất thì nổ tung. Chỉ là hình.</summary>
    public class RainFx : MonoBehaviour
    {
        private const int Drops = 16;
        private const float CloudHeight = 4.6f, Speed = 22f;

        private readonly Transform[] _drops = new Transform[Drops];
        private readonly float[] _phase = new float[Drops], _speed = new float[Drops];
        private Sprite[] _splash;
        private Vector2 _ground;
        private float _radius, _until, _nextSplash;

        public static RainFx Spawn(Vector2 center, float radius, float duration, Sprite[] cloud, Sprite drop, Sprite[] splash)
        {
            if (drop == null) return null;
            Vector2 ground = SkillGround.Below(center);
            var fx = new GameObject("Skill4_Rain").AddComponent<RainFx>();
            fx.transform.position = ground;
            fx._ground = ground;
            fx._radius = radius;
            fx._splash = splash;
            fx._until = Time.time + duration;
            for (int i = 0; i < Drops; i++)
            {
                var sr = new GameObject("Drop").AddComponent<SpriteRenderer>();
                sr.transform.SetParent(fx.transform, false);
                sr.sprite = drop;
                sr.transform.localScale = Vector3.one * (i % 2 == 0 ? 1f : 0.8f);
                sr.sortingOrder = 4;
                sr.color = new Color(1, 1, 1, 0.8f);
                fx._drops[i] = sr.transform;
                fx._phase[i] = (i + Random.value) / Drops * CloudHeight; // rải đều theo chiều cao để mưa liền mạch
                fx._speed[i] = Speed * Random.Range(0.8f, 1.2f);
                fx.Place(i);
            }
            if (cloud != null && cloud.Length > 0)
            {
                float width = cloud[0].bounds.size.x;
                int n = Mathf.Max(1, Mathf.RoundToInt(radius * 2f / (width * 0.72f)));
                for (int i = 0; i < n; i++)
                {
                    float x = n == 1 ? 0f : Mathf.Lerp(-radius + width * 0.35f, radius - width * 0.35f, i / (n - 1f));
                    StagedFx.Spawn("Cloud", cloud, ground + new Vector2(x, CloudHeight + (i % 2) * 0.3f), 1f, 4 - i % 2, 7f,
                        0, cloud.Length - 1, duration);
                }
            }
            return fx;
        }

        /// <summary>Đặt hạt vào một cột ngẫu nhiên trong vùng, cao đúng theo quãng đã rơi.</summary>
        private void Place(int i) =>
            _drops[i].position = _ground + new Vector2(Mathf.Lerp(-_radius, _radius, (i + Random.value) / Drops), CloudHeight - _phase[i]);

        private void Update()
        {
            if (Time.time >= _until)
            {
                Destroy(gameObject);
                return;
            }
            for (int i = 0; i < Drops; i++)
            {
                float step = _speed[i] * Time.deltaTime;
                _phase[i] += step;
                if (_phase[i] < CloudHeight)
                {
                    _drops[i].position += Vector3.down * step;
                    continue;
                }
                if (Time.time >= _nextSplash)
                {
                    _nextSplash = Time.time + 0.16f;
                    StagedFx.Spawn("Splash", _splash, new Vector2(_drops[i].position.x, _ground.y), Random.Range(0.38f, 0.6f), 4, 24f);
                }
                _phase[i] = Mathf.Repeat(_phase[i], CloudHeight);
                Place(i);
            }
        }
    }
}
