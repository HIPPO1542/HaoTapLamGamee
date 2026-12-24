#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;

namespace MaPhap.Player
{
    [RequireComponent(typeof(CharacterEquipment))]
    public sealed class CharacterDemo : MonoBehaviour
    {
        private CharacterEquipment _equipment;
        private bool _show;
        private int _index;
        private bool? _flip;

        private void Awake() => _equipment = GetComponent<CharacterEquipment>();

        private void Update()
        {
            var keys = Keyboard.current;
            if (keys == null) return;
            if (keys.f2Key.wasPressedThisFrame)
            {
                if (_show) { Close(); return; }
                _show = true;
                Apply();
            }
            if (!_show) return;
            if (keys.f3Key.wasPressedThisFrame)
            {
                _index = (_index + 1) % 8;
                Apply();
            }
            if (keys.f4Key.wasPressedThisFrame)
            {
                _flip = _flip == null ? true : _flip.Value ? false : (bool?)null;
                Apply();
            }
            if (keys.f5Key.wasPressedThisFrame) _equipment.TogglePreviewItem(105);
            if (keys.zKey.wasPressedThisFrame) _equipment.TogglePreviewItem(100);
            if (keys.xKey.wasPressedThisFrame) _equipment.TogglePreviewItem(103);
            if (keys.cKey.wasPressedThisFrame) _equipment.TogglePreviewItem(101);
            if (keys.vKey.wasPressedThisFrame) _equipment.TogglePreviewItem(102);
            if (keys.bKey.wasPressedThisFrame) _equipment.TogglePreviewItem(104);
        }

        private void Apply() => _equipment.Preview(true, _index == 0 ? null : (CharPose?)(_index - 1), _flip);

        private void OnDisable()
        {
            if (_show && _equipment) Close();
        }

        private void Close()
        {
            _show = false;
            _index = 0;
            _flip = null;
            _equipment.Preview(false, null, null);
        }

        private GUIStyle _hint;

        private void OnGUI()
        {
            if (!_show) return;
            _hint ??= new GUIStyle(GUI.skin.box) { font = UI.GameUiTheme.Regular, fontSize = UI.GameUiTheme.Tag,
                normal = { textColor = UI.GameUiTheme.Ivory } };
            GUI.Box(new Rect(10, 105, 470, 57),
                $"F2 Đóng   F3 {(_index == 0 ? "Tự động" : _equipment.CurrentPose.ToString())}   F4 Đổi hướng\n" +
                "Z Mặt   X Tóc   C Áo   V Quần   B Ngọc bội   F5 Trang phục", _hint);
        }
    }
}
#endif
