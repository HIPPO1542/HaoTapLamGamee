using MaPhap.Player;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>
    /// Lối sang map khác. Map đích chưa có thì chỉ hiện tên khi M1 lại gần; chuyển map làm ở bước dựng map kế tiếp.
    /// </summary>
    public class MapExit : MonoBehaviour
    {
        [SerializeField] private string _displayName;
        [SerializeField] private float _showRange = 2.5f;
        [SerializeField] private TextMesh _label;

        private Transform _player;

        public string DisplayName => _displayName;
        public bool LabelVisible => _label != null && _label.gameObject.activeSelf;

        /// <summary>Tool Editor gán.</summary>
        public void Setup(string displayName, float showRange, TextMesh label)
        {
            _displayName = displayName;
            _showRange = showRange;
            _label = label;
        }

        private void Start()
        {
            var motor = FindAnyObjectByType<PlayerMotor2D>();
            if (motor != null) _player = motor.transform;
            Show(false);
        }

        private void Update()
        {
            if (_player != null) Show(((Vector2)(_player.position - transform.position)).sqrMagnitude <= _showRange * _showRange);
        }

        private void Show(bool visible)
        {
            if (_label != null && _label.gameObject.activeSelf != visible) _label.gameObject.SetActive(visible);
        }
    }
}
