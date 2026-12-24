using MaPhap.World;
using MaPhap.Elements;

namespace MaPhap.Core
{
    /// <summary>Một scene mẫu có thể là nhiều địa điểm. Quê nhân vật không đổi khi đi thuyền.</summary>
    public static class OriginRoute
    {
        public const string Town = World.MapCatalog.Town;
        public static bool IsField(string map) => World.MapCatalog.IsField(map);
        public static string Template(string map) => World.MapCatalog.Template(map);

        public static string Resume(OriginProfile profile)
        {
            string map = Server.World.MapAccess.Resume(profile.Map, profile.CanEnterClusterTwo,profile.Pass.Through);
            if (HiddenMaps.Denial(map, profile.Tl, profile:profile) != null) map = "Map_Lang";
            if (map != "Map_Lang" || profile.Step != Lesson.Complete) profile.AtStation = false;
            if (map == "Map_Nha" || profile.Step != Lesson.Complete || (uint)profile.LastVillage > 5)
                profile.LastVillage = 0;
            return map;
        }

        public static string Id(OriginProfile profile, string map) =>
            World.MapCatalog.Id(map, profile.IsTrial ? profile.Local : profile.Element, profile.Local, profile.AtStation);

        // Khóa rương trước khi tách tuyến không có tên hệ. Gán một lần cho quê nhân vật.
        public static string RestoreChest(ElementType home, string key) =>
            key.StartsWith("Map_", System.StringComparison.Ordinal) ? $"C1/{home}/{key}" : key;

        public static string Name(ElementType region, string map)
        {
            int zone = WorldAtlas.Number(map);
            if (zone!=0) return WorldAtlas.Name(zone);
            if (map == "Map_HangSoi") return region switch
            {
                ElementType.Kim => "Hang Bạch Hổ",
                ElementType.Moc => "Hang Báo Sừng",
                ElementType.Thuy => "Động Giao Long",
                ElementType.Hoa => "Hang Hỏa Khuyển",
                _ => "Động Ma Mút"
            };
            string village = VillageLore.For(region).Name;
            if (map == "Map_Lang") return village;
            string area = map switch
            {
                "Map_Nha" => "Nhà",
                "Map_CanhDong" => "Cánh Đồng",
                "Map_BiaRung" => "Bìa Rừng",
                "Map_DuongMon" => "Đường Mòn",
                "Map_TanTich" => "Tàn Tích",
                _ => ""
            };
            return area + " " + village.Replace(" Thôn", "");
        }
    }
}
