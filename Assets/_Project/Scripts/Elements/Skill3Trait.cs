using System;
using UnityEngine;

namespace MaPhap.Elements
{
    public enum DashKind
    {
        /// <summary>Kim: lướt xuyên địch, tàn ảnh kiếm chém lại đường lướt.</summary>
        AfterImage = 0,
        /// <summary>Mộc: dây leo kéo theo hướng bấm, giữ xuống thì bật lùi.</summary>
        Vine = 1,
        /// <summary>Thủy: miễn làm chậm.</summary>
        Water = 2,
        /// <summary>Hỏa: đốt địch trên đường lướt.</summary>
        FireTrail = 3,
        /// <summary>Thổ: lặn đất lao tới mục tiêu rồi húc.</summary>
        Burrow = 4,
    }

    /// <summary>Chiêu ô 3 (cơ động) của một hệ. Số cấp 1 theo bảng số liệu kỹ năng Hào duyệt 15/12.</summary>
    [Serializable]
    public struct Skill3Trait
    {
        public string Name;
        public DashKind Kind;
        [Tooltip("Quãng lướt, pixel (32px = 1 ô)")] public float DistancePixels;
        [Tooltip("Mộc: quãng bật lùi, pixel")] public float BackPixels;
        [Tooltip("Thời gian lướt, giây")] public float Duration;
        [Tooltip("% Công Lực: tàn ảnh (Kim), mỗi nhịp cháy (Hỏa), cú húc (Thổ)")] public float DamagePercent;
        [Tooltip("Kim: tàn ảnh ra đòn sau bao lâu, giây")] public float Delay;
        [Tooltip("Hỏa: thời gian cháy, giây")] public float TrailDuration;
        [Tooltip("Hỏa: nhịp cháy, giây")] public float TrailInterval;
        [Tooltip("Thổ: hất lùi, pixel")] public float KnockbackPixels;
        [Tooltip("Thủy: miễn chậm thêm bao lâu sau khi lướt, giây")] public float SlowImmuneAfter;

        public float ShotRange;
        public float ShotPercent;
        public int UtilityPercent;
        public float UtilitySeconds;

        public string Describe()
        {
            string effect = Kind switch
            {
                DashKind.AfterImage => $"giảm {UtilityPercent}% Giáp địch {UtilitySeconds}s",
                DashKind.Vine => $"hồi {UtilityPercent}% HP cho người có tỉ lệ máu thấp nhất gần mình",
                DashKind.Water => $"làm chậm {UtilityPercent}% trong {UtilitySeconds}s",
                DashKind.FireTrail => $"+{UtilityPercent}% sát thương nếu địch chậm, bị khống chế hoặc vỡ giáp",
                _ => $"khiêu khích {UtilitySeconds}s",
            };
            return $"Đứng yên bắn {ShotRange}px, {ShotPercent}% Công Lực, {effect}. Giữ hướng hoặc không có địch để lướt. " + DashDescription();
        }

        private string DashDescription() => Kind switch
        {
            DashKind.AfterImage => $"lướt {DistancePixels:0} px xuyên địch, sau {Delay:0.#} giây tàn ảnh kiếm chém lại đường lướt {DamagePercent:0}% Công Lực",
            DashKind.Vine => $"dây leo kéo {DistancePixels:0} px theo hướng đang bấm, giữ S/↓ thì bật lùi {BackPixels:0} px",
            DashKind.Water => $"lướt {DistancePixels:0} px, miễn làm chậm khi lướt và {SlowImmuneAfter:0.#} giây sau",
            DashKind.FireTrail => $"lướt {DistancePixels:0} px, đốt địch trên đường lướt trong {TrailDuration:0.#} giây, {DamagePercent:0}% Công Lực mỗi {TrailInterval:0.#} giây",
            _ => $"lặn đất lao tới mục tiêu trong {DistancePixels:0} px, húc {DamagePercent:0}% Công Lực và hất {KnockbackPixels:0} px",
        };
    }
}
