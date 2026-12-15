using MaPhap.Stats;

namespace MaPhap.Elements
{
    /// <summary>
    /// Số liệu 5 hệ theo bản Hào chốt ngày 2026-12-11 (chỉ dùng khi tạo/cập nhật asset; sau đó chỉnh trong asset Element_*).
    /// Số có ghi "(tạm)" là Claude chọn vì bản của Hào chưa ghi, chờ Hào xác nhận.
    /// </summary>
    public static class ElementPresets
    {
        /// <summary>Tăng khi bảng số đổi, để tool cập nhật lại asset cũ.</summary>
        public const int DataVersion = 4;

        public static ElementCombat Combat(ElementType t) => t switch
        {
            // Kim: 15% chảy máu 4s, +25% sát thương chí mạng nhận vào, mỗi giây mất 10% Công Lực người đánh (tạm)
            ElementType.Kim => new ElementCombat(15, ElementEffectKind.Bleed, 4f, 25f, 10f, 0f),
            // Mộc: 15% trúng độc 4s, -25% Giáp, -30% hồi phục
            ElementType.Moc => new ElementCombat(15, ElementEffectKind.Poison, 4f, 25f, 30f, 0f),
            // Thủy: 12% đóng băng 1,5s, sau đó chậm 35% tốc chạy/tốc đánh 2,5s
            ElementType.Thuy => new ElementCombat(12, ElementEffectKind.Freeze, 1.5f, 35f, 0f, 2.5f),
            // Hỏa: 15% thiêu đốt 4s, mỗi giây 1,5% máu tối đa; Boss mỗi giây tối đa 200% Công Lực người đánh (tạm)
            ElementType.Hoa => new ElementCombat(15, ElementEffectKind.Burn, 4f, 1.5f, 200f, 0f),
            // Thổ: 15% choáng 1,2s, sau đó mất bay 2,5s (Hào đổi từ 12% sang 15%)
            _ => new ElementCombat(15, ElementEffectKind.Stun, 1.2f, 0f, 0f, 2.5f),
        };

        public static StatBonus Bonus(ElementType t) => t switch
        {
            ElementType.Kim => new StatBonus(0, 0, 0, 0, 0, damagePercent: 6),
            ElementType.Moc => new StatBonus(10, 0, 0, 0, 0),
            ElementType.Thuy => new StatBonus(0, 10, 0, 0, 0),
            ElementType.Hoa => new StatBonus(0, 5, 0, 0, 0, damagePercent: 4),
            _ => new StatBonus(5, 0, 0, 8, 0),
        };

        /// <summary>Đặc trưng Chiêu 1 theo bảng số liệu kỹ năng Hào duyệt 15/12.</summary>
        public static Skill1Trait Skill1(ElementType t)
        {
            Skill1Trait s = Skill1Trait.Neutral;
            switch (t)
            {
                case ElementType.Kim: s.KiCostPercent = 85; s.FinisherProcBonus = 10; break;
                case ElementType.Moc: s.LifeStealPercent = 3f; break;
                case ElementType.Thuy: s.HitSlowPercent = 10; s.HitSlowDuration = 1f; break;
                case ElementType.Hoa: s.SplashPixels = 24f; s.SplashPercent = 50f; break;
                default: s.FinisherKnockbackMultiplier = 2f; break;
            }
            return s;
        }    }
}
