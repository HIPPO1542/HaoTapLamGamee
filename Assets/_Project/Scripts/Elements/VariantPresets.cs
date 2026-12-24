namespace MaPhap.Elements
{
    /// <summary>Mẫu tạo dữ liệu dị biến. Giữ Phong để đọc tài nguyên cũ.</summary>
    public static class VariantPresets
    {
        public static float[] Factors(VariantType type) => type switch
        {
            VariantType.Loi => new float[] { 1.024f, 1.011f, 1.008f, 1.035f, 1.055f, 1.021f, 1.025f, 1.023f, 0.997f, 1.007f, 1.01f, 1.018f, 1.028f, 1.024f, 0.994f },
            VariantType.AmAnh => new float[] { 1.006f, 1.003f, 0.987f, 1.006f, 1.007f, 0.98f, 1.011f, 1.01f, 0.983f, 0.979f, 1.001f, 0.979f, 1.02f, 1.02f, 0.981f },
            VariantType.TrieuHoan => new float[] { 0.991f, 0.995f, 0.982f, 0.975f, 0.971f, 0.96f, 0.996f, 1f, 0.966f, 0.996f, 0.995f, 0.989f, 0.976f, 0.977f, 0.947f },
            _ => System.Array.Empty<float>(),
        };

        public static VariantAttack Attack(VariantType t) => t switch
        {
            VariantType.Loi => new VariantAttack { Cooldown = 6f, Name = "Thiên Lôi Giáng Thế", HitPercent = 280f, RangePixels = 288f, Bounces = 3, BounceFalloffPercent = 20, BouncePixels = 128f },
            VariantType.Phong => new VariantAttack { Name = "Cuồng Phong Trảm", TickPercent = 50f, RangePixels = 192f, Duration = 3f, Interval = 0.375f, PullPixels = 64f },
            VariantType.AmAnh => new VariantAttack { Cooldown = 6f, BreakSeconds = 5f, BreakPercent = 8, Name = "Ám Hồn Thực Tâm", HitPercent = 220f, RootSeconds = 1.5f, RangePixels = 256f, Duration = 4f, Interval = 1f, HealReducePercent = 30 },
            _ => new VariantAttack { Cooldown = 12f, Name = "Triệu Hồi Linh Thú", TickPercent = 65f, Duration = 25f, Interval = 0.8f, PetHpPercent = 35, PetSharePercent = 6, ControlledBonusPercent = 40 },
        };

        public static VariantControl Control(VariantType t) => t switch
        {
            VariantType.Loi => new VariantControl { Cooldown = 15f, Name = "Lôi Ấn Bộc Phá", HitPercent = 320f, RangePixels = 320f, ControlDuration = 0.4f, MarkPercent = 60f, MaxMarks = 5, MarkSeconds = 8f, ShieldPower = 1.7f, PiercePercent = 25 },
            VariantType.Phong => new VariantControl { Name = "Bão Tố Đẩy Lùi", HitPercent = 80f, RadiusPixels = 128f, PushPixels = 160f, AfterPercent = 25, AfterDuration = 3f },
            VariantType.AmAnh => new VariantControl { Cooldown = 16f, Name = "Xiềng Xích Bóng Tối", HitPercent = 300f, RangePixels = 224f, ControlDuration = 0.85f, MaxMarks = 4, PetLockScale = 0.25f },
            _ => new VariantControl { Cooldown = 20f, Name = "Linh Thú Hộ Chủ", RadiusPixels = 64f, ControlDuration = 6f, AfterPercent = 6, AfterDuration = 3f },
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
