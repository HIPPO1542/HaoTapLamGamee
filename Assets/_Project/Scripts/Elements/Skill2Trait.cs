using System;
using UnityEngine;

namespace MaPhap.Elements
{
    /// <summary>Chiêu ô 2 (tầm xa, một mục tiêu) của một hệ. Số cấp 1 theo bảng số liệu kỹ năng Hào duyệt 15/12.</summary>
    [Serializable]
    public struct Skill2Trait
    {
        public string Name;
        [Tooltip("% Công Lực mỗi viên")]
        public float DamagePercent;
        [Tooltip("Cộng thêm: hệ số này × Giáp hiện tại của người đánh (Thổ 30)")]
        public int GiapMultiplier;
        [Tooltip("Số viên mỗi lần bắn (Mộc 3)")]
        public int Count;
        [Tooltip("Góc quạt giữa viên đầu và viên cuối (độ)")]
        public float SpreadDegrees;
        [Tooltip("Tầm bay, pixel (32px = 1 ô)")]
        public float RangePixels;
        [Tooltip("Tốc độ bay, pixel/giây")]
        public float SpeedPixels;
        [Tooltip("Ném vòng cung xuống mục tiêu (Thổ)")]
        public bool Arc;
        [Tooltip("Nổ ở điểm cuối: trúng 1 mục tiêu gần nhất trong bán kính này, pixel (Hỏa 32)")]
        public float ExplodePixels;
        [Tooltip("% KI so với bảng chung (Kim 85)")]
        public int KiCostPercent;
        [Tooltip("Điểm % chí mạng riêng của chiêu (Kim 10)")]
        public int CritBonus;
        [Tooltip("Hệ số chí mạng của chiêu (Kim 2,5), 0 = mặc định 2")]
        public float CritMultiplier;
        [Tooltip("Tăng % sát thương khi mục tiêu đang Trúng độc (Mộc 30)")]
        public int BonusVsPoisoned;
        [Tooltip("Tăng % sát thương khi mục tiêu bị chậm hoặc đóng băng (Thủy 40)")]
        public int BonusVsSlowed;

        /// <summary>Mô tả ngắn cho tab Kỹ năng.</summary>
        public string Describe()
        {
            string dmg = Count > 1 ? $"{Count} viên × {DamagePercent:0}%" : $"{DamagePercent:0}%";
            string s = dmg + " Công Lực";
            if (GiapMultiplier > 0) s += $" + {GiapMultiplier} × Giáp";
            s += $", tầm {RangePixels:0} px";
            if (CritBonus > 0) s += $", +{CritBonus}% chí mạng, chí mạng ×{CritMultiplier:0.#}";
            if (BonusVsPoisoned > 0) s += $", +{BonusVsPoisoned}% nếu địch Trúng độc";
            if (BonusVsSlowed > 0) s += $", +{BonusVsSlowed}% nếu địch bị chậm hay đóng băng";
            if (ExplodePixels > 0) s += ", nổ tại điểm chạm";
            return s;
        }
    }
}
