namespace MaPhap.Elements
{
    /// <summary>
    /// Tương khắc ngũ hành (tài liệu Co_Che_Tuong_Khac_Ngu_Hanh_v3 của Hào):
    /// Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim.
    /// </summary>
    public static class ElementCounter
    {
        public static ElementType Beats(ElementType a) => a switch
        {
            ElementType.Kim => ElementType.Moc,
            ElementType.Moc => ElementType.Tho,
            ElementType.Tho => ElementType.Thuy,
            ElementType.Thuy => ElementType.Hoa,
            _ => ElementType.Kim,
        };

        /// <summary>% sát thương cộng thêm (âm = bị giảm) khi hệ <paramref name="attacker"/> đánh hệ <paramref name="defender"/>.</summary>
        public static int DamagePercent(ElementType attacker, ElementType defender, int strength)
        {
            if (Beats(attacker) == defender) return strength;
            if (Beats(defender) == attacker) return -strength;
            return 0;
        }
    }
}