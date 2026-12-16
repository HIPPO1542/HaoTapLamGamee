using System;
using UnityEngine;

namespace MaPhap.Elements
{
    public enum SupportKind
    {
        /// <summary>Kim: tăng chí mạng và tốc đánh, đổi lấy Giáp.</summary>
        KillingIntent = 0,
        /// <summary>Mộc: kết giới hồi máu, xóa hiệu ứng xấu.</summary>
        HealBarrier = 1,
        /// <summary>Thủy: khiên nước và giảm sát thương nhận.</summary>
        WaterArmor = 2,
        /// <summary>Hỏa: đổi máu lấy KI và sát thương.</summary>
        InnerFire = 3,
        /// <summary>Thổ: khiên đá, tăng Giáp, dội sát thương.</summary>
        GoldenBody = 4,
    }

    /// <summary>Chiêu ô 5 (hỗ trợ, sinh tồn) của một hệ. Số cấp 1 theo bảng số liệu kỹ năng Hào duyệt 15/12.</summary>
    [Serializable]
    public struct Skill5Trait
    {
        public string Name;
        public SupportKind Kind;
        [Tooltip("Giây")] public float Duration;
        [Tooltip("Kim: hệ số chí mạng khi có buff")] public float CritMultiplier;
        [Tooltip("Kim: điểm % chí mạng cộng thêm")] public int CritBonus;
        [Tooltip("Kim: % tốc đánh ô 1–2")] public int AttackSpeedPercent;
        [Tooltip("% Giáp gốc (âm = giảm)")] public int GiapPercent;
        [Tooltip("Mộc: bán kính chọn người nhận hồi máu, pixel")] public float RadiusPixels;
        [Tooltip("Mộc: % HP tối đa hồi ngay")] public float HealPercent;
        [Tooltip("Mộc: % HP tối đa hồi mỗi giây")] public float HealPerSecondPercent;
        [Tooltip("Thủy, Thổ: khiên theo % HP tối đa")] public float ShieldPercent;
        [Tooltip("Thủy: % giảm sát thương nhận")] public int ReducePercent;
        [Tooltip("Hỏa: mất % HP hiện tại")] public float HpCostPercent;
        [Tooltip("Hỏa: hồi % KI tối đa")] public float KiRestorePercent;
        [Tooltip("Hỏa: % sát thương gây ra")] public int DamagePercent;
        [Tooltip("Thổ: % sát thương dội lại người đánh")] public int ReflectPercent;
        [Tooltip("Thổ: % KI tối đa hồi mỗi lần khiên đỡ đòn")] public int KiPercentPerBlock;

        public float TeamRadius;
        public int TeamPercent;

        public string Describe()
        {
            string share = Kind switch
            {
                SupportKind.KillingIntent => "tốc đánh",
                SupportKind.InnerFire => "sát thương",
                SupportKind.WaterArmor => "tốc chạy, xóa chậm",
                _ => "giảm sát thương nhận",
            };
            return SoloDescription() + (TeamPercent > 0 ? $". Đồng đội trong {TeamRadius}px nhận {TeamPercent}% {share}." : "");
        }

        private string SoloDescription() => Kind switch
        {
            SupportKind.KillingIntent => $"{Duration:0.#} giây: chí mạng ×{CritMultiplier:0.#}, +{CritBonus}% chí mạng, +{AttackSpeedPercent}% tốc đánh ô 1–2, {GiapPercent}% Giáp",
            SupportKind.HealBarrier => $"chọn đồng đội trong {RadiusPixels:0} px khi tung chiêu, hồi ngay {HealPercent:0}% HP, thêm {HealPerSecondPercent:0}% mỗi giây trong {Duration:0.#} giây, xóa 1 hiệu ứng xấu",
            SupportKind.WaterArmor => $"{Duration:0.#} giây: khiên {ShieldPercent:0}% HP, giảm {ReducePercent}% sát thương nhận",
            SupportKind.InnerFire => $"mất {HpCostPercent:0}% HP hiện tại, hồi {KiRestorePercent:0}% KI, +{DamagePercent}% sát thương trong {Duration:0.#} giây",
            _ => $"{Duration:0.#} giây: khiên {ShieldPercent:0}% HP, +{GiapPercent}% Giáp, dội lại {ReflectPercent}% sát thương, mỗi lần khiên đỡ hồi {KiPercentPerBlock}% KI",
        };
    }
}
