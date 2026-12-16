using MaPhap.Stats;
using MaPhap.World;
using UnityEngine;

namespace MaPhap.Player
{
    /// <summary>
    /// Luật chết (tổng quan v3, mục 05): chết hiện bia mộ và lựa chọn hồi sinh. "Về nhà" miễn phí,
    /// về điểm an toàn với HP/KI đầy, giữ Tinh Lực/Tinh Năng. Hồi sinh tại chỗ tốn Vàng để sau này.
    /// Đang ở map khác thì chuyển về map Nhà.
    /// </summary>
    [RequireComponent(typeof(CharacterStatsComponent), typeof(Rigidbody2D))]
    public class PlayerRespawn : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private SpriteRenderer _tombstone;
        [Tooltip("Scene Nhà")]
        [SerializeField] private string _homeScene = "Map_Nha";

        private CharacterStats _stats;
        private Rigidbody2D _body;

        public bool TombstoneVisible => _tombstone != null && _tombstone.enabled;

        /// <summary>Tool Editor gán hình nhân vật và bia mộ.</summary>
        public void Setup(SpriteRenderer visual, SpriteRenderer tombstone)
        {
            _visual = visual;
            _tombstone = tombstone;
        }

        private void Awake()
        {
            _stats = GetComponent<CharacterStatsComponent>().Stats;
            _body = GetComponent<Rigidbody2D>();
            ShowTombstone(false);
        }

        private void OnEnable()
        {
            _stats.Died += OnDied;
            _stats.HpChanged += OnHpChanged;
        }

        private void OnDisable()
        {
            _stats.Died -= OnDied;
            _stats.HpChanged -= OnHpChanged;
        }

        /// <summary>Sống lại bằng cách nào thì bia mộ cũng phải mất.</summary>
        private void OnHpChanged(long hp, long max)
        {
            if (hp > 0 && TombstoneVisible) ShowTombstone(false);
        }

        private void OnDied() => ShowTombstone(true);

        /// <summary>Nút "Về nhà": miễn phí, chỉ dùng được khi đã chết.</summary>
        public bool GoHome()
        {
            if (!_stats.IsDead) return false;
            if (gameObject.scene.name != _homeScene)
            {
                if (!MapTravel.Go(GetComponent<PlayerMotor2D>(), _homeScene, null, true)) return false;
            }
            else
            {
                _body.linearVelocity = Vector2.zero;
                _body.position = transform.position = FindAnyObjectByType<MapInfo>().StartPosition;
            }
            ShowTombstone(false);
            _stats.RestoreAll();
            return true;
        }

        private void ShowTombstone(bool show)
        {
            if (_visual != null) _visual.enabled = !show;
            if (_tombstone != null) _tombstone.enabled = show;
        }
    }
}