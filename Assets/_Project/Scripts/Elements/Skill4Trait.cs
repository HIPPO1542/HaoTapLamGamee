using System;
using UnityEngine;

namespace MaPhap.Elements
{
    public enum AreaKind
    {
        /// <summary>Kim: dải kim châm phía trước.</summary>
        NeedleStrip = 0,
        /// <summary>Mộc: vùng bào tử, đốt máu địch và hồi máu phe mình.</summary>
        SporeField = 1,
        /// <summary>Thủy: trận băng làm chậm, đứng lâu thì đóng băng.</summary>
        FrostField = 2,
        /// <summary>Hỏa: nổ lớn rồi cháy tiếp.</summary>
        Explosion = 3,
        /// <summary>Thổ: địa chấn kéo quái, khiêu khích, tự giảm sát thương nhận.</summary>
        Quake = 4,
    }

    /// <summary>Chiêu ô 4 (diện rộng) của một hệ. Số cấp 1 theo bảng số liệu kỹ năng Hào duyệt 15/12.</summary>
    [Serializable]
    public struct Skill4Trait
    {
        public string Name;
        public AreaKind Kind;
        [Tooltip("Bán kính vùng, pixel (32px = 1 ô)")] public float RadiusPixels;
        [Tooltip("Kim: dải dài × cao, pixel")] public Vector2 StripPixels;
        [Tooltip("Vùng tồn tại, giây")] public float Duration;
        [Tooltip("Mỗi nhịp, giây")] public float Interval;
        [Tooltip("% Công Lực ngay khi ra chiêu")] public float BurstPercent;
        [Tooltip("% Công Lực mỗi nhịp")] public float TickPercent;
        [Tooltip("Mộc: % HP tối đa hồi cho phe mình mỗi nhịp")] public float HealPercent;
        [Tooltip("Thủy: % chậm khi đứng trong vùng")] public int SlowPercent;
        [Tooltip("Thủy: đứng liên tục bao lâu thì đóng băng, giây")] public float FreezeAfter;
        [Tooltip("Thủy: đóng băng bao lâu, giây")] public float FreezeDuration;
        [Tooltip("Hỏa: nổ ở mục tiêu trong tầm này, không có thì nổ quanh mình, pixel")] public float CastRangePixels;
        [Tooltip("Thổ: kéo quái lại gần, pixel")] public float PullPixels;
        [Tooltip("Thổ: khiêu khích và giảm sát thương nhận bao lâu, giây")] public float TauntDuration;
        [Tooltip("Thổ: % giảm sát thương nhận")] public int SelfReducePercent;
        [Tooltip("% KI so với bảng chung (Mộc 120)")] public int KiCostPercent;

        public string Describe() => Kind switch
        {
            AreaKind.NeedleStrip => $"dải kim {StripPixels.x:0} × {StripPixels.y:0} px phía trước trong {Duration:0.#} giây, {Mathf.RoundToInt(Duration / Interval)} nhịp × {TickPercent:0}% Công Lực",
            AreaKind.SporeField => $"vùng {RadiusPixels:0} px trong {Duration:0.#} giây, mỗi {Interval:0.#} giây địch chịu {TickPercent:0}% Công Lực, phe mình hồi {HealPercent:0.#}% HP",
            AreaKind.FrostField => $"trận băng {RadiusPixels:0} px trong {Duration:0.#} giây, {TickPercent:0}% Công Lực mỗi {Interval:0.#} giây, chậm {SlowPercent}%, đứng {FreezeAfter:0.#} giây thì đóng băng",
            AreaKind.Explosion => $"nổ {RadiusPixels:0} px {BurstPercent:0}% Công Lực, cháy tiếp {Duration:0.#} giây {TickPercent:0}% mỗi {Interval:0.#} giây",
            _ => $"địa chấn {RadiusPixels:0} px {BurstPercent:0}% Công Lực, kéo quái {PullPixels:0} px, khiêu khích và giảm {SelfReducePercent}% sát thương nhận {TauntDuration:0.#} giây",
        };
    }
}
