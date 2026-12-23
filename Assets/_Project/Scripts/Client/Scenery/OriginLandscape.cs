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
            var level = GetComponentInChildren<RegionalMap>().transform;
            int zone=WorldAtlas.Number(journey.Here);
            _scenery = level.Find("Canh");
            string map = journey.Here;
            _layered = !journey.Town;
            ElementType region = zone!=0 ? WorldAtlas.Theme(zone) : journey.Profile.Local;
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
            _center = zone!=0 ? (WorldAtlas.Right(zone)-10)*.5f : journey.Home || OriginRoute.IsField(map) ? (RegionalMap.RightEdge(map)-10)*0.5f : 15;
            bool forest = region == ElementType.Moc && map == "Map_BiaRung";

            _zoom = map switch
            {
                "Map_Nha" => 1.35f, "Map_BiaRung" => 1.18f, "Map_DuongMon" => 1.08f,
                "Map_TanTich" => 1.4f, _ => 1
            };
            if (zone==0)
            {
                _sky = Place("Phong cảnh", art.panorama, _center, 0, 1, -100);
                if (forest) _sky.color = new Color32(166,201,193,255);
                if (map == "Map_TanTich") _sky.color = new Color32(160, 185, 205, 255);
            }
            else
            {
                if (zone==7)
                {
                    Place("Trúc",journey.Data.Bamboo,-4,0,5,-27);
                    Place("Trúc",journey.Data.Bamboo,28,1.3f,4,-27);
                }
                enabled=false;
                level.GetComponentInParent<AtlasStage>().Backdrop(_camera);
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
