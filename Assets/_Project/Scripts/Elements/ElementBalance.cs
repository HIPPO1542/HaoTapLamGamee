using MaPhap.Stats;

namespace MaPhap.Elements
{
    /// <summary>
    /// Thước đo cân bằng giữa các hệ: quy mọi thứ về "điểm" tương đương % sát thương Chiêu 1.
    /// Điểm = % sát thương + giá trị hiệu ứng + giá trị buff. Các hệ nên có điểm gần bằng nhau (mục tiêu 140).
    /// Trọng số là ước lượng ban đầu, sẽ chỉnh lại khi có quái và PK để chơi thử.
    /// </summary>
    public static class ElementBalance
    {
        public const float TargetScore = 140f;

        public static float EffectValue(in ElementCombat c) => c.Effect switch
        {
            ElementEffectKind.Burn => c.EffectPercent * 1.0f,                         // sát thương cộng thẳng
            ElementEffectKind.ArmorPierce => c.EffectPercent * 0.5f,                  // chỉ có lợi khi mục tiêu có Giáp
            ElementEffectKind.Slow => c.EffectPercent * c.EffectDuration * 0.444f,    // khống chế, giữ khoảng cách
            ElementEffectKind.Lifesteal => c.EffectPercent * 4f / 3f,                 // trụ lâu
            ElementEffectKind.Weaken => c.EffectPercent * c.EffectDuration * 0.667f,  // giảm sát thương nhận
            _ => 0f,
        };

        public static float BuffValue(in StatBonus b) =>
            b.HpPercent * 1.0f + b.KiPercent * 0.5f + b.CongLucPercent * 1.1f + b.GiapPercent * 0.5f + b.ChiMangFlat * 1.0f;

        public static float Score(in ElementCombat c, in StatBonus b) => c.DamagePercent + EffectValue(c) + BuffValue(b);
    }
}
