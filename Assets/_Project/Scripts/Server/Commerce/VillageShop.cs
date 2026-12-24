using MaPhap.Elements;

namespace MaPhap.Server.Commerce
{
    public static class VillageShop
    {
        public static bool Serves(ElementType home, ElementType local, bool atStation) =>
            !atStation && local == home;

        public static long TradingDay(long unixSeconds) => (unixSeconds + 7 * 3600) / 86400;

        public static bool Offers(ElementType local, int id, bool smith, bool crystal,
            int orb, int guard, int hammer) =>
            id >= 0 && id <= hammer && smith == (id < orb) &&
            (!smith || id / 4 == (int)local) && (!crystal || id >= guard);
    }
}
