using System;
using System.Collections.Generic;
using System.Linq;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.World;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Editor
{
    public static partial class BiaRungSceneBuilder
    {
        private const string RegionalEnemies = EnemyDataDir + "/NguThon";
        private const string RegionalPrefabs = "Assets/_Project/Prefabs/Resources";

        // Mỗi loài kế thừa chỉ số của đúng bậc quái. Hai loài đi đường núi dùng số liệu map 5.
        private static EnemyDefinition[] BuildFauna(ElementType type)
        {
            string[] names = type switch
            {
                ElementType.Kim => new[] { "Bọ Kim Dương", "Chồn Nanh Bạc", "Dê Thiết Giáp", "Lợn Máy Đồng", "Ưng Sư", "Bạch Hổ Kim Giáp", "Kim Nghê Giữ Chuông" },
                ElementType.Moc => new[] { "Nấm Chân Lá", "Bọ Ngựa Trúc", "Gấu Trúc Đỏ", "Thụ Nhân Rêu", "Kỳ Đà Hoa", "Báo Sừng Cổ Thụ", "Viên Vương Rừng Già" },
                ElementType.Thuy => new[] { "Cua Càng Đỏ", "Cá Thòi Lòi", "Rái Cá Vỏ Ốc", "Rùa San Hô", "Tôm Hùm Tím", "Giao Long Bích Hải", "Hải Tượng Tàu Đắm" },
                ElementType.Hoa => new[] { "Thằn Lằn Lửa", "Tê Tê Than", "Cáo Bờm Lửa", "Trâu Dung Nham", "Hỏa Tích", "Song Đầu Hỏa Khuyển", "Cự Nhân Lõi Lửa" },
                _ => new[] { "Nhím Cát", "Chuột Chũi", "Tê Tê Ngọc", "Tê Giác Đá", "Bọ Cạp Vàng", "Voi Ma Mút Cổ", "Nhân Sư Sa Thạch" }
            };
            string[] models = { "BoCapDat","SoiNon","SoiXam","GauRung","SoiDauDan","HacLangVuong","GauCoThu","SoiXam_Map5","GauRung_Map5" };
            float[] widths = { 1.26f, 1.45f, 1.72f, 2.03f, 2.28f, 3.35f, 2.95f };
            var atlas = AssetDatabase.LoadAllAssetsAtPath($"{EnemyArtDir}/Fauna_{type}.png")
                .OfType<Sprite>().ToDictionary(s=>s.name);
            var result = new EnemyDefinition[models.Length];
            for (int i = 0; i < result.Length; i++)
            {
                int row = i < 7 ? i : i-5;
                string key = $"{type}_{models[i]}";
                string path = $"{RegionalEnemies}/{key}.asset";
                var source = AssetDatabase.LoadAssetAtPath<EnemyDefinition>($"{EnemyDataDir}/Enemy_{models[i]}.asset");
                var def = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(path);
                if (!def)
                {
                    def = UnityEngine.Object.Instantiate(source);
                    AssetDatabase.CreateAsset(def, path);
                }
                else EditorUtility.CopySerialized(source, def);
                def.name = key;
                var frames = Enumerable.Range(0,4).Select(n=>atlas[$"{type}_{row}_{n}"]).ToArray();
                def.SetRegionalForm(source,names[row],frames,widths[row]);
                EditorUtility.SetDirty(def);
                result[i] = def;
            }
            return result;
        }

        [MenuItem("MaPhap/Dựng địa hình và quái năm tuyến Cụm 1")]
        public static void BuildRegionalMaps()
        {
            EnsureFolder(RegionalEnemies);
            EnsureFolder(RegionalPrefabs + "/TuyenCum1");
            var previous = _map;
            var enemies = _enemyRoot;
            var white = AssetDatabase.LoadAssetAtPath<Sprite>($"{UiArtDir}/UI_White.png");
            try
            {
                foreach (ElementType type in Enum.GetValues(typeof(ElementType)))
                {
                    var builder = new RegionalBuilder(type, BuildFauna(type), white);
                    foreach (MapSpec spec in Cum1Maps())
                    {
                        if (spec.Scene == "Map_Lang") continue;
                        _map = spec;
                        string scene = spec.Scene;
                        string path = RegionalMap.Path(type, scene);
                        _map.Scene = $"Map_Tuyen_{type}_{scene.Substring(4)}";
                        var root = new GameObject(_map.Scene);
                        try
                        {
                            builder.Build(root.transform, scene);
                            if (!PrefabUtility.SaveAsPrefabAsset(root,$"{RegionalPrefabs}/{path}.prefab"))
                                throw new InvalidOperationException(path);
                        }
                        finally { UnityEngine.Object.DestroyImmediate(root); }
                    }
                    Debug.Log($"Đã dựng địa hình và quái {type}.");
                }
                AssetDatabase.SaveAssets();
            }
            finally { _map = previous; _enemyRoot = enemies; }
        }

        private sealed partial class RegionalBuilder
        {
            private ElementType Region { get; }
            private readonly EnemyDefinition[] _fauna;
            private readonly Sprite _white;
            private readonly List<(int Role, float X, Ledge Flat, bool Terrain, bool Rare)> _residents = new();
            private Transform _decor, _gates;
            private bool _cave;

            public RegionalBuilder(ElementType type, EnemyDefinition[] fauna, Sprite white)
            {
                Region = type;
                _fauna = fauna;
                _white = white;
            }

            public void Build(Transform root, string scene)
            {
                _residents.Clear();
                _map.Water = Array.Empty<Rect>();
                _map.Back = Array.Empty<Solid>();
                _decor = Group(root,"Canh");
                _gates = Group(root,"Exits");
                _enemyRoot = Group(root,"Enemies");
                if (Region == ElementType.Tho || Region == ElementType.Kim)
                {
                    _map.Ground = "L6_DatSoi";
                    _map.GroundRow = 9;
                }
                _cave = scene == "Map_HangSoi";
                if (Region == ElementType.Hoa || _cave)
                {
                    _map.Ground = "L6_DatHang";
                    _map.GroundRow = 17;
                }
                _map.MaxX = RegionalMap.RightEdge(scene);
                switch (scene)
                {
                    case "Map_Nha": HouseGarden(); break;
                    case "Map_CanhDong": Meadow(); break;
                    case "Map_BiaRung": Forest(); break;
                    case "Map_DuongMon": Ridge(); break;
                    case "Map_HangSoi": Den(); break;
                    case "Map_TanTich": Ruins(); break;
                    default: throw new InvalidOperationException(scene);
                }
                float x = _map.Start.x;
                root.gameObject.AddComponent<RegionalMap>().SetEntry(new Vector3(x, Floor(x)+0.8f));
                PlaceResidents();
                BuildTerrain(root);
            }

            // Mặt cắt đất của từng tuyến. Bậc nổi, trần, vách và nền hầm dùng cùng bộ tô địa hình gốc.
            private void Land(params float[] xy)
            {
                var floor = Line(xy);
                // Đường chính lên hoặc xuống tối đa 1 ô cho mỗi 2 ô ngang (khoảng 26,6°).
                for (int i=1; i<floor.Length; i++)
                {
                    Vector2 step = floor[i] - floor[i-1];
                    if (Mathf.Abs(step.y) > step.x * 0.5f + 0.001f)
                        throw new InvalidOperationException($"{_map.Scene} quá dốc ở {floor[i]}");
                }
                if (_cave) floor[floor.Length-1].x = _map.MaxX+2;
                _map.Solids = new[] { new Solid(floor) };
            }
            private float Floor(float x) => Solid.At(_map.Solids[0].Top,x,true);
            private void Span(float[] top, float[] bottom)
            {
                var ledge = new Solid(Line(top),Line(bottom));
                _map.Solids = _map.Solids.Append(ledge).ToArray();
            }
            private void Tunnel(float x, float end, float top, float clearance)
            {
                Span(new[] { x,top, end,top }, new[] { x,clearance, (x+end)*0.5f,clearance+0.3f, end,clearance });
                _map.Back = _map.Back.Append(new Solid(Line(x+0.15f,clearance+0.48f,end-0.15f,clearance+0.48f))).ToArray();
            }
            private void Pool(float start, float end, float y)
            {
                _map.Water = _map.Water.Append(new Rect(start,-3,end-start,y+3)).ToArray();
            }
            private void Tree(params float[] xs)
            {
                foreach (float x in xs) Decor("Cay_1",_decor,x,-30);
            }
            private void Underbrush(params float[] xs)
            {
                string[] props = Region switch
                {
                    ElementType.Kim => new[] { "Da_Chong", "HoaDong", "Da_Nho" },
                    ElementType.Moc => new[] { "DuongXi", "Nam", "Bui_Tron" },
                    ElementType.Thuy => new[] { "LauSay", "Da_Reu", "ThungGo" },
                    ElementType.Hoa => new[] { "Da_Nhon", "Xuong", "Da_Chong" },
                    _ => new[] { "ThapDa", "BuiGai", "Da_Nho" }
                };
                for (int i=0;i<xs.Length;i++) Decor(props[i%3],_decor,xs[i],-6);
            }
            private void At(int role, params float[] xs)
            {
                foreach (float x in xs) OnGround(role,x,Floor(x)+0.1f);
            }
            private void OnRoof(int role, params float[] xs)
            {
                foreach (float x in xs) OnGround(role,x,_map.SurfaceFrom);
            }
            private void OnGround(int role, float x, float from, bool rare = false)
            {
                float y = GroundAt(x,from);
                foreach (var solid in _map.Solids)
                {
                    var top = solid.Top;
                    for (int i=1; i<top.Length; i++)
                    {
                        Vector2 a = top[i-1], b = top[i];
                        if (a.y != b.y || !Mathf.Approximately(a.y,y) || x < a.x || x > b.x) continue;
                        SpawnOnFlat(role,x,new Ledge(a.x,b.x,y),true,rare);
                        return;
                    }
                }
                throw new InvalidOperationException($"{_map.Scene}: {_fauna[role].DisplayName} ở x={x} nằm trên dốc.");
            }
            private void SpawnOnFlat(int role, float x, Ledge flat, bool terrain = false, bool rare = false)
                => _residents.Add((role,x,flat,terrain,rare));

            // Chờ đủ cửa và quái rồi chia khoảng tuần tra. Khi giao chiến vẫn dùng đường đi gốc.
            private void PlaceResidents()
            {
                var exits = _gates.GetComponentsInChildren<MapExit>();
                const float tierHeight = 3.2f;
                foreach (var (role,x,flat,terrain,rare) in _residents)
                {
                    var def = _fauna[role];
                    Vector2 half = def.Sprite.bounds.extents * def.BodyScale;
                    float margin = half.x + Px;
                    float left = Mathf.Max(flat.MinX,MapMinX) + margin;
                    float right = Mathf.Min(flat.MaxX,MapMaxX) - margin;
                    void KeepClear(float center, float distance)
                    {
                        if (center < x) left = Mathf.Max(left,center+distance);
                        else right = Mathf.Min(right,center-distance);
                    }
                    foreach (var exit in exits)
                    {
                        Vector2 arrival = exit.ArrivePosition;
                        float dy = Mathf.Abs(flat.Y+half.y-arrival.y);
                        float gap = (exit.Kind==MapExitKind.Side || dy<tierHeight) ? 3f+half.x : 0f;
                        // Tinh anh và boss cùng tầng không phát hiện người vừa qua cửa.
                        if (def.AggroRange>0f && dy <= def.AttackHeight+1.6f) gap = Mathf.Max(gap,def.AggroRange+0.25f);
                        if (gap>0f) KeepClear(arrival.x,gap);
                    }
                    foreach (var other in _residents)
                    {
                        if (other.X==x || Mathf.Abs(other.Flat.Y-flat.Y)>=tierHeight) continue;
                        KeepClear((x+other.X)*0.5f, Mathf.Max(1.7f,half.x+0.8f));
                    }
                    if (x<left || x>right || left>=right)
                        throw new InvalidOperationException($"{_map.Scene}: {def.DisplayName} ở x={x} cần nằm trong [{left}, {right}].");
                    CreateEnemy(def,x,_enemyRoot,_white,terrain ? new Ledge(0,0,flat.Y+0.1f) : flat,
                        rare ? TreeTopSuperChance : 0f,new Vector2(left,right));
                }
            }
            private void Shelf(int role, float x, float y, bool rare = false)
            {
                string sprite = _cave ? "Buc_Hang_5" :
                    _map.Ground == "L6_DatRung" ? "Buc_Dat_5" : "Buc_Da_5";
                var ledge = Platform(_decor,sprite,x,y,sprite=="Buc_Hang_5" ? 6 : sprite=="Buc_Dat_5" ? 9 : 10);
                if (role>=0) SpawnOnFlat(role,x,ledge,rare:rare);
            }
            private void Door(string id, float x, string text, string scene, string exit)
            {
                DoorExit(id,_gates,new Vector2(x,Floor(x)+0.8f),text,1.9f,scene,exit,1.55f);
            }
            private void Edge(string id, bool right, string text, string target, string arrival)
            {
                if (right && !_cave) ExtendRoute();
                SideExit(id,_gates,right,text,target,arrival);
            }

            // Extend the road beyond the original quest landmarks. Keep the same roster.
            private void ExtendRoute()
            {
                var path = _map.Solids[0].Top.ToList();
                Vector2 start = path.Last();
                float length = _map.MaxX+2-start.x;
                if (length<10) return;
                int n = Mathf.RoundToInt(length/12f);
                float step=length/n;
                var movers=_residents.Where(r=>!r.Rare && r.Role!=5 && r.Role!=6)
                    .OrderByDescending(r=>r.X).Take(Mathf.Max(1,n-1)).ToArray();
                for (int i=0;i<n;i++)
                {
                    float x=start.x+i*step;
                    float rise=Mathf.Sin((i+1)*1.67f+(int)Region)*1.8f;
                    float h=Mathf.Clamp(path.Last().y+rise,0,4.5f);
                    h=Mathf.Clamp(h,path.Last().y-2,path.Last().y+2);
                    path.Add(new Vector2(x+4,h));
                    path.Add(new Vector2(x+step,h));
                }
                _map.Solids[0]=new Solid(path.ToArray());
                for(int i=0;i<n;i++)
                {
                    float x=start.x+i*step;
                    float mid=x+step*0.5f+1;
                    if(i<movers.Length)
                    {
                        _residents.Remove(movers[i]);
                        At(movers[i].Role,mid);
                    }
                    Tree(x+1+(i%2)*3);
                    Underbrush(x+0.5f,x+4,x+step-2);
                    if(i%2==0) Shelf(-1,x+2,Mathf.Max(Floor(x),Floor(x+4))+3.2f);
                }
            }

            private void HouseGarden()
            {
                switch (Region)
                {
                    case ElementType.Kim:
                        Land(-12,1.3f,-10,1.3f,-7,0,-4,0,-1,1.4f,11,1.4f,15,3.2f,20,3.2f);
                        Tree(-9,13); Underbrush(-3,12,16); break;
                    case ElementType.Moc:
                        Land(-12,0,-5,0,-3.6f,-0.6f,-3,-0.6f,1,1.4f,11,1.4f,14,0,15,0,18,1,20,1);
                        Pool(-5,1,-0.25f); Bridge(_decor,-4.9f,-0.6f,0.15f);
                        Tree(-8,11,17); Underbrush(-5,1,14); break;
                    case ElementType.Thuy:
                        Land(-12,0,-5,0,-3.8f,-0.6f,-3,-0.6f,1,1.4f,10,1.4f,13,0,20,0);
                        Pool(-5,0,-0.2f); Bridge(_decor,-4.9f,-1.5f,0.15f);
                        Tree(-9,-2,17.7f); Underbrush(-4,11,16.8f); break;
                    case ElementType.Hoa:
                        Land(-12,1.4f,-10,1.4f,-7,0,-5,0,-2,1.4f,10.5f,1.4f,14,-0.15f,15,-0.15f,18,1.25f,20,1.25f);
                        Tree(-9,14); Underbrush(-3,10.8f,17); break;
                    default:
                        Land(-12,0,-4,0,-1,1.4f,10.4f,1.4f,12.5f,2.4f,14.5f,2.4f,17,1.4f,20,1.4f);
                        Tree(-8,15); Underbrush(-3,1,13); break;
                }
                House(_decor,"Nha_M1",4.5f,29,27,238);
                Scatter(_decor,3,("LinhThao",-6.6f),("LinhThao",-5.6f),("RuongDo",9.6f));
                NameTag(_decor,-6.1f,1.6f,"Cây Linh Thảo");
                NameTag(_decor,9.6f,1.3f,"Rương Đồ Cá Nhân");
                Decor("Gieng",_decor,11.7f,-6);
                Edge("Exit_Lang",true,"Làng","Map_Lang","Exit_Nha");
                Edge("Exit_VuonSau",false,"Cánh Đồng","Map_CanhDong","Exit_VuonNha");
            }

            private void Meadow()
            {
                float garden, flight;
                switch (Region)
                {
                    case ElementType.Kim: // Ba thềm trên mây, đỉnh cao phía đông
                        Land(-12,0,-2.5f,0,1.5f,1.6f,7,1.6f,10,3,16,3,19.5f,1.5f,23,1.5f,27,3.4f,36,3.4f);
                        garden=2; flight=12;
                        Tree(-9,6,18,31); Underbrush(-4,5,13,21,25,33);
                        At(0,-3.5f,6,11,21,28); At(1,15); Shelf(1,26,7.4f);
                        Shelf(1,21,5.8f); Shelf(1,27.5f,11);
                        break;
                    case ElementType.Moc: // Võng rừng và cầu thấp bắc qua suối
                        Land(-12,1.4f,-5,1.4f,-2,0,4.8f,0,7.4f,1,9.4f,1,13.5f,-0.8f,15,-0.8f,18,0.65f,24,0.65f,27,2,30,2,34,0.2f,36,0.2f);
                        garden=-4; flight=21;
                        Pool(8,20,-0.18f); var creek = Bridge(_decor,11,17,-0.04f);
                        Tree(-8,3,8,20,29,33); Underbrush(-6,-1,4,9,17,22,27,32);
                        At(0,0,4,8.4f); SpawnOnFlat(0,13,creek); At(0,18.8f);
                        At(1,23,28); Shelf(1,16,4.2f);
                        Shelf(1,12,5.5f); break;
                    case ElementType.Thuy: // Hai đầm triều, bãi cát giữa các cầu gỗ
                        Land(-12,0.7f,-5,0.7f,-2,-0.7f,3,-0.7f,6,0.6f,12,0.6f,15.5f,-0.9f,23,-0.9f,26.5f,0.75f,30,0.75f,33,0,36,0);
                        garden=7; flight=24;
                        Pool(-5,6,-0.2f); Pool(12,26,-0.12f);
                        var west = Bridge(_decor,-3.7f,5,0.25f);
                        var east = Bridge(_decor,13,24.8f,0.27f);
                        Tree(-7,10,27,33); Underbrush(-4,6,12,25,29);
                        SpawnOnFlat(0,-2.5f,west); SpawnOnFlat(0,2.5f,west); At(0,11);
                        SpawnOnFlat(0,16.5f,east); SpawnOnFlat(0,22,east); At(1,28);
                        Shelf(1,14,4); Shelf(1,24,5.3f);
                        Shelf(1,4,4.6f); break;
                    case ElementType.Hoa: // Triền núi hình phễu, lò bỏ hoang ở đáy
                        Land(-12,2.35f,-2.25f,2.35f,1,0.8f,2.5f,0.8f,5,-0.4f,15.5f,-0.4f,19.5f,1.45f,23,1.45f,27,3.15f,31,3.15f,34,1.8f,36,1.8f);
                        garden=1; flight=17;
                        Tree(-9,4,19,30); Underbrush(-4,2,8,16,21,26,32);
                        At(0,-3.25f,5.8f,10.3f,14.7f,21); At(1,28); Shelf(1,13,3.6f);
                        Shelf(1,9,5.2f); Shelf(1,5,7.6f); break;
                    default: // Hai đường trên và dưới cổng sa thạch
                        Land(-12,0,1.9f,0,4.5f,1.2f,7,1.2f,9.5f,0,24,0,27.25f,1.6f,36,1.6f);
                        Tunnel(10,23,5.4f,3.5f);
                        garden=-3; flight=19;
                        Tree(-7,4,15,28,33); Underbrush(-4,1,7,13,22,26,31);
                        At(0,1,5.75f,10.5f,15,28); At(1,19,23); OnRoof(1,12,20);
                        Shelf(-1,7,3.4f); Shelf(-1,25.7f,3.5f); break;
                }
                Decor("BienGo",_gates,garden,-4);
                Door("Exit_VuonNha",garden,"Lối vườn sau về Nhà","Map_Nha","Exit_VuonSau");
                Edge("Exit_Lang",false,"Làng","Map_Lang","Exit_CongLang");
                Edge("Exit_BiaRung",true,"Bìa Rừng","Map_BiaRung","Exit_CanhDong");
                TopExit("Exit_Troi",_gates,flight,"Đường Mòn","Map_DuongMon","Exit_Troi");
            }

            private void Forest()
            {
                float hidden, den;
                switch (Region)
                {
                    case ElementType.Kim:
                        Land(-12,0.5f,-6,0.5f,-2,2,8,2,11.5f,0.3f,22.5f,0.3f,26,1.9f,29,1.9f,32,3.3f,42,3.3f);
                        hidden=27; den=17;
                        Tree(-8,-1,7,23,29,39); Underbrush(-5,4,11,19,25,33,38);
                        At(2,0,12.6f,21.35f); At(3,6,33.5f); Shelf(3,14,4.5f); Shelf(3,31,8,true);
                        Shelf(3,8,6.2f); break;
                    case ElementType.Moc:
                        _map.MaxX = RegionalMap.WoodForestRight;
                        Land(-12,0,15,0,18,-0.8f,21,-0.8f,24,0.6f,35,0.6f,39,2.35f,
                            47,2.35f,53,0,63,0,68,2,74,2,79,0,82,0);
                        hidden=6; den=43;
                        Pool(14,24,-0.28f); var creek = Bridge(_decor,14.9f,22.6f,0.05f);
                        Tree(-9,-3,16,24,35,48,55,63,73,79);
                        Underbrush(-6,1,5,12,15,22,25,32,38,47,50,56,61,67,72,78);
                        Shelf(-1,32,3.8f);
                        Shelf(-1,58,4.4f);
                        BigDecor("CayCoThu",_decor,hidden-232*Px,TreeBase,-11);
                        foreach (var ledge in new[] {TreeLeft,TreeRight,TreeTop})
                        {
                            var branch=new Ledge(ledge.MinX-TreeX+hidden-232*Px,ledge.MaxX-TreeX+hidden-232*Px,ledge.Y);
                            LedgeCollider("Cành "+ledge.Y,_decor,branch);
                            SpawnOnFlat(3,(branch.MinX+branch.MaxX)*0.5f,branch,rare:ledge.Y==TreeTop.Y);
                        }
                        At(2,-2,29,70); SpawnOnFlat(3,18.5f,creek); At(3,58); Shelf(-1,18.4f,3.6f);
                        break;
                    case ElementType.Thuy:
                        Land(-12,1,3.5f,1,7.5f,-0.8f,13,-0.8f,17,1,20,1,23.5f,-0.7f,29.5f,-0.7f,33.5f,1,42,1);
                        hidden=36; den=-2;
                        Pool(3,17,-0.18f); Pool(20,34,-0.14f);
                        var west = Bridge(_decor,5.5f,15,0.38f);
                        var east = Bridge(_decor,21.5f,32.5f,0.4f);
                        Tree(-8,4,18,33,39); Underbrush(-6,3,16,20,35,39);
                        SpawnOnFlat(2,10,west); At(2,18.5f); SpawnOnFlat(2,31,east);
                        At(3,2.25f); SpawnOnFlat(3,25,east);
                        Shelf(3,8,4.2f); Shelf(3,22,4.6f); Shelf(3,29,7,true);
                        break;
                    case ElementType.Hoa:
                        Land(-12,0,-5,0,0,2.15f,3,2.15f,7,0.25f,10,0.25f,14,2.1f,16,2.1f,21,0,35,0,39,1.8f,42,1.8f);
                        hidden=15; den=27;
                        Tree(-7,3,18,34); Underbrush(-5,2,7,13,16,21,31,37);
                        At(2,1.5f,8.5f,22.45f); At(3,31.75f); Shelf(3,8,5.4f,true);
                        Shelf(3,18,6); Shelf(3,24,4); Shelf(3,2,8);
                        break;
                    default:
                        Land(-12,0,11,0,16,2.25f,22.5f,2.25f,26.5f,0.35f,36,0.35f,39,1.65f,42,1.65f);
                        hidden=4; den=32;
                        Tunnel(-2,9,5.1f,3.2f);
                        Tree(-8,2,10,20,27,39); Underbrush(-5,1,8,15,21,26,35);
                        At(2,-3.5f,8.5f,17); At(3,21.25f,27.75f);
                        OnGround(3,4,_map.SurfaceFrom,true);
                        Shelf(3,12,5); Shelf(3,23,6.4f); break;
                }
                if (Region!=ElementType.Moc)
                {
                    string seal = Region switch { ElementType.Thuy => "ThungGo", ElementType.Hoa => "Da_Nhon",
                        ElementType.Tho => "TruGay", _ => "ThapDa" };
                    Decor(seal,_decor,hidden,-7,false,Floor(hidden)+0.15f);
                }
                BigDecor("CuaHang",_decor,den-186*Px,CaveBase,-20,Floor(den));
                Edge("Exit_CanhDong",false,"Cánh Đồng","Map_CanhDong","Exit_BiaRung");
                Edge("Exit_DuongMon",true,"Đường Mòn","Map_DuongMon","Exit_BiaRung");
                Door("Exit_HangSoi",den,"Hang Sói","Map_HangSoi","Exit_BiaRung");
                Door("Exit_MapAn",hidden,"Có ánh sáng lạ…","Map_TanTich","Exit_GocCay");
            }

            private void Ridge()
            {
                float crack, flight;
                switch (Region)
                {
                    case ElementType.Kim:
                        Land(-12,0,-7,0,-3.8f,1.5f,-1,1.5f,2.5f,3,5.5f,3,9,4.6f,15,4.6f,18.5f,3.1f,21.5f,3.1f,24.5f,1.8f,34,1.8f);
                        crack=20; flight=4;
                        Tree(-8,5,14,23); Underbrush(-4,1,7,16,21,28);
                        At(7,-2.4f,4,10,14); At(8,25.6f);
                        Shelf(7,12,10.2f); Shelf(8,19,7);
                        Shelf(8,0,6.2f); Shelf(8,25,5.5f);
                        break;
                    case ElementType.Moc:
                        Land(-12,1.8f,-5,1.8f,-1,0,4,0,7,-1,13,-1,16,0,22,0,24.5f,1.2f,34,1.2f);
                        crack=21; flight=20;
                        Pool(4,16,-0.3f); var creek = Bridge(_decor,4,16,0.05f);
                        Tree(-7,3,17,24,31); Underbrush(-3,1,4,16,23,28);
                        At(7,0); SpawnOnFlat(7,6,creek); SpawnOnFlat(7,12,creek); At(7,16.95f);
                        At(8,25.75f); Shelf(8,3,4); Shelf(8,14,5.5f); Shelf(8,22,4.6f);
                        Shelf(7,8,8); break;
                    case ElementType.Thuy:
                        Land(-12,0,-3,0,0,-1,6,-1,10,0.9f,15,0.9f,20,-1.1f,25,-1.1f,28.5f,0.55f,34,0.55f);
                        crack=13; flight=2;
                        Pool(-3,9,-0.28f); Pool(15,29,-0.28f);
                        var west = Bridge(_decor,-3,8,0.1f);
                        var east = Bridge(_decor,17.7f,27.6f,0.14f);
                        Tree(-6,10,16,30); Underbrush(-4,9,14,17,29);
                        SpawnOnFlat(7,-1.75f,west); SpawnOnFlat(7,2.6f,west); SpawnOnFlat(7,7,west);
                        SpawnOnFlat(7,19.5f,east); SpawnOnFlat(8,25,east);
                        Shelf(8,1,3.9f); Shelf(8,9,6); Shelf(8,18,4.2f);
                        Shelf(-1,25,5.5f); Shelf(7,22,8); break;
                    case ElementType.Hoa:
                        Land(-12,1.2f,-6,1.2f,-3.5f,0,17,0,22,2.2f,24.5f,2.2f,28.5f,0.4f,34,0.4f);
                        crack=7; flight=23;
                        Tunnel(2,15,5.7f,3.45f);
                        Tree(-9,1,14,26); Underbrush(-6,4,12,17,23,25);
                        At(7,-2.5f,2.5f,11.5f,23); At(8,15.8f);
                        OnRoof(8,5,12);
                        Shelf(7,6,9.4f); Shelf(8,18.5f,5.2f); break;
                    default:
                        Land(-12,0,7.5f,0,10,1.1f,13,1.1f,15.5f,0,27,0,29.5f,1.15f,34,1.15f);
                        crack=11; flight=8;
                        Tunnel(-4,5,5.1f,3.2f); Tunnel(16,26,6.5f,3.7f);
                        Tree(-8,0,12,22,27); Underbrush(-5,4,10,16,24,26);
                        At(7,-2.5f,6.4f,16.7f,25.5f); At(8,2,21);
                        OnRoof(8,0,19);
                        Shelf(7,21,10.1f); Shelf(-1,12,5.1f); break;
                }

                Decor("Da_Nhon",_gates,crack,-6,false,Floor(crack)+0.15f);
                Door("Exit_KheNut",crack,"Khe nứt","Map_HangSoi","Exit_KheNut");
                Edge("Exit_BiaRung",false,"Bìa Rừng","Map_BiaRung","Exit_DuongMon");
                Edge("Exit_Cum2",true,"Cổng Thác Bạc","","");
                Decor("Cong_PhongAn",_decor,_map.MaxX-1.5f,-12);
                TopExit("Exit_Troi",_gates,flight,"Cánh Đồng","Map_CanhDong","Exit_Troi");
            }

            private void Den()
            {
                float hidden, boss, ledgeX, ledgeY;
                float[] roof;
                switch (Region)
                {
                    case ElementType.Kim: // Đường xuống hang từ phía trên
                        Land(-12,3.7f,-8,3.7f,-4.5f,2.1f,4,2.1f,9,0,23,0,27,1.8f,32,1.8f);
                        roof=new float[]{-12,12,-4,12,3,10,9,8,16,10,25,9,32,11};
                        hidden=1; boss=18; ledgeX=23; ledgeY=5.4f;
                        At(7,-3.35f); At(4,11); Shelf(4,5,6.4f); Shelf(4,12,4.4f); Shelf(4,18,6.5f);
                        break;
                    case ElementType.Moc: // Buồng hang cao dần, sảnh dưới vòm rễ
                        Land(-12,0,-3,0,0.5f,1.6f,3,1.6f,6.5f,0,16,0,21,2.25f,32,2.25f);
                        roof=new float[]{-12,7,-1,10,6,8,13,11,21,12,28,10,32,11};
                        hidden=22; boss=13.5f; ledgeX=4; ledgeY=6.2f;
                        At(7,-4); At(4,1.75f,8); Shelf(4,9,4.2f); Shelf(4,16,6.4f);
                        break;
                    case ElementType.Thuy: // Hai bờ nước, sảnh boss ở đảo giữa
                        Land(-12,0.75f,-6,0.75f,-2.5f,-0.8f,4,-0.8f,8,1,20.5f,1,24,-0.65f,25,-0.65f,28.5f,0.9f,32,0.9f);
                        roof=new float[]{-12,8,1,7.4f,9,11,17,11,24,8,32,10};
                        Pool(-6,8,-0.22f); Pool(20,29,-0.22f);
                        var west = Bridge(_decor,-4.6f,6.7f,0.38f);
                        Bridge(_decor,21,27,0.58f);
                        hidden=10; boss=18.6f; ledgeX=23; ledgeY=4.7f;
                        SpawnOnFlat(7,-3.4f,west); SpawnOnFlat(4,1.3f,west);
                        Shelf(4,3,4.2f); Shelf(4,11,5.7f); Shelf(4,18,5);
                        break;
                    case ElementType.Hoa: // Đường gấp xuống lòng núi lửa
                        Land(-12,1,-7,1,-5,0,1,0,5.5f,2,10,2,13.5f,0.4f,24,0.4f,29,2.5f,32,2.5f);
                        roof=new float[]{-12,10,-2,8,7,12,13,9,20,11,24,8,32,10};
                        hidden=0; boss=19.8f; ledgeX=9; ledgeY=7.2f;
                        At(7,-4); At(4,8.5f,14.8f); Shelf(4,2,4.6f); Shelf(4,17,5);
                        break;
                    default: // Lối hầm ngắn trước điện voi
                        Land(-12,0,7,0,10,1.4f,20,1.4f,24,0,32,0);
                        roof=new float[]{-12,9,-6,11,5,11,10,9,17,12,26,9,32,8};
                        Tunnel(-3,5,5,3.4f);
                        hidden=2; boss=16.65f; ledgeX=22; ledgeY=5;
                        At(7,-3); At(4,11.3f); Shelf(4,8,5.4f); OnRoof(4,1); Shelf(4,15,6.5f);
                        break;
                }
                roof[roof.Length-2]=_map.MaxX+2;
                Span(new float[]{-12,17,_map.MaxX+2,17},roof);
                Underbrush(31,33);
                foreach(float x in new[]{-6f,5f,13f,26f})
                    Hanging(_decor,"ThachNhu",x,Solid.At(Line(roof),x,false)+0.22f);
                Scatter(_decor,-8,("PhaLe_Lon",-8f),("MangDa",7),("PhaLe_Lon",boss+2),("PhaLe_Nho",27));
                Scatter(_decor,-5,("Nam",-4),("Xuong",6),("PhaLe_Nho",boss-3));
                At(5,boss);
                Shelf(7,ledgeX,ledgeY);
                Decor("Da_VetCao",_decor,hidden,-8,false,Floor(hidden)+0.12f);
                Edge("Exit_BiaRung",false,"Bìa Rừng","Map_BiaRung","Exit_HangSoi");
                Edge("Exit_KheNut",true,"Đường Mòn","Map_DuongMon","Exit_KheNut");
                Door("Exit_MapAn",hidden,"Có gió lùa sau tảng đá…","Map_TanTich","Exit_HangSoi");
            }

            private void Ruins()
            {
                float boss;
                switch (Region)
                {
                    case ElementType.Kim:
                        Land(-12,0,-6,0,-2,1.8f,1,1.8f,5,3.65f,18.5f,3.65f,22,2.1f,25,2.1f,29,0.35f,34,0.35f);
                        boss=11.6f;
                        Tree(-7,4,22,31); At(7,-0.5f); At(8,6.25f,17,23.5f);
                        Shelf(8,3,7.3f); Shelf(7,14,8); Shelf(7,24,7.5f); Shelf(8,-3,5.6f);
                        break;
                    case ElementType.Moc:
                        Land(-12,2,4,2,8.5f,0,20.5f,0,24,-1,26,-1,30,0.95f,34,0.95f);
                        Pool(19,30,-0.34f); var creek = Bridge(_decor,20,28,0.18f);
                        boss=14.5f;
                        Tree(-8,2,9,20,29); Monument(-6,2);
                        At(7,2); At(8,-3,9.65f,19.35f); SpawnOnFlat(8,25,creek); Shelf(8,22,4); Shelf(7,15,6.2f);
                        SpawnOnFlat(7,-1,RuinAt(-6,RuinFloor,2));
                        break;
                    case ElementType.Thuy:
                        Land(-12,0,-6,0,-3,-1,2,-1,6,1,18,1,22,-1,25,-1,29,0,34,0);
                        Pool(-6,6,-0.18f); Pool(18,29,-0.18f);
                        var west = Bridge(_decor,-6,4.8f,0.1f);
                        var east = Bridge(_decor,19.8f,29,0.1f);
                        boss=12;
                        Tree(-8,6,18,30); SpawnOnFlat(7,2,west); At(8,7.2f,16.8f); SpawnOnFlat(8,25.5f,east);
                        Shelf(8,-2,3.8f); Shelf(8,4,6); Shelf(7,19,4.8f); Shelf(7,23.5f,7.4f);
                        break;
                    case ElementType.Hoa:
                        Land(-12,2,-2,2,2,0.2f,8.5f,0.2f,11,-0.9f,20.5f,-0.9f,23.75f,0.7f,26.25f,0.7f,30,2.5f,34,2.5f);
                        boss=14;
                        Tree(-8,7,25); At(7,-3.5f); At(8,3.25f,7.25f,19.25f,25);
                        Shelf(8,22,5.4f); Shelf(7,13,4); Shelf(7,2,6);
                        break;
                    default:
                        Land(-12,1,-4,1,0,0,19,0,22,1.3f,34,1.3f);
                        boss=10;
                        Tunnel(18,29,6.1f,4.4f);
                        Tree(-8,17,28); At(7,1); At(8,5,16,24);
                        OnRoof(8,20,25.8f); Shelf(7,9,5); Shelf(7,24,10);
                        break;
                }
                At(6,boss);
                Scatter(_decor,-6,("DauCot",boss-4),("TruGay",boss+4),("DauCot",-7),("TruGay",28));
                Underbrush(-6,3,15,26,30);
                Edge("Exit_GocCay",false,"Bìa Rừng","Map_BiaRung","Exit_MapAn");
                Edge("Exit_HangSoi",true,"Hang Sói","Map_HangSoi","Exit_MapAn");
            }

            private void Monument(float left, float y)
            {
                BigDecor("TanTich",_decor,left,RuinBase,-15,y);
                LedgeCollider("Sân đền",_decor,RuinAt(left,RuinFloor,y));
                LedgeCollider("Mái đền",_decor,RuinAt(left,RuinRoof,y));
            }
        }
    }
}
