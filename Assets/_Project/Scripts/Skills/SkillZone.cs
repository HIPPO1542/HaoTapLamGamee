using System;
using System.Collections.Generic;
using MaPhap.Combat;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Vùng kỹ năng nằm lại trên sân: cứ mỗi nhịp gọi lại một lần, hết giờ thì tự hủy. Hình tròn hoặc hình chữ nhật.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class SkillZone : MonoBehaviour
    {
        private static readonly Core.ScenePool<SkillZone> Domains = new(12);
        private bool _pooled;
        private readonly List<Damageable> _found = new List<Damageable>();
        private UnityEngine.Object _owner;
        private Damageable _locked;
        public bool Allows(Damageable actor) => SkillTargets.Allows(_locked, actor);
        private Vector2 _size;
        private bool _circle;
        internal DomainContour Floor { get; set; }
        private float _duration, _interval, _elapsed;
        private int _ticks, _done;
        private Action<SkillZone> _onTick;

        public Vector2 Center => transform.position;
        public float Radius => _size.x * 0.5f;
        public float Interval => _interval;
        /// <summary>Vùng biết chạy (lốc xoáy), unit mỗi giây.</summary>
        public Vector2 Velocity { get; set; }
        /// <summary>Đồ riêng của từng lần dùng chiêu: ai đã được gieo hiệu ứng hệ.</summary>
        public HashSet<Damageable> Rolled { get; } = new HashSet<Damageable>();

        public static SkillZone Circle(UnityEngine.Object owner, string name, Vector2 center, float radius, float duration, float interval, Action<SkillZone> onTick) =>
            Spawn(owner, name, center, Vector2.one * radius * 2f, true, duration, interval, onTick);

        public static SkillZone Box(UnityEngine.Object owner, string name, Vector2 center, Vector2 size, float duration, float interval, Action<SkillZone> onTick) =>
            Spawn(owner, name, center, size, false, duration, interval, onTick);

        private static SkillZone Spawn(UnityEngine.Object owner, string name, Vector2 center, Vector2 size, bool circle, float duration, float interval, Action<SkillZone> onTick)
        {
            bool pooled = owner is DomainSkill && name == "Skill8_Domain";
            var z = pooled ? Domains.Rent(name) : new GameObject(name).AddComponent<SkillZone>();
            z._pooled = pooled;
            var go = z.gameObject;
            var source = owner is Component component ? component.gameObject : owner as GameObject;
            if (source && source.scene != go.scene)
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, source.scene);
            go.transform.position = center;
            z._elapsed = z._done = 0;
            z._owner = owner;
            if (owner is ActiveSkill skill) z._locked = skill.CastTarget;
            z._size = size;
            z._circle = circle;
            z._duration = duration;
            z._interval = Mathf.Max(0.02f, interval);
            z._ticks = Mathf.RoundToInt(duration / z._interval);
            z._onTick = onTick;
            return z;
        }

        /// <summary>Hình của vùng: hình tròn thì phóng cho vừa, hình chữ nhật thì lát gạch theo chiều ngang.</summary>
        public SkillZone WithVisual(Sprite sprite, Color color, int order = 4)
        {
            if (sprite == null) return this;
            var go = new GameObject("Visual");
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
            Vector2 s = sprite.bounds.size;
            if (_circle) go.transform.localScale = new Vector3(_size.x / s.x, _size.y / s.y, 1f);
            else
            {
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(_size.x, s.y);
                go.transform.localPosition = new Vector3(0f, (s.y - _size.y) * 0.5f, 0f); // chạm đáy vùng
            }
            return this;
        }

        /// <summary>Danh sách dùng lại giữa các lần gọi, đừng giữ lâu.</summary>
        public List<Damageable> Find(bool allies)
        {
            if (Floor != null)
            {
                // Quét cả hai sườn dốc rồi lọc lại theo tâm mục tiêu.
                SkillTargets.InBox(Center, _size, allies, _found, source: this);
                for (int i = _found.Count - 1; i >= 0; i--)
                    if (!Contains(_found[i].transform.position)) _found.RemoveAt(i);
            }
            else if (_circle) SkillTargets.InCircle(Center, Radius, allies, _found, source: this);
            else SkillTargets.InBox(Center, _size, allies, _found, source: this);
            if (!allies) SkillTargets.Restrict(_found, _locked);
            return _found;
        }

        public bool Contains(Vector2 point) => _circle
            ? Vector2.Distance(point, Center) <= Radius || (Floor != null && Floor.OnSlope(point))
            : Mathf.Abs(point.x - Center.x) <= _size.x * 0.5f && Mathf.Abs(point.y - Center.y) <= _size.y * 0.5f;

        internal void Expire()
        {
            if (!_pooled) { Destroy(gameObject); return; }
            if (!gameObject.activeSelf) return;
            Domains.Return(this);
            _found.Clear();
            Rolled.Clear();
            _locked = null;
            _owner = null;
            _onTick = null;
            Floor = null;
            Velocity = Vector2.zero;
        }

        private void Update()
        {
            if (_owner == null)
            {
                Expire();
                return;
            }
            _elapsed += Time.deltaTime;
            if (Velocity != Vector2.zero) transform.position += (Vector3)(Velocity * Time.deltaTime);
            while (_done < _ticks && _elapsed >= (_done + 1) * _interval - 1e-3f)
            {
                _done++;
                _onTick?.Invoke(this);
            }
            if (_elapsed >= _duration) Expire();
        }
    }
}
