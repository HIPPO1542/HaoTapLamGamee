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
        /// <summary>Thủy: khiên nước, giảm sát thương nhận, tăng tốc chạy.</summary>
        WaterArmor = 2,
        /// <summary>Hỏa: đổi máu lấy KI và sát thương.</summary>
        InnerFire = 3,
        /// <summary>Thổ: khiên đá, tăng Giáp, dội sát thương.</summary>
        GoldenBody = 4,
    }

    /// <summary>Chỉ số ô 5 ở một cấp. Dùng thẳng số trong bảng, không nhân thêm hệ số sát thương theo cấp.</summary>
    [Serializable]
    public struct Skill5Level
    {
        [Tooltip("Kim: hệ số chí mạng khi có buff")] public float CritMultiplier;
        [Tooltip("Kim: điểm % chí mạng cộng thêm")] public float CritBonus;
        [Tooltip("Kim: % tốc đánh ô 1–2")] public int AttackSpeedPercent;
        [Tooltip("% Giáp gốc (âm = giảm)")] public int GiapPercent;
        [Tooltip("Mộc: % HP tối đa hồi ngay")] public float HealPercent;
        [Tooltip("Mộc: % HP tối đa hồi mỗi giây")] public float HealPerSecondPercent;
        [Tooltip("Thủy, Thổ: khiên theo % HP tối đa")] public float ShieldPercent;
        [Tooltip("Thủy: % giảm sát thương nhận")] public int ReducePercent;
        [Tooltip("Thủy: % tốc chạy của bản thân")] public int MoveSpeedPercent;
        [Tooltip("Hỏa: hồi % KI tối đa, một lần")] public float KiRestorePercent;
        [Tooltip("Hỏa: % sát thương gây ra")] public float DamagePercent;
        [Tooltip("Thổ: % sát thương dội lại người đánh")] public int ReflectPercent;
        [Tooltip("Phần của đồng đội: Kim tốc đánh, Thủy tốc chạy, Hỏa sát thương, Thổ giảm sát thương")] public float TeamPercent;
    }

    /// <summary>Chiêu ô 5 (hỗ trợ, sinh tồn) của một hệ, theo bảng cấp 1–7 trong docs/BUFF_O_5.md (chốt 17/12).</summary>
    [Serializable]
    public struct Skill5Trait
    {
        public string Name;
        public SupportKind Kind;
        [Tooltip("Giây")] public float Duration;
        [Tooltip("Hỏa: mất % HP hiện tại")] public float HpCostPercent;
        [Tooltip("Thổ: % KI tối đa hồi khi khiên đỡ đòn, tối đa 1 lần mỗi giây")] public float KiPercentPerBlock;
        [Tooltip("Thổ: số lần hồi KI tối đa mỗi lần dùng chiêu")] public int KiBlockLimit;
        [Tooltip("Bán kính chọn đồng đội lúc tung chiêu, pixel")] public float TeamRadius;
        [Tooltip("Cấp 1 → 7")] public Skill5Level[] Levels;

        public Skill5Level At(int level) =>
            Levels == null || Levels.Length == 0 ? default : Levels[Mathf.Clamp(level, 1, Levels.Length) - 1];

        public string Describe(int level)
        {
            Skill5Level v = At(level);
            string team = Kind switch
            {
                SupportKind.HealBarrier => "",
                SupportKind.KillingIntent => $"+{v.TeamPercent:0.#}% tốc đánh ô 1–2",
                SupportKind.InnerFire => $"+{v.TeamPercent:0.#}% sát thương",
                SupportKind.WaterArmor => $"xóa chậm, +{v.TeamPercent:0.#}% tốc chạy",
                _ => $"giảm {v.TeamPercent:0.#}% sát thương nhận",
            };
            return Solo(v) + (team.Length > 0 ? $". Đồng đội trong {TeamRadius:0} px: {team}" : "");
        }

        private string Solo(Skill5Level v) => Kind switch
        {
            SupportKind.KillingIntent => $"{Duration:0.#} giây: chí mạng ×{v.CritMultiplier:0.##}, +{v.CritBonus:0.#}% chí mạng, +{v.AttackSpeedPercent}% tốc đánh ô 1–2, {v.GiapPercent}% Giáp",
            SupportKind.HealBarrier => $"mình và đồng đội trong {TeamRadius:0} px: hồi ngay {v.HealPercent:0.##}% HP, thêm {v.HealPerSecondPercent:0.##}% mỗi giây trong {Duration:0.#} giây, xóa 1 hiệu ứng xấu",
            SupportKind.WaterArmor => $"{Duration:0.#} giây: khiên {v.ShieldPercent:0.#}% HP, giảm {v.ReducePercent}% sát thương nhận, xóa chậm, +{v.MoveSpeedPercent}% tốc chạy",
            SupportKind.InnerFire => $"mất {HpCostPercent:0}% HP hiện tại, hồi {v.KiRestorePercent:0.##}% KI một lần, +{v.DamagePercent:0.#}% sát thương trong {Duration:0.#} giây",
            _ => $"{Duration:0.#} giây: khiên {v.ShieldPercent:0.#}% HP, +{v.GiapPercent}% Giáp, dội lại {v.ReflectPercent}% sát thương (trừ Boss), khiên đỡ đòn hồi {KiPercentPerBlock:0.#}% KI, tối đa {KiBlockLimit} lần",
        };
    }
}
