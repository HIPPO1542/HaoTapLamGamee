using MaPhap.World;

namespace MaPhap.Server.World
{
    public static class MapAccess
    {
        public static bool Unlocked(MapDefinition rule, long power, bool objective = false) => rule == null || rule.Allows(power) || objective && power >= rule.minPower;

        public static bool HasSpace(int occupants, int limit) => occupants >= 0 && occupants < limit;

        public static string Resume(string map, bool canEnterClusterTwo, int through = 12) =>
            map == "Map_Nha" || map == "Map_Lang" || MapCatalog.IsField(map) ||
            (WorldAtlas.Number(map) is >=7 && WorldAtlas.Number(map) <= through && canEnterClusterTwo) ? map : "Map_Lang";

        public static bool CanTravel(string destination, string from, bool canEnterClusterTwo,
            bool dashing, bool dead, bool allowDead, bool preview = false, int through = 12, bool switchZone = false)
        {
            if (dashing || dead && !allowDead) return false;
            int a=WorldAtlas.Number(from), b=WorldAtlas.Number(destination);
            if (switchZone && destination == from) return true;
            if (b==0) return true;
            if (!canEnterClusterTwo) return false;
            if (a==0) return b==7 && from=="Map_DuongMon";
            return WorldAtlas.Linked(a,b) && (preview || (b<=through && b is 13 or 18) || WorldAtlas.Requirement(a,b)==null);
        }
    }
}
