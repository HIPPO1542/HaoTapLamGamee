using MaPhap.Elements;
using MaPhap.Placeholder;
using UnityEngine;

namespace MaPhap.World
{
    // Chỉ điều khiển hình vẽ. Địa hình, điểm đứng NPC và các bục nhảy vẫn cố định.
    internal sealed class SceneryWind
    {
        private static readonly int Motion = Shader.PropertyToID("_Wind");
        private static readonly int Area = Shader.PropertyToID("_Area");
        private readonly MaterialPropertyBlock _properties = new MaterialPropertyBlock();
        private readonly Material _foliage, _sky;
        private Material _stream;
        private readonly Texture2D _clouds;

        internal SceneryWind(SpriteRenderer[] scenery,ElementType type,bool station,bool underground,bool layered)
        {
            var shader = Resources.Load<Shader>("SceneBreeze");
            if(!underground)
            {
                _foliage = new Material(shader) { name = "Gió trên tán lá" };
                _sky = new Material(shader) { name = "Mây trôi" };
                if (layered)
                {
                    _sky.SetFloat("_Haze", .16f);
                    ApplyDetail();
                    Core.CombatDetail.Changed += ApplyDetail;
                }
                else _sky.EnableKeyword("CLOUD_BAND");
                _clouds = CloudBand.Create();
                _sky.SetTexture("_CloudBand",_clouds);
                Palette(type,station);
            }
            foreach (var sr in scenery)
            {
                if (sr.sprite == null) continue;
                var key = sr.name;
                if (key == "Nuoc" || key == "Đường làng" && type is ElementType.Moc or ElementType.Thuy or ElementType.Hoa)
                {
                    var rect = sr.sprite.rect;
                    var span = key == "Nuoc" ? new Vector2(0, rect.width)
                        : (VillageLayout.For(type).Span + Vector2.one*12) * 32;
                    _stream = new Material(shader) { name = "Dòng nước" };
                    _stream.EnableKeyword("STREAM");
                    _stream.SetVector(Motion,new Vector4(rect.width,rect.height,span.x,span.y));
                    float level = type==ElementType.Hoa ? 0.5f : VillageGround.WaterLevel;
                    _stream.SetFloat("_WaterTop",key=="Nuoc" ? rect.height : (5f+level)*32+5);
                    sr.sharedMaterial = _stream;
                }
                else if(underground) continue;
                else if (key is "Toàn cảnh" or "Phong cảnh" or "L1_Troi")
                    sr.sharedMaterial = _sky;
                else if (key.StartsWith("Cay_") || key is "Thông" or "Tán cây")
                    Bend(sr,0.021f,0.20f);
                else if (key is "CayCoThu" or "Cổ thụ")
                    Bend(sr,0.008f,0.66f);
                else if (key is "Trúc" or "Rặng trúc" or "Trúc bờ suối")
                    Bend(sr,0.032f,0.09f);
                else if (key == "Cảnh vật" && type == ElementType.Moc && !station)
                    Bend(sr,0.045f,0.44f);
                else if (key is "Bui_Tron" or "BuiGai" or "Bui_Thap" or "LinhThao" or "Hoa" or "HoaDong")
                    Bend(sr,0.062f,0.09f);
                else if (key is "DuongXi" or "CoCao" or "LuaMi" or "LauSay")
                    Bend(sr,0.088f,0.05f);
            }
        }

        private void Bend(SpriteRenderer sr,float amount,float root)
        {
            var s = sr.sprite;
            Rect r = s.rect;
            float width = s.texture.width, height = s.texture.height;
            Vector3 scale = sr.transform.lossyScale;
            float distance = Mathf.Min(amount * sr.bounds.size.y,0.155f) / Mathf.Max(0.001f,Mathf.Abs(scale.x));
            float phase = 0.42f*sr.transform.position.x + sr.transform.position.y*0.13f;
            sr.sharedMaterial = _foliage;
            sr.GetPropertyBlock(_properties);
            _properties.SetVector(Area,new Vector4(r.x/width,r.y/height,r.width/width,r.height/height));
            _properties.SetVector(Motion,new Vector4(phase,distance,distance/s.bounds.size.x,root));
            sr.SetPropertyBlock(_properties);
        }

        private void Palette(ElementType type,bool station)
        {
            Color32 sun = new Color32(255,252,235,120);
            Color32 shade = new Color32(197,228,255,140);
            var layer = new Vector4(0.59f,2.45f,1,0);
            if (!station)
            {
                switch (type)
                {
                    case ElementType.Kim:
                        sun = new Color32(255,244,234,144);
                        shade = new Color32(218,212,254,147);
                        layer = new Vector4(0.68f,3.1f,1,1);
                        break;
                    case ElementType.Moc:
                        layer = new Vector4(0.76f,4.2f,2,0);
                        break;
                    case ElementType.Hoa:
                        sun = new Color32(255,203,105,116);
                        shade = new Color32(244,106,74,138);
                        layer = new Vector4(0.655f,2.95f,0,0);
                        break;
                    case ElementType.Tho:
                        sun = new Color32(255,242,197,126);
                        shade = new Color32(249,212,155,135);
                        layer = new Vector4(0.69f,3.2f,1,0);
                        break;
                }
            }
            _sky.SetColor("_Sun",sun);
            _sky.SetColor("_Shade",shade);
            _sky.SetVector(Motion,layer);
        }

        private void ApplyDetail()
        {
            bool low = Core.CombatDetail.Low;
            _sky.DisableKeyword(low ? "CLOUD_BAND" : "CLOUD_LIGHT");
            _sky.EnableKeyword(low ? "CLOUD_LIGHT" : "CLOUD_BAND");
        }

        internal void Dispose()
        {
            Core.CombatDetail.Changed -= ApplyDetail;
            Object.Destroy(_stream);
            Object.Destroy(_sky);
            Object.Destroy(_foliage);
            Object.Destroy(_clouds);
        }
    }
}
