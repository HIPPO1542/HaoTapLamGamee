using System;
using System.Linq;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.World;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Editor
{
    public static partial class BiaRungSceneBuilder
    {
        private const string AtlasArtDir = "Assets/_Project/Art/Placeholder/Atlas";
        private const string AtlasData = EnemyDataDir + "/Atlas";
        private const string AtlasPrefabs = RegionalPrefabs + "/Atlas";

        [MenuItem("MaPhap/Dựng lại bản đồ Cụm 2–5")]
        public static void BuildAtlas()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            EnsureFolder(AtlasData);
            EnsureFolder(AtlasArtDir);
            EnsureFolder(AtlasPrefabs);
            var previous = _map;
            var enemies = _enemyRoot;
            var preview = UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene();
            try
            {
                var white = AssetDatabase.LoadAssetAtPath<Sprite>($"{UiArtDir}/UI_White.png");
                for (int i=WorldAtlas.First;i<=WorldAtlas.Last;i++)
                {
                    _map = new MapSpec { Scene="Map_Atlas"+i, MaxX=WorldAtlas.Right(i), SafeZone=WorldAtlas.Safe(i) };
                    var root = new GameObject(_map.Scene);
                    UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root,preview);
                    try
                    {
                        var type = WorldAtlas.Theme(i);
                        var species = Roster.Where(s=>s.Map==i).ToArray();
                        var forms = species.Select((s,n)=>s.Form(type,n)).ToArray();
                        var builder = new RegionalBuilder(type,forms,white);
                        builder.BuildLevel(root.transform,i,species);
                        if (!PrefabUtility.SaveAsPrefabAsset(root,$"{AtlasPrefabs}/{i}.prefab"))
                            throw new InvalidOperationException(_map.Scene);
                    }
                    finally { UnityEngine.Object.DestroyImmediate(root); }
                }
                AssetDatabase.SaveAssets();
                Debug.Log("Atlas complete");
            }
            finally
            {
                _map = previous;
                _enemyRoot = enemies;
                UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        private enum Kind { Ground, Perch, Air, Elite, Boss }
        private readonly struct Species
        {
            public readonly int Map;
            public readonly Kind Role;
            private readonly string _name;
            private readonly int _hp,_max,_atk,_power;
            public Species(int map,string name,Kind role,int hp,int max,int atk,int power)
            {
                Map=map; Role=role; _name=name; _hp=hp; _max=max; _atk=atk; _power=power;
            }

            public EnemyDefinition Form(ElementType type,int index)
            {
                string path=$"{AtlasData}/Zone{Map}_{index}.asset";
                var existing=AssetDatabase.LoadAssetAtPath<EnemyDefinition>(path);
                if (existing) return existing;
                string model=Role switch
                {
                    Kind.Boss => Map%2==0 ? "HacLangVuong" : "GauCoThu",
                    Kind.Elite => "SoiDauDan",
                    Kind.Air => "BoCapDat",
                    _ => Map%3==0 ? "GauRung" : Map%3==1 ? "SoiXam" : "SoiNon"
                };
                var source=AssetDatabase.LoadAssetAtPath<EnemyDefinition>($"{RegionalEnemies}/{type}_{model}.asset");
                var form=UnityEngine.Object.Instantiate(source);
                // Chưa có bảng chỉ số nhánh thức tỉnh. Dùng mẫu tạm, không sinh tiền.
                form.Setup(_name,source.Sprite,source.GoldSprite,_hp==0?source.HpMin:_hp,_max==0?source.HpMax:_max,
                    _atk==0?source.CongLucMin:_atk,_power==0?source.CongLucMax:_power,0,0,source.ChaseSpeed,source.AttackRange);
                var data=new SerializedObject(form);
                data.FindProperty("_archetype").objectReferenceValue=null;
                data.FindProperty("_goldChance").floatValue=0;
                data.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(form,path);
                return form;
            }
        }
        private static readonly Species[] Roster =
        {
                new(8,"Thủy Quái Đầm Lầy",Kind.Ground,12000,16000,420,550),
                new(8,"Chuồn Chuồn Bùn Đen",Kind.Air,11000,14000,440,520),
                new(9,"Rắn Nước Độc Tố",Kind.Ground,22000,28000,750,900),
                new(9,"Muỗi Khí Độc Khổng Lồ",Kind.Air,19000,24000,780,880),
                new(10,"Ưng Nước Xanh",Kind.Air,28000,34000,920,1050),
                new(10,"Kỳ Nhông Bám Thác",Kind.Perch,32000,38000,880,1000),
                new(11,"Ếch Sủi Bọt Đen",Kind.Ground,35000,42000,1000,1150),
                new(11,"Hải Âu Sương Mù",Kind.Air,30000,37000,1050,1200),
                new(12,"Dơi Mù Hơi Nước",Kind.Air,40000,46000,1100,1250),
                new(12,"Cự Giải Tinh Anh",Kind.Elite,80000,80000,1300,1300),
                new(12,"Thủy Quái Chúa",Kind.Boss,320000,320000,2400,2400),
                new(14,"Ưng Ma Cánh Thép",Kind.Air,95000,115000,3000,3500),
                new(14,"Chó Săn Đá Vụn",Kind.Ground,85000,105000,2700,3200),
                new(15,"Kỵ Sĩ Đá Vỡ",Kind.Ground,65000,85000,2100,2600),
                new(15,"Hồn Cờ Rách",Kind.Air,75000,95000,2500,3000),
                new(16,"Kền Kền Giáp Rỉ",Kind.Air,130000,155000,3400,3900),
                new(16,"Vệ Binh Cầu Đá",Kind.Elite,320000,320000,4800,4800),
                new(17,"Pháo Thủ Tượng Cổ",Kind.Perch,160000,160000,3800,3800),
                new(17,"Thủ Vệ Cầu Đá",Kind.Boss,1200000,1200000,6500,6500),
                new(19,"Mộc Yêu Biến Dị",Kind.Ground,260000,320000,8500,10000),
                new(19,"Bướm Phấn Tử Thi",Kind.Air,240000,290000,8800,10200),
                new(20,"Báo Đen Hư Không",Kind.Ground,380000,450000,11500,13500),
                new(20,"Quạ Mù Sương Độc",Kind.Air,330000,390000,11000,12800),
                new(21,"Chiến Binh Than Cháy",Kind.Ground,460000,540000,13500,15500),
                new(21,"Tín Đồ Hiến Tế",Kind.Perch,480000,560000,14000,16000),
                new(21,"Dơi Tro Tàn",Kind.Air,420000,490000,13800,15200),
                new(22,"Cổ Thụ Tinh Anh",Kind.Elite,1300000,1300000,18000,18000),
                new(23,"Rễ Thần Ký Sinh",Kind.Ground,600000,600000,15000,15000),
                new(23,"Chúa Tể Rừng Sâu",Kind.Boss,6500000,6500000,22000,22000),
                new(25,"Ma Nhân Bóng Tối",Kind.Ground,750000,900000,24000,28000),
                new(25,"Thiên Sứ Gãy Cánh Đá",Kind.Air,720000,860000,25000,29000),
                new(26,"Cỗ Máy Tàu Ngầm Điên",Kind.Ground,950000,1150000,28000,32000),
                new(26,"Oán Linh Hành Khách",Kind.Air,880000,1050000,27000,31000),
                new(26,"Hắc Long Vệ Binh",Kind.Elite,3200000,3200000,45000,45000),
                new(27,"Kỵ Sĩ Hắc Ám",Kind.Ground,1100000,1300000,32000,36000),
                new(27,"Đèn Lồng Hồn Đô Thị",Kind.Air,1050000,1250000,33000,37000),
                new(28,"Quân Chủ Hắc Ám · Vực Chủ Vô Diện",Kind.Boss,45000000,45000000,65000,65000),
                new(29,"Bọ Cạp Tích Điện",Kind.Ground,0,0,0,0),
                new(29,"Sứa Sấm Bay",Kind.Air,0,0,0,0),
                new(29,"Lôi Thú Giáp Đồng",Kind.Boss,0,0,0,0),
                new(30,"Kẻ Vô Diện Bóng Đen",Kind.Ground,0,0,0,0),
                new(30,"Đom Đóm Hư Vô",Kind.Air,0,0,0,0),
                new(30,"Ám Ảnh Quán Quân",Kind.Boss,0,0,0,0),
                new(31,"Xương Thú Lắp Ghép",Kind.Ground,0,0,0,0),
                new(31,"Hồn Thú Lơ Lửng",Kind.Air,0,0,0,0),
                new(31,"Cổ Thú Tế Đàn",Kind.Boss,0,0,0,0),
                new(32,"Kẻ Gác Cổng Vỡ",Kind.Ground,0,0,0,0),
                new(32,"Mảnh Vỡ Không Gian",Kind.Air,0,0,0,0),
                new(32,"Thủ Hộ Khe Nứt",Kind.Boss,0,0,0,0),
                new(33,"Tu Sĩ Chuông Câm",Kind.Ground,0,0,0,0),
                new(33,"Tiếng Vọng Chuông Đen",Kind.Air,0,0,0,0),
                new(33,"Ác Mộng Giữ Chuông",Kind.Boss,0,0,0,0),
                new(34,"Tượng Kính Phản Chiếu",Kind.Ground,0,0,0,0),
                new(34,"Chim Ánh Sáng Chết",Kind.Air,0,0,0,0),
                new(34,"Phán Quan Ánh Sáng Đen",Kind.Boss,0,0,0,0),
        };

        private sealed partial class RegionalBuilder
        {
            public void BuildLevel(Transform root,int i,Species[] species)
            {
                _decor=Group(root,"Canh");
                _gates=Group(root,"Exits");
                _enemyRoot=Group(root,"Enemies");
                if (Region!=ElementType.Moc) _map.Ground="L6_DatSoi";
                if (i is 12 or 21 or 26 or 30 or 32) { _map.Ground="L6_DatHang"; _map.GroundRow=17; }
                var layers=Group(root,"AtlasLayers");
                var art=new MaPhap.Placeholder.AtlasArt(i);
                for(int n=0;n<3;n++)
                {
                    string path=$"{AtlasArtDir}/Zone{i}_{n}.png";
                    if (!System.IO.File.Exists(path)) System.IO.File.WriteAllBytes(path,art.Layers[n].EncodeToPNG());
                    var sprite=ImportPixelSprite(path,Vector2.one*.5f);
                    CreateSprite(n==0?"Chân trời":n==1?"Cảnh xa":"Cảnh gần",sprite,layers,-105+n*10);
                }
                Terrain(i);
                Routes(i);
                Populate(i,species);
                root.gameObject.AddComponent<RegionalMap>().SetEntry(new Vector3(-7,i==16?2.8f:Floor(-7)+.8f));
                BuildTerrain(root);
            }

            private void Routes(int i)
            {
                string Key(int n)=>WorldAtlas.Key(n);
                string Label(int n)=>WorldAtlas.Name(n);
                void Gate(int n,float x,float? y=null)
                {
                    DoorExit("To"+n,_gates,new Vector2(x,(y??Floor(x))+.8f),Label(n)+" [S]",1.9f,Key(n),i==10 && n==8 ? "To9" : "To"+i,1.65f);
                    Decor("Tram_DichChuyen",_decor,x,-9,false,(y??Floor(x))+.1f);
                }
                int left=i switch { 13=>11, 26=>24, 27=>25, 29 or 30 or 31=>18, 32=>26, 33 or 34=>27, _=>i-1 };
                if (i==7) SideExit("Exit_Nha",_gates,false,"Đường Mòn","Map_DuongMon","Exit_Cum2");
                else SideExit("To"+left,_gates,false,Label(left),Key(left),"To"+i);
                int right=i switch { 11=>13, 25=>27, 29 or 30 or 31=>22, _=>i+1 };
                if (i is not (12 or 26 or 28) && i<32)
                    SideExit("To"+right,_gates,true,Label(right),Key(right),"To"+i);
                switch(i)
                {
                    case 9: DoorExit("High",_gates,new Vector2(47,7.8f),Label(10)+" [S]",1.7f,Key(10),"High"); break;
                    case 10: Gate(8,0); DoorExit("High",_gates,new Vector2(32,10.8f),Label(9)+" [S]",1.7f,Key(9),"High"); break;
                    case 11: Gate(12,46); break;
                    case 18: case 22: Gate(29,3); Gate(30,21); Gate(31,39); break;
                    case 21: Gate(23,55); break;
                    case 23: Gate(21,2); break;
                    case 24: Gate(26,33); break;
                    case 25: Gate(26,30); break;
                    case 26: Gate(25,6); Gate(32,55); break;
                    case 27: Gate(33,20); Gate(34,72); break;
                }
            }
            private void Terrain(int i)
            {
                float end=_map.MaxX+2;
                void Row(string sprite,params float[] xs)
                {
                    foreach(float x in xs) Decor(sprite,_decor,x,-20,false,Floor(x)+.1f);
                }
                void Slab(float x,float y,float width)
                {
                    Span(new[]{x,y,x+width,y},new[]{x,y-.7f,x+width,y-.7f});
                }
                switch(i)
                {
                    case 7:
                        Land(-12,0,7,0,13,2,26,2,32,0,end,0);
                        Row("Nha_Shop",1); Row("CoiXayGio",19); Row("Nha_ThoRen",35); Row("Gieng",9);
                        break;
                    case 8:
                        Land(-12,0,4,0,9,-2,19,-2,24,0,35,0,40,-2,53,-2,58,0,end,0);
                        Pool(4,24,-.38f); Pool(35,58,-.38f);
                        Bridge(_decor,4,24,0); Bridge(_decor,35,58,0); Row("LauSay",2,25,33,59);
                        break;
                    case 9:
                        Land(-12,1,2,1,6,0,45,0,51,2,end,2);
                        Bridge(_decor,4,18,3.5f); Bridge(_decor,21,34,5); Bridge(_decor,38,52,7);
                        Tree(-4,1,6,12,20,26,35,41,46,54);
                        break;
                    case 10:
                        Land(-12,0,5,0,10,2,16,2,21,4,26,4,32,7,end,7);
                        Slab(2,3,5); Slab(11,5,5); Slab(21,7,5); Slab(30,10,7);
                        Row("Gieng",12,36); break;
                    case 11:
                        Land(-12,0,14,0,19,2,26,2,31,0,61,0,65,1.5f,72,1.5f,76,0,end,0);
                        Row("Da_Reu",13,22,37,51,68,79); break;
                    case 12:
                        Land(-12,3,-3,3,5,0,13,0,17,-1,36,-1,40,0,end,0);
                        Slab(10,3,6); Slab(35,3,6); Pool(13,40,-.45f); Row("MangDa",2,19,32,44); break;
                    case 13:
                        Land(-12,0,8,0,16,3,33,3,41,0,end,0);
                        Slab(13,7,22); Row("Nha_DaoSu",0); Row("Nha_ThuongHoi",44); Row("ThapDa",14,34); break;
                    case 14:
                        Land(-12,2,0,2,6,0,23,0,29,2,36,2,42,-1,61,-1,69,2,end,2);
                        Row("Da_Nhon",0,10,25,34,49,54,67,75); Slab(10,5,8); Slab(51,4,6); break;
                    case 15:
                        Land(-12,0,0,0,6,2,49,2,55,0,end,0);
                        Row("ThapDa",6,48); Row("Da_Chong",3,13,33,53);
                        Slab(4,6,7); Slab(44,6,7); break;
                    case 16:
                        Land(-12,-3,end,-3);
                        for(int n=0;n<5;n++) Slab(-12+n*20,2+n%2,14);
                        break;
                    case 17:
                        Land(-12,0,0,0,4,1,41,1,45,0,end,0);
                        Slab(3,5,8); Slab(36,5,8); Row("Cong_PhongAn",48); break;
                    case 18:
                        Land(-12,5,4,5,14,1,29,1,39,5,44,5,54,1,end,1);
                        Bridge(_decor,4,39,5); Tree(1,15,28,43); Row("Nha_DaoSu",12,30); break;
                    case 19:
                        Land(-12,4,2,4,11,0,35,0,41,2,52,2,58,0,end,0);
                        Tree(-4,5,13,23,36,44,57,64,70); Slab(8,4,16); Slab(28,6,12); Slab(48,5,17);
                        Row("ToOng",7,25,38,54,69); break;
                    case 20:
                        Land(-12,1,0,1,6,-1,13,-1,19,2,24,2,30,-1,39,-1,45,2,50,2,56,0,end,0);
                        Pool(0,19,.25f); Pool(24,45,.25f); Row("Nam",0,18,21,43,51); break;
                    case 21:
                        Land(-12,0,11,0,17,2,24,2,30,4,39,4,47,0,end,0);
                        Row("Cay_Kho",1,7,18,37,46,64); Row("Xuong",9,23,40,59); Slab(29,8,10); break;
                    case 22:
                        Land(-12,1,9,1,14,3,29,3,35,1,60,1,66,3,74,3,80,1,end,1);
                        Row("TruGay",8,16,26,44,53,68,76); Row("DauCot",10,35,57,78); break;
                    case 23:
                        Land(-12,2,5,2,11,0,44,0,50,2,end,2);
                        Tree(0,8,14,40,48,55); Slab(6,5,10); Slab(41,5,10); Row("ToOng",8,15,41,49); break;
                    case 24:
                        Land(-12,1,7,1,13,3,23,3,32,0,end,0);
                        Row("Cong_PhongAn",16); Row("Nha_ThoRen",1); Row("XeHong",26,40); break;
                    case 25:
                        Land(-12,0,19,0,25,2,36,2,43,0,end,0);
                        Span(new float[]{1,3,17,7,24,7},new float[]{1,2,17,6,24,6});
                        Span(new float[]{37,8,57,3},new float[]{37,7,57,2});
                        Slab(13,10,14); Row("XeHong",10,34,60); break;
                    case 26:
                        Land(-12,2,6,2,12,0,end,0);
                        Slab(12,6,33); Row("XeHong",16,26,39,48); Slab(15,2,7); Slab(26,2,7); Slab(37,2,7); break;
                    case 27:
                        Land(-12,0,24,0,29,1,64,1,69,0,end,0);
                        Row("XeHong",3,14,32,59,82,91); Row("DenLong",0,26,38,47,68,79,96); break;
                    case 28:
                        Land(-12,2,6,2,12,0,88,0,94,2,end,2);
                        Row("ThapDa",2,26,50,74,98); Row("Cong_PhongAn",50); break;
                    case 29:
                        Land(-12,0,-2,0,2,-1,15,-1,19,0,end,0); Pool(-2,19,-.3f); Row("ThapDa",0,16); break;
                    case 30:
                        Land(-12,2,-2,2,4,0,14,0,20,2,end,2); Row("DenLong",-3,7,19); break;
                    case 31:
                        Land(-12,0,-2,0,4,2,16,2,22,0,end,0); Row("Xuong",0,4,15,20); break;
                    case 32:
                        Land(-12,0,end,0); Slab(-3,4,6); Slab(15,5,6); Row("Tram_DichChuyen",10); break;
                    case 33:
                        Land(-12,0,1,0,6,2,12,2,17,0,end,0); Row("TruGay",1,17); Slab(5,6,9); break;
                    case 34:
                        Land(-12,1,2,1,7,3,16,3,21,1,end,1); Row("PhaLe_Lon",0,6,15,22); break;
                    default: throw new ArgumentOutOfRangeException(nameof(i));
                }
                if(i==28)
                {
                    Color32[] colors={new(255,229,153,255),new(125,225,157,255),new(109,203,255,255),
                        new(255,115,92,255),new(211,161,122,255)};
                    for(int n=0;n<5;n++)
                        Decor("PhaLe_Lon",_decor,2+24*n,-12).color=colors[n];
                }
                if (i!=16) for(int x=-5;x<_map.MaxX-2;x+=9) Underbrush(x,x+1.5f);
            }
            private void Populate(int i,Species[] species)
            {
                for(int k=0;k<species.Length;k++)
                {
                    var def=_fauna[k];
                    void Spawn(float x,float y,float radius=2)
                    {
                        CreateEnemy(def,x,_enemyRoot,_white,new Ledge(x-radius,x+radius,y));
                    }
                    switch(species[k].Role)
                    {
                        case Kind.Air:
                            foreach(float x in i>=29 ? new float[]{6} : new[]{_map.MaxX*.22f,_map.MaxX*.69f})
                            {
                                Spawn(x,i==16?7:Mathf.Min(11,Floor(x)+6));
                                _enemyRoot.GetChild(_enemyRoot.childCount-1).gameObject.name="Flight";
                            }
                            break;
                        case Kind.Boss:
                            float boss=i==28?50:i==12?28:i>=29?13:_map.MaxX*.46f;
                            Spawn(boss,Floor(boss),i>=29?3:8); break;
                        case Kind.Perch:
                            if(i==10){Spawn(4.5f,3);Spawn(13.5f,5);Spawn(23.5f,7);}
                            else if(i==17){Spawn(7,5);Spawn(40,5);}
                            else Spawn(34,8);
                            break;
                        default:
                            if(i==16){Spawn(15,3,5);Spawn(35,2,5);Spawn(55,3,5);break;}
                            if(i==26 && species[k].Role==Kind.Elite){Spawn(29,6,9);break;}
                            float[] points=i switch
                            {
                                8=>new float[]{0,27,32,63}, 9=>new float[]{9,18,30,40,54},
                                11=>new float[]{2,10,22,34,57,68,81,88}, 12=>new float[]{8},
                                14=>new float[]{8,16,32,46,56,74},15=>new float[]{9,18,28,37,46},
                                19=>new float[]{0,16,28,47,61,69},20=>new float[]{-2,21,47,58},
                                21=>new float[]{3,9,20,37,66},22=>new float[]{12,31,50,61,70,81},
                                23=>new float[]{13,40},25=>new float[]{4,14,24,47,59},
                                26=>new float[]{18,30,42},27=>new float[]{3,11,33,42,51,60,83,93},
                                _=>new float[]{1}
                            };
                            foreach(float x in points)
                            {
                                float y=Floor(x);
                                CreateEnemy(def,x,_enemyRoot,_white,new Ledge(0,0,y+.1f),patrolRange:new Vector2(x-1.6f,x+1.6f));
                            }
                            break;
                    }
                }
            }
        }
    }
}
