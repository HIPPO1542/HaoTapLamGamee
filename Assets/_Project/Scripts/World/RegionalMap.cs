using MaPhap.Core;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Nạp địa hình, cửa và quái của tuyến trước khi chọn điểm vào map.</summary>
    public sealed class RegionalMap : MonoBehaviour
    {
        [SerializeField] private Vector3 _entry;
        public void SetEntry(Vector3 entry) => _entry = entry;
        public static string Path(ElementType type, string map) => $"TuyenCum1/{type}_{map.Substring(4)}";

        public static bool Install(MapInfo map, OriginProfile profile, string scene)
        {
            if (scene != "Map_Nha" && !OriginRoute.IsField(scene)) return false;
            var region = scene == "Map_Nha" ? profile.Element : profile.Local;
            var prefab = Resources.Load<GameObject>(Path(region,scene));
            if (prefab == null) throw new System.InvalidOperationException($"Chưa dựng {region}/{scene}");
            foreach (var item in map.gameObject.scene.GetRootGameObjects())
                if (item.name == "Enemies" || item.name == "CocTap") item.SetActive(false);
            foreach (string group in new[] { "Canh", "L6_Ground", "Exits" })
                map.transform.Find(group).gameObject.SetActive(false);
            var level = Instantiate(prefab, map.transform, false).GetComponent<RegionalMap>();
            map.Setup(map.DisplayName, map.SafeZone, level._entry, map.HeightRange);
            return true;
        }
    }
}
