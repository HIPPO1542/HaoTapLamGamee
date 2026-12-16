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

        private static Transform _enemyRoot;

        private sealed class MapSpec
        {
            public string Scene, DisplayName;
            public float MinX = -10f, MaxX = 70f, CameraMaxY = 20f;
            public Vector3 Start = new Vector3(0f, 1f, 0f);
            public bool SafeZone, Dummy;
            public string Sky = "L1_TroiXanh", Far = "L2_RungXa", Mid = "L3_RungGiua", Ground = "L6_DatRung";
            public int GroundRow = 9; // hàng pixel của mặt đi trong hình đất
            public Color SkyColor = new Color32(0x3E, 0x9B, 0xEA, 0xFF), FarFill = new Color32(0x08, 0x6E, 0x94, 0xFF);
            public Color SkyTint = Color.white, FarTint = Color.white, MidTint = Color.white, GroundTint = Color.white;
            public Action<Transform> Scenery;
            public Action<Sprite> Enemies;
        }

        /// <summary>Bìa Rừng dựng sau cùng để là scene đang mở và đứng đầu Build Settings.</summary>
        private static MapSpec[] Cum1Maps() => new[]
        {
            new MapSpec
            {
                Scene = "Map_Nha", DisplayName = "Nhà", MaxX = 26f, CameraMaxY = 10f, SafeZone = true,
                Start = new Vector3(8f, 0.8f, 0f), Scenery = NhaScenery,
            },
            new MapSpec
            {
                Scene = "Map_Lang", DisplayName = "Làng Tiền Tiêu", MaxX = 62f, CameraMaxY = 14f, SafeZone = true,
                Start = new Vector3(-6f, 0.8f, 0f), Mid = null, Scenery = LangScenery,
            },
            new MapSpec
            {
                Scene = "Map_CanhDong", DisplayName = "Cánh Đồng Cỏ Hoang", Start = new Vector3(-6f, 0.8f, 0f),
                Mid = null, FarTint = new Color(1f, 1f, 0.9f), Scenery = CanhDongScenery, Enemies = CanhDongEnemies,
            },
            new MapSpec
            {
                Scene = "Map_DuongMon", DisplayName = "Đường Mòn Đá Cuội", Start = new Vector3(-6f, 0.8f, 0f),
                FarTint = new Color(0.82f, 0.88f, 1f), MidTint = new Color(0.8f, 0.86f, 0.95f), GroundTint = new Color(0.86f, 0.86f, 0.92f),
                Scenery = DuongMonScenery, Enemies = DuongMonEnemies,
            },
            new MapSpec
            {
                Scene = "Map_HangSoi", DisplayName = "Hang Sói Hoang", MaxX = 52f, CameraMaxY = 12f, Start = new Vector3(-6f, 0.8f, 0f),
                SkyColor = new Color32(0x14, 0x12, 0x22, 0xFF), SkyTint = new Color(0.1f, 0.1f, 0.18f), FarTint = new Color(0.2f, 0.2f, 0.36f),
                MidTint = new Color(0.22f, 0.2f, 0.36f), GroundTint = new Color(0.5f, 0.46f, 0.68f),
                Scenery = HangSoiScenery, Enemies = HangSoiEnemies,
            },
            new MapSpec
            {
                Scene = "Map_TanTich", DisplayName = "Tàn Tích Rêu Phong", MaxX = 52f, CameraMaxY = 16f, Start = new Vector3(-6f, 0.8f, 0f),
                SkyTint = new Color(0.75f, 1f, 0.9f), FarTint = new Color(0.85f, 1f, 0.85f), MidTint = new Color(0.8f, 1f, 0.85f),
                Scenery = TanTichScenery, Enemies = TanTichEnemies,
            },
            new MapSpec
            {
                Scene = "Map_BiaRung", DisplayName = "Bìa rừng", Dummy = true, Scenery = BiaRungScenery, Enemies = BiaRungEnemies,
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
            18000, 18000, 140, 140, 400, 600, 4f, 2.6f), "HacLang"), EnemyRank.Boss, 2.2f, 250f / 32f, 1800f, 0.6f, 2.4f);

        /// <summary>Boss nhỏ của map ẩn. Tài liệu chưa có số: tên, HP, Công Lực, Vàng, 5 phút hồi sinh đều là SỐ TẠM.</summary>
        private static EnemyDefinition AncientBear() => Ranked(Animated(EnsureEnemy("Enemy_GauCoThu", "Gấu Cổ Thụ", "Enemy_GauCoThu", PlaceholderEnemyArt.Bear,
            8000, 8000, 90, 90, 150, 250, 2.6f, 2.4f), "GauCoThu"), EnemyRank.Boss, 1.6f, 250f / 32f, 300f, 0.55f, 2.2f);

        private static EnemyDefinition Animated(EnemyDefinition def, string frames)
        {
            LoadEnemyFrames(def, frames);
            return def;
        }

        /// <summary>Chỉ đặt hạng lúc asset còn mới, để chỉnh sửa của Hào trong Inspector không bị ghi đè.</summary>
        private static EnemyDefinition Ranked(EnemyDefinition def, EnemyRank rank, float scale, float aggro, float respawn, float windup, float height)
        {
            if (!Mathf.Approximately(def.BodyScale, 1f)) return def;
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

        private static void Place(EnemyDefinition def, Sprite white, params float[] xs)
        {
            foreach (float x in xs) CreateEnemy(def, x, _enemyRoot, white);
        }

        private static void PlaceOn(EnemyDefinition def, Sprite white, Ledge ledge) =>
            CreateEnemy(def, (ledge.MinX + ledge.MaxX) * 0.5f, _enemyRoot, white, ledge);

        private static void BiaRungEnemies(Sprite white)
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

        private static void Scatter(Transform parent, int order, params (string name, float x)[] items)
        {
            foreach ((string name, float x) in items) Decor(name, parent, x, order);
        }

        private static void NameTag(Transform parent, float x, float y, string text) =>
            WorldLabel.Create(parent, text, new Vector3(x, y, 0f), new Color(1f, 0.95f, 0.7f), 21);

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
            Scatter(t, -30, ("Cay_0", -7f), ("Cay_2", 18f), ("Cay_1", 24f));
            House(t, "Nha_M1", 6f, 46, 20, 226);
            Scatter(t, -5, ("Hoa", -4f), ("Bui_Tron", 0.4f), ("Hoa", 13f), ("Bui_Thap", 15f), ("CoCao", 21f));
            Scatter(t, 3, ("CoCao", -6f));
            NameTag(t, -6f, 1.6f, "Cây Linh Thảo");
            CreateSprite("RuongDo", ChestSprite(false), t, 3).transform.position = new Vector3(11f, 0.38f, 0f);
            NameTag(t, 11f, 1.3f, "Rương Đồ Cá Nhân");
            Transform e = Group(map, "Exits");
            Decor("BienGo", e, 24f, -4);
            SideExit("Exit_Lang", e, true, "Làng Tiền Tiêu", "Map_Lang", "Exit_Nha");
            SideExit("Exit_VuonSau", e, false, "Cánh Đồng Cỏ Hoang", "Map_CanhDong", "Exit_VuonNha");
        }

        // ---------- 2. Làng Tiền Tiêu ----------
        private static void LangScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_1", -5f), ("Cay_0", 9f), ("Cay_2", 21f), ("Cay_1", 33f), ("Cay_0", 52f));
            House(t, "Nha_ThoRen", 3f, 44, 20, 204);
            House(t, "Nha_Shop", 15f, 24, 50, 230);
            House(t, "Nha_ThuongHoi", 27f, 10, 50, 120);
            Ledge deck = House(t, "Nha_DaoSu", 40f, 196, 20, 214);
            Platform(t, "Buc_Dat_3", 45.6f, 2f, 13);
            Ledge top = Platform(t, "Buc_Dat_3", 46.5f, deck.Y + 2.2f, 13);
            Chest(t, "Ruong_Lang", (top.MinX + top.MaxX) * 0.5f, top.Y, 50);
            Npc(t, "NPC_ThoRen", "Thợ Rèn", 6.5f);
            Npc(t, "NPC_Shop", "Shop", 19f);
            Npc(t, "NPC_ThuongHoi", "Thương Hội", 30.5f);
            Npc(t, "NPC_DaoSu", "Đạo Sư", 37f);
            Scatter(t, -5, ("Hoa", -2f), ("Bui_Tron", 9f), ("Hoa", 23f), ("Bui_Thap", 34f), ("CoCao", 49f), ("Hoa", 57f));
            Decor("TruGay", t, 53f, -4);
            NameTag(t, 53f, 2.2f, "Trạm Dịch Chuyển (chưa mở)");
            Transform e = Group(map, "Exits");
            Decor("BienGo", e, 59.5f, -4);
            SideExit("Exit_Nha", e, false, "Nhà", "Map_Nha", "Exit_Lang");
            SideExit("Exit_CongLang", e, true, "Cánh Đồng Cỏ Hoang", "Map_CanhDong", "Exit_Lang");
        }

        // ---------- 3. Cánh Đồng Cỏ Hoang ----------
        private static readonly Ledge MeadowA = new Ledge(12.5f, 15.5f, 4.4f), MeadowB = new Ledge(27.5f, 32.5f, 4.9f), MeadowC = new Ledge(50.5f, 55.5f, 4.7f);

        private static void CanhDongScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_0", -6f), ("Cay_2", 21f), ("Cay_1", 44f), ("Cay_0", 64f));
            Platform(t, "Buc_Dat_4", 8f, 2.3f, 7);
            Platform(t, "Buc_Dat_3", 14f, 4.4f, 13);
            Platform(t, "Buc_Dat_4", 24.5f, 2.5f, 7);
            Platform(t, "Buc_Dat_5", 30f, 4.9f, 9);
            Platform(t, "Buc_Dat_4", 37f, 7f, 7);
            Platform(t, "Buc_Dat_4", 47f, 2.4f, 7);
            Platform(t, "Buc_Dat_5", 53f, 4.7f, 9);
            Scatter(t, -5, ("CoCao", -1f), ("Hoa", 2f), ("CoCao", 5f), ("Hoa", 10f), ("CoCao", 16f), ("CoCao", 19f), ("Hoa", 27f), ("CoCao", 34f),
                ("Bui_Thap", 40f), ("CoCao", 42f), ("Hoa", 50f), ("CoCao", 57f), ("Bui_Tron", 60f));
            Decor("Da_Reu", t, 64.5f, 6); // che rương phía sau
            Chest(t, "Ruong_CanhDong", 65.2f, 0f, 50);
            Transform e = Group(map, "Exits");
            Decor("BienGo", e, -3f, -4);
            Decor("BienGo", e, 67.8f, -4);
            SideExit("Exit_Lang", e, false, "Làng Tiền Tiêu", "Map_Lang", "Exit_CongLang");
            SideExit("Exit_BiaRung", e, true, "Bìa Rừng", "Map_BiaRung", "Exit_CanhDong");
            DoorExit("Exit_VuonNha", e, new Vector2(-3f, 0.8f), "Lối vườn sau về Nhà", 1.5f, "Map_Nha", "Exit_VuonSau");
            TopExit("Exit_Troi", e, 36f, "Bay lên: Đường Mòn Đá Cuội", "Map_DuongMon", "Exit_Troi");
        }

        private static void CanhDongEnemies(Sprite white)
        {
            EnemyDefinition scorpion = Scorpion(), young = YoungWolf();
            Place(scorpion, white, 5f, 11f, 17f, 23f, 30f, 36f, 43f);
            PlaceOn(young, white, MeadowA);
            PlaceOn(young, white, MeadowB);
            PlaceOn(young, white, MeadowC);
            Place(young, white, 49f, 55f, 60f);
        }

        // ---------- 5. Đường Mòn Đá Cuội ----------
        private static readonly Vector2[] MountainSteps =
        {
            new Vector2(7f, 2.3f), new Vector2(13.5f, 4.5f), new Vector2(20f, 6.7f), new Vector2(27f, 8.9f), new Vector2(34f, 11.1f), new Vector2(41f, 13.3f),
            new Vector2(30f, 3f), new Vector2(38f, 5.2f), new Vector2(46f, 7.4f), new Vector2(54f, 9.6f), new Vector2(50f, 15.5f), new Vector2(58f, 17.6f),
        };

        private static Ledge Around(Vector2 p) => new Ledge(p.x - 2.5f, p.x + 2.5f, p.y);

        private static void DuongMonScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_Thong", -6f), ("Cay_Thong", 3f), ("Cay_Thong", 17f), ("Cay_Thong", 25f), ("Cay_Thong", 44f), ("Cay_Thong", 62f));
            Scatter(t, -8, ("Da_Nui", 0f), ("Da_Reu", 11f), ("Da_Nui", 22f), ("Da_Nui", 35f), ("Da_Reu", 49f), ("Da_Nui", 59f));
            foreach (Vector2 p in MountainSteps) Platform(t, "Buc_Da_5", p.x, p.y, 10);
            Scatter(t, -5, ("Da_Nho", 5f), ("DuongXi", 15f), ("Da_Lon", 28f), ("Da_Nho", 40f), ("CoCao", 46f), ("Da_Lon", 56f));
            Chest(t, "Ruong_DinhNui", 58.8f, MountainSteps[11].y, 150);
            Transform e = Group(map, "Exits");
            Decor("BienGo", e, -8f, -4, true);
            SideExit("Exit_BiaRung", e, false, "Bìa Rừng", "Map_BiaRung", "Exit_DuongMon");
            SideExit("Exit_Cum2", e, true, "Phong ấn: Thị Trấn Thác Bạc\n(chưa mở)", "", "");
            TopExit("Exit_Troi", e, 22f, "Bay lên: Cánh Đồng Cỏ Hoang", "Map_CanhDong", "Exit_Troi");
            SpriteRenderer crack = CreateSprite("KheNut", MapSprite("Da_Nui"), e, -6);
            crack.transform.position = new Vector3(54f, MountainSteps[9].y + crack.sprite.bounds.extents.y - 4 * Px, 0f);
            DoorExit("Exit_KheNut", e, new Vector2(54f, MountainSteps[9].y + 0.8f), "Khe nứt: Hang Sói Hoang", 1.6f, "Map_HangSoi", "Exit_KheNut");
        }

        private static void DuongMonEnemies(Sprite white)
        {
            EnemyDefinition wolf = MountainWolf(), bear = MountainBear();
            Place(wolf, white, 4f, 9f, 14f, 19f, 24f, 30f, 36f, 42f);
            Place(bear, white, 49f, 55f, 61f);
            foreach (int i in new[] { 3, 5, 7, 8, 10 }) PlaceOn(bear, white, Around(MountainSteps[i]));
            PlaceOn(wolf, white, Around(MountainSteps[1]));
        }

        // ---------- 6. Hang Sói Hoang ----------
        private static readonly Color CaveTint = new Color(0.55f, 0.5f, 0.75f);
        private static readonly Vector2[] CaveSteps =
        {
            new Vector2(1f, 2.5f), new Vector2(8f, 4.8f), new Vector2(16f, 6.8f), new Vector2(24f, 4.6f), new Vector2(43f, 3f), new Vector2(9f, 9.6f), new Vector2(0f, 11.6f),
        };

        private static void HangSoiScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            foreach (Vector2 p in CaveSteps) Platform(t, "Buc_Da_5", p.x, p.y, 10, CaveTint);
            foreach (float x in new[] { -6f, 5f, 19f, 29f, 41f, 48f }) Decor("Da_Nui", t, x, -8, x > 10f).color = CaveTint;
            foreach (float x in new[] { 3f, 12f, 27f, 33f, 39f }) Decor("Xuong", t, x, -5).color = new Color(0.85f, 0.82f, 0.95f);
            Chest(t, "Ruong_TranHang", -0.6f, CaveSteps[6].y, 100);
            Transform e = Group(map, "Exits");
            SideExit("Exit_BiaRung", e, false, "Ra Bìa Rừng", "Map_BiaRung", "Exit_HangSoi");
            SideExit("Exit_KheNut", e, true, "Ra Đường Mòn Đá Cuội", "Map_DuongMon", "Exit_KheNut");
            DoorExit("Exit_MapAn", e, new Vector2(19f, 0.8f), "Có gió lùa sau tảng đá...", 1.8f, "Map_TanTich", "Exit_HangSoi", 1.2f);
        }

        private static void HangSoiEnemies(Sprite white)
        {
            EnemyDefinition wolf = MountainWolf(), alpha = AlphaWolf();
            Place(wolf, white, 4f, 9f, 14f);
            foreach (int i in new[] { 1, 2, 3, 5 }) PlaceOn(alpha, white, Around(CaveSteps[i]));
            Place(BlackWolfKing(), white, 35f);
        }

        // ---------- Ẩn. Tàn Tích Rêu Phong ----------
        private const float GateLeft = 2f, GateRight = 34f;
        private static Ledge RuinAt(float left, Ledge ledge) => new Ledge(ledge.MinX - RuinX + left, ledge.MaxX - RuinX + left, ledge.Y);

        private static void TanTichScenery(Transform map)
        {
            Transform t = Group(map, "Canh");
            Scatter(t, -30, ("Cay_1", -5f), ("Cay_0", 18f), ("Cay_2", 28f), ("Cay_1", 48f));
            foreach (float left in new[] { GateLeft, GateRight })
            {
                BigDecor("TanTich", t, left, RuinBase, -15);
                LedgeCollider("San_" + left, t, RuinAt(left, RuinFloor));
                LedgeCollider("Noc_" + left, t, RuinAt(left, RuinRoof));
            }
            Platform(t, "Buc_Da_5", 18f, 3f, 10);
            Platform(t, "Buc_Da_5", 24.5f, 5.4f, 10);
            Scatter(t, -5, ("DauCot", -3f), ("TruGay", 0f), ("DuongXi", 14f), ("DauCot", 21f), ("TruGay", 27f), ("Hoa", 31f), ("DauCot", 47f));
            Ledge roof = RuinAt(GateRight, RuinRoof);
            Chest(t, "Ruong_TanTich", roof.MaxX - 1f, roof.Y, 300);
            Transform e = Group(map, "Exits");
            SideExit("Exit_GocCay", e, false, "Gốc cây cổ thụ: Bìa Rừng", "Map_BiaRung", "Exit_MapAn");
            SideExit("Exit_HangSoi", e, true, "Lối mờ: Hang Sói Hoang", "Map_HangSoi", "Exit_MapAn");
        }

        private static void TanTichEnemies(Sprite white)
        {
            EnemyDefinition bear = MountainBear(), wolf = MountainWolf();
            Place(wolf, white, 0f, 4f, 15f);
            Place(bear, white, 9f, 37f, 43f);
            PlaceOn(bear, white, RuinAt(GateLeft, RuinFloor));
            PlaceOn(bear, white, RuinAt(GateLeft, RuinRoof));
            PlaceOn(bear, white, RuinAt(GateRight, RuinFloor));
            PlaceOn(bear, white, new Ledge(22f, 27f, 5.4f));
            Place(AncientBear(), white, 24f);
        }
    }
}
