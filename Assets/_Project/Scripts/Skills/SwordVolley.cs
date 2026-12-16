using System.Collections.Generic;
using MaPhap.Combat;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 4 hệ Kim: kiếm vàng hiện ra sau lưng rồi phóng liên tiếp vào quái trong dải. Chỉ là hình, sát thương do SkillZone tính.</summary>
    public class SwordVolley : MonoBehaviour
    {
        private const int PerWave = 3;
        private const float Hang = 0.14f, Speed = 34f, WaveEvery = 0.44f, Stagger = 0.045f, Size = 0.86f;

        private class Sword
        {
            public Transform Body;
            public Vector2 Target;
            public float Launch;
        }

        private readonly List<Sword> _flying = new List<Sword>();
        private readonly List<Damageable> _found = new List<Damageable>();
        private Sprite[] _swords, _hit;
        private Vector2 _origin, _center, _size;
        private float _dir, _until, _next;
        private int _count;
        private Damageable _locked;

        public static SwordVolley Spawn(Vector2 origin, float dir, Vector2 center, Vector2 size, float duration, Sprite[] swords, Sprite[] hit, Damageable locked)
        {
            if (swords == null || swords.Length == 0) return null;
            var v = new GameObject("Skill4_Swords").AddComponent<SwordVolley>();
            v._locked = locked;
            v._origin = origin;
            v._dir = dir;
            v._center = center;
            v._size = size;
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
                for (int lane = 0; lane < PerWave; lane++) Summon(lane);
            }
            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                Sword s = _flying[i];
                if (Time.time < s.Launch) // hiện ra, lùi nhẹ lấy đà
                {
                    s.Body.localScale = Vector3.one * (Size * Mathf.Lerp(1.15f, 0.3f, (s.Launch - Time.time) / Hang));
                    continue;
                }
                s.Body.localScale = new Vector3(Size * 1.2f, Size * 0.85f, 1f);
                s.Body.position = Vector2.MoveTowards(s.Body.position, s.Target, Speed * Time.deltaTime);
                if (((Vector2)s.Body.position - s.Target).sqrMagnitude > 0.01f) continue;
                FrameFx.Burst("Skill4_SwordHit", _hit, null, Color.white, s.Target, 0.48f, 18);
                Destroy(s.Body.gameObject);
                _flying.RemoveAt(i);
            }
            if (Time.time >= _until && _flying.Count == 0) Destroy(gameObject);
        }

        /// <summary>Một loạt kiếm xòe thành hàng sau lưng, cao dần, rồi cùng lao tới.</summary>
        private void Summon(int lane)
        {
            Vector2 from = _origin + new Vector2(-_dir * (1.9f - lane * 0.3f), 0.65f + lane * 0.58f);
            SkillTargets.InBox(_center, _size, false, _found);
            SkillTargets.Restrict(_found, _locked);
            Vector2 to = _found.Count > 0
                ? (Vector2)_found[_count % _found.Count].transform.position + Random.insideUnitCircle * 0.3f
                : new Vector2(_center.x + _dir * _size.x * 0.5f, from.y - 0.2f);
            Vector2 d = to - from;
            var sr = new GameObject("Sword").AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.transform.position = from;
            sr.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            sr.sprite = _swords[_count % _swords.Length];
            sr.sortingOrder = 4;
            _flying.Add(new Sword { Body = sr.transform, Target = to, Launch = Time.time + Hang + lane * Stagger });
            _count++;
        }
    }
}
