using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Skills
{
    /// <summary>Viên đạn của ô 2: bay thẳng hoặc vòng cung, trúng một mục tiêu rồi biến mất, đụng tường/đất thì tan.</summary>
    [NoAutoStaticsCleanup]
    public class SkillProjectile : MonoBehaviour
    {
        private const float HitRadius = 0.18f;

        private static readonly List<RaycastHit2D> Hits = new List<RaycastHit2D>();

        private RangedStrikeSkill _owner;
        private RangedStrikeSkill.Cast _cast;
        private Skill2Trait _trait;
        private Sprite _impactSprite;
        private Sprite[] _impactFrames;
        private Vector2 _start, _delta;
        private float _arcHeight, _duration, _time;
        private SpriteRenderer _renderer;
        private float _nextTrail;
        private float _size = 1f, _emberSide = 1f;
        private int _tier;
        private Sprite _mote;

        /// <param name="delta">Từ điểm bắn tới điểm cuối.</param>
        public static SkillProjectile Launch(RangedStrikeSkill owner, RangedStrikeSkill.Cast cast, in Skill2Trait trait,
            ElementDefinition element, Vector2 start, Vector2 delta)
        {
            var go = new GameObject("Skill2_Projectile");
            go.transform.position = start;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = element.Skill2Sprite;
            sr.sortingOrder = 18;
            Sprite[] shot = SkillLook.Shot(element, cast.Level);
            var p = go.AddComponent<SkillProjectile>();
            p._size = (trait.Count > 1 ? 0.68f : 0.83f) * SkillLook.Size(cast.Level) * SkillLook.ShotFit(shot);
            p._tier = SkillLook.Tier(cast.Level);
            p._mote = element.Skill2Sprite;
            sr.transform.localScale = Vector3.one * p._size;
            p._renderer = sr;
            p._owner = owner;
            p._cast = cast;
            p._trait = trait;
            p._impactSprite = element.StrikeSprite;
            p._impactFrames = element.HitFrames;
            if (shot.Length > 0) FrameFx.Attach(sr, shot, 14f, true);
            p._start = start;
            p._delta = delta;
            p._arcHeight = trait.Arc ? Mathf.Min(1f, delta.magnitude * 0.25f) : 0f;
            p._duration = Mathf.Max(0.05f, delta.magnitude / Mathf.Max(1f, trait.SpeedPixels / 32f));
            p.Face(p.PositionAt(0.05f) - start);
            return p;
        }

        private Vector2 PositionAt(float t) => _start + _delta * t + new Vector2(0f, 4f * _arcHeight * t * (1f - t));

        private void Face(Vector2 direction)
        {
            if (direction.sqrMagnitude < 1e-6f) return;
            // Hình vẽ hướng sang phải.
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            _renderer.flipY = _tier >= 2 && direction.x < 0f; // hình cấp cao có trên dưới, bắn sang trái không bị lộn ngược
        }

        private void Update()
        {
            if (_owner == null)
            {
                Destroy(gameObject);
                return;
            }
            Vector2 from = transform.position;
            _time += Time.deltaTime;
            float t = Mathf.Min(1f, _time / _duration);
            Vector2 to = PositionAt(t);
            Vector2 step = to - from;
            if (step.sqrMagnitude > 1e-8f)
            {
                Hits.Clear();
                Physics2D.CircleCast(from, HitRadius, step.normalized, ContactFilter2D.noFilter, Hits, step.magnitude);
                Hits.Sort((a, b) => a.distance.CompareTo(b.distance));
                foreach (RaycastHit2D hit in Hits)
                {
                    Damageable d = hit.collider.GetComponentInParent<Damageable>();
                    if (d != null)
                    {
                        if (!SkillTargets.Allows(_cast.Locked, d) || !SkillTargets.IsFoe(d)) continue;
                        End(from + step.normalized * hit.distance, d);
                        return;
                    }
                    if (hit.collider.isTrigger || hit.collider.usedByEffector) continue; // bục một chiều thì bay xuyên
                    Vector2 point = from + step.normalized * hit.distance;
                    if (_trait.Count > 1 && hit.normal.y > 0.7f && Mathf.Abs(_delta.x) > 0.5f)
                    {
                        // Loạt nhiều viên: viên thấp nhất của quạt lướt sát mặt đất thay vì cắm xuống.
                        to = point + new Vector2(0f, 0.02f);
                        _delta.y = 0f;
                        _start = to - _delta * t;
                        break;
                    }
                    End(point, null);
                    return;
                }
                Face(step);
            }
            transform.position = to;
            if ((_trait.Count == 1 || _tier >= 1) && Time.time >= _nextTrail)
            {
                _nextTrail = Time.time + (_tier >= 2 ? 0.045f : 0.07f);
                var echo = FadeOut.Spawn("Skill2_Trail", _renderer.sprite, to, new Color(1f, 1f, 1f, 0.32f + 0.08f * _tier), 0.1f + 0.05f * _tier, 8);
                echo.transform.rotation = transform.rotation;
                echo.flipY = _renderer.flipY;
                echo.transform.localScale = Vector3.one * (_size * (0.66f + 0.06f * _tier));
                if (_tier >= 1 && _mote != null) Ember(to, step);
            }
            if (t >= 1f) End(to, null);
        }

        /// <summary>Mảnh của hệ rơi lại dọc đường bay, lệch dần ra hai bên.</summary>
        private void Ember(Vector2 at, Vector2 step)
        {
            _emberSide = -_emberSide;
            Vector2 across = Vector2.Perpendicular(step.normalized) * _emberSide;
            SpriteRenderer sr = FadeOut.Spawn("Skill2_Ember", _mote, at + across * 0.12f, Color.white, 0.2f + 0.05f * _tier, 8);
            sr.transform.rotation = transform.rotation;
            sr.transform.localScale = Vector3.one * ((0.16f + 0.05f * _tier) / Mathf.Max(0.1f, _mote.bounds.size.x));
            sr.gameObject.AddComponent<Drift>().Velocity = across * (0.7f + 0.35f * _tier);
        }

        private void End(Vector2 point, Damageable target)
        {
            if (target == null && _trait.ExplodePixels > 0f)
            {
                float radius = _trait.ExplodePixels / 32f;
                if (ReferenceEquals(_cast.Locked, null)) target = SkillTargets.Nearest(point, radius);
                else if (SkillTargets.IsFoe(_cast.Locked) && Vector2.Distance(point, _cast.Locked.transform.position) <= radius)
                    target = _cast.Locked;
            }
            if (target != null) _owner.OnProjectileHit(_cast, target, 0);
            SpawnImpact(point);
            if (_tier >= 3 && target != null && !_cast.SpiritShown)
            {
                _cast.SpiritShown = true; // loạt nhiều viên cũng chỉ gọi một linh thể
                SkillLook.Spirit(_cast.Element.Spirit, point, _cast.Level, _delta.x < 0f, 0.3f, 0.72f);
            }
            Destroy(gameObject);
        }

        private void SpawnImpact(Vector2 point)
        {
            SkillLook.Impact("Skill2_Impact", _impactFrames, _impactSprite, Color.white, point, _trait.ExplodePixels > 0f ? 1.15f : 0.73f, 19,
                _cast.Level, _trait.Count > 1 ? null : _mote);
        }
    }
}
