using MaPhap.Core;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Trang trí địa hình và phối cảnh theo từng vùng.</summary>
    [DefaultExecutionOrder(105)]
    public sealed class OriginLandscape : MonoBehaviour
    {
        private Camera _camera;
        private SpriteRenderer _sky;
        private float _center, _zoom;
        private bool _layered;
        private Transform _scenery;

        public void Build(OriginJourney journey)
        {
            var level = journey.Town ? transform : GetComponentInChildren<RegionalMap>().transform;
            _scenery = level.Find("Canh");
            string map = journey.Here;
            _layered = !journey.Town;
            ElementType region = journey.Town ? ElementType.Thuy : journey.Profile.Local;
            var art = journey.Data.Village(region);
            Color tint = region switch
            {
                ElementType.Kim => new Color32(242, 233, 255, 255),
                ElementType.Moc => new Color32(204, 255, 212, 255),
                ElementType.Thuy => new Color32(175, 238, 255, 255),
                ElementType.Hoa => new Color32(255, 159, 120, 255),
                _ => new Color32(255, 220, 165, 255)
            };
            foreach (var sr in level.Find("L6_Ground").GetComponentsInChildren<SpriteRenderer>())
                if (sr.name != "Nuoc") sr.color *= tint;
            if (map == "Map_HangSoi")
            {
                // Giữ trần tối. Quặng và thạch nhũ bắt màu của mạch khoáng địa phương.
                foreach (var sr in transform.Find("Parallax").GetComponentsInChildren<SpriteRenderer>())
                    sr.color *= tint;
                foreach (var sr in _scenery.GetComponentsInChildren<SpriteRenderer>())
                    if (sr.name.StartsWith("PhaLe") || sr.name == "ThachNhu") sr.color = tint;

                enabled = false;
                return;
            }

            transform.Find("Parallax").gameObject.SetActive(false);
            _camera = Camera.main;
            _center = journey.Home || OriginRoute.IsField(map) ? (RegionalMap.RightEdge(map)-10)*0.5f : 15;
            bool forest = region == ElementType.Moc && map == "Map_BiaRung";

            _zoom = map switch
            {
                "Map_Nha" => 1.35f, "Map_BiaRung" => 1.18f, "Map_DuongMon" => 1.08f,
                "Map_TanTich" => 1.4f, _ => 1
            };
            _sky = Place("Phong cảnh", art.panorama, _center, 0, 1, -100);
            if (forest) _sky.color = new Color32(166,201,193,255);
            if (map == "Map_TanTich") _sky.color = new Color32(160, 185, 205, 255);
            if (journey.Town)
            {
                BuildTown(journey.Data);
                return;
            }

            foreach (var sr in _scenery.GetComponentsInChildren<SpriteRenderer>())
            {
                if (sr.name.StartsWith("Cay_"))
                {
                    float ground = sr.bounds.min.y;
                    float height = 3.9f + Mathf.PingPong(sr.transform.position.x, 2.25f);
                    if (forest)
                    {
                        float phase = sr.transform.position.x;
                        height = 4.1f + 2.1f * Mathf.Abs(Mathf.Sin(phase*0.81f));
                        sr.color = new Color32(208,225,197,255);
                    }
                    if (sr.sortingOrder == -41) height = 3.3f;
                    SetArt(sr, art.tree, ground, height);
                    sr.flipX = sr.transform.position.x < _center;
                }
                else if (sr.name.StartsWith("Buc_") || sr.name == "CayCoThu" ||
                    sr.name == "CuaHang" || sr.name == "TanTich") sr.color *= tint;
            }
        }

        // Chỗ đáp chung đầu Cụm 2. Không mang quầy, rương hay sân tập của làng mẫu sang.
        private void BuildTown(OriginSettings data)
        {
            _scenery.Find("Cau").SetParent(transform, true);
            _scenery.Find("Cau_Mat").SetParent(transform, true);
            _scenery.gameObject.SetActive(false);
            var west = transform.Find("Exits/Exit_Nha").GetComponent<MapExit>();
            west.Redirect("Về Đường Mòn", "Map_DuongMon", "Exit_Cum2");
            transform.Find("Exits/Exit_CongLang").gameObject.SetActive(false);
            var shore = data.Village(ElementType.Thuy);
            var stone = data.Village(ElementType.Tho);
            _sky.sprite = stone.panorama;
            Place("Thông", stone.tree, -8, -0.12f, 5.4f, -27);
            Place("Cổng trấn", stone.landmark, -3, -0.1f, 5.4f, -15);
            Place("Trúc", data.Bamboo, 3, -0.1f, 6.4f, -27);
            Place("Nhà ven sông", shore.shop, 6, -0.1f, 4.5f, -15);
            Place("Guồng nước", shore.hall, 17, 1.48f, 5.6f, -15);
            Place("Trúc", data.Bamboo, 29.6f, 1.32f, 5.3f, -27);
            Place("Tháp", stone.hall, 34, 1.68f, 6.5f, -15);
            Place("Thông", stone.tree, 39.5f, 1.68f, 5.6f, -27);
            WorldLabel.Create(transform, "Thị Trấn Thác Bạc", new Vector3(-3,3.7f), Color.white, 24);
        }

        private SpriteRenderer Place(string label, Sprite sprite, float x, float y, float height, int order)
        {
            var sr = new GameObject(label).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform,false);
            sr.sortingOrder = order;
            sr.transform.position = new Vector3(x,y);
            SetArt(sr, sprite, y, height);
            return sr;
        }

        private static void SetArt(SpriteRenderer sr, Sprite sprite, float bottom, float height)
        {
            float scale = height / sprite.bounds.size.y;
            sr.sprite = sprite;
            sr.transform.localScale = Vector3.one * scale;
            sr.transform.position = new Vector3(sr.transform.position.x, bottom - sprite.bounds.min.y * scale);
        }

        private void LateUpdate() => VillageStage.PlaceSky(_camera, _sky, _center, _zoom, _layered);
    }
}
