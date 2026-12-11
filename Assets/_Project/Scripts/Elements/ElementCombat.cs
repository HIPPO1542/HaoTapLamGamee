using System;
using UnityEngine;

namespace MaPhap.Elements
{
    public enum ElementEffectKind
    {
        None = 0,
        /// <summary>Kim — Chảy máu: tăng sát thương chí mạng nhận vào, mất máu vật lý mỗi giây.</summary>
        Bleed = 10,
        /// <summary>Mộc — Trúng độc: giảm Giáp và giảm hồi phục.</summary>
        Poison = 11,
        /// <summary>Thủy — Đóng băng: tê cứng, hết băng thì chậm tốc chạy và tốc đánh.</summary>
        Freeze = 12,
        /// <summary>Hỏa — Thiêu đốt: mỗi giây mất % máu tối đa (giới hạn với Boss).</summary>
        Burn = 13,
        /// <summary>Thổ — Choáng: không cử động, không dùng kỹ năng; hết choáng thì mất bay một lúc.</summary>
        Stun = 14,
    }

    /// <summary>Hiệu ứng hệ gây lên mục tiêu khi đánh trúng. Chỉnh trong asset Element_*.</summary>
    [Serializable]
    public struct ElementCombat
    {
        [Tooltip("% cơ hội gây hiệu ứng mỗi lần đánh trúng")]
        [Range(0, 100)] public int ProcChance;
        public ElementEffectKind Effect;
        [Tooltip("Thời gian hiệu ứng chính (giây)")]
        public float Duration;
        [Tooltip("Chảy máu: % sát thương chí mạng nhận thêm. Trúng độc: % giảm Giáp. Đóng băng: % chậm sau băng. Thiêu đốt: % máu tối đa mỗi giây")]
        public float Value1;
        [Tooltip("Chảy máu: sát thương mỗi giây = % Công Lực người đánh. Trúng độc: % giảm hồi phục. Thiêu đốt: với Boss mỗi giây tối đa = % Công Lực người đánh")]
        public float Value2;
        [Tooltip("Đóng băng: thời gian bị chậm sau băng. Choáng: thời gian mất bay sau choáng (giây)")]
        public float AfterDuration;

        public ElementCombat(int procChance, ElementEffectKind effect, float duration, float value1, float value2, float afterDuration)
        {
            ProcChance = procChance;
            Effect = effect;
            Duration = duration;
            Value1 = value1;
            Value2 = value2;
            AfterDuration = afterDuration;
        }

        public string EffectName => Effect switch
        {
            ElementEffectKind.Bleed => "Chảy máu",
            ElementEffectKind.Poison => "Trúng độc",
            ElementEffectKind.Freeze => "Đóng băng",
            ElementEffectKind.Burn => "Thiêu đốt",
            ElementEffectKind.Stun => "Choáng",
            _ => "Không",
        };

        /// <summary>Mô tả hiệu ứng cho giao diện.</summary>
        public string DescribeEffect() => Effect switch
        {
            ElementEffectKind.Bleed => $"Chảy máu {Duration:0.#}s: +{Value1:0.#}% sát thương chí mạng nhận vào, mỗi giây mất máu vật lý {Value2:0.#}% Công Lực người đánh",
            ElementEffectKind.Poison => $"Trúng độc {Duration:0.#}s: -{Value1:0.#}% Giáp, -{Value2:0.#}% hồi phục",
            ElementEffectKind.Freeze => $"Đóng băng {Duration:0.#}s, sau đó chậm {Value1:0.#}% tốc chạy và tốc đánh trong {AfterDuration:0.#}s",
            ElementEffectKind.Burn => $"Thiêu đốt {Duration:0.#}s: mỗi giây mất {Value1:0.#}% máu tối đa (Boss có giới hạn)",
            ElementEffectKind.Stun => $"Choáng {Duration:0.#}s, sau đó mất khả năng bay {AfterDuration:0.#}s",
            _ => "Không",
        };
    }
}
