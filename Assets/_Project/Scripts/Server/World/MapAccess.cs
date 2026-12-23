using MaPhap.World;

namespace MaPhap.Server.World
{
    public static class MapAccess
    {
        public static string Resume(string map, bool canEnterClusterTwo) =>
            map == "Map_Nha" || map == "Map_Lang" || MapCatalog.IsField(map) ||
            (WorldAtlas.Number(map) is >=7 and <=12 && canEnterClusterTwo) ? map : "Map_Lang";

        public static bool CanTravel(string destination, string from, bool canEnterClusterTwo,
            bool dashing, bool dead, bool allowDead, bool preview = false)
        {
            if (dashing || dead && !allowDead) return false;
            int a=WorldAtlas.Number(from), b=WorldAtlas.Number(destination);
            if (b==0) return true;
            if (!canEnterClusterTwo) return false;
            if (a==0) return b==7 && from=="Map_DuongMon";
            return WorldAtlas.Linked(a,b) && (preview || WorldAtlas.Requirement(a,b)==null);
        }
    }
}
