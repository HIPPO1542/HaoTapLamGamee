namespace MaPhap.Elements
{
    /// <summary>Số liệu 4 hệ Dị Biến theo bảng Hào duyệt 15/12 (chỉ dùng khi tạo asset; sau đó chỉnh trong asset Variant_*).</summary>
    public static class VariantPresets
    {
        public static VariantAttack Attack(VariantType t) => t switch
        {
            VariantType.Loi => new VariantAttack { Name = "Thiên Lôi Giáng Thế", HitPercent = 400f, RangePixels = 288f, Bounces = 3, BounceFalloffPercent = 20, BouncePixels = 128f },
            VariantType.Phong => new VariantAttack { Name = "Cuồng Phong Trảm", TickPercent = 50f, RangePixels = 192f, Duration = 3f, Interval = 0.375f, PullPixels = 64f },
            VariantType.AmAnh => new VariantAttack { Name = "Ám Hồn Thực Tâm", HitPercent = 150f, TickPercent = 60f, RangePixels = 256f, Duration = 4f, Interval = 1f, HealReducePercent = 30 },
            _ => new VariantAttack { Name = "Triệu Hồi Linh Thú", TickPercent = 60f, Duration = 10f, Interval = 1f, PetHpPercent = 30, PetSharePercent = 15 },
        };

        public static VariantControl Control(VariantType t) => t switch
        {
            VariantType.Loi => new VariantControl { Name = "Lôi Ngục Tê Liệt", HitPercent = 120f, RangePixels = 192f, RadiusPixels = 96f, ControlDuration = 1.2f, AfterPercent = 30, AfterDuration = 3f },
            VariantType.Phong => new VariantControl { Name = "Bão Tố Đẩy Lùi", HitPercent = 80f, RadiusPixels = 128f, PushPixels = 160f, AfterPercent = 25, AfterDuration = 3f },
            VariantType.AmAnh => new VariantControl { Name = "Xiềng Xích Bóng Tối", HitPercent = 60f, RangePixels = 224f, ControlDuration = 1.8f },
            _ => new VariantControl { Name = "Lồng Giam Hư Không", HitPercent = 100f, RadiusPixels = 64f, ControlDuration = 2f },
        };

        /// <summary>Lôi tốn KI hơn 20%.</summary>
        public static int KiCostPercent(VariantType t) => t == VariantType.Loi ? 120 : 100;

        public static string DisplayName(VariantType t) => t switch
        {
            VariantType.Loi => "Lôi",
            VariantType.Phong => "Phong",
            VariantType.AmAnh => "Ám Ảnh",
            _ => "Triệu Hoán",
        };
    }
}
