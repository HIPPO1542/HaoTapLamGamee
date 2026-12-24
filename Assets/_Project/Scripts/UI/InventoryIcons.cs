using MaPhap.Core;
using MaPhap.Player;
using UnityEngine;

namespace MaPhap.UI
{
    // Only the legacy bag uses these IDs. Catalog IDs and modular outfit IDs are separate.
    internal static class InventoryIcons
    {
        private static readonly string[] Codes =
        {
            "kim_ao_cap1", "kim_quan_cap1", "kim_gang_cap1", "kim_giay_cap1",
            "moc_ao_cap1", "moc_quan_cap1", "moc_gang_cap1", "moc_giay_cap1",
            "thuy_ao_cap1", "thuy_quan_cap1", "thuy_gang_cap1", "thuy_giay_cap1",
            "hoa_ao_cap1", "hoa_quan_cap1", "hoa_gang_cap1", "hoa_giay_cap1",
            "tho_ao_cap1", "tho_quan_cap1", "tho_gang_cap1", "tho_giay_cap1",
            "ngoc_tinh_cau_1", "duoc_thuy_1", "da_ho_the", "da_chien_than", "da_tinh_tu",
            "da_bao_ve", "bua_duc_lo", "da_bao_ve", "bua_duc_lo", "linh_dan_1",
            "da_ho_the", "da_chien_than", "da_tinh_tu",
            "da_vang", "da_tinh_nang", "da_hut_hp", "da_hut_ki", "da_phan_don",
            "da_suc_danh", "da_sinh_luc", "da_noi_luc", "da_phong_thu", "khe_uoc_thu"
        };

        public static Color32 Border(int id)
        {
            var catalog=CharacterCatalog.Shared;
            var item=(uint)id < Codes.Length ? catalog.Item(Codes[id]) : catalog.Item(id);
            return GameUiTheme.Rarity(item?.rarity);
        }

        public static Sprite Bag(int id, HudIcons fallback)
        {
            var catalog = CharacterCatalog.Shared;
            var item = (uint)id < Codes.Length ? catalog.Item(Codes[id]) : catalog.Item(id);
            HudIcon old = id switch
            {
                >= 0 and < OriginBag.Orb => HudIcon.Coat + id%4,
                OriginBag.Orb => HudIcon.Orb,
                OriginBag.Potion => HudIcon.Potion,
                OriginBag.Fruit => HudIcon.Fruit,
                OriginBag.Hammer or 28 => HudIcon.Hammer,
                _ => HudIcon.Gem
            };
            return catalog.Icon(item, fallback[old]);
        }

        public static Sprite ByCode(string code, Sprite fallback)
        {
            var catalog = CharacterCatalog.Shared;
            return catalog.Icon(catalog.Item(code), fallback);
        }
    }
}
