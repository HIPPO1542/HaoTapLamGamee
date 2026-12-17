using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Elements
{
    /// <summary>
    /// Số liệu 5 hệ theo bản Hào chốt ngày 2026-12-11 (chỉ dùng khi tạo/cập nhật asset; sau đó chỉnh trong asset Element_*).
    /// Số có ghi "(tạm)" là Claude chọn vì bản của Hào chưa ghi, chờ Hào xác nhận.
    /// </summary>
    public static class ElementPresets
    {
        /// <summary>Tăng khi bảng số đổi, để tool cập nhật lại asset cũ.</summary>
        public const int DataVersion = 10;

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
        }

        /// <summary>Chiêu ô 2 theo bảng số liệu kỹ năng Hào duyệt 15/12. Tốc độ bay của Mộc, Hỏa, Thổ là số tạm (bảng chưa ghi).</summary>
        public static Skill2Trait Skill2(ElementType t) => t switch
        {
            ElementType.Kim => new Skill2Trait
            {
                Name = "Xuyên Tâm Chỉ", DamagePercent = 300f, Count = 1, RangePixels = 320f, SpeedPixels = 800f,
                KiCostPercent = 85, CritBonus = 10, CritMultiplier = 2.5f,
            },
            ElementType.Moc => new Skill2Trait
            {
                Name = "Độc Châm Liên Xạ", DamagePercent = 90f, Count = 3, SpreadDegrees = 15f, RangePixels = 224f, SpeedPixels = 700f,
                KiCostPercent = 100, BonusVsPoisoned = 30,
            },
            ElementType.Thuy => new Skill2Trait
            {
                Name = "Thủy Tiễn Xoáy", DamagePercent = 280f, Count = 1, RangePixels = 288f, SpeedPixels = 700f,
                KiCostPercent = 100, BonusVsSlowed = 40,
            },
            ElementType.Hoa => new Skill2Trait
            {
                Name = "Hỏa Cầu Nén", DamagePercent = 340f, Count = 1, RangePixels = 256f, SpeedPixels = 600f,
                KiCostPercent = 100, ExplodePixels = 32f,
            },
            _ => new Skill2Trait
            {
                Name = "Phi Thạch Kích", DamagePercent = 200f, GiapMultiplier = 30, Count = 1, RangePixels = 192f, SpeedPixels = 480f,
                Arc = true, KiCostPercent = 100,
            },
        };

        /// <summary>Chiêu ô 3 theo bảng Hào duyệt 15/12. Thời gian lướt là số tạm (bảng chưa ghi).</summary>
        public static Skill3Trait Skill3(ElementType t) => t switch
        {
            ElementType.Kim => new Skill3Trait { Name = "Ảnh Kim Độn", Kind = DashKind.AfterImage, DistancePixels = 160f, Duration = 0.16f, DamagePercent = 120f, Delay = 0.3f, ShotRange = 192, ShotPercent = 135, UtilityPercent = 15, UtilitySeconds = 3 },
            ElementType.Moc => new Skill3Trait { Name = "Lướt Dây Leo", Kind = DashKind.Vine, DistancePixels = 192f, BackPixels = 96f, Duration = 0.28f, ShotRange = 192, ShotPercent = 90, UtilityPercent = 4, UtilitySeconds = 0 },
            ElementType.Thuy => new Skill3Trait { Name = "Thủy Lưu Bộ", Kind = DashKind.Water, DistancePixels = 144f, Duration = 0.22f, SlowImmuneAfter = 0.5f, ShotRange = 192, ShotPercent = 95, UtilityPercent = 35, UtilitySeconds = 2 },
            ElementType.Hoa => new Skill3Trait { Name = "Hỏa Diệm Xung", Kind = DashKind.FireTrail, DistancePixels = 128f, Duration = 0.2f, DamagePercent = 15f, TrailDuration = 2f, TrailInterval = 0.5f, ShotRange = 192, ShotPercent = 165, UtilityPercent = 25, UtilitySeconds = 0 },
            _ => new Skill3Trait { Name = "Địa Long Độn", Kind = DashKind.Burrow, DistancePixels = 160f, Duration = 0.3f, DamagePercent = 120f, KnockbackPixels = 24f, ShotRange = 192, ShotPercent = 105, UtilityPercent = 0, UtilitySeconds = 2 },
        };

        /// <summary>Chiêu ô 4 tầm trung.</summary>
        public static Skill4Trait Skill4(ElementType t) => t switch
        {
            ElementType.Kim => new Skill4Trait { Name = "Loạn Vũ Kim Châm", Kind = AreaKind.NeedleStrip, StripPixels = new Vector2(64f, 48f), Duration = 2f, Interval = 0.25f, TickPercent = 60f, KiCostPercent = 100, CastRangePixels = 192 },
            ElementType.Moc => new Skill4Trait { Name = "Vùng Bào Tử Sinh Mệnh", Kind = AreaKind.SporeField, RadiusPixels = 96f, Duration = 5f, Interval = 0.5f, TickPercent = 20f, HealPercent = 1f, KiCostPercent = 120, CastRangePixels = 192 },
            ElementType.Thuy => new Skill4Trait { Name = "Hàn Băng Trận", Kind = AreaKind.FrostField, RadiusPixels = 112f, Duration = 4f, Interval = 0.5f, TickPercent = 25f, SlowPercent = 25, FreezeAfter = 2f, FreezeDuration = 1.5f, KiCostPercent = 100, CastRangePixels = 192 },
            ElementType.Hoa => new Skill4Trait { Name = "Liệt Hỏa Bạo Oanh", Kind = AreaKind.Explosion, RadiusPixels = 128f, Duration = 1.5f, Interval = 0.5f, BurstPercent = 350f, TickPercent = 30f, CastRangePixels = 192f, KiCostPercent = 100 },
            _ => new Skill4Trait { Name = "Địa Chấn Khiêu Khích", Kind = AreaKind.Quake, RadiusPixels = 112f, Duration = 3f, BurstPercent = 180f, PullPixels = 48f, TauntDuration = 3f, SelfReducePercent = 20, KiCostPercent = 100, CastRangePixels = 192 },
        };

        /// <summary>Chiêu ô 5 theo bảng cấp 1–7 chốt 17/12 (docs/BUFF_O_5.md).</summary>
        public static Skill5Trait Skill5(ElementType t) => t switch
        {
            ElementType.Kim => new Skill5Trait { Name = "Sát Ý Bộc Phát", Kind = SupportKind.KillingIntent, Duration = 5f, TeamRadius = 192, Levels = SevenLevels(i => new Skill5Level
                { CritMultiplier = new[] { 2.05f, 2.05f, 2.1f, 2.1f, 2.15f, 2.15f, 2.2f }[i], CritBonus = 3f + 0.5f * i, AttackSpeedPercent = 14 + i, GiapPercent = -10, TeamPercent = 4 + i }) },
            ElementType.Moc => new Skill5Trait { Name = "Kết Giới Mộc Linh", Kind = SupportKind.HealBarrier, Duration = 4f, TeamRadius = 96, Levels = SevenLevels(i => new Skill5Level
                { HealPercent = 6 + i, HealPerSecondPercent = new[] { 1f, 1f, 1.25f, 1.5f, 1.5f, 1.75f, 2f }[i] }) },
            ElementType.Thuy => new Skill5Trait { Name = "Thủy Giáp Hộ Thể", Kind = SupportKind.WaterArmor, Duration = 5f, TeamRadius = 192, Levels = SevenLevels(i => new Skill5Level
                { ShieldPercent = 8 + i, ReducePercent = 4 + i, MoveSpeedPercent = 8 + 2 * i, TeamPercent = 8 + 2 * i }) },
            ElementType.Hoa => new Skill5Trait { Name = "Cuồng Viêm Nội Tức", Kind = SupportKind.InnerFire, Duration = 4f, HpCostPercent = 10f, TeamRadius = 192, Levels = SevenLevels(i => new Skill5Level
                { KiRestorePercent = 1.5f + 0.25f * i, DamagePercent = 14 + i, TeamPercent = 5f + 0.5f * i }) },
            _ => new Skill5Trait { Name = "Bất Hoại Kim Thân", Kind = SupportKind.GoldenBody, Duration = 6f, KiPercentPerBlock = 0.5f, KiBlockLimit = 3, TeamRadius = 192, Levels = SevenLevels(i => new Skill5Level
                { ShieldPercent = 13 + 2 * i, GiapPercent = 22 + 3 * i, ReflectPercent = 4 + i, TeamPercent = 6 + i }) },
        };

        private static Skill5Level[] SevenLevels(System.Func<int, Skill5Level> at)
        {
            var levels = new Skill5Level[7];
            for (int i = 0; i < levels.Length; i++) levels[i] = at(i);
            return levels;
        }
    }
}
