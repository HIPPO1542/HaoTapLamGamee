using MaPhap.Stats;

namespace MaPhap.Elements
{
    /// <summary>
    /// Số liệu khởi tạo 5 hệ (chỉ dùng khi tạo asset lần đầu; sau đó chỉnh trong asset Element_*).
    /// Mỗi hệ một lối chơi, điểm cân bằng ~140 (xem ElementBalance).
    /// </summary>
    public static class ElementPresets
    {
        public static ElementCombat Combat(ElementType t) => t switch
        {
            ElementType.Hoa => new ElementCombat(115, ElementEffectKind.Burn, 20, 2f),          // dồn sát thương
            ElementType.Kim => new ElementCombat(110, ElementEffectKind.ArmorPierce, 40, 0f),   // phá Giáp, chí mạng
            ElementType.Tho => new ElementCombat(105, ElementEffectKind.Weaken, 15, 2f),        // đỡ đòn
            ElementType.Thuy => new ElementCombat(95, ElementEffectKind.Slow, 30, 1.5f),        // khống chế, bền KI
            _ => new ElementCombat(90, ElementEffectKind.Lifesteal, 15, 0f),                    // Mộc: hồi phục, trâu
        };

        public static StatBonus Bonus(ElementType t) => t switch
        {
            ElementType.Hoa => new StatBonus(0, 10, 0, 0, 0),
            ElementType.Kim => new StatBonus(0, 0, 5, 0, 3),
            ElementType.Tho => new StatBonus(15, 0, 0, 0, 0),
            ElementType.Thuy => new StatBonus(10, 30, 0, 0, 0),
            _ => new StatBonus(30, 0, 0, 0, 0),
        };
    }
}
