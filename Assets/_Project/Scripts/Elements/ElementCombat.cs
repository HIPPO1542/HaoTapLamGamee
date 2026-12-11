using System;
using UnityEngine;

namespace MaPhap.Elements
{
    public enum ElementEffectKind
    {
        None = 0,
        /// <summary>Hỏa: đốt thêm X% sát thương đòn đánh, chia đều trong N giây, bỏ qua Giáp.</summary>
        Burn = 1,
        /// <summary>Kim: bỏ qua X% Giáp mục tiêu.</summary>
        ArmorPierce = 2,
        /// <summary>Thủy: mục tiêu chạy chậm X% trong N giây.</summary>
        Slow = 3,
        /// <summary>Mộc: hồi HP bằng X% sát thương gây ra.</summary>
        Lifesteal = 4,
        /// <summary>Thổ: mục tiêu gây ít hơn X% sát thương trong N giây.</summary>
        Weaken = 5,
    }

    /// <summary>Số liệu chiến đấu của một hệ khi dùng Chiêu 1. Chỉnh trong asset Element_*.</summary>
    [Serializable]
    public struct ElementCombat
    {
        [Tooltip("% sát thương Chiêu 1 so với mức gốc của kỹ năng (100 = giữ nguyên)")]
        public int DamagePercent;
        public ElementEffectKind Effect;
        [Tooltip("Độ mạnh hiệu ứng (%): đốt % sát thương, xuyên % Giáp, chậm %, hút %, yếu %")]
        public int EffectPercent;
        [Tooltip("Thời gian hiệu ứng (giây), dùng cho Đốt, Làm chậm, Làm yếu")]
        public float EffectDuration;

        public ElementCombat(int damagePercent, ElementEffectKind effect, int effectPercent, float effectDuration)
        {
            DamagePercent = damagePercent;
            Effect = effect;
            EffectPercent = effectPercent;
            EffectDuration = effectDuration;
        }

        /// <summary>Mô tả hiệu ứng cho giao diện.</summary>
        public string DescribeEffect() => Effect switch
        {
            ElementEffectKind.Burn => $"Đốt {EffectPercent}% sát thương trong {EffectDuration:0.#} giây (bỏ qua Giáp)",
            ElementEffectKind.ArmorPierce => $"Xuyên {EffectPercent}% Giáp",
            ElementEffectKind.Slow => $"Làm chậm {EffectPercent}% trong {EffectDuration:0.#} giây",
            ElementEffectKind.Lifesteal => $"Hồi HP bằng {EffectPercent}% sát thương gây ra",
            ElementEffectKind.Weaken => $"Mục tiêu giảm {EffectPercent}% sát thương trong {EffectDuration:0.#} giây",
            _ => "Không",
        };
    }
}
