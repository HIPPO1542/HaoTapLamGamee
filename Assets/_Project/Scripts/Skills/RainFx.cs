using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Mưa đá lạnh của ô 4 hệ Thủy: mây đen ập tới, hạt mưa quất chéo xuống, chạm đất thì nổ tung. Chỉ là hình.</summary>
    public class RainFx : MonoBehaviour
    {
        private const int Drops = 70;
        private const float CloudHeight = 4.6f, Speed = 24f, Slant = -0.28f;

        private readonly Transform[] _drops = new Transform[Drops];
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
                sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan(-Slant) * -Mathf.Rad2Deg);
                sr.sprite = drop;
                sr.transform.localScale = Vector3.one * (i % 2 == 0 ? 1.5f : 1f);
                sr.sortingOrder = i % 3 == 0 ? 4 : 18; // có hạt trước, có hạt sau người
                fx._drops[i] = sr.transform;
                fx.Restart(i, Random.Range(0f, CloudHeight));
            }
            if (cloud != null && cloud.Length > 0)
            {
                float width = cloud[0].bounds.size.x;
                int n = Mathf.Max(1, Mathf.RoundToInt(radius * 2f / (width * 0.72f)));
                for (int i = 0; i < n; i++)
                {
                    float x = n == 1 ? 0f : Mathf.Lerp(-radius + width * 0.35f, radius - width * 0.35f, i / (n - 1f));
                    StagedFx.Spawn("Cloud", cloud, ground + new Vector2(x, CloudHeight + (i % 2) * 0.3f), 1f, 19 - i % 2, 7f,
                        0, cloud.Length - 1, duration, i * 0.04f);
                }
            }
            return fx;
        }

        private void Restart(int i, float height) =>
            _drops[i].position = _ground + new Vector2(Random.Range(-_radius, _radius) - Slant * height, height);

        private void Update()
        {
            if (Time.time >= _until)
            {
                Destroy(gameObject);
                return;
            }
            var step = new Vector3(Slant, -1f, 0f) * (Speed * Time.deltaTime);
            for (int i = 0; i < Drops; i++)
            {
                _drops[i].position += step;
                if (_drops[i].position.y > _ground.y) continue;
                if (Time.time >= _nextSplash)
                {
                    _nextSplash = Time.time + 0.03f;
                    StagedFx.Spawn("Splash", _splash, new Vector2(_drops[i].position.x, _ground.y), Random.Range(0.55f, 0.9f), 17, 24f);
                }
                Restart(i, CloudHeight + Random.Range(0f, 2f));
            }
        }
    }
}
