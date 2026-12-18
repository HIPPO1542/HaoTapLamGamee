using MaPhap.Core;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Cùng mẫu địa hình và bãi quái, mỗi tuyến có cảnh nền và đường nhảy riêng.</summary>
    [DefaultExecutionOrder(105)]
    public sealed class OriginLandscape : MonoBehaviour
    {
        private Camera _camera;
        private SpriteRenderer _sky;
        private float _center, _zoom;
        private Transform _scenery;

        public void Build(OriginJourney journey)
        {
            _scenery = transform.Find("Canh");
            string map = journey.Here;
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
            foreach (var sr in transform.Find("L6_Ground").GetComponentsInChildren<SpriteRenderer>())
                if (sr.name != "Nuoc") sr.color *= tint;
            if (map == "Map_HangSoi")
            {
                // Giữ trần tối. Quặng và thạch nhũ bắt màu của mạch khoáng địa phương.
                foreach (var sr in transform.Find("Parallax").GetComponentsInChildren<SpriteRenderer>())
                    sr.color *= tint;
                foreach (var sr in _scenery.GetComponentsInChildren<SpriteRenderer>())
                    if (sr.name.StartsWith("PhaLe") || sr.name == "ThachNhu") sr.color = tint;
                VaryPath(region, map);
                enabled = false;
                return;
            }

            transform.Find("Parallax").gameObject.SetActive(false);
            _camera = Camera.main;
            _center = journey.Home ? 4 : map == "Map_CanhDong" ? 12 : 15;
            _zoom = map switch
            {
                "Map_Nha" => 1.35f, "Map_BiaRung" => 1.18f, "Map_DuongMon" => 1.08f,
                "Map_TanTich" => 1.4f, _ => 1
            };
            _sky = Place("Phong cảnh", art.panorama, _center, 0, 1, -100);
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
                    float height = 4.6f + Mathf.PingPong(sr.transform.position.x, 2f);
                    if (sr.sortingOrder == -41) height = 3.3f;
                    SetArt(sr, art.tree, ground, height);
                    sr.flipX = sr.transform.position.x < _center;
                }
                else if (sr.name.StartsWith("Buc_") || sr.name == "CayCoThu" ||
                    sr.name == "CuaHang" || sr.name == "TanTich") sr.color *= tint;
            }
            VaryPath(region, map);
        }

        // Chỉ dời những bệ không có quái tuần tra. Mặt va chạm và rương đi theo bệ.
        private void VaryPath(ElementType region, string map)
        {
            Vector2 offset = region switch
            {
                ElementType.Kim => new Vector2(-0.8f, 0.65f),
                ElementType.Moc => new Vector2(0.55f, 0.25f),
                ElementType.Thuy => new Vector2(-0.45f, -0.5f),
                ElementType.Hoa => new Vector2(0.9f, 0.75f),
                _ => new Vector2(0.15f, -0.2f)
            };
            switch (map)
            {
                case "Map_CanhDong":
                    ShiftLedge("Buc_7_4", offset * 1.75f);
                    ShiftLedge("Buc_13_2", new Vector2(-offset.x * 0.6f, offset.y));
                    break;
                case "Map_BiaRung":
                    ShiftLedge("Buc_-7_5", offset);
                    ShiftLedge("Buc_-2_3", new Vector2(-offset.x, offset.y));
                    ShiftLedge("Buc_22_6", offset * 2);
                    break;
                case "Map_DuongMon":
                    ShiftLedge("Buc_0_3", offset * 0.75f);
                    break;
                case "Map_HangSoi":
                    Vector3 move = new Vector3(offset.x, offset.y * 0.55f);
                    ShiftLedge("Buc_27_6", move);
                    _scenery.Find("Ruong_TranHang").position += move;
                    break;
                case "Map_TanTich":
                    ShiftLedge("Buc_17_2", offset);
                    break;
            }
        }

        private void ShiftLedge(string name, Vector3 offset)
        {
            _scenery.Find(name).position += offset;
            _scenery.Find(name + "_Mat").position += offset;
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

        private void LateUpdate() => VillageStage.PlaceSky(_camera, _sky, _center, _zoom);
    }
}
