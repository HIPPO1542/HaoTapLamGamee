using System;
using System.Collections.Generic;
using System.IO;
using MaPhap.Enemies;
using MaPhap.Placeholder;
using MaPhap.World;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Editor
{
    /// <summary>
    /// 7 map của Cụm 1 theo sơ đồ Hào duyệt 16/12: Nhà, Làng, Cánh Đồng, Bìa Rừng, Đường Mòn, Hang Sói, map ẩn Tàn Tích.
    /// Hình riêng của các map này nằm trong Art/Placeholder/Cum1, không có thì lấy ở BiaRung.
    /// </summary>
    public static partial class BiaRungSceneBuilder
    {
        private const string Cum1ArtDir = "Assets/_Project/Art/Placeholder/Cum1";
        private const string AuraMaterialPath = DataDir + "/EnemyAura.mat";
        private const float NpcHeight = 2.1f;

        private static readonly Color MeadowFill = new Color32(84, 135, 112, 255); // chân hình đồi cỏ xa

        private static Transform _enemyRoot;

        private sealed class MapSpec
        {
            public string Scene, DisplayName, Folder = "Assets/_Project/Scenes";
            public bool InBuild = true;
            public float MinX = -10f, MaxX = 70f, CameraMaxY = 20f;
            public Vector3 Start = new Vector3(0f, 1f, 0f);
            public bool SafeZone, Dummy;
            public string Sky = "L1_TroiXanh", Far = "L2_RungXa", Mid = "L3_RungGiua", Ground = "L6_DatRung";
            public float FarY = 2.5f; // đáy lớp nền xa
            public int GroundRow = 9; // hàng pixel của mặt đi trong hình đất
            public Color SkyColor = new Color32(0x3E, 0x9B, 0xEA, 0xFF), FarFill = new Color32(0x08, 0x6E, 0x94, 0xFF);
            public Color SkyTint = Color.white, FarTint = Color.white, MidTint = Color.white, GroundTint = Color.white;
            /// <summary>Các khối đất. Trống = đất phẳng ở độ cao 0.</summary>
            public Solid[] Solids;
            /// <summary>Vùng có vách tối phía sau (hầm, hang).</summary>
            public Solid[] Back = Array.Empty<Solid>();
            /// <summary>Hồ nước: mặt nước là mép trên của khung.</summary>
            public Rect[] Water = Array.Empty<Rect>();
            /// <summary>Đặt đồ vật thì tìm mặt đất từ độ cao này trở xuống (map có trần thì thấp hơn trần).</summary>
            public float SurfaceFrom = 100f;
            public Action<Transform> Scenery;
            public Action<Sprite> Enemies;
        }

        /// <summary>Phòng thử phẳng cho test tự động, để đổi bố cục map thật không làm hỏng test chiêu và quái.</summary>
        private static MapSpec TestArena() => new MapSpec
        {
            Scene = "Map_PhongThu", DisplayName = "Phòng thử", Folder = "Assets/_Project/Tests/Scenes", InBuild = false,
            Dummy = true, Scenery = TestArenaScenery, Enemies = TestArenaEnemies,
        };

        /// <summary>Bìa Rừng dựng sau cùng để là scene đang mở và đứng đầu Build Settings.</summary>
        private static MapSpec[] Cum1Maps() => new[]
        {
            new MapSpec
            {
                Scene = "Map_Nha", DisplayName = "Nhà", MaxX = 18f, CameraMaxY = 7f, SafeZone = true,
                Start = new Vector3(9f, 2.3f, 0f), Scenery = NhaScenery,
                // Nhà nằm trên gò nhỏ, hai bên thoải xuống.
                Solids = new[] { new Solid(Line(-12, 0, -5, 0, -1.5f, 1.4f, 11, 1.4f, 14, 0, 20, 0)) },
            },
            new MapSpec
            {
                Scene = "Map_Lang", DisplayName = "Làng Tiền Tiêu", MaxX = 40f, CameraMaxY = 10f, SafeZone = true,
                Start = new Vector3(-7f, 0.8f, 0f), Mid = null, Scenery = LangScenery,
                // Làng ba bậc, có suối chảy ngang và cầu gỗ.
                Far = "L2_DoiCo", FarY = -0.6f, FarFill = MeadowFill,
                Solids = new[] { new Solid(Line(-12, 0, 10, 0, 12.6f, 1.6f, 20.6f, 1.6f, 22.4f, 0.2f, 23, -1.2f, 26.2f, -1.2f, 26.8f, 0.2f, 27.2f, 0.2f, 29.4f, 1.8f, 42, 1.8f)) },
                Water = new[] { new Rect(22, -2f, 5.5f, 1.75f) },
            },
            new MapSpec
            {
                Scene = "Map_CanhDong", DisplayName = "Cánh Đồng Cỏ Hoang", MaxX = 34f, CameraMaxY = 10f, Start = new Vector3(-7f, 0.8f, 0f),
                Mid = null, Far = "L2_DoiCo", FarY = -0.6f, FarFill = MeadowFill, Scenery = CanhDongScenery, Enemies = CanhDongEnemies,
                // Đồi thoải, ao nước, đồi lớn có hang đất khoét ở vách phải.
                Solids = new[]
                {
                    new Solid(Line(-12, 0, -5, 0, -1, 1.5f, 3, 1.5f, 6, 0, 9, 0, 10, -1.1f, 15, -1.1f, 16, 0, 36, 0)),
                    new Solid(Line(18, 0, 22, 2.8f, 29, 2.8f), Line(18, -0.5f, 24.2f, -0.5f, 24.6f, 1.7f, 29, 1.8f)),
                },
                Back = new[] { new Solid(Line(24, 2.2f, 28.7f, 2.2f), Line(24, -0.5f, 28.7f, -0.5f)) },
                Water = new[] { new Rect(8.5f, -2f, 8f, 1.7f) },
            },
            new MapSpec
            {
                Scene = "Map_DuongMon", DisplayName = "Đường Mòn Đá Cuội", MaxX = 32f, CameraMaxY = 13f, Start = new Vector3(-8f, 0.8f, 0f),
                Far = "L2_NuiXa", FarY = -0.2f, FarFill = new Color32(40, 78, 62, 255), Mid = "L3_NuiGiua", MidTint = new Color(0.85f, 0.9f, 0.95f), Ground = "L6_DatSoi",
                Scenery = DuongMonScenery, Enemies = DuongMonEnemies,
                // Núi bậc thang leo tới đỉnh, dưới chân có hầm xuyên núi và vũng nước ngầm.
                Solids = new[]
                {
                    new Solid(Line(-12, 0, -7, 0, -4.5f, 1.2f, -2, 1.2f, 0, 0, 9, 0, 10.5f, -1, 14, -1, 15.5f, 0, 34, 0)),
                    new Solid(Line(3, 4.4f, 8, 4.4f, 8, 6.4f, 13, 6.4f, 13, 8.4f, 16.5f, 8.4f, 19, 10.2f, 23, 10.2f, 23, 8, 26.5f, 8),
                        Line(3, 3.4f, 6, 3.1f, 12, 3.5f, 20, 3.2f, 26.5f, 3.6f)),
                },
                Back = new[] { new Solid(Line(3.3f, 4, 26.2f, 4.4f), Line(3.3f, -2, 26.2f, -2)) },
                Water = new[] { new Rect(8.5f, -2f, 8f, 1.65f) },
            },
            new MapSpec
            {
                Scene = "Map_HangSoi", DisplayName = "Hang Sói Hoang", MaxX = 30f, CameraMaxY = 9.5f, Start = new Vector3(-8f, 8.8f, 0f),
                SkyColor = new Color32(0x14, 0x12, 0x22, 0xFF), Sky = "L1_Hang", Far = "L2_CotHang", FarY = -0.6f, FarTint = new Color(0.55f, 0.55f, 0.75f),
                FarFill = new Color32(0x14, 0x12, 0x22, 0xFF), Mid = null, Ground = "L6_DatHang", GroundRow = 17,
                Scenery = HangSoiScenery, Enemies = HangSoiEnemies, SurfaceFrom = 11f,
                // Vào từ miệng hang trên cao, xuống dần tới sảnh Boss ở đáy. Trần hang thấp dần, có thạch nhũ.
                Solids = new[]
                {
                    new Solid(Line(-12, 8, -5, 8, -3, 6.8f, 2, 6.8f, 2, 4.8f, 6.5f, 4.8f, 10, 2.4f, 12.5f, 2.4f, 12.5f, 0, 32, 0)),
                    new Solid(Line(-12, 17, 32, 17), Line(-12, 12.5f, -4, 12, 0.2f, 11.6f, 0.8f, 10.2f, 1.4f, 11.5f, 5, 9.8f, 9, 9, 13, 8.6f, 13.6f, 7.2f, 14.2f, 8.5f,
                        19, 9.4f, 24.4f, 8.8f, 25, 7.5f, 25.6f, 8.7f, 32, 8)),
                },
            },
            new MapSpec
            {
                Scene = "Map_TanTich", DisplayName = "Tàn Tích Rêu Phong", MaxX = 32f, CameraMaxY = 12f, Start = new Vector3(-8f, 0.8f, 0f),
                SkyTint = new Color(0.75f, 1f, 0.9f), FarTint = new Color(0.85f, 1f, 0.85f), MidTint = new Color(0.8f, 1f, 0.85f),
                Scenery = TanTichScenery, Enemies = TanTichEnemies,
                // Sân trũng ở giữa, thềm đá cao bên phải, dưới thềm là hầm mộ.
                Solids = new[]
                {
                    new Solid(Line(-12, 0, 6.5f, 0, 8, -1, 17, -1, 18.5f, 0, 34, 0)),
                    new Solid(Line(20, 3.2f, 34, 3.2f), Line(20, 2.2f, 28.4f, 2.3f, 28.6f, -0.5f, 34, -0.5f)),
                },
                Back = new[] { new Solid(Line(20.3f, 2.8f, 28.8f, 2.8f), Line(20.3f, -0.5f, 28.8f, -0.5f)) },
            },
            new MapSpec
            {
                Scene = "Map_BiaRung", DisplayName = "Bìa rừng", MaxX = 40f, CameraMaxY = 12f, Start = new Vector3(-7.5f, 0.8f, 0f),
                Dummy = true, Scenery = BiaRungScenery, Enemies = BiaRungEnemies,
                // Gò đất đầu rừng, bãi quanh cây cổ thụ, cửa hang, rồi lên thềm tàn tích.
                Solids = new[] { new Solid(Line(-12, 0, -6, 0, -3.5f, 1.3f, 0, 1.3f, 2, 0, 25.8f, 0, 28.8f, 1.8f, 42, 1.8f)) },
            },
        };

        /// <summary>Thiếu scene trong Build Settings thì không chuyển map được: tự thêm khi mở project.</summary>
        [InitializeOnLoadMethod]
        private static void EnsureScenesInBuild() => EditorApplication.delayCall += () =>
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            int before = scenes.Count;
            foreach (MapSpec m in Cum1Maps())
            {
                string path = $"Assets/_Project/Scenes/{m.Scene}.unity";
                if (File.Exists(path) && !scenes.Exists(s => s.path == path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            }
            if (scenes.Count != before) EditorBuildSettings.scenes = scenes.ToArray();
        };

        // ---------- Quái ----------
        // Số theo bảng quái của tài liệu thế giới. Sang map kế trong cụm: HP và Công Lực +20%, Vàng +15%.

        private static EnemyDefinition Wolf() => Animated(EnsureEnemy("Enemy_SoiXam", "Sói Xám Mắt Đỏ", "Enemy_SoiXam", PlaceholderEnemyArt.Wolf,
            350, 600, 15, 25, 15, 25, 3.2f, 1.2f), "SoiXam");

        private static EnemyDefinition Bear() => Animated(EnsureEnemy("Enemy_GauRung", "Gấu Rừng Độc Giáp", "Enemy_GauRung", PlaceholderEnemyArt.Bear,
            900, 1100, 35, 42, 20, 30, 2.2f, 1.5f), "GauRung");

        private static EnemyDefinition MountainWolf() => Animated(EnsureEnemy("Enemy_SoiXam_Map5", "Sói Xám Mắt Đỏ", "Enemy_SoiXam", PlaceholderEnemyArt.Wolf,
            420, 720, 18, 30, 17, 29, 3.2f, 1.2f), "SoiXam");

        private static EnemyDefinition MountainBear() => Animated(EnsureEnemy("Enemy_GauRung_Map5", "Gấu Rừng Độc Giáp", "Enemy_GauRung", PlaceholderEnemyArt.Bear,
            1080, 1320, 42, 50, 23, 35, 2.2f, 1.5f), "GauRung");

        private static EnemyDefinition Scorpion() => Animated(EnsureEnemy("Enemy_BoCapDat", "Bọ Cạp Đất", "Enemy_BoCapDat", PlaceholderEnemyArt.Scorpion,
            350, 420, 15, 17, 15, 18, 2.2f, 1.1f), "BoCapDat");

        private static EnemyDefinition YoungWolf() => Ranked(Animated(EnsureEnemy("Enemy_SoiNon", "Sói Non", "Enemy_SoiNon", PlaceholderEnemyArt.Wolf,
            380, 480, 16, 20, 15, 20, 3f, 1.1f), "SoiNon"), EnemyRank.Thuong, 0.78f, 0f, 5f, 0.3f, 1.2f);

        private static EnemyDefinition AlphaWolf() => Ranked(Animated(EnsureEnemy("Enemy_SoiDauDan", "Sói Đầu Đàn", "Enemy_SoiDauDan", PlaceholderEnemyArt.Wolf,
            3200, 3200, 65, 65, 60, 90, 3.6f, 1.6f), "SoiDauDan"), EnemyRank.TinhAnh, 1.4f, 250f / 32f, 20f, 0.35f, 1.5f);

        private static EnemyDefinition BlackWolfKing() => Ranked(Animated(EnsureEnemy("Enemy_HacLangVuong", "Hắc Lang Vương", "Enemy_HacLang", PlaceholderEnemyArt.Wolf,
            18000, 18000, 140, 140, 400, 600, 4f, 2.6f), "HacLang"), EnemyRank.Boss, 1f, 250f / 32f, 1800f, 0.6f, 2.4f);

        /// <summary>Boss nhỏ của map ẩn. Tài liệu chưa có số: tên, HP, Công Lực, Vàng, 5 phút hồi sinh đều là SỐ TẠM.</summary>
        private static EnemyDefinition AncientBear() => Ranked(Animated(EnsureEnemy("Enemy_GauCoThu", "Gấu Cổ Thụ", "Enemy_GauCoThu", PlaceholderEnemyArt.Bear,
            8000, 8000, 90, 90, 150, 250, 2.6f, 2.4f), "GauCoThu"), EnemyRank.Boss, 1f, 250f / 32f, 300f, 0.55f, 2.2f);

        private static EnemyDefinition Animated(EnemyDefinition def, string frames)
        {
            LoadEnemyFrames(def, frames);
            return def;
        }

        /// <summary>Chỉ đặt hạng lúc asset còn mới, để chỉnh sửa của Hào trong Inspector không bị ghi đè.</summary>
        private static EnemyDefinition Ranked(EnemyDefinition def, EnemyRank rank, float scale, float aggro, float respawn, float windup, float height)
        {
            if (def.Rank != EnemyRank.Thuong || !Mathf.Approximately(def.BodyScale, 1f)) return def;
            def.SetupRank(rank, scale, aggro, respawn, windup, height);
            if (rank == EnemyRank.Thuong) def.SetSuperChance(2f);
            EditorUtility.SetDirty(def);
            return def;
        }

        private static Material EnsureAuraMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(AuraMaterialPath);
            if (material != null) return material;
            material = new Material(Shader.Find("GUI/Text Shader")); // tô một màu theo dáng hình
            AssetDatabase.CreateAsset(material, AuraMaterialPath);
            return material;
        }

        /// <summary>Đứng ở mặt đất đầu tiên từ độ cao from trở xuống (trong hầm, trên sườn núi).</summary>
        private static void PlaceBelow(EnemyDefinition def, Sprite white, float from, params float[] xs)
        {
            foreach (float x in xs) CreateEnemy(def, x, _enemyRoot, white, new Ledge(0f, 0f, from));
        }

        private static void Place(EnemyDefinition def, Sprite white, params float[] xs)
        {
            foreach (float x in xs) CreateEnemy(def, x, _enemyRoot, white, new Ledge(0f, 0f, _map.Solids != null ? _map.SurfaceFrom : 0f));
        }

        private static void PlaceOn(EnemyDefinition def, Sprite white, Ledge ledge) =>
            CreateEnemy(def, (ledge.MinX + ledge.MaxX) * 0.5f, _enemyRoot, white, ledge);

        private static void TestArenaEnemies(Sprite white)
        {
            EnemyDefinition wolf = Wolf(), bear = Bear();
            // Càng đi sâu càng khó. Bìa rừng và quanh cây cổ thụ: Sói thưa. Trước cửa hang: bầy Sói đứng gần nhau.
            Place(wolf, white, 14f, 19f, 26f, 32f, 40.5f, 45f, 49.5f);
            // Khu tàn tích: Gấu dưới đất và trên hai tầng.
            Place(bear, white, 57f, 63f);
            CreateEnemy(bear, 57.2f, _enemyRoot, white, RuinFloor);
            CreateEnemy(bear, 62.1f, _enemyRoot, white, RuinRoof);
            // Cây cổ thụ: nhánh phải, và ngọn cây (ngõ cụt, Siêu Quái hay ra).
            CreateEnemy(bear, 34.5f, _enemyRoot, white, TreeRight);
            CreateEnemy(bear, 30.4f, _enemyRoot, white, TreeTop, TreeTopSuperChance);
        }

        // ---------- Dựng cảnh dùng chung ----------

        private static Transform Group(Transform map, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(map);
            return t;
        }

        private static Ledge Platform(Transform parent, string sprite, float x, float y, int walkRow, Color tint = default)
        {
            string name = $"Buc_{x:0}_{y:0}";
            PlatformAt(name, sprite, parent, x, y, walkRow);
            if (tint.a > 0f) parent.Find(name).GetComponent<SpriteRenderer>().color = tint;
            float half = MapSprite(sprite).bounds.extents.x;
            return new Ledge(x - half, x + half, y);
        }

        private static void ScatterBelow(Transform parent, int order, float from, params (string name, float x)[] items)
        {
            foreach ((string name, float x) in items) Decor(name, parent, x, order, false, from);
        }

        private static void Scatter(Transform parent, int order, params (string name, float x)[] items)
        {
            foreach ((string name, float x) in items) Decor(name, parent, x, order);
        }

        private static void NameTag(Transform parent, float x, float y, string text) =>
            WorldLabel.Create(parent, text, new Vector3(x, GroundAt(x) + y, 0f), new Color(1f, 0.95f, 0.7f), 21);

        private static void Npc(Transform parent, string sprite, string name, float x)
        {
            Decor(sprite, parent, x, 4).name = "NPC_" + name;
            NameTag(parent, x, NpcHeight, name);
        }

        private static Sprite ChestSprite(bool open) =>
            EnsurePlaceholder(open ? "Ruong_Mo" : "Ruong_Dong", PlaceholderEnemyArt.Chest(open), false, Cum1ArtDir);

        private static void Chest(Transform parent, string name, float x, float y, long gold)
        {
            Sprite closed = ChestSprite(false);
            SpriteRenderer sr = CreateSprite(name, closed, parent, 5);
            sr.transform.position = new Vector3(x, y + closed.bounds.extents.y - 2 * Px, 0f);
            TextMesh label = WorldLabel.Create(sr.transform, "Rương Vàng [E]", new Vector3(0f, 0.75f, 0f), new Color(1f, 0.88f, 0.42f), 21);
            sr.gameObject.AddComponent<TreasureChest>().Setup(gold, sr, ChestSprite(true), label);
        }

        /// <summary>Nhà đứng trên đất, mái đi được. walkRow và hai mép mái đo bằng pixel trên PNG.</summary>
        private static Ledge House(Transform parent, string sprite, float x, int walkRow, int roofLeft, int roofRight)
        {
            SpriteRenderer sr = Decor(sprite, parent, x, -12);
            Vector2 size = sr.sprite.bounds.size;
            float left = x - size.x * 0.5f, top = sr.transform.position.y + size.y * 0.5f;
            var roof = new Ledge(left + roofLeft * Px, left + roofRight * Px, top - walkRow * Px);
            LedgeCollider(sprite + "_Mai", parent, roof);
            return roof;
        }

        // ---------- 1. Nhà ----------
        private static void NhaScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_0", -8f), ("Cay_2", 12.2f), ("Cay_1", 17f));
            House(t, "Nha_M1", 4.5f, 29, 27, 238);
            Scatter(t, -5, ("Hoa", -5.4f), ("Bui_Tron", -0.6f), ("Hoa", 10.6f), ("Bui_Thap", 14.6f));
            Scatter(t, 3, ("LinhThao", -6.6f), ("LinhThao", -5.6f), ("HangRao", -4f), ("RuongDo", 9.6f));
            Scatter(t, -6, ("Gieng", 13.6f));
            NameTag(t, -6.1f, 1.6f, "Cây Linh Thảo");
            NameTag(t, 9.6f, 1.3f, "Rương Đồ Cá Nhân");
            Transform e = Group(map, "Exits");
            Decor("BienGo", e, 16f, -4);
            SideExit("Exit_Lang", e, true, "Làng Tiền Tiêu", "Map_Lang", "Exit_Nha");
            SideExit("Exit_VuonSau", e, false, "Cánh Đồng Cỏ Hoang", "Map_CanhDong", "Exit_VuonNha");
        }

        // ---------- 2. Làng Tiền Tiêu ----------
        private static void LangScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_1", -9f), ("Cay_0", -1.6f), ("Cay_2", 10.6f), ("Cay_0", 21.8f));
            House(t, "Nha_ThoRen", -5.2f, 37, 2, 209);
            House(t, "Nha_Shop", 2.3f, 14, 1, 211);
            House(t, "Nha_ThuongHoi", 16.8f, 9, 1, 211);
            Ledge deck = House(t, "Nha_DaoSu", 35f, 174, 60, 292);
            Ledge top = new Ledge(deck.MinX + 65 * Px, deck.MinX + 170 * Px, deck.Y + 141 * Px); // chòi trên ngọn cây
            LedgeCollider("Nha_DaoSu_Choi", t, top);
            Bridge(t, 22f, 27.2f, 0.25f);
            Platform(t, "Buc_Dat_3", 22.6f, 3.6f, 13);
            Platform(t, "Buc_Dat_4", 26f, 5.6f, 7);
            Platform(t, "Buc_Dat_3", 29.6f, 7.4f, 13);
            Chest(t, "Ruong_Lang", (top.MinX + top.MaxX) * 0.5f, top.Y, 50);
            Npc(t, "NPC_ThoRen", "Thợ Rèn", -4.4f);
            Npc(t, "NPC_Shop", "Shop", 3.4f);
            Npc(t, "NPC_ThuongHoi", "Thương Hội", 15f);
            Npc(t, "NPC_DaoSu", "Đạo Sư", 33.6f);
            Scatter(t, -5, ("ThungGo", -1.4f), ("XeRau", 6.4f), ("DenLong", 12.8f), ("ThungGo", 19.6f), ("LauSay", 21.8f), ("LauSay", 27.4f), ("HoaDong", 28.8f), ("DenLong", 39.4f));
            Decor("Tram_DichChuyen", t, 8.9f, -12);
            NameTag(t, 8.9f, 3.1f, "Trạm Dịch Chuyển (chưa mở)");
            Transform e = Group(map, "Exits");
            SideExit("Exit_Nha", e, false, "Nhà", "Map_Nha", "Exit_Lang");
            SideExit("Exit_CongLang", e, true, "Cánh Đồng Cỏ Hoang", "Map_CanhDong", "Exit_Lang");
        }

        // ---------- 3. Cánh Đồng Cỏ Hoang ----------
        private static readonly Ledge MeadowA = new Ledge(10.5f, 14.5f, 2.3f), MeadowB = new Ledge(15.3f, 20.3f, 4.8f), MeadowC = new Ledge(22.2f, 28.9f, 2.8f + 91 * Px); // ban công cối xay

        private static void CanhDongScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_0", -8f), ("Cay_2", 7.6f));
            House(t, "CoiXayGio", 25.55f, 223, 0, 216);
            Platform(t, "Buc_Dat_4", 12.5f, MeadowA.Y, 7);
            Platform(t, "Buc_Dat_5", 17.8f, MeadowB.Y, 9);
            Platform(t, "Buc_Dat_3", 31.4f, 1.6f, 13);
            Platform(t, "Buc_Dat_3", 7.4f, 4.3f, 13);
            Scatter(t, -6, ("CuonRom", -5.8f), ("BuNhin", 2.6f), ("XeHong", 29.9f), ("Da_Reu", 33.4f));
            Scatter(t, -5, ("LuaMi", -4.4f), ("HoaDong", -2.4f), ("LuaMi", 1.9f), ("LuaMi", 3.4f), ("HoaDong", 5f), ("LauSay", 8.9f), ("LauSay", 16.3f), ("HoaDong", 19.6f),
                ("CuonRom", 28.3f), ("ToOng", 17.6f));
            Chest(t, "Ruong_CanhDong", 25.5f, 0f, 50); // trong hang đất dưới đồi
            Transform e = Group(map, "Exits");
            Decor("BienGo", e, 1f, -4, true);
            SideExit("Exit_Lang", e, false, "Làng Tiền Tiêu", "Map_Lang", "Exit_CongLang");
            SideExit("Exit_BiaRung", e, true, "Bìa Rừng", "Map_BiaRung", "Exit_CanhDong");
            DoorExit("Exit_VuonNha", e, new Vector2(1f, 2.3f), "Lối vườn sau về Nhà", 1.5f, "Map_Nha", "Exit_VuonSau");
            TopExit("Exit_Troi", e, 22f, "Bay lên: Đường Mòn Đá Cuội", "Map_DuongMon", "Exit_Troi");
        }

        private static void CanhDongEnemies(Sprite white)
        {
            EnemyDefinition scorpion = Scorpion(), young = YoungWolf();
            Place(scorpion, white, -1.5f, 7.6f, 17.4f, 31.4f);
            PlaceBelow(scorpion, white, 1f, 27f);
            Place(young, white, 24.4f);
            PlaceOn(young, white, MeadowB);
            PlaceOn(young, white, MeadowC);
        }

        // ---------- 4. Bìa Rừng ----------
        // Dùng lại cây cổ thụ, cửa hang, tàn tích của bản Hào đã duyệt, xếp sát lại và cho tàn tích lên thềm cao.
        private const float ForestTree = 2f, ForestCave = 14.3f, ForestRuin = 28.2f, ForestTerrace = 1.8f;
        private static Ledge OnTree(Ledge l) => new Ledge(l.MinX - TreeX + ForestTree, l.MaxX - TreeX + ForestTree, l.Y);

        private static void BiaRungScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_0", -8f), ("Cay_1", 27f), ("Cay_2", 38.6f));
            BigDecor("CuaHang", t, ForestCave, CaveBase, -20);
            BigDecor("CayCoThu", t, ForestTree, TreeBase, -10);
            BigDecor("TanTich", t, ForestRuin, RuinBase, -15, ForestTerrace);
            LedgeCollider("Nhanh_Trai", t, OnTree(TreeLeft));
            LedgeCollider("Nhanh_Phai", t, OnTree(TreeRight));
            LedgeCollider("Ngon_Cay", t, OnTree(TreeTop));
            LedgeCollider("TanTich_San", t, RuinAt(ForestRuin, RuinFloor, ForestTerrace));
            LedgeCollider("TanTich_Noc", t, RuinAt(ForestRuin, RuinRoof, ForestTerrace));
            Platform(t, "Buc_Dat_4", -2.4f, 3.2f, 7);
            Platform(t, "Buc_Dat_3", -6.8f, 5.2f, 13);
            Platform(t, "Buc_Da_5", 21.6f, 6.2f, 10);
            Scatter(t, -5, ("Hoa", -5.6f), ("Bui_Tron", -2.8f), ("DuongXi", 0.6f), ("Da_Nho", 4.8f), ("Bui_Thap", 6.4f), ("CoCao", 12.6f), ("Hoa", 14.6f),
                ("DuongXi", 25.2f), ("DauCot", 30f), ("CoCao", 35.8f), ("TruGay", 38.4f));
            Transform e = Group(map, "Exits");
            SideExit("Exit_CanhDong", e, false, "Cánh Đồng Cỏ Hoang", "Map_CanhDong", "Exit_BiaRung");
            SideExit("Exit_DuongMon", e, true, "Đường Mòn Đá Cuội", "Map_DuongMon", "Exit_BiaRung");
            DoorExit("Exit_HangSoi", e, new Vector2(ForestCave + 186 * Px, 0.8f), "Hang Sói Hoang", 2.6f, "Map_HangSoi", "Exit_BiaRung");
            DoorExit("Exit_MapAn", e, new Vector2(ForestTree + 232 * Px, 0.8f), "Có ánh sáng lạ trong gốc cây...", 1.6f, "Map_TanTich", "Exit_GocCay", 1.2f);
        }

        private static void BiaRungEnemies(Sprite white)
        {
            EnemyDefinition wolf = Wolf(), bear = Bear();
            // Càng đi sâu càng khó: Sói thưa dưới cây, bầy Sói trước cửa hang, Gấu ở thềm tàn tích.
            Place(wolf, white, 9f, 16.5f, 22.5f);
            Place(bear, white, 34f);
            PlaceOn(bear, white, RuinAt(ForestRuin, RuinFloor, ForestTerrace));
            PlaceOn(bear, white, RuinAt(ForestRuin, RuinRoof, ForestTerrace));
            PlaceOn(bear, white, OnTree(TreeRight));
            Ledge top = OnTree(TreeTop); // ngọn cây: ngõ cụt, Siêu Quái hay ra
            CreateEnemy(bear, (top.MinX + top.MaxX) * 0.5f, _enemyRoot, white, top, TreeTopSuperChance);
        }

        // ---------- 5. Đường Mòn Đá Cuội ----------
        private static Ledge Around(Vector2 p) => new Ledge(p.x - 2.5f, p.x + 2.5f, p.y);
        private static readonly Vector2 HillStep = new Vector2(0.2f, 2.5f), EastLow = new Vector2(27.6f, 2.8f), EastHigh = new Vector2(29.2f, 5.4f);

        private static void DuongMonScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_Thong", -8.4f), ("Cay_ThongCong", 5.4f), ("Cay_Thong", 14.8f), ("Cay_Kho", 19.4f));
            ScatterBelow(t, -41, 2f, ("Cay_Thong", 0.8f));
            Scatter(t, -8, ("Da_Nhon", -3.4f), ("Da_Chong", 10.8f));
            Platform(t, "Buc_Nui_5", HillStep.x, HillStep.y, 4);
            Platform(t, "Buc_Nui_3", EastLow.x, EastLow.y, 3);
            Platform(t, "Buc_Nui_5", EastHigh.x, EastHigh.y, 4);
            Scatter(t, -5, ("ThapDa", -6f), ("CoCao", 3.8f), ("DuongXi", 16f), ("ThapDa", 20.4f));
            ScatterBelow(t, -5, 2f, ("Da_Nho", 4.6f), ("Da_Chong", 17f), ("Xuong", 21f), ("DuongXi", 25.2f));
            ScatterBelow(t, -12, 2f, ("Cong_PhongAn", 30.1f));
            Chest(t, "Ruong_DinhNui", 22f, 10.2f, 150);
            Transform e = Group(map, "Exits");
            SideExit("Exit_BiaRung", e, false, "Bìa Rừng", "Map_BiaRung", "Exit_DuongMon");
            SideExit("Exit_Cum2", e, true, "Phong ấn: Thị Trấn Thác Bạc\n(chưa mở)", "", "");
            TopExit("Exit_Troi", e, 10.5f, "Bay lên: Cánh Đồng Cỏ Hoang", "Map_CanhDong", "Exit_Troi");
            Decor("Da_Nhon", e, 25f, -6).name = "KheNut";
            DoorExit("Exit_KheNut", e, new Vector2(25f, 8.8f), "Khe nứt: Hang Sói Hoang", 1.6f, "Map_HangSoi", "Exit_KheNut");
        }

        private static void DuongMonEnemies(Sprite white)
        {
            EnemyDefinition wolf = MountainWolf(), bear = MountainBear();
            Place(wolf, white, -3.2f);
            PlaceBelow(wolf, white, 2f, 6.5f, 17.5f);
            PlaceBelow(bear, white, 2f, 23.5f);
            Place(wolf, white, 5.6f);
            Place(bear, white, 10.5f, 20.6f);
            PlaceOn(wolf, white, Around(EastHigh));
        }

        // ---------- 6. Hang Sói Hoang ----------
        private static readonly Vector2 HallLow = new Vector2(15.6f, 3f), HallMid = new Vector2(21.4f, 4.8f), HallHigh = new Vector2(27.2f, 5.6f);

        /// <summary>Thạch nhũ treo từ trần: mép trên của hình nằm ở độ cao y.</summary>
        private static void Hanging(Transform parent, string sprite, float x, float y)
        {
            SpriteRenderer sr = CreateSprite(sprite, MapSprite(sprite), parent, -39); // sau lớp đất trần
            sr.transform.position = new Vector3(x, y - sr.sprite.bounds.extents.y, 0f);
        }

        private static void HangSoiScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            foreach (Vector2 p in new[] { HallLow, HallMid, HallHigh }) Platform(t, "Buc_Hang_5", p.x, p.y, 6);
            House(t, "Be_Boss", 22f, 61, 60, 316); // ngai đá của Boss
            foreach ((float x, float y) in new[] { (-6.6f, 12.9f), (4f, 11.2f), (10.6f, 9.6f), (21.6f, 9.9f) }) Hanging(t, "ThachNhu", x, y);
            Scatter(t, -8, ("PhaLe_Lon", -7.6f), ("Da_VetCao", 4.6f), ("MangDa", 14f), ("PhaLe_Lon", 29f));
            Scatter(t, -5, ("Xuong", -4.2f), ("Nam", -1.8f), ("PhaLe_Nho", 1.2f), ("OSoi", 11.2f), ("Nam", 2.9f), ("PhaLe_Nho", 13.4f));
            Chest(t, "Ruong_TranHang", 28.4f, HallHigh.y, 100);
            Transform e = Group(map, "Exits");
            SideExit("Exit_BiaRung", e, false, "Ra Bìa Rừng", "Map_BiaRung", "Exit_HangSoi");
            SideExit("Exit_KheNut", e, true, "Ra Đường Mòn Đá Cuội", "Map_DuongMon", "Exit_KheNut");
            DoorExit("Exit_MapAn", e, new Vector2(4.6f, 5.6f), "Có gió lùa sau tảng đá...", 1.8f, "Map_TanTich", "Exit_HangSoi", 1.2f);
        }

        private static void HangSoiEnemies(Sprite white)
        {
            EnemyDefinition wolf = MountainWolf(), alpha = AlphaWolf();
            Place(wolf, white, -1.5f);
            Place(alpha, white, 4f, 11f); // con đầu canh lối ẩn, đủ xa miệng hang để vừa vào không bị đánh
            PlaceOn(alpha, white, Around(HallLow));
            PlaceOn(alpha, white, Around(HallMid));
            Place(BlackWolfKing(), white, 19f);
        }

        // ---------- Ẩn. Tàn Tích Rêu Phong ----------
        private const float GateLeft = -5.5f, GateRight = 20.5f, GateTerrace = 3.2f;
        private static readonly Vector2 CourtLow = new Vector2(17f, 1.6f), CourtHigh = new Vector2(12.4f, 4.4f);
        private static Ledge RuinAt(float left, Ledge ledge, float groundY = 0f) =>
            new Ledge(ledge.MinX - RuinX + left, ledge.MaxX - RuinX + left, ledge.Y + groundY);

        private static void TanTichScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_1", -8f), ("Cay_0", 10f), ("Cay_2", 17f), ("Cay_1", 31f));
            foreach ((float left, float y) in new[] { (GateLeft, 0f), (GateRight, GateTerrace) })
            {
                BigDecor("TanTich", t, left, RuinBase, -15, y);
                LedgeCollider("San_" + left, t, RuinAt(left, RuinFloor, y));
                LedgeCollider("Noc_" + left, t, RuinAt(left, RuinRoof, y));
            }
            Platform(t, "Buc_Da_5", CourtLow.x, CourtLow.y, 10);
            Platform(t, "Buc_Da_5", CourtHigh.x, CourtHigh.y, 10);
            Scatter(t, -5, ("DauCot", -7f), ("TruGay", 5.8f), ("DuongXi", 9f), ("DauCot", 15.6f), ("Hoa", 23f), ("TruGay", 30f));
            ScatterBelow(t, -5, 1f, ("Xuong", 22f), ("DauCot", 26f));
            Chest(t, "Ruong_TanTich", 27.8f, 0f, 300); // cuối hầm mộ dưới thềm đá
            Transform e = Group(map, "Exits");
            SideExit("Exit_GocCay", e, false, "Gốc cây cổ thụ: Bìa Rừng", "Map_BiaRung", "Exit_MapAn");
            SideExit("Exit_HangSoi", e, true, "Lối mờ: Hang Sói Hoang", "Map_HangSoi", "Exit_MapAn");
        }

        private static void TanTichEnemies(Sprite white)
        {
            EnemyDefinition bear = MountainBear(), wolf = MountainWolf();
            Place(wolf, white, -0.6f);
            PlaceBelow(bear, white, 1f, 24.5f);
            Place(bear, white, 25f);
            PlaceOn(bear, white, RuinAt(GateLeft, RuinFloor));
            PlaceOn(bear, white, RuinAt(GateLeft, RuinRoof));
            PlaceOn(bear, white, RuinAt(GateRight, RuinFloor, GateTerrace));
            PlaceOn(wolf, white, Around(CourtHigh));
            Place(AncientBear(), white, 12.4f);
        }
    }
}
