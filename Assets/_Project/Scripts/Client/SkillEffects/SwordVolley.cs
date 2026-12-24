using System.Collections.Generic;
using MaPhap.Combat;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 4 hệ Kim: kiếm vàng hiện ra sau lưng rồi phóng liên tiếp vào quái trong dải. Chỉ là hình, sát thương do SkillZone tính.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class SwordVolley : MonoBehaviour
    {
        private static readonly Core.ScenePool<SwordVolley> Pool = new(12);
        private readonly Stack<Sword> _ready = new();
        private const int BasePerWave = 3;
        private const float Hang = 0.14f, Speed = 34f, WaveEvery = 0.44f, Stagger = 0.045f, Size = 0.72f;

        private class Sword
        {
            public SpriteRenderer Image;
            public Transform Body;
            public Damageable Target;
            public Vector2 Offset;
            public float Launch;
            public Vector2 Start;
        }

        private readonly List<Sword> _flying = new List<Sword>();
        private readonly List<Damageable> _targets = new();
        private Sprite[] _swords, _hit;
        private Vector2 _origin;
        private float _dir, _until, _next;
        private int _count, _perWave, _level;
        private float _size;

        public static SwordVolley Spawn(Vector2 origin, float dir, float duration, Sprite[] swords, Sprite[] hit, List<Damageable> targets, int level, bool light = false)
        {
            if (swords == null || swords.Length == 0) return null;
            var v = Pool.Rent("Skill4_Swords");
            v._next = Time.time;
            v._count = 0;
            v._targets.AddRange(targets);
            v._level = level;
            v._perWave = light ? 2 : BasePerWave + (level >= 5 ? 1 : 0);
            v._size = Size * SkillLook.Compact(level);
            v._origin = origin;
            v._dir = dir;
            v._swords = swords;
            v._hit = hit;
            v._until = Time.time + Mathf.Max(0.1f, duration - Hang);
            return v;
        }

        private void Update()
        {
            while (Time.time < _until && Time.time >= _next)
            {
                _next = Mathf.Max(_next, Time.time - WaveEvery) + WaveEvery;
                for (int lane = 0; lane < _perWave; lane++) Summon(lane);
            }
            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                Sword s = _flying[i];
                if (!SkillTargets.IsFoe(s.Target) || !s.Target.isActiveAndEnabled || s.Target.gameObject.scene != gameObject.scene)
                {
                    Retire(s);
                    _flying.RemoveAt(i);
                    continue;
                }
                Vector2 to = (Vector2)s.Target.transform.position + s.Offset;
                Vector2 delta = to - (Vector2)s.Body.position;
                s.Body.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
                if (Time.time < s.Launch) // hiện ra, lùi nhẹ lấy đà
                {
                    s.Body.localScale = Vector3.one * (_size * Mathf.Lerp(1.15f, 0.3f, (s.Launch - Time.time) / Hang));
                    continue;
                }
                s.Body.localScale = new Vector3(_size * 1.2f, _size * 0.85f, 1f);
                float t = Mathf.Clamp01((Time.time - s.Launch) * Speed / Mathf.Max(2f, Vector2.Distance(s.Start, to)));
                Vector2 next = Vector2.Lerp(s.Start, to, t) + Vector2.up * (s.Offset.y * 2.4f * Mathf.Sin(Mathf.PI * t));
                Vector2 step = next - (Vector2)s.Body.position;
                if (step.sqrMagnitude > 0.001f)
                    s.Body.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(step.y, step.x) * Mathf.Rad2Deg);
                s.Body.position = next;
                if (((Vector2)s.Body.position - to).sqrMagnitude > 0.01f) continue;
                SkillLook.Snap("Skill4_SwordHit", _hit, null, Color.white, to, 0.42f, 18, _level);
                Retire(s);
                _flying.RemoveAt(i);
            }
            if (Time.time >= _until && _flying.Count == 0)
            {
                _targets.Clear();
                Pool.Return(this);
            }
        }

        private void Retire(Sword s)
        {
            s.Target = null;
            s.Image.enabled = false;
            _ready.Push(s);
        }

        /// <summary>Một loạt kiếm xòe thành hàng sau lưng, cao dần, rồi cùng lao tới.</summary>
        private void Summon(int lane)
        {
            Vector2 from = _origin + new Vector2(-_dir * (1.9f - lane * 0.3f), 0.65f + lane * 0.58f * BasePerWave / _perWave * SkillLook.Compact(_level));
            if (_targets.Count == 0) return;
            Damageable victim = _targets[_count % _targets.Count];
            if (!SkillTargets.IsFoe(victim) || !victim.isActiveAndEnabled || victim.gameObject.scene != gameObject.scene)
            {
                _targets.RemoveAt(_count % _targets.Count);
                return;
            }
            Vector2 offset = Vector2.up * ((lane - (_perWave - 1) * 0.5f) * 0.18f);
            Vector2 to = (Vector2)victim.transform.position + offset;
            Vector2 d = to - from;
            if (!_ready.TryPop(out var sword))
            {
                var image = new GameObject("Sword").AddComponent<SpriteRenderer>();
                image.transform.SetParent(transform, false);
                SkillLook.Tone(image);
                sword = new Sword { Image = image, Body = image.transform };
            }
            var sr = sword.Image;
            sr.enabled = true;
            sr.transform.localScale = Vector3.one * (_size * 0.3f);
            sr.transform.position = from;
            sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            sr.sprite = _swords[_count % _swords.Length];
            sr.sortingOrder = 4;
            sword.Start = from;
            sword.Target = victim;
            sword.Offset = offset;
            sword.Launch = Time.time + Hang + lane * Stagger;
            _flying.Add(sword);
            _count++;
        }
    }
}
