using System;
using UnityEngine;

namespace MaPhap.Elements
{
    /// <summary>Đặc trưng Chiêu 1 (tay không) theo hệ. Sát thương gốc 5 hệ như nhau (100/100/150%).</summary>
    [Serializable]
    public struct Skill1Trait
    {
        [Tooltip("% KI so với bảng chung (Kim 85)")]
        public int KiCostPercent;
        [Tooltip("Điểm % cơ hội hiệu ứng cộng thêm ở đòn 3 (Kim 10)")]
        public int FinisherProcBonus;
        [Tooltip("% sát thương gây ra hồi thành máu (Mộc 3)")]
        public float LifeStealPercent;
        [Tooltip("Mỗi đòn trúng làm chậm % (Thủy 10), không cộng dồn")]
        public int HitSlowPercent;
        public float HitSlowDuration;
        [Tooltip("Lan thêm phía sau mục tiêu, pixel (Hỏa 24)")]
        public float SplashPixels;
        [Tooltip("% sát thương phần lan (Hỏa 50)")]
        public float SplashPercent;
        [Tooltip("Nhân quãng đẩy lùi đòn 3 (Thổ 2)")]
        public float FinisherKnockbackMultiplier;

        public static Skill1Trait Neutral => new Skill1Trait { KiCostPercent = 100, FinisherKnockbackMultiplier = 1f };

        /// <summary>Mô tả ngắn cho tab Kỹ năng.</summary>
        public string Describe()
        {
            if (FinisherProcBonus > 0) return $"đòn 3 +{FinisherProcBonus}% cơ hội hiệu ứng" + (KiCostPercent < 100 ? $", tốn ít hơn {100 - KiCostPercent}% KI" : "");
            if (LifeStealPercent > 0) return $"hút máu {LifeStealPercent:0.#}% sát thương";
            if (HitSlowPercent > 0) return $"mỗi đòn làm chậm {HitSlowPercent}% trong {HitSlowDuration:0.#}s";
            if (SplashPixels > 0) return $"lan {SplashPixels:0} px sau mục tiêu, {SplashPercent:0}% sát thương";
            if (FinisherKnockbackMultiplier > 1f) return $"đòn 3 đẩy lùi gấp {FinisherKnockbackMultiplier:0.#}";
            return "";
        }
    }
}