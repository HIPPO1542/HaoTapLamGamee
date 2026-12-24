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
        private static readonly Unity.Profiling.ProfilerMarker MeasureAmbience = new Unity.Profiling.ProfilerMarker("MaPhap.Ambience");
        private enum Motion { Leaf, Ember, Smoke, Fire, Glint, Reflection, Drop, Firefly, Orbit, Butterfly, Swallow, Bat, Fish, Sand, Torch, Cascade, Mist }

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

        internal void Build(OriginJourney journey)
        {
            _camera = Camera.main;
            int zone=journey ? WorldAtlas.Number(journey.Here) : 0;
            _region = zone!=0 ? WorldAtlas.Theme(zone) : journey ? journey.Profile.Local : ElementType.Moc;
            _art = new AmbientArt();
            _root = new GameObject("Không khí").transform;
            _root.SetParent(transform,false);
            var scenery = GetComponentsInChildren<SpriteRenderer>();
            _wind = new SceneryWind(scenery,_region,journey == null || journey.Station,gameObject.scene.name=="Map_HangSoi", !journey || !journey.Town);
            if (_region==ElementType.Moc && journey!=null && (journey.Village || journey.Here=="Map_BiaRung"))
            {
                // Keep the same particle limit on the longer route.
                float edge = journey.Village ? VillageLayout.WoodRight : RegionalMap.WoodForestRight;
                for (float x=1;x<edge;x+=22)
                    Cluster(Motion.Swallow,_art.Swallow(false),new Vector2(x,6.7f),12,1.6f,
                        new Color32(103,134,161,214),2,16f);
                foreach (var point in journey.Village
                    ? new[]{new Vector2(-3,3.2f),new Vector2(15,2.7f),new Vector2(33,1),new Vector2(49,1.6f)}
                    : new[]{new Vector2(1,1),new Vector2(21,1.2f),new Vector2(38,3.6f),new Vector2(59,1.1f),new Vector2(75,2.6f)})
                    Cluster(Motion.Butterfly,_art.Butterfly,point,1.7f,0.8f,new Color32(255,202,86,255),2,7f);
            }
            string scene=gameObject.scene.name;
            if(scene=="Map_HangSoi")
            {
                foreach(var gate in GetComponentsInChildren<MapExit>())
                {
                    if(gate.Kind!=MapExitKind.Side) continue;
                    var mount=(Vector2)gate.ArrivePosition+new Vector2(gate.transform.position.x<0 ? 1 : -1,1.25f);
                    Cluster(Motion.Torch,_art.Torch,mount,0,0,new Color32(255,185,87,255),1,1);
                    Cluster(Motion.Fire,_art.Glow,mount+Vector2.up*0.13f,0,0,new Color32(255,145,60,196),1,1);
                }
                for(float x=0;x<35;x+=14)
                    Cluster(Motion.Bat,_art.Bat(false),new Vector2(x,5.4f),5,0.7f,new Color32(176,153,205,230),2,6);
            }
            else if(journey && !journey.Station)
            {
                if(journey.Village && _region is ElementType.Moc or ElementType.Thuy)
                    Water(journey.Layout.Span.x,journey.Layout.Span.y,VillageGround.WaterLevel);
                if(journey.Village && _region==ElementType.Hoa)
                    Cluster(Motion.Ember,_art.Spark,new Vector2(25,0.55f),2.6f,1.45f,new Color32(255,173,64,244),5,2.6f);
                float right=zone!=0 ? WorldAtlas.Right(zone) : RegionalMap.RightEdge(scene);
                for(float x=0;x<right;x+=17)
                {
                    if(zone!=0 && _region==ElementType.Moc || scene=="Map_TanTich")
                        Cluster(Motion.Firefly,_art.Spark,new Vector2(x,1),7,4,new Color32(161,231,255,197),3,6);
                    else if(_region==ElementType.Hoa)
                        Cluster(Motion.Ember,_art.Spark,new Vector2(x,1),7,4,new Color32(255,165,80,212),3,4);
                    else if(_region==ElementType.Tho)
                        Cluster(Motion.Sand,_art.Needle,new Vector2(x,2),9,1,new Color32(246,208,129,178),3,6);
                    else if(!journey.Town && _region!=ElementType.Moc && scene=="Map_BiaRung")
                        Cluster(Motion.Swallow,_art.Swallow(false),new Vector2(x,6),8,1,new Color32(147,161,174,224),2,10);
                }
            }
            if (zone==7)
            {
                Cluster(Motion.Glint,_art.Glint,new Vector2(17.5f,2.45f),1.1f,.3f,
                    new Color32(208,251,255,204),4,2.5f);
                Cluster(Motion.Butterfly,_art.Butterfly,new Vector2(27,3),3,1.4f,
                    new Color32(255,209,121,232),3,4.6f);
            }
            if (zone is 10 or 11)
            {
                float x=zone==10?18:46;
                float bottom=zone==10?3:0;
                Cluster(Motion.Cascade,_art.Drop,new Vector2(x,13),zone==11?4:2,13-bottom,
                    new Color32(192,240,255,170),16,1.15f);
                Cluster(Motion.Mist,_art.Glow,new Vector2(x,bottom+.15f),3,1.1f,
                    new Color32(205,247,255,70),6,2.3f);
            }
            if (zone is 9 or 18 or 20 or 23 or 26)
            {
                for(int x=0;x<WorldAtlas.Right(zone);x+=16)
                    Cluster(Motion.Mist,_art.Glow,new Vector2(x,.4f),7,1.4f,
                        zone==20 ? new Color32(172,241,88,112) : new Color32(168,210,233,94),3,5);
            }
            if (zone is 12 or 20 or 29)
                Water(zone==20?25:zone==29?2:16,zone==20?44:zone==29?15:36,zone==20?.25f:zone==29?-.3f:-.45f);
            bool river = false;
            foreach (var sr in scenery)
                if (sr.name == "Nuoc") river = true;
            if (river)
                foreach(var bridge in scenery)
                    if(bridge.name=="Cau") Water(bridge.bounds.min.x,bridge.bounds.max.x,-0.38f);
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
            if(_region==ElementType.Thuy && right-left>3)
            {
                float center=(left+right)*0.5f;
                Cluster(Motion.Fish,_art.Fish,new Vector2(center,level-0.28f),
                    Mathf.Min(2,(right-left)*0.38f),0.18f,new Color32(245,163,78,215),2,5.4f);
            }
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
                image.sortingOrder = kind is Motion.Reflection or Motion.Fish ? 13 : kind == Motion.Orbit ? 5 : -3;
                float variant = Mathf.Repeat(seed+i*0.618f,1);
                _pieces.Add(new Particle
                {
                    Image = image, Kind = kind, Origin = from, Spread = width, Travel = height,
                    Phase = Mathf.Repeat(seed+(float)i/count,1), Rate = 1f/(period*(0.90f+variant*0.2f)),
                    Size = 0.72f+variant*0.45f, Tint = color
                });
            }
        }

        private float _nextDraw;
        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f || Time.time < _nextDraw) return;
            _nextDraw = Time.time + (Core.CombatDetail.Low ? 1f / 30f : 1f / 60f);
            Draw(Time.time);
        }

        private void Draw(float time)
        {
            using var measurement = MeasureAmbience.Auto();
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
                    if (image.enabled) image.enabled = false;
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
                    case Motion.Cascade:
                        at.y-=p.Travel*(.42f*t+.58f*t*t);
                        scaleY*=3+9*t;
                        break;
                    case Motion.Mist:
                        at.y+=p.Travel*t;
                        at.x+=t*2;
                        scaleX*=3+2*t;
                        scaleY*=1.3f+t;
                        break;
                    case Motion.Butterfly:
                        float wing = time*19+angle;
                        at.x += Mathf.Sin(t*Tau+angle)*0.55f;
                        at.y += Mathf.Sin(t*Tau*2)*0.29f+Mathf.Sin(wing)*0.05f;
                        scaleX *= 0.28f+0.68f*Mathf.Abs(Mathf.Cos(wing));
                        rotation = 19*Mathf.Cos(t*Tau+angle);
                        break;
                    case Motion.Sand:
                        at.x=p.Origin.x+(2*t-1)*p.Spread;
                        at.y+=Mathf.Sin(angle+t*Tau)*p.Travel;
                        scaleY*=0.35f;
                        break;
                    case Motion.Fish:
                        image.flipX=seed<0.5f;
                        at.x=p.Origin.x+(image.flipX?-1:1)*(2*t-1)*p.Spread;
                        at.y+=Mathf.Sin(angle+t*Tau)*p.Travel;
                        scaleX*=0.86f+0.13f*Mathf.Sin(time*16+angle);
                        rotation=12*Mathf.Cos(t*Tau+angle);
                        break;
                    case Motion.Bat:
                    case Motion.Swallow:
                        image.sprite = p.Kind==Motion.Bat ? _art.Bat(Mathf.Sin(time*24+angle)>0) :
                            _art.Swallow(Mathf.Sin(time*15+angle)>0.2f);
                        image.flipX = seed<0.5f;
                        at.x = p.Origin.x+(image.flipX?-1:1)*(2*t-1)*p.Spread;
                        at.y += Mathf.Sin(t*Tau+angle)*p.Travel+Mathf.Sin(time*7+angle)*0.055f;
                        rotation = Mathf.Cos(t*Tau+angle)*13;
                        break;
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
                    case Motion.Torch:
                        alpha=1;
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
                        at.x += 1.22f*(t-0.5f) + 0.09f*Mathf.Sin(t*Tau+angle);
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
        }
    }
}
