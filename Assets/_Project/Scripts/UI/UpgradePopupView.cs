using System;
using MaPhap.Stats;
using UnityEngine;
using UnityEngine.UI;

namespace MaPhap.UI
{
    /// <summary>Bảng nhỏ cộng điểm một chỉ số: tiêu đề, thông tin, 3 nút +1/+10/+100 (ghi rõ giá), nút Đóng.</summary>
    [Serializable]
    public class UpgradePopupView
    {
        public static readonly int[] Counts = { 1, 10, 100 };

        [SerializeField] private GameObject _root;
        [SerializeField] private Text _title;
        [SerializeField] private Text _info;
        [SerializeField] private Button[] _buttons;
        [SerializeField] private Text[] _buttonTexts;
        [SerializeField] private Button _close;

        public GameObject Root => _root;
        public bool IsOpen => _root != null && _root.activeSelf;
        public Button Close => _close;
        public Button GetButton(int index) => _buttons[index];
        public string GetButtonText(int index) => _buttonTexts[index].text;

        public UpgradePopupView(GameObject root, Text title, Text info, Button[] buttons, Text[] buttonTexts, Button close)
        {
            _root = root;
            _title = title;
            _info = info;
            _buttons = buttons;
            _buttonTexts = buttonTexts;
            _close = close;
        }

        public void SetOpen(bool open)
        {
            if (_root != null) _root.SetActive(open);
        }

        public void Refresh(CharacterStats s, StatType stat, string label)
        {
            _title.text = $"Cộng {label}";
            _info.text = $"Hiện có: {StatRowView.FormatValue(stat, s.GetBase(stat))}     Tinh Năng: {NumberFormat.Full(s.TinhNang)}";
            for (int i = 0; i < _buttons.Length; i++)
            {
                int n = Counts[i];
                bool can = s.CanUpgrade(stat, n);
                long cost = s.GetUpgradeCost(stat, n);
                long next = s.GetBase(stat) + StatUpgradeRules.Step(stat) * n;
                string price = next > s.CurrentCaps.Get(stat) ? "vượt giới hạn" : $"{NumberFormat.Short(cost)} TN";
                _buttonTexts[i].text = $"{StatRowView.FormatGain(stat, n)}   ({price})";
                _buttons[i].interactable = can;
            }
        }
    }
}
