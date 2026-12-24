using MaPhap.Elements;

namespace MaPhap.World
{
    public static class MapCatalog
    {
        public const string Town = "Map_ThacBac";

        public static bool IsField(string map) => map is "Map_CanhDong" or "Map_BiaRung" or
            "Map_DuongMon" or "Map_HangSoi" or "Map_TanTich";

        public static string Template(string map) => WorldAtlas.Number(map) != 0 ? "Map_BiaRung" : map;

        public static string Id(string map, ElementType home, ElementType local, bool atStation)
        {
            if (map == Town) return "C2/ThacBac";
            int zone=WorldAtlas.Number(map);
            if (zone!=0) return $"C{WorldAtlas.Cluster(zone)}/{map}";
            if (map == "Map_Lang" && atStation) return "Transit/VanMon";
            var region = map == "Map_Nha" ? home : local;
            return $"C1/{region}/{map}";
        }
    }
}
