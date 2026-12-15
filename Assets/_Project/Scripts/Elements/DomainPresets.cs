namespace MaPhap.Elements
{
    /// <summary>Số liệu 3 Lĩnh Vực theo bảng Hào duyệt 15/12 (chỉ dùng khi tạo asset; sau đó chỉnh trong asset Domain_*).</summary>
    public static class DomainPresets
    {
        public static DomainTrait Trait(DomainType t) => t switch
        {
            DomainType.KhongGian => new DomainTrait
            {
                Name = "Hư Không Đoạn Tuyệt", RadiusPixels = 192f, Duration = 5f, CastTime = 0.6f,
                BlocksDash = true, ProjectileReducePercent = 35, CooldownSpeedPercent = 15,
            },
            DomainType.TamLinh => new DomainTrait
            {
                Name = "Huyễn Cảnh Mê Tâm", RadiusPixels = 224f, Duration = 5f, CastTime = 0.6f,
                ReverseDuration = 1.5f, GiapReducePercent = 20, KiDrainPercent = 2f, BossEffectPercent = 50,
            },
            _ => new DomainTrait
            {
                Name = "Thánh Quang Thẩm Phán", RadiusPixels = 128f, Duration = 5f, CastTime = 0.6f,
                HealPercent = 3f, CleanseEvery = 2, TrueDamagePercent = 80f,
            },
        };

        public static string DisplayName(DomainType t) => t switch
        {
            DomainType.KhongGian => "Không Gian",
            DomainType.TamLinh => "Tâm Linh",
            _ => "Quang",
        };
    }
}
