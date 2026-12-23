using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Placeholder;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Chỉ dựng đàn trên ba map ngoài trời đủ rộng. Không dùng ngẫu nhiên khi đổi khu.</summary>
    public sealed class SkyPatrol : MonoBehaviour
    {
        private RaptorArt _art;
        private EnemyDefinition _form;

        internal static void Populate(RegionalMap map, ElementType element, string scene)
        {
            var homes = Homes(element, scene);
            if (homes.Length == 0) return;

            // Dùng mẫu quái thường yếu nhất của khu, giữ giá trị rơi và thời gian hồi sinh.
            EnemyController template = null;
            foreach (var enemy in map.GetComponentsInChildren<EnemyController>())
                if (enemy.Definition.Rank == EnemyRank.Thuong &&
                    (!template || enemy.Definition.HpMin < template.Definition.HpMin)) template = enemy;
            if (!template) return;
            var flock = new GameObject("Đàn chim");
            flock.SetActive(false);
            flock.transform.SetParent(map.transform, false);
            flock.AddComponent<SkyPatrol>().Build(template, element, homes);
            flock.SetActive(true);
        }

        private void Build(EnemyController template, ElementType element, Vector2[] homes)
        {
            string species = element switch
            {
                ElementType.Kim => "Ưng Kim Vũ",
                ElementType.Moc => "Cú Lá Trúc",
                ElementType.Thuy => "Bói Cá Lam",
                ElementType.Hoa => "Cắt Lửa",
                _ => "Cú Cát"
            };
            _art = new RaptorArt(element);
            var f = _art.Frames;
            var flap = new Sprite[12];
            System.Array.Copy(f, flap, flap.Length);
            _form = Instantiate(template.Definition);
            _form.name = species;
            // Loài riêng, không tính vào chỉ tiêu săn quái mặt đất.
            _form.SetRegionalForm(template.Definition, species, f, 1.5f);
            _form.SetupFrames(flap, flap, new[] { f[0], f[12], f[13], f[14], f[7] },
                new[] { f[7], f[9] }, new[] { f[3], f[5], f[6] });
            _form.SetSuperChance(0);
            foreach (Vector2 home in homes)
            {
                var bird = Instantiate(template, home, Quaternion.identity, transform);
                bird.name = species;
                bird.ConfigureFlight(_form, home.x);
            }
        }

        private void OnDestroy()
        {
            _art?.Dispose();
            if (_form) Destroy(_form);
        }

        // Tâm của từng khoảng bay đã kiểm tra với mặt đất, bục và cả hai đầu cổng.
        private static Vector2[] Homes(ElementType element, string scene) => (element, scene) switch
        {
            (ElementType.Kim, "Map_CanhDong") => new[] { new Vector2(31.5f, 7.5f), new Vector2(68.5f, 7f), new Vector2(92.5f, 8.5f) },
            (ElementType.Kim, "Map_BiaRung") => new[] { new Vector2(38.5f, 7.5f), new Vector2(55f, 9f), new Vector2(2.5f, 7f) },
            (ElementType.Kim, "Map_DuongMon") => new[] { new Vector2(30.5f, 6f), new Vector2(57.5f, 9.5f) },
            (ElementType.Moc, "Map_CanhDong") => new[] { new Vector2(27f, 6.5f), new Vector2(59f, 7.5f), new Vector2(81f, 9.5f) },
            (ElementType.Moc, "Map_BiaRung") => new[] { new Vector2(48.5f, 6f), new Vector2(24f, 5f), new Vector2(37.5f, 6f) },
            (ElementType.Moc, "Map_DuongMon") => new[] { new Vector2(28.5f, 5.5f), new Vector2(57.5f, 8f) },
            (ElementType.Thuy, "Map_CanhDong") => new[] { new Vector2(29.5f, 5f), new Vector2(69f, 5.5f), new Vector2(48f, 4.5f) },
            (ElementType.Thuy, "Map_BiaRung") => new[] { new Vector2(72.5f, 8.5f), new Vector2(41.5f, 8.5f), new Vector2(56.5f, 4.5f) },
            (ElementType.Thuy, "Map_DuongMon") => new[] { new Vector2(30.5f, 5f), new Vector2(57.5f, 8.5f) },
            (ElementType.Hoa, "Map_CanhDong") => new[] { new Vector2(22.5f, 5.5f), new Vector2(48f, 4.5f), new Vector2(81f, 9f) },
            (ElementType.Hoa, "Map_BiaRung") => new[] { new Vector2(34.5f, 4.5f), new Vector2(72.5f, 9.5f), new Vector2(56.5f, 4.5f) },
            (ElementType.Hoa, "Map_DuongMon") => new[] { new Vector2(28.5f, 5f), new Vector2(46f, 4.5f) },
            (ElementType.Tho, "Map_CanhDong") => new[] { new Vector2(31f, 6f), new Vector2(81f, 8.5f), new Vector2(46.5f, 5f) },
            (ElementType.Tho, "Map_BiaRung") => new[] { new Vector2(38f, 5.5f), new Vector2(72.5f, 9.5f), new Vector2(55f, 5f) },
            (ElementType.Tho, "Map_DuongMon") => new[] { new Vector2(30.5f, 5.5f), new Vector2(57.5f, 9.5f) },
            _ => System.Array.Empty<Vector2>()
        };
    }
}
