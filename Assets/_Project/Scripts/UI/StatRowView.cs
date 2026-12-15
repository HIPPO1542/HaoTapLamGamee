using System;
using MaPhap.Stats;
using UnityEngine;
using UnityEngine.UI;

namespace MaPhap.UI
{
    /// <summary>
    /// Một dòng chỉ số trong mục Tiềm năng: dòng 1 "Tên: giá trị", dòng 2 "+20 HP cần 1.200 TN",
    /// nút "+" bên phải mở bảng cộng điểm (+1/+10/+100).
    /// </summary>
    [Serializable]
    public class StatRowView
    {
        [SerializeField] private StatType _stat;
        [SerializeField] private string _label;
        [SerializeField] private Text _value;
        [SerializeField] private Text _info;
        [SerializeField] private Button _open;

        public StatType Stat => _stat;
        public string Label => _label;
        public Button Open => _open;
        public string ValueText => _value != null ? _value.text : "";
        public string InfoText => _info != null ? _info.text : "";

        public StatRowView(StatType stat, string label, Text value, Text info, Button open)
        {
            _stat = stat;
            _label = label;
            _value = value;
            _info = info;
            _open = open;
        }

        public void Refresh(CharacterStats s)
        {
            long v = s.GetBase(_stat);
            long total = s.GetTotal(_stat);
            _value.text = total == v
                ? $"{_label}: {FormatValue(_stat, v)}"
                : $"{_label}: {FormatValue(_stat, v)}   (+{FormatValue(_stat, total - v)} từ hệ)";
            bool capped = v + StatUpgradeRules.Step(_stat) > s.CurrentCaps.Get(_stat);
            _info.text = capped
                ? "Đã đạt giới hạn, cần Đột phá"
                : $"{FormatGain(_stat, 1)} cần {NumberFormat.Full(s.GetUpgradeCost(_stat))} Tinh Năng (trần {FormatValue(_stat, s.CurrentCaps.Get(_stat))})";
        }

        public static string FormatValue(StatType stat, long v) =>
            stat == StatType.ChiMang ? $"{v}%" : NumberFormat.Full(v);

        /// <summary>"+20 HP", "+200 KI", "+1 Sức đánh", "+1% Chí Mạng".</summary>
        public static string FormatGain(StatType stat, int count)
        {
            long amount = StatUpgradeRules.Step(stat) * count;
            return stat switch
            {
                StatType.Hp => $"+{NumberFormat.Full(amount)} HP",
                StatType.Ki => $"+{NumberFormat.Full(amount)} KI",
                StatType.CongLuc => $"+{NumberFormat.Full(amount)} Sức đánh",
                StatType.Giap => $"+{NumberFormat.Full(amount)} Giáp",
                _ => $"+{NumberFormat.Full(amount)}% Chí Mạng",
            };
        }
    }
}
