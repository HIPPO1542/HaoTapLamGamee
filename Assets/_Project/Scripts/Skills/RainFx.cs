using MaPhap.Combat;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Mưa hai lớp. Mỗi giọt có điểm rơi và tốc độ riêng, dùng lại renderer khi chạm đất.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class RainFx : MonoBehaviour
    {
        private static readonly Core.ScenePool<RainFx> Pool = new(6);
        private int _dropCount, _cloudCount;
        private const int BaseDrops = 32;
        private const float Height = 3.85f;
        private struct Drop
        {
            internal SpriteRenderer Image;
            internal Vector2 End, Start, Offset;
            internal float Progress, Rate, Alpha;
        }

        private Drop[] _drops;
        private float _size = 1f;
        private readonly System.Random _random = new System.Random(2929);
        private SpriteRenderer[] _sky;
        private Damageable _anchor;
        private Sprite[] _cloud, _splash;
        private Vector2 _ground;
        private float _radius, _duration, _age, _nextSplash;

        public static RainFx Spawn(Vector2 center, float radius, float duration, Sprite[] cloud, Sprite drop, Sprite[] splash, Damageable anchor, int level, bool reduced = false, bool compact = false)
        {
            if (drop == null) return null;
            var fx = Pool.Rent("Skill4_Rain");
            fx._age = fx._nextSplash = 0;
            fx._cloudCount = 0;
            fx._anchor = anchor;
            fx._size = SkillLook.Compact(level);
            fx._dropCount = (BaseDrops + 2 * SkillLook.Tier(level)) / (reduced ? 2 : 1);
            if (compact) fx._dropCount = 8; // Một giọt cho mỗi dải ngang.
            fx._drops ??= new Drop[BaseDrops + 6];
            fx._ground = SkillGround.Below(center);
            fx.transform.position = fx._ground;
            fx._radius = radius;
            fx._duration = duration;
            fx._splash = compact ? null : splash;
            if (cloud != null && cloud.Length > 0 && cloud[0] != null)
            {
                fx._cloud = cloud;
                int count = Mathf.Max(2, Mathf.RoundToInt(radius * 2f / (cloud[0].bounds.size.x * 0.72f)));
                fx._cloudCount = count;
                if (fx._sky == null || fx._sky.Length < count) System.Array.Resize(ref fx._sky, count);
                for (int i = 0; i < count; i++)
                {
                    var piece = fx._sky[i] ??= fx.Layer("Storm", cloud[0], 3 - i % 2);
                    piece.enabled = true;
                    piece.sprite = cloud[0];
                    piece.flipX = i % 2 != 0;
                    piece.transform.localScale = new Vector3(1f, Mathf.Lerp(1f, fx._size, 0.6f), 1f) * (i % 2 == 0 ? 1f : 1.05f);
                }
            }
            for (int i = 0; i < fx._dropCount; i++)
            {
                var image = fx._drops[i].Image ??= fx.Layer("Drop", drop, i % 4 == 0 ? 11 : 4);
                image.enabled = true;
                image.sprite = drop;
                fx.ResetDrop(i, (i + fx.Sample()) / fx._dropCount);
            }
            fx.Paint();
            return fx;
        }

        private SpriteRenderer Layer(string label, Sprite sprite, int order)
        {
            var sr = new GameObject(label).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.sprite = sprite;
            SkillLook.Tone(sr);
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
            d.Alpha = near ? 0.82f : 0.45f;
            d.Image.transform.localScale = new Vector3(near ? 1.2f : 0.88f, (near ? 1.46f : 0.75f) + Sample() * 0.32f, 1) * Mathf.Lerp(1f, _size, 0.5f);
            d.Image.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.x, -delta.y) * Mathf.Rad2Deg);
            d.Offset = -delta.normalized * d.Image.sprite.bounds.extents.y * d.Image.transform.localScale.y;
        }

        private void Paint()
        {
            float fade = Mathf.Clamp01(Mathf.Min((_age + 0.03f) / 0.17f, (_duration - _age) / 0.26f));
            if (_cloudCount > 0)
            {
                float half = Mathf.Max(0, _radius - _cloud[0].bounds.size.x * 0.35f);
                for (int i = 0; i < _cloudCount; i++)
                {
                    float phase = _age * 1.8f + i * 1.7f;
                    var piece = _sky[i];
                    var frame = _cloud[((int)(_age * 7) + i) % _cloud.Length];
                    if (piece.sprite != frame) piece.sprite = frame;
                    float x = Mathf.Lerp(-half, half, i / (_cloudCount - 1f));
                    piece.transform.localPosition = new Vector3(x + 0.08f * Mathf.Sin(phase), Height + 0.53f + (i % 2) * 0.18f + 0.045f * Mathf.Cos(phase));
                    piece.color = new Color(1, 1, 1, fade * (i % 2 == 0 ? 0.72f : 0.62f));
                }
            }
            for (int i = 0; i < _dropCount; i++)
            {
                ref Drop d = ref _drops[i];
                d.Image.transform.position = Vector2.Lerp(d.Start, d.End, d.Progress) + d.Offset;
                d.Image.color = new Color(1, 1, 1, fade * d.Alpha);
            }
        }

        private void Update()
        {
            _age += Time.deltaTime;
            if (SkillTargets.IsFoe(_anchor))
            {
                _ground.x = _anchor.transform.position.x;
                transform.position = _ground;
            }
            if (_age >= _duration)
            {
                for (int i = 0; i < _dropCount; i++) _drops[i].Image.enabled = false;
                for (int i = 0; i < _cloudCount; i++) _sky[i].enabled = false;
                _anchor = null;
                Pool.Return(this);
                return;
            }
            for (int i = 0; i < _dropCount; i++)
            {
                ref Drop d = ref _drops[i];
                d.Progress += Time.deltaTime * d.Rate;
                if (d.Progress < 1) continue;
                if (_splash != null && _age >= _nextSplash && _duration - _age > 0.18f)
                {
                    _nextSplash = _age + 0.068f;
                    StagedFx.Spawn("Splash", _splash, d.End, (0.48f + Sample() * 0.24f) * _size, 4, 36f)?.Muted();
                }
                ResetDrop(i, Mathf.Repeat(d.Progress, 1));
            }
            Paint();
        }
    }
}
