using MaPhap.Core;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Nạp địa hình, cửa và quái của tuyến trước khi chọn điểm vào map.</summary>
    public sealed class RegionalMap : MonoBehaviour
    {
        [SerializeField] private Vector3 _entry;
        internal Vector3 Entry => _entry;
        public void SetEntry(Vector3 entry) => _entry = entry;
        public const float WoodForestRight = 80f;

        public static float RightEdge(string scene) => scene switch
        {
            "Map_Nha" => 14, "Map_Lang" => VillageLayout.WoodRight,
            "Map_CanhDong" => 100, "Map_BiaRung" => WoodForestRight,
            "Map_DuongMon" => 65, "Map_HangSoi" => 35, "Map_TanTich" => 50,
            _ => throw new System.ArgumentOutOfRangeException(nameof(scene))
        };

        public static string Path(ElementType type, string map) => $"TuyenCum1/{type}_{map.Substring(4)}";

        public static bool Install(MapInfo map, OriginProfile profile, string scene)
        {
            int zone = WorldAtlas.Number(scene);
            if (zone!=0) return AtlasStage.Install(map,zone,profile.IsTrial);
            // Cần dời cổng trước khi MapTravel đọc ArrivePosition.
            if (scene == "Map_Lang" && !profile.AtStation)
                VillageStage.MoveGate(map.transform);
            if (scene != "Map_Nha" && !OriginRoute.IsField(scene)) return false;
            var region = scene == "Map_Nha" && !profile.IsTrial ? profile.Element : profile.Local;
            var prefab = Resources.Load<GameObject>(Path(region,scene));
            if (prefab == null) throw new System.InvalidOperationException($"Chưa dựng {region}/{scene}");
            foreach (var item in map.gameObject.scene.GetRootGameObjects())
                if (item.name == "Enemies" || item.name == "CocTap") item.SetActive(false);
            foreach (string group in new[] { "Canh", "L6_Ground", "Exits" })
                map.transform.Find(group).gameObject.SetActive(false);
            var level = Instantiate(prefab, map.transform, false).GetComponent<RegionalMap>();
            SkyPatrol.Populate(level, region, scene);
            map.ExtendRight(RightEdge(scene));
            map.Setup(map.DisplayName, map.SafeZone, level._entry, map.HeightRange);
            return true;
        }
    }
}
