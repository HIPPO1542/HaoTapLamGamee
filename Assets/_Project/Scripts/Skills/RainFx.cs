using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Mưa hai lớp. Mỗi giọt có điểm rơi và tốc độ riêng, dùng lại renderer khi chạm đất.</summary>
    public class RainFx : MonoBehaviour
    {
        private const int Drops = 32;
        private const float Height = 3.85f;
        private struct Drop
        {
            internal SpriteRenderer Image;
            internal Vector2 End, Start, Offset;
            internal float Progress, Rate, Alpha;
        }

        private readonly Drop[] _drops = new Drop[Drops];
        private readonly System.Random _random = new System.Random(2929);
        private SpriteRenderer _sky;
        private Sprite[] _cloud, _splash;
        private Vector2 _ground;
        private float _radius, _duration, _age, _nextSplash;

        public static RainFx Spawn(Vector2 center, float radius, float duration, Sprite[] cloud, Sprite drop, Sprite[] splash)
        {
            if (drop == null) return null;
            var fx = new GameObject("Skill4_Rain").AddComponent<RainFx>();
            fx._ground = SkillGround.Below(center);
            fx.transform.position = fx._ground;
            fx._radius = radius;
            fx._duration = duration;
            fx._splash = splash;
            if (cloud != null && cloud.Length > 0 && cloud[0] != null)
            {
                fx._cloud = cloud;
                fx._sky = fx.Layer("Storm", cloud[0], 3);
                fx._sky.transform.localScale = new Vector3(2.2f * radius / cloud[0].bounds.size.x, 1, 1);
            }
            for (int i = 0; i < Drops; i++)
            {
                fx._drops[i].Image = fx.Layer("Drop", drop, i % 4 == 0 ? 11 : 4);
                fx.ResetDrop(i, (i + fx.Sample()) / Drops);
            }
            fx.Paint();
            return fx;
        }

        private SpriteRenderer Layer(string label, Sprite sprite, int order)
        {
            var sr = new GameObject(label).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        private float Sample() => (float)_random.NextDouble();

        private void ResetDrop(int index, float progress)
        {
            ref Drop d = ref _drops[index];
            float x = _radius * (2f * (index % 8 + Sample()) / 8f - 1f);
            float wind = 0.52f + 0.24f * Mathf.Sin(_age * 3f) + Sample() * 0.16f;
            d.Start = _ground + new Vector2(Mathf.Min(_radius, x + wind), Height + Sample() * 0.32f);
            d.End = SkillGround.Below(_ground + new Vector2(x, Height - 0.1f));
            Vector2 delta = d.End - d.Start;
            bool near = index % 4 == 0;
            d.Progress = progress;
            d.Rate = (near ? 17 : 12) / Mathf.Max(1f, delta.magnitude) * (0.9f + Sample() * 0.22f);
            d.Alpha = near ? 0.96f : 0.62f;
            d.Image.transform.localScale = new Vector3(near ? 1.2f : 0.88f, (near ? 1.46f : 0.75f) + Sample() * 0.32f, 1);
            d.Image.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.x, -delta.y) * Mathf.Rad2Deg);
            d.Offset = -delta.normalized * d.Image.sprite.bounds.extents.y * d.Image.transform.localScale.y;
        }

        private void Paint()
        {
            float fade = Mathf.Clamp01(Mathf.Min((_age + 0.03f) / 0.17f, (_duration - _age) / 0.26f));
            if (_sky != null)
            {
                _sky.sprite = _cloud[(int)(_age * 6) % _cloud.Length];
                _sky.transform.localPosition = new Vector3(0.13f * Mathf.Sin(_age * 2f), Height + 0.58f + 0.06f * Mathf.Cos(_age * 3f));
                _sky.color = new Color(1, 1, 1, fade * 0.96f);
            }
            for (int i = 0; i < Drops; i++)
            {
                ref Drop d = ref _drops[i];
                d.Image.transform.position = Vector2.Lerp(d.Start, d.End, d.Progress) + d.Offset;
                d.Image.color = new Color(1, 1, 1, fade * d.Alpha);
            }
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (_age >= _duration)
            {
                Destroy(gameObject);
                return;
            }
            for (int i = 0; i < Drops; i++)
            {
                ref Drop d = ref _drops[i];
                d.Progress += Time.deltaTime * d.Rate;
                if (d.Progress < 1) continue;
                if (_age >= _nextSplash && _duration - _age > 0.18f)
                {
                    _nextSplash = _age + 0.068f;
                    StagedFx.Spawn("Splash", _splash, d.End, 0.62f + Sample() * 0.4f, 4, 30f);
                }
                ResetDrop(i, Mathf.Repeat(d.Progress, 1));
            }
            Paint();
        }
    }
}
