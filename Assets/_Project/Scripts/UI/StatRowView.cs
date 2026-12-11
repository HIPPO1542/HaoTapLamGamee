using System;
using MaPhap.Stats;
using UnityEngine;
using UnityEngine.UI;

namespace MaPhap.UI
{
    /// <summary>Một dòng chỉ số trong tab Nhân vật: tên, giá trị gốc, giá cộng, nút +1/+10/+100.</summary>
    [Serializable]
    public class StatRowView
    {
        [SerializeField] private StatType _stat;
        [SerializeField] private Text _value;
        [SerializeField] private Text _cost;
        [SerializeField] private Button _add1;
        [SerializeField] private Button _add10;
        [SerializeField] private Button _add100;

        public StatType Stat => _stat;
        public Button Add1 => _add1;
        public Button Add10 => _add10;
        public Button Add100 => _add100;

        public StatRowView(StatType stat, Text value, Text cost, Button add1, Button add10, Button add100)
        {
            _stat = stat;
            _value = value;
            _cost = cost;
            _add1 = add1;
            _add10 = add10;
            _add100 = add100;
        }

        public void Refresh(CharacterStats s)
        {
            long v = s.GetBase(_stat);
            _value.text = _stat == StatType.ChiMang ? $"{v}%" : NumberFormat.Full(v);
            bool capped = v + StatUpgradeRules.Step(_stat) > s.CurrentCaps.Get(_stat);
            _cost.text = capped ? "Đã đạt giới hạn" : $"Cần {NumberFormat.Short(s.GetUpgradeCost(_stat))} TN";
            _add1.interactable = s.CanUpgrade(_stat, 1);
            _add10.interactable = s.CanUpgrade(_stat, 10);
            _add100.interactable = s.CanUpgrade(_stat, 100);
        }
    }
}
