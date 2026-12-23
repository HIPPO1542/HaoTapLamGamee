namespace MaPhap.Elements
{
    /// <summary>
    /// Tương khắc ngũ hành (tài liệu Co_Che_Tuong_Khac_Ngu_Hanh_v3 của Hào):
    /// Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim.
    /// Hệ khắc: +12% sát thương, +5% cơ hội hiệu ứng. Bị khắc đánh ngược: -10% sát thương.
    /// Không áp dụng lên Boss.
    /// </summary>
    public static class ElementCounter
    {
        public const int CounterDamagePercent = 12;
        public const int CounterProcBonus = 5;
        public const int CounteredDamagePercent = -10;

        /// <summary>Hệ mà <paramref name="a"/> khắc.</summary>
        public static ElementType Beats(ElementType a) => a switch
        {
            ElementType.Kim => ElementType.Moc,
            ElementType.Moc => ElementType.Tho,
            ElementType.Tho => ElementType.Thuy,
            ElementType.Thuy => ElementType.Hoa,
            _ => ElementType.Kim,
        };

        /// <summary>% sát thương cộng thêm (âm = bị giảm) khi hệ <paramref name="attacker"/> đánh hệ <paramref name="defender"/>.</summary>
        public static int DamagePercent(ElementType attacker, ElementType defender, bool targetIsBoss)
        {
            if (targetIsBoss) return 0;
            if (Beats(attacker) == defender) return CounterDamagePercent;
            if (Beats(defender) == attacker) return CounteredDamagePercent;
            return 0;
        }

        /// <summary>Điểm % cơ hội gây hiệu ứng cộng thêm khi đánh hệ bị khắc.</summary>
        public static int ProcBonus(ElementType attacker, ElementType defender, bool targetIsBoss) =>
            !targetIsBoss && Beats(attacker) == defender ? CounterProcBonus : 0;
    }
}