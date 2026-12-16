using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Combat
{
    /// <summary>Gắn lên quái, cọc tập để người chơi chọn làm mục tiêu: tên, chân dung, vị trí dấu tam giác.</summary>
    [RequireComponent(typeof(Damageable))]
    [NoAutoStaticsCleanup]
    public class FocusTarget : MonoBehaviour
    {
        private static readonly List<FocusTarget> ActiveList = new List<FocusTarget>();

        [SerializeField] private string _displayName = "Mục tiêu";
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private Collider2D _collider;
        [Tooltip("Dấu tam giác cao hơn tâm bao nhiêu (unit)")]
        [SerializeField] private float _markerHeight = 1f;

        [Tooltip("Chân dung trên khung mục tiêu. Trống = lấy hình đang hiện")]
        [SerializeField] private Sprite _portrait;

        private Damageable _damageable;

        public static IReadOnlyList<FocusTarget> Active => ActiveList;
        public Damageable Damageable => _damageable != null ? _damageable : _damageable = GetComponent<Damageable>();
        /// <summary>Khung va chạm, để biết đã vào tầm đánh chưa.</summary>
        public Bounds Bounds => _collider != null ? _collider.bounds : new Bounds(transform.position, Vector3.one);
        public bool Alive => isActiveAndEnabled && !Damageable.Stats.IsDead;
        public string DisplayName { get => _displayName; set => _displayName = value; }
        public Sprite Portrait => _portrait != null ? _portrait : _visual != null ? _visual.sprite : null;
        public Vector3 MarkerPosition => transform.position + new Vector3(0f, _markerHeight, 0f);

        /// <summary>Tool Editor gán dữ liệu.</summary>
        public void Setup(string displayName, SpriteRenderer visual, Collider2D col, float markerHeight, Sprite portrait = null)
        {
            _portrait = portrait;
            _displayName = displayName;
            _visual = visual;
            _collider = col;
            _markerHeight = markerHeight;
        }

        private void OnEnable() => ActiveList.Add(this);
        private void OnDisable() => ActiveList.Remove(this);

        /// <summary>Điểm bấm có trúng vật này không (nới thêm <paramref name="padding"/> cho dễ bấm).</summary>
        public bool Contains(Vector2 point, float padding)
        {
            if (_collider == null) return false;
            Bounds b = _collider.bounds;
            b.Expand(padding * 2f);
            return point.x >= b.min.x && point.x <= b.max.x && point.y >= b.min.y && point.y <= b.max.y;
        }
    }
}
