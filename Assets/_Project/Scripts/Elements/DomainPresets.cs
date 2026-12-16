namespace MaPhap.Elements
{
    /// <summary>Số liệu 3 Lĩnh Vực (chỉ dùng khi tạo asset; sau đó chỉnh trong asset Domain_*).</summary>
    public static class DomainPresets
    {
        public static DomainTrait Trait(DomainType t) => t switch
        {
            DomainType.KhongGian => new DomainTrait
            {
                Name = "Hư Không Đoạn Tuyệt", RadiusPixels = 192f, Duration = 5f, CastTime = 0.6f,
                DamageCutPercent = 30, SlowPercent = 40, BossEffectPercent = 10,
            },
            DomainType.TamLinh => new DomainTrait
            {
                Name = "Huyễn Cảnh Mê Tâm", RadiusPixels = 224f, Duration = 5f, CastTime = 0.6f,
                StunSeconds = 2, BossEffectPercent = 10,
            },
            _ => new DomainTrait
            {
                Name = "Thánh Quang Thẩm Phán", RadiusPixels = 128f, Duration = 5f, CastTime = 0.6f,
                DrainCurrentPercent = 50, BossEffectPercent = 10,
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
