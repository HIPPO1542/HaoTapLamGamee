using MaPhap.Elements;

namespace MaPhap.Core
{
    /// <summary>Một scene mẫu có thể là nhiều địa điểm. Quê nhân vật không đổi khi đi thuyền.</summary>
    public static class OriginRoute
    {
        public const string Town = "Map_ThacBac";

        public static bool IsField(string map) => map is "Map_CanhDong" or "Map_BiaRung" or
            "Map_DuongMon" or "Map_HangSoi" or "Map_TanTich";

        public static string Template(string map) => map == Town ? "Map_Lang" : map;

        public static string Resume(OriginProfile profile)
        {
            string map = profile.Map;
            if (map != "Map_Nha" && map != "Map_Lang" && !IsField(map) &&
                !(map == Town && profile.CanEnterClusterTwo)) map = "Map_Lang";
            if (map != "Map_Lang" || profile.Step != Lesson.Complete) profile.AtStation = false;
            if (map == "Map_Nha" || profile.Step != Lesson.Complete || (uint)profile.LastVillage > 5)
                profile.LastVillage = 0;
            return map;
        }

        public static string Id(OriginProfile profile, string map)
        {
            if (map == Town) return "C2/ThacBac";
            if (map == "Map_Lang" && profile.AtStation) return "Transit/VanMon";
            var region = map == "Map_Nha" ? profile.Element : profile.Local;
            return $"C1/{region}/{map}";
        }

        // Khóa rương trước khi tách tuyến không có tên hệ. Gán một lần cho quê nhân vật.
        public static string RestoreChest(ElementType home, string key) =>
            key.StartsWith("Map_", System.StringComparison.Ordinal) ? $"C1/{home}/{key}" : key;

        public static string Name(ElementType region, string map)
        {
            if (map == Town) return "Thị Trấn Thác Bạc";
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
