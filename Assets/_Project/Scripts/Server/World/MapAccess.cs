using MaPhap.World;

namespace MaPhap.Server.World
{
    public static class MapAccess
    {
        public static string Resume(string map, bool canEnterClusterTwo) =>
            map == "Map_Nha" || map == "Map_Lang" || MapCatalog.IsField(map) ||
            (map == MapCatalog.Town && canEnterClusterTwo) ? map : "Map_Lang";

        public static bool CanTravel(string destination, string from, bool canEnterClusterTwo,
            bool dashing, bool dead, bool allowDead) =>
            !dashing && (!dead || allowDead) &&
            (destination != MapCatalog.Town || (from == "Map_DuongMon" && canEnterClusterTwo));
    }
}
