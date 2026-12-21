using System.Collections.Generic;
using MaPhap.Elements;
using MaPhap.Placeholder;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Đặt hiệu ứng theo cảnh vật thật một lần khi vào map. Không đụng tới bộ số ngẫu nhiên của chiến đấu.</summary>
    [DefaultExecutionOrder(110)]
    [DisallowMultipleComponent]
    public sealed class MapAmbience : MonoBehaviour
    {
        private enum Motion { Leaf, Ember, Smoke, Fire, Glint, Reflection, Drop, Firefly, Orbit }

        private struct Particle
        {
            internal SpriteRenderer Image;
            internal Motion Kind;
            internal Vector2 Origin;
            internal Color Tint;
            internal float Spread, Travel, Phase, Rate, Size;
        }

        private const int Limit = 48;
        private const float Tau = Mathf.PI*2;
        private readonly List<Particle> _pieces = new List<Particle>(Limit);
        private AmbientArt _art;
        private SceneryWind _wind;
        private Transform _root;
        private Camera _camera;
        private ElementType _region;
        private Material _still;

        internal void Build(OriginJourney journey)
        {
            _camera = Camera.main;
            _region = journey == null ? ElementType.Moc : journey.Town ? ElementType.Tho : journey.Profile.Local;
            _art = new AmbientArt();
            _root = new GameObject("Không khí").transform;
            _root.SetParent(transform,false);
            var scenery = GetComponentsInChildren<SpriteRenderer>();
            // Dùng một vật liệu chung cho cảnh tĩnh, kể cả hang không có gió.
            _still = new Material(Resources.Load<Shader>("SceneBreeze")) { name = "Cảnh cuộn" };
            _still.EnableKeyword("STILL_SPRITE");
            foreach (var sr in scenery)
            {
                // Khung NPC và sprite cắt từ atlas giữ vật liệu gốc để không lẫn ô bên cạnh.
                var sprite = sr.sprite;
                if (!sprite || !sr.sharedMaterial || sr.TryGetComponent<NpcIdle>(out _) ||
                    sprite.rect.width != sprite.texture.width || sprite.rect.height != sprite.texture.height) continue;
                if (sr.sharedMaterial.shader.name is "Sprites/Default" or "Universal Render Pipeline/2D/Sprite-Lit-Default"
                    or "Universal Render Pipeline/2D/Sprite-Unlit-Default")
                    sr.sharedMaterial = _still;
            }
            if (gameObject.scene.name != "Map_HangSoi")
                _wind = new SceneryWind(scenery,_region,journey == null || journey.Station);
            bool river = false;
            foreach (var sr in scenery)
                if (sr.name == "Nuoc") river = true;
            foreach (var sr in scenery)
            {
                if (sr.sprite == null) continue;
                string key = sr.name;
                var b = sr.bounds;
                if (key.StartsWith("NPC_")) NpcIdle.Attach(sr);
                else if (key.StartsWith("Cay_") || key is "Tán cây" or "Thông" or "CayCoThu" or "Cổ thụ")
                    Canopy(b,false);
                else if (key is "Trúc" or "Rặng trúc" or "Trúc bờ suối") Canopy(b,true);
                else if (key == "Lò rèn") Forge(b);
                else if (key == "Lò gốm")
                    Cluster(Motion.Ember,_art.Spark,new Vector2(b.center.x,b.min.y+b.size.y*0.2f),
                        0.25f,1.35f,new Color32(255,187,72,240),3,2.35f);
                else if (key == "Cau" && river)
                    // Các cầu dã ngoại bắc qua lòng suối. Đặt vệt sáng dưới cả mép sóng thấp nhất.
                    Water(b.min.x,b.max.x,-0.38f);
                else if (key.StartsWith("PhaLe"))
                    Cluster(Motion.Glint,_art.Glint,new Vector2(b.center.x,b.max.y-0.16f),
                        b.size.x*0.28f,0.24f,new Color32(185,253,255,219),2,4.6f);
                else if (key == "ThachNhu") Drip(b);
                else if (key is "LinhThao" or "Nam" or "DuongXi" or "Giếng tưới")
                    Cluster(Motion.Firefly,_art.Spark,b.center,0.72f,0.83f,new Color32(237,255,116,215),1,5.4f);
                else if (key == "Ngũ hành")
                    Cluster(Motion.Orbit,_art.Glint,b.center,1.1f,0.55f,new Color32(255,235,150,210),3,6.2f);
                else if (key is "Lầu chuông" or "DauCot" or "Tháp canh" or "HoaDong")
                    Cluster(Motion.Glint,_art.Glint,new Vector2(b.center.x,b.max.y-b.size.y*0.24f),
                        b.size.x*0.32f,b.size.y*0.22f,new Color32(255,237,145,205),2,5.1f);
            }
            if (journey != null && journey.Village && _region is ElementType.Moc or ElementType.Thuy)
                Water(journey.Layout.Span.x,journey.Layout.Span.y,VillageGround.WaterLevel);
            Draw(Time.time);
        }

        private void Forge(Bounds b)
        {
            // Vị trí ống khói và cửa lửa tính theo kích thước từng lò.
            float chimney = _region switch
            {
                ElementType.Kim => 0.205f, ElementType.Hoa => 0.265f, _ => 0.31f
            };
            float hearth = _region switch
            {
                ElementType.Kim => 0.152f, ElementType.Moc => 0.242f, ElementType.Hoa => 0.135f, _ => 0.19f
            };
            var top = new Vector2(b.center.x+b.size.x*chimney,b.max.y-0.03f);
            var fire = new Vector2(b.center.x+b.size.x*hearth,b.min.y+b.size.y*0.185f);
            Cluster(Motion.Smoke,_art.Smoke,top,0.075f,2.38f,new Color32(237,227,208,129),5,4.25f);
            Cluster(Motion.Ember,_art.Spark,fire,0.15f,1.27f,new Color32(255,190,68,255),4,1.94f);
            Cluster(Motion.Fire,_art.Glow,fire,0,0,new Color32(255,205,61,129),1,1);
        }

        private void Canopy(Bounds tree,bool bamboo)
        {
            Sprite leaf = bamboo ? _art.Reed : _region switch
            {
                ElementType.Kim or ElementType.Tho => _art.Needle,
                ElementType.Hoa => _art.Maple,
                ElementType.Thuy => _art.Reed,
                _ => _art.Leaf
            };
            Color32 tint = bamboo ? new Color32(180,228,88,230) : _region switch
            {
                ElementType.Kim => new Color32(246,208,92,236),
                ElementType.Moc => new Color32(176,225,67,246),
                ElementType.Thuy => new Color32(133,211,74,232),
                ElementType.Hoa => new Color32(255,105,44,246),
                _ => new Color32(172,206,154,228)
            };
            float h = tree.size.y * (bamboo ? 0.68f : 0.73f);
            int count = bamboo ? 2 : tree.size.y > 6.5f ? 4 : 3;
            Cluster(Motion.Leaf,leaf,new Vector2(tree.center.x,tree.min.y+h),
                tree.size.x*0.33f,h,tint,count,4.8f+0.24f*h);
        }

        private void Water(float left,float right,float level)
        {
            int cells = Mathf.Max(1,Mathf.RoundToInt((right-left)/2.7f));
            for (int i=0;i<cells;i++)
            {
                float x = Mathf.Lerp(left,right,(i+0.5f)/cells);
                Cluster(Motion.Reflection,_art.Ripple,new Vector2(x,level-0.05f),
                    0.54f,0.15f,new Color32(191,253,255,215),1,2.9f);
            }
        }

        private void Drip(Bounds b)
        {
            Vector2 tip = new Vector2(b.center.x,b.min.y);
            float distance = 0;
            foreach (var hit in Physics2D.RaycastAll(tip,Vector2.down,18))
            {
                if (hit.distance < 0.1f || hit.collider.isTrigger || hit.rigidbody || !hit.transform.IsChildOf(transform)) continue;
                distance = hit.distance;
                break;
            }
            if (distance > 1)
                Cluster(Motion.Drop,_art.Drop,tip,0,distance,new Color32(148,220,255,218),1,5.7f);
        }

        private void Cluster(Motion kind,Sprite sprite,Vector2 from,float width,float height,Color color,int count,float period)
        {
            float seed = Mathf.Repeat(from.x*0.346f+from.y*0.73f,1);
            for (int i=0;i<count && _pieces.Count<Limit;i++)
            {
                var image = new GameObject(kind.ToString()).AddComponent<SpriteRenderer>();
                image.transform.SetParent(_root,false);
                image.sprite = sprite;
                image.sortingOrder = kind == Motion.Reflection ? 13 : kind == Motion.Orbit ? 5 : -3;
                float variant = Mathf.Repeat(seed+i*0.618f,1);
                _pieces.Add(new Particle
                {
                    Image = image, Kind = kind, Origin = from, Spread = width, Travel = height,
                    Phase = Mathf.Repeat(seed+(float)i/count,1), Rate = 1f/(period*(0.90f+variant*0.2f)),
                    Size = 0.72f+variant*0.45f, Tint = color
                });
            }
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            Draw(Time.time);
        }

        private void Draw(float time)
        {
            if (!_camera) return;
            Vector3 eye = _camera.transform.position;
            float half = _camera.orthographicSize;
            float radius = half*_camera.aspect + 2;
            float breeze = Mathf.Sin(time*0.64f)*0.24f;
            foreach (var p in _pieces)
            {
                var image = p.Image;
                if (Mathf.Abs(p.Origin.x-eye.x) > radius+p.Spread || Mathf.Abs(p.Origin.y-eye.y) > half+p.Travel+2)
                {
                    image.enabled = false;
                    continue;
                }
                float clock = time*p.Rate+p.Phase;
                float cycle = Mathf.Floor(clock);
                float t = clock-cycle;
                float seed = Mathf.Repeat(p.Phase*7.37f+cycle*0.618f,1f);
                float angle = seed*Tau;
                float alpha = Mathf.Clamp01(Mathf.Min(t,1-t)*6);
                float scaleX = p.Size, scaleY = p.Size, rotation = 0;
                Vector2 at = p.Origin;
                at.x += (seed*2-1)*p.Spread;
                switch (p.Kind)
                {
                    case Motion.Leaf:
                        float sway = angle+t*Tau*1.65f;
                        at.x += Mathf.Sin(sway)*0.46f + breeze + t*(0.85f+p.Phase);
                        at.y -= p.Travel*(0.07f+0.91f*t) + Mathf.Sin(sway*2)*0.085f;
                        rotation = -38+65*Mathf.Cos(sway)+20*Mathf.Sin(time*2.7f+angle);
                        scaleX *= 1.22f;
                        scaleY *= 0.49f+0.82f*Mathf.Abs(Mathf.Cos(sway*1.56f));
                        image.flipX = Mathf.Cos(sway*1.56f)<0;
                        break;
                    case Motion.Smoke:
                        at.y += p.Travel*t;
                        at.x += t*(0.98f+0.45f*Mathf.Sin(time*0.78f)+seed*0.42f)+0.14f*Mathf.Sin(9*t+angle)*t;
                        scaleX = scaleY = (0.65f+1.85f*t)*p.Size;
                        alpha *= 1-t*t;
                        break;
                    case Motion.Fire:
                        float heat = 0.55f+0.22f*Mathf.Sin(time*10)+0.18f*Mathf.Sin(time*17.7f);
                        scaleX = 1.34f+heat*0.46f;
                        scaleY = 1.12f+heat*0.86f;
                        at.y += heat*0.07f;
                        alpha = heat;
                        break;
                    case Motion.Ember:
                        at.x += 0.18f*Mathf.Sin(11*t+angle) + t*(0.3f+breeze);
                        at.y += t*p.Travel;
                        scaleX *= 0.98f;
                        scaleY *= 1.1f-t*0.48f;
                        alpha *= (1-t*t)*(0.88f+0.12f*Mathf.Sin(28*t));
                        break;
                    case Motion.Reflection:
                        at.y -= seed*p.Travel;
                        at.x += 0.55f*(t-0.5f);
                        scaleX *= 0.5f+1.48f*Mathf.Sin(Mathf.PI*t);
                        alpha *= Mathf.Sin(Mathf.PI*t);
                        break;
                    case Motion.Drop:
                        float fall = Mathf.Clamp01((t-0.1f)*5);
                        at.y -= fall*fall*p.Travel;
                        scaleY *= 0.5f+fall;
                        alpha *= Mathf.Clamp01((0.3f-t)*28);
                        break;
                    case Motion.Glint:
                        at.y -= p.Travel*Mathf.Sin(angle);
                        alpha *= Mathf.Max(0,Mathf.Sin(t*Tau));
                        scaleX = scaleY = p.Size*alpha;
                        break;
                    case Motion.Firefly:
                        at.x += Mathf.Sin(8*t+angle)*0.27f;
                        at.y += p.Travel*t + Mathf.Cos(time*2+angle)*0.12f;
                        alpha *= 0.6f+0.4f*Mathf.Sin(time*3.4f+angle);
                        break;
                    case Motion.Orbit:
                        at.x = p.Origin.x+Mathf.Cos(t*Tau)*p.Spread;
                        at.y += Mathf.Sin(t*Tau)*p.Travel-Mathf.Sin(time*2)*0.16f;
                        alpha = 0.72f+0.26f*Mathf.Sin(t*Tau);
                        break;
                }
                image.enabled = alpha > 0.035f;
                if (!image.enabled) continue;
                Color tint = p.Tint;
                tint.a *= alpha;
                image.color = tint;
                image.transform.SetPositionAndRotation(at,Quaternion.Euler(0,0,rotation));
                image.transform.localScale = new Vector3(scaleX,scaleY,1);
            }
        }

        private void OnDestroy()
        {
            _art?.Dispose();
            _wind?.Dispose();
            if (_still) Destroy(_still);
        }
    }
}
