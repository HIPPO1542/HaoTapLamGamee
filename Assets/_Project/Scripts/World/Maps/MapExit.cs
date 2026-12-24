using MaPhap.Player;
using UnityEngine;

namespace MaPhap.World
{
    public enum MapExitKind
    {
        /// <summary>Mép trái/phải: đi hoặc bay tới là sang map.</summary>
        Side,
        /// <summary>Mép trên: bay tới là sang map.</summary>
        Top,
        /// <summary>Cửa giữa map: đứng trước cửa bấm S/↓ hoặc bấm chuột vào cửa.</summary>
        Door,
    }

    /// <summary>Lối sang map khác. Không có map đích thì chỉ hiện tên khi M1 lại gần.</summary>
    public class MapExit : MonoBehaviour
    {
        private const float SideReach = 0.6f;

        [SerializeField] private string _displayName;
        [SerializeField] private float _showRange = 2.5f;
        [SerializeField] private TextMesh _label;
        [SerializeField] private MapExitKind _kind = MapExitKind.Door;
        [Tooltip("Tên scene đích. Trống = chưa đi được")]
        [SerializeField] private string _targetScene;
        [Tooltip("Tên lối ra ở scene đích, nơi M1 xuất hiện")]
        [SerializeField] private string _targetExit;
        [Tooltip("M1 đứng ở đâu khi đến bằng lối này, tính từ vị trí lối")]
        [SerializeField] private Vector2 _arriveOffset;

        private PlayerMotor2D _player;
        private SpriteRenderer _gateArt;
        private bool _armed, _wasDown;

        public string DisplayName => _displayName;
        public bool LabelVisible => _label != null && _label.gameObject.activeSelf;
        public MapExitKind Kind => _kind;
        public string TargetScene => _targetScene;
        public string TargetExit => _targetExit;
        public Vector3 ArrivePosition => transform.position + (Vector3)_arriveOffset;

        public void Redirect(string label, string scene, string exit)
        {
            _displayName = label;
            if (_label) _label.text = label;
            _targetScene = scene;
            _targetExit = exit;
        }

        /// <summary>Tool Editor gán.</summary>
        public void Setup(string displayName, float showRange, TextMesh label, MapExitKind kind, string targetScene, string targetExit, Vector2 arriveOffset)
        {
            _displayName = displayName;
            _showRange = showRange;
            _label = label;
            _kind = kind;
            _targetScene = targetScene;
            _targetExit = targetExit;
            _arriveOffset = arriveOffset;
        }

        private void Start()
        {
            _player = FindAnyObjectByType<PlayerMotor2D>();
            if (name == "Exit_Cum2")
                foreach (var sprite in transform.root.GetComponentsInChildren<SpriteRenderer>())
                    if (sprite.name == "Cong_PhongAn") { _gateArt = sprite; break; }
            Show(false);
        }

        private void Update()
        {
            if (_player == null) return;
            Vector2 to = _player.transform.position - transform.position;
            bool near = _kind == MapExitKind.Top ? to.y > -_showRange : to.sqrMagnitude <= _showRange * _showRange;
            Show(near);
            if (_kind == MapExitKind.Top && near)
                _label.transform.position = new Vector3(_player.transform.position.x, transform.position.y + 0.4f, 0f);

            bool down = _player.Input != null && _player.Input.Move.y < -0.5f;
            bool pressed = down && !_wasDown;
            _wasDown = down;
            if (string.IsNullOrEmpty(_targetScene) || MapTravel.Busy) return;

            bool inside = Inside(to);
            if (!inside) _armed = true; // vừa đến bằng lối này thì phải bước ra rồi quay lại mới đi tiếp
            if (_kind == MapExitKind.Door ? near && pressed && _player.IsGrounded : inside && _armed)
            {
                bool moved = MapTravel.Go(_player, _targetScene, _targetExit);
                // Cửa tự động chỉ báo khóa một lần cho mỗi lần bước vào.
                if (!moved && !_player.IsDashing && (HiddenMaps.Find(_targetScene) != null || WorldAtlas.Number(_targetScene) is 13 or 18)) _armed = false;
            }
        }

        private bool Inside(Vector2 to)
        {
            switch (_kind)
            {
                case MapExitKind.Side: return Mathf.Abs(to.x) <= SideReach;
                case MapExitKind.Top: return to.y >= 0f;
                default: return false;
            }
        }

        internal bool Hit(Vector2 point)
        {
            if (LabelVisible && Contains(_label.GetComponent<MeshRenderer>().bounds, point)) return true;
            if (_gateArt && Contains(_gateArt.bounds, point)) return true;
            Vector2 d = point - (Vector2)transform.position;
            if (_kind == MapExitKind.Top) return LabelVisible && d.y >= -0.5f;
            return Mathf.Abs(d.x) <= 1.6f && d.y > -1.2f && d.y < 2.4f;
        }

        private static bool Contains(Bounds bounds, Vector2 point) =>
            bounds.Contains(new Vector3(point.x, point.y, bounds.center.z));

        internal bool TryEnter(PlayerMotor2D player)
        {
            Vector2 to = player.transform.position - transform.position;
            if (_kind == MapExitKind.Door ? to.sqrMagnitude > _showRange * _showRange : !Inside(to))
                return false;
            if (!string.IsNullOrEmpty(_targetScene) && !MapTravel.Go(player, _targetScene, _targetExit)
                && !player.IsDashing && (HiddenMaps.Find(_targetScene) != null || WorldAtlas.Number(_targetScene) is 13 or 18)) _armed = false;
            return true;
        }

        private void Show(bool visible)
        {
            if (_label != null && _label.gameObject.activeSelf != visible) _label.gameObject.SetActive(visible);
        }
    }
}
