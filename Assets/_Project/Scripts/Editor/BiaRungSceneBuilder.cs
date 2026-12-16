using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Input;
using MaPhap.Placeholder;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using MaPhap.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace MaPhap.Editor
{
    /// <summary>
    /// Dựng scene Bìa rừng (bản chơi thử) từ đầu: hình tạm, parallax, mặt đất, M1, camera.
    /// Menu: MaPhap > Dựng lại scene Bìa rừng.
    /// Hình tạm chỉ được ghi khi file PNG chưa có, nên asset thật đã thay vào sẽ không bị ghi đè.
    /// </summary>
    public static class BiaRungSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Map_BiaRung.unity";
        private const string ArtDir = "Assets/_Project/Art/Placeholder/BiaRung";
        private const string UiArtDir = "Assets/_Project/Art/Placeholder/UI";
        private const string DataDir = "Assets/_Project/Data";
        private const string MovementConfigPath = DataDir + "/M1_Movement.asset";
        private const string StatsConfigPath = DataDir + "/M1_Stats.asset";
        private const string DummyStatsPath = DataDir + "/CocTap_Stats.asset";
        private const string Skill1Path = DataDir + "/Skill1_DamDa.asset";
        private const string Skill2Path = DataDir + "/Skill2_TamXa.asset";
        private const string Skill3Path = DataDir + "/Skill3_CoDong.asset";
        private const string Skill4Path = DataDir + "/Skill4_ChuyenBiet.asset";
        private const string Skill5Path = DataDir + "/Skill5_HoTro.asset";
        private const string Skill6Path = DataDir + "/Skill6_DiBien.asset";
        private const string Skill7Path = DataDir + "/Skill7_KhongChe.asset";
        private const string Skill8Path = DataDir + "/Skill8_LinhVuc.asset";
        private const string DomainDataDir = DataDir + "/Domains";
        private const string VariantDataDir = DataDir + "/Variants";
        private const string PhysicsMaterialPath = DataDir + "/NoFriction.physicsMaterial2D";
        private const string EnemyDataDir = DataDir + "/Enemies";
        private const string EnemyArtDir = "Assets/_Project/Art/Placeholder/Enemies";
        private const string ElementDataDir = DataDir + "/Elements";
        private const string ElementArtDir = "Assets/_Project/Art/Placeholder/Elements";

        // Biên map (unit thế giới). 1 unit = 32px.
        public const float MapMinX = -10f;
        public const float MapMaxX = 70f;
        private const float CameraSize = 6f;
        private const float AssumedAspect = 16f / 9f;
        private const float CameraMinY = 4f;
        private const float CameraMaxY = 20f;

        [MenuItem("MaPhap/Dựng lại scene Bìa rừng")]
        public static void BuildFromMenu()
        {
            if (File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog("Dựng lại scene Bìa rừng",
                    "Scene Map_BiaRung đã có. Dựng lại sẽ ghi đè các chỉnh sửa trong scene (hình PNG và dữ liệu giữ nguyên). Tiếp tục?",
                    "Dựng lại", "Hủy"))
                return;
            Build();
        }

        private const string PortraitPath = "Assets/_Project/Art/Placeholder/M1/M1_Portrait.png";

        /// <summary>Gọi từ dòng lệnh: -executeMethod MaPhap.Editor.BiaRungSceneBuilder.Build</summary>
        public static void Build()
        {
            EnsureFolder(ArtDir);
            EnsureFolder(UiArtDir);
            EnsureFolder(DataDir);

            Sprite sky = EnsurePlaceholder("L1_Sky", PlaceholderArt.Sky(), true);
            Sprite sun = EnsurePlaceholder("L1_Sun", PlaceholderArt.Sun(), false);
            Sprite mountains = EnsurePlaceholder("L2_Mountains", PlaceholderArt.Mountains(), true);
            Sprite hills = EnsurePlaceholder("L3_Hills", PlaceholderArt.Hills(), true);
            Sprite ground = EnsurePlaceholder("L6_Ground", PlaceholderArt.Ground(), true);
            Sprite platform = EnsurePlaceholder("L6_Platform", PlaceholderArt.Platform(), true);
            Sprite m1 = EnsurePlaceholder("M1_Idle", PlaceholderArt.CharacterM1(), false);
            Sprite m1Punch = EnsurePlaceholder("M1_Punch", PlaceholderArt.CharacterM1Punch(), false);
            Sprite m1Kick = EnsurePlaceholder("M1_Kick", PlaceholderArt.CharacterM1Kick(), false);
            Sprite energy = EnsurePlaceholder("FX_StrikeEnergy", PlaceholderArt.StrikeEnergy(), false);
            Sprite dummySprite = EnsurePlaceholder("CocTap", PlaceholderArt.TrainingDummy(), false);

            var movement = LoadOrCreate<PlayerMovementConfig>(MovementConfigPath);
            var stats = LoadOrCreate<CharacterStatsConfig>(StatsConfigPath);
            if (stats.CapsVersion < CharacterStatsConfig.CurrentCapsVersion)
            {
                stats.ResetCapsToDefault();
                EditorUtility.SetDirty(stats);
            }
            var skill1 = LoadOrCreate<SkillDefinition>(Skill1Path);
            bool newDummyStats = AssetDatabase.LoadAssetAtPath<CharacterStatsConfig>(DummyStatsPath) == null;
            var dummyStats = LoadOrCreate<CharacterStatsConfig>(DummyStatsPath);
            if (newDummyStats)
            {
                var dso = new SerializedObject(dummyStats);
                dso.FindProperty("_settings.BaseHp").longValue = 100_000;
                dso.FindProperty("_settings.BaseKi").longValue = 0;
                dso.FindProperty("_settings.BaseCongLuc").longValue = 0;
                dso.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(dummyStats);
            }
            PhysicsMaterial2D noFriction = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(PhysicsMaterialPath);
            if (noFriction == null)
            {
                noFriction = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
                AssetDatabase.CreateAsset(noFriction, PhysicsMaterialPath);
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // NewScene giải phóng asset chưa được tham chiếu: tải lại để không bị tham chiếu rỗng.
            movement = AssetDatabase.LoadAssetAtPath<PlayerMovementConfig>(MovementConfigPath);
            stats = AssetDatabase.LoadAssetAtPath<CharacterStatsConfig>(StatsConfigPath);
            skill1 = AssetDatabase.LoadAssetAtPath<SkillDefinition>(Skill1Path);
            List<ElementDefinition> elements = EnsureElements();
            if (skill1.DataVersion < SkillDefinition.CurrentDataVersion)
            {
                // Ô 1: KI cố định theo cấp, hồi chiêu 0,6s, combo 3 đòn (bảng số liệu Hào duyệt 15/12).
                skill1.SetupLevels(KiCostMode.Fixed, new long[] { 2, 15, 130, 700, 1_800, 3_100, 8_400 }, 0f, 0.6f, 100f);
                skill1.SetupCombo(new[] { 100f, 100f, 150f }, new[] { 48f, 48f, 56f }, 8f, 1f);
                EditorUtility.SetDirty(skill1);
                AssetDatabase.SaveAssets();
            }
            // KI cố định theo cấp và hồi chiêu theo bảng Hào duyệt 15/12. Sát thương, tầm, thời lượng theo hệ nằm ở asset Element_*.
            SkillDefinition skill2 = EnsureSkill(Skill2Path, "Tầm xa một mục tiêu", 2, 3.5f, 5, 50, 440, 2_300, 6_100, 10_000, 28_000);
            SkillDefinition skill3 = EnsureSkill(Skill3Path, "Cơ động", 3, 6f, 6, 60, 530, 2_800, 7_300, 12_000, 34_000);
            SkillDefinition skill4 = EnsureSkill(Skill4Path, "Chuyên biệt", 4, 11f, 12, 130, 1_100, 5_500, 15_000, 25_000, 67_000);
            SkillDefinition skill5 = EnsureSkill(Skill5Path, "Hỗ trợ", 5, 16f, 15, 160, 1_300, 6_900, 18_000, 31_000, 84_000);
            // Ô 6–8 tốn % KI tối đa.
            SkillDefinition skill6 = EnsureSkill(Skill6Path, "Dị Biến tấn công", 6, 14f, KiCostMode.PercentOfMaxKi, new long[0], 16f);
            SkillDefinition skill7 = EnsureSkill(Skill7Path, "Dị Biến khống chế", 7, 19f, KiCostMode.PercentOfMaxKi, new long[0], 20f);
            SkillDefinition skill8 = EnsureSkill(Skill8Path, "Lĩnh Vực", 8, 50f, KiCostMode.PercentOfMaxKi, new long[0], 35f);
            List<VariantDefinition> variants = EnsureVariants();
            List<DomainDefinition> domains = EnsureDomains();
            dummyStats = AssetDatabase.LoadAssetAtPath<CharacterStatsConfig>(DummyStatsPath);
            noFriction = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(PhysicsMaterialPath);

            // Camera + ánh sáng 2D toàn cục
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = CameraSize;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0x3E, 0x9B, 0xEA, 0xFF);
            camGo.AddComponent<AudioListener>();
            float viewW = CameraSize * 2f * AssumedAspect;
            float camStartX = MapMinX + viewW * 0.5f;
            camGo.transform.position = new Vector3(camStartX, CameraMinY, -10f);

            var lightGo = new GameObject("Global Light 2D");
            var light = lightGo.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Global;
            light.intensity = 1f;

            var map = new GameObject("Map_BiaRung").transform;

            // Parallax: L1 trời, L2 núi/lâu đài xa, L3 đồi/rừng gần.
            var parallaxRoot = new GameObject("Parallax").transform;
            parallaxRoot.SetParent(map);
            Transform skyLayer = CreateParallaxLayer("L1_Sky", sky, parallaxRoot, cam.transform, new Vector2(1f, 1f), -100,
                CameraMinY - CameraSize, CameraSize * 2f, viewW, camStartX);
            var sunGo = CreateSprite("Sun", sun, skyLayer, -99);
            sunGo.transform.position = new Vector3(camStartX + 6f, CameraMinY + 3.5f, 0f);
            CreateParallaxLayer("L2_Mountains", mountains, parallaxRoot, cam.transform, new Vector2(0.85f, 0.2f), -90,
                0.5f, mountains.rect.height / PlaceholderArt.PixelsPerUnit, viewW, camStartX);
            CreateParallaxLayer("L3_Hills", hills, parallaxRoot, cam.transform, new Vector2(0.6f, 0.1f), -80,
                -0.5f, hills.rect.height / PlaceholderArt.PixelsPerUnit, viewW, camStartX);

            // L6 mặt đất: giữ tọa độ thế giới, KHÔNG có ParallaxLayer.
            var groundRoot = new GameObject("L6_Ground").transform;
            groundRoot.SetParent(map);
            float mapW = MapMaxX - MapMinX;
            CreateSolid("Ground", ground, groundRoot, new Vector2((MapMinX + MapMaxX) * 0.5f, -1.5f), new Vector2(mapW, 3f), false);
            CreateSolid("Platform_1", platform, groundRoot, new Vector2(8f, 1.8f), new Vector2(4f, 1f), true);
            CreateSolid("Platform_2", platform, groundRoot, new Vector2(13f, 3.8f), new Vector2(3f, 1f), true);
            CreateSolid("Platform_3", platform, groundRoot, new Vector2(22f, 2.0f), new Vector2(5f, 1f), true);

            var bounds = new GameObject("MapBounds").transform;
            bounds.SetParent(map);
            CreateWall("Wall_Left", bounds, MapMinX - 0.5f);
            CreateWall("Wall_Right", bounds, MapMaxX + 0.5f);
            // Trần: bay tới mép trên màn hình là dừng, không mất khỏi khung hình.
            var ceiling = new GameObject("Ceiling");
            ceiling.transform.SetParent(bounds);
            ceiling.transform.position = new Vector3((MapMinX + MapMaxX) * 0.5f, CameraMaxY + CameraSize + 0.5f, 0f);
            ceiling.AddComponent<BoxCollider2D>().size = new Vector2(mapW + 2f, 1f);

            // Nhân vật M1
            var player = new GameObject("M1");
            player.transform.position = new Vector3(0f, 1f, 0f);
            var body = player.AddComponent<Rigidbody2D>();
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.freezeRotation = true;
            var capsule = player.AddComponent<CapsuleCollider2D>();
            capsule.size = new Vector2(0.6f, 1.4f);
            capsule.offset = new Vector2(0f, -0.05f);
            capsule.sharedMaterial = noFriction;
            var inputReader = player.AddComponent<PlayerInputReader>();
            var visual = CreateSprite("Visual", m1, player.transform, 10);
            var motor = player.AddComponent<PlayerMotor2D>();
            var so = new SerializedObject(motor);
            so.FindProperty("_config").objectReferenceValue = movement;
            so.FindProperty("_inputReader").objectReferenceValue = inputReader;
            so.FindProperty("_visual").objectReferenceValue = visual;
            so.ApplyModifiedPropertiesWithoutUndo();
            var statsComp = player.AddComponent<CharacterStatsComponent>();
            var statsSo = new SerializedObject(statsComp);
            statsSo.FindProperty("_config").objectReferenceValue = stats;
            statsSo.ApplyModifiedPropertiesWithoutUndo();
            var playerDamageable = player.AddComponent<Damageable>();
            playerDamageable.Setup(statsComp, visual);
            playerDamageable.Friendly = true;
            player.AddComponent<StatusEffects>();
            player.AddComponent<CombatBuffs>();
            player.AddComponent<PlayerWallet>();
            player.AddComponent<PlayerLootPicker>();
            Sprite tombSprite = EnsurePlaceholder("BiaMo", PlaceholderEnemyArt.Tombstone(), false);
            var tombstone = CreateSprite("Tombstone", tombSprite, player.transform, 10);
            // Chân bia chạm đất: đáy collider của M1 ở -0,75.
            tombstone.transform.localPosition = new Vector3(0f, -0.75f + tombSprite.bounds.extents.y, 0f);
            tombstone.enabled = false;
            player.AddComponent<PlayerRespawn>().Setup(visual, tombstone);
            var strike = player.AddComponent<MeleeStrikeSkill>();
            var strikeSo = new SerializedObject(strike);
            strikeSo.FindProperty("_skill").objectReferenceValue = skill1;
            strikeSo.FindProperty("_motor").objectReferenceValue = motor;
            strikeSo.FindProperty("_stats").objectReferenceValue = statsComp;
            strikeSo.FindProperty("_body").objectReferenceValue = visual;
            strikeSo.FindProperty("_punchSprite").objectReferenceValue = m1Punch;
            strikeSo.FindProperty("_kickSprite").objectReferenceValue = m1Kick;
            strikeSo.FindProperty("_energySprite").objectReferenceValue = energy;
            var playerElement = player.AddComponent<PlayerElement>();
            playerElement.Setup(elements, (int)ElementType.Hoa, statsComp);
            strikeSo.FindProperty("_element").objectReferenceValue = playerElement;
            strikeSo.ApplyModifiedPropertiesWithoutUndo();

            // TẠM cho bản thử: mở sẵn cả 8 ô. Game thật chỉ có ô 1; ô 2–5 do NPC Đạo Sư mở, ô 6–7 ở Đột phá lần 1, ô 8 ở Đột phá lần 2.
            var unlocks = player.AddComponent<SkillUnlocks>();
            unlocks.Setup(SkillUnlocks.SlotCount);
            var playerVariant = player.AddComponent<PlayerVariant>();
            playerVariant.Setup(variants, "<Keyboard>/r"); // game thật: chọn khi Đột phá lần 1
            var playerDomain = player.AddComponent<PlayerDomain>();
            playerDomain.Setup(domains, "<Keyboard>/t"); // game thật: chọn khi Đột phá lần 2
            void Wire(ActiveSkill skill, SkillDefinition def)
            {
                var sso = new SerializedObject(skill);
                sso.FindProperty("_skill").objectReferenceValue = def;
                sso.FindProperty("_motor").objectReferenceValue = motor;
                sso.FindProperty("_stats").objectReferenceValue = statsComp;
                sso.FindProperty("_element").objectReferenceValue = playerElement;
                sso.FindProperty("_unlocks").objectReferenceValue = unlocks;
                sso.FindProperty("_body").objectReferenceValue = visual;
                SerializedProperty cast = sso.FindProperty("_castSprite");
                if (cast != null) cast.objectReferenceValue = m1Punch;
                SerializedProperty variant = sso.FindProperty("_variant");
                if (variant != null) variant.objectReferenceValue = playerVariant;
                SerializedProperty domain = sso.FindProperty("_domain");
                if (domain != null) domain.objectReferenceValue = playerDomain;
                SerializedProperty summoner = sso.FindProperty("_summoner");
                if (summoner != null) summoner.objectReferenceValue = player.GetComponent<VariantAttackSkill>();
                sso.ApplyModifiedPropertiesWithoutUndo();
            }
            Wire(player.AddComponent<RangedStrikeSkill>(), skill2);
            Wire(player.AddComponent<DashSkill>(), skill3);
            Wire(player.AddComponent<AreaSkill>(), skill4);
            Wire(player.AddComponent<SupportSkill>(), skill5);
            Wire(player.AddComponent<VariantAttackSkill>(), skill6);
            Wire(player.AddComponent<VariantControlSkill>(), skill7);
            Wire(player.AddComponent<DomainSkill>(), skill8);

            // Chọn mục tiêu: tam giác nhỏ trên đầu quái (hình tạm)
            var marker = CreateSprite("FocusMarker", EnsurePlaceholder("FocusMarker", PlaceholderEnemyArt.FocusMarker(), false, EnemyArtDir), null, 22);
            marker.enabled = false;
            player.AddComponent<PlayerFocus>().Setup(marker);
            player.AddComponent<PlayerAutoAttack>();
            PlayerAnimationSet animationSet = EnsurePlayerAnimation();
            PlayerAnimationSet.Clip idle = animationSet.Get(PlayerAnim.Idle);
            if (idle != null) visual.sprite = idle.Frames[0];
            player.AddComponent<PlayerAnimator>().Setup(visual, animationSet);
            player.AddComponent<SkillFeedback>().Setup(EnsureFeedback(), visual, EnsurePlaceholder("UI_White", PlaceholderArt.UiWhite(), false, UiArtDir));

            // Cọc tập (vật thử tạm thời để đánh thử Chiêu 1)
            var dummy = new GameObject("CocTap");
            dummy.transform.position = new Vector3(4f, 0.75f, 0f);
            var dummyVisual = CreateSprite("Visual", dummySprite, dummy.transform, 5);
            var dummyCol = dummy.AddComponent<BoxCollider2D>();
            dummyCol.isTrigger = true;
            dummyCol.size = new Vector2(0.6f, 1.5f);
            var dummyStatsComp = dummy.AddComponent<CharacterStatsComponent>();
            var dsComp = new SerializedObject(dummyStatsComp);
            dsComp.FindProperty("_config").objectReferenceValue = dummyStats;
            dsComp.ApplyModifiedPropertiesWithoutUndo();
            var dummyDamageable = dummy.AddComponent<Damageable>();
            dummyDamageable.Setup(dummyStatsComp, dummyVisual);
            dummy.AddComponent<StatusEffects>();
            dummy.AddComponent<TrainingDummy>();
            dummy.AddComponent<FocusTarget>().Setup("Cọc tập", dummyVisual, dummyCol, 1.05f);

            // Quái (đặt xa cọc tập): Sói gần, Gấu ở sâu trong rừng.
            Sprite white = EnsurePlaceholder("UI_White", PlaceholderArt.UiWhite(), false, UiArtDir);
            EnemyDefinition wolf = EnsureEnemy("Enemy_SoiXam", "Sói Xám Mắt Đỏ", "Enemy_SoiXam", PlaceholderEnemyArt.Wolf,
                350, 600, 15, 25, 15, 25, 3.2f, 1.2f);
            EnemyDefinition bear = EnsureEnemy("Enemy_GauRung", "Gấu Rừng Độc Giáp", "Enemy_GauRung", PlaceholderEnemyArt.Bear,
                900, 1100, 35, 42, 20, 30, 2.2f, 1.5f);
            var enemyRoot = new GameObject("Enemies").transform;
            foreach (float x in new[] { 14f, 19f, 26f, 32f }) CreateEnemy(wolf, x, enemyRoot, white);
            foreach (float x in new[] { 42f, 50f, 59f }) CreateEnemy(bear, x, enemyRoot, white);

            // HUD + Menu (uGUI, bố cục kiểu MMORPG chibi)
            var hudSprites = new HudSprites
            {
                White = EnsurePlaceholder("UI_White", PlaceholderArt.UiWhite(), false, UiArtDir),
                Panel = EnsurePlaceholder("UI_Panel", PlaceholderArt.UiPanel(), false, UiArtDir, PlaceholderArt.UiBorder),
                Button = EnsurePlaceholder("UI_Button", PlaceholderArt.UiButton(), false, UiArtDir, PlaceholderArt.UiBorder),
                Slot = EnsurePlaceholder("UI_Slot", PlaceholderArt.UiSlot(), false, UiArtDir, PlaceholderArt.UiBorder),
                Wood = EnsurePlaceholder("UI_MenuWood", PlaceholderArt.UiWood(), false, UiArtDir, PlaceholderArt.UiBorder),
                Paper = EnsurePlaceholder("UI_MenuPaper", PlaceholderArt.UiPaper(), false, UiArtDir, PlaceholderArt.UiBorder),
                Skill1Icon = EnsurePlaceholder("Icon_Skill1_DamDa", PlaceholderArt.IconFist(), false, UiArtDir),
                Lock = EnsurePlaceholder("Icon_Lock", PlaceholderArt.IconLock(), false, UiArtDir),
                Portrait = File.Exists(PortraitPath) ? ImportPixelSprite(PortraitPath, new Vector2(0.5f, 0.5f)) : m1,
            };
            hudSprites.MenuIcons = new Sprite[8];
            for (int i = 0; i < hudSprites.MenuIcons.Length; i++)
                hudSprites.MenuIcons[i] = EnsurePlaceholder($"UI_MenuIcon_{i}", PlaceholderArt.MenuIcon(i), false, UiArtDir);
            HudBuilder.Build(statsComp, strike, playerElement, "Bìa rừng", hudSprites);

            var follow = camGo.AddComponent<CameraFollow2D>();
            follow.Setup(player.transform, new Vector2(MapMinX, MapMaxX), new Vector2(CameraMinY, CameraMaxY));

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[MaPhap] Đã dựng scene {ScenePath}");
        }

        /// <summary>Asset kỹ năng ô 2–5: KI cố định theo cấp. Asset đã có thì giữ nguyên.</summary>
        private static SkillDefinition EnsureSkill(string path, string displayName, int slot, float cooldown, params long[] kiByLevel) =>
            EnsureSkill(path, displayName, slot, cooldown, KiCostMode.Fixed, kiByLevel, 0f);

        private static SkillDefinition EnsureSkill(string path, string displayName, int slot, float cooldown, KiCostMode mode, long[] kiByLevel, float kiPercent)
        {
            var def = AssetDatabase.LoadAssetAtPath<SkillDefinition>(path);
            if (def != null) return def;
            def = ScriptableObject.CreateInstance<SkillDefinition>();
            def.SetupIdentity(displayName, slot);
            def.SetupLevels(mode, kiByLevel, kiPercent, cooldown, 100f);
            def.SetupCombo(new float[0], new float[0], 0f, 0f);
            AssetDatabase.CreateAsset(def, path);
            return def;
        }

        /// <summary>Số liệu quái theo tài liệu thế giới (15/12). Asset đã có thì giữ nguyên chỉnh sửa của Hào.</summary>
        private static EnemyDefinition EnsureEnemy(string assetName, string displayName, string artName, Func<PixelCanvas> art,
            long hpMin, long hpMax, long congLucMin, long congLucMax, long goldMin, long goldMax, float chaseSpeed, float attackRange)
        {
            EnsureFolder(EnemyDataDir);
            EnsureFolder(EnemyArtDir);
            string path = $"{EnemyDataDir}/{assetName}.asset";
            var def = AssetDatabase.LoadAssetAtPath<EnemyDefinition>(path);
            if (def != null) return def;
            Sprite sprite = EnsurePlaceholder(artName, art(), false, EnemyArtDir);
            Sprite gold = EnsurePlaceholder("Item_Vang", PlaceholderEnemyArt.GoldPile(), false, EnemyArtDir);
            def = ScriptableObject.CreateInstance<EnemyDefinition>();
            def.Setup(displayName, sprite, gold, hpMin, hpMax, congLucMin, congLucMax, goldMin, goldMax, chaseSpeed, attackRange);
            AssetDatabase.CreateAsset(def, path);
            return def;
        }

        private static void CreateEnemy(EnemyDefinition def, float x, Transform parent, Sprite white)
        {
            Vector2 size = def.Sprite.bounds.size;
            var go = new GameObject(def.DisplayName);
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(x, size.y * 0.5f, 0f); // chân chạm đất y = 0
            var visual = CreateSprite("Visual", def.Sprite, go.transform, 6);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.freezeRotation = true;
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(size.x * 0.7f, size.y * 0.9f);
            col.offset = new Vector2(0f, -size.y * 0.05f);
            var stats = go.AddComponent<CharacterStatsComponent>(); // chỉ số do EnemyController đặt khi xuất hiện
            var damageable = go.AddComponent<Damageable>();
            damageable.Setup(stats, visual);
            damageable.GivesTinh = true;
            go.AddComponent<StatusEffects>();

            go.AddComponent<FocusTarget>().Setup(def.DisplayName, visual, col, size.y * 0.5f + 0.95f); // trên bảng tên

            const float barWidth = 1.2f;
            var plateGo = new GameObject("Nameplate");
            plateGo.transform.SetParent(go.transform, false);
            plateGo.transform.localPosition = new Vector3(0f, size.y * 0.5f + 0.2f, 0f);
            var label = WorldLabel.Create(plateGo.transform, def.DisplayName, new Vector3(0f, 0.28f, 0f), Color.white, 16);
            Vector2 px = white.bounds.size;
            var back = CreateSprite("HpBack", white, plateGo.transform, 14);
            back.color = new Color(0.08f, 0.06f, 0.06f, 0.9f);
            back.transform.localScale = new Vector3((barWidth + 0.08f) / px.x, 0.17f / px.y, 1f);
            var fill = CreateSprite("HpFill", white, plateGo.transform, 15);
            fill.color = new Color(0.9f, 0.22f, 0.18f);
            fill.transform.localScale = new Vector3(barWidth / px.x, 0.1f / px.y, 1f);
            var plate = plateGo.AddComponent<EnemyNameplate>();
            plate.Setup(label, back, fill, barWidth);
            plate.SetFill(1f);

            go.AddComponent<EnemyController>().Setup(def, visual, col, plate);
        }

        private static Transform CreateParallaxLayer(string name, Sprite sprite, Transform parent, Transform cam,
            Vector2 factor, int order, float bottomY, float height, float viewW, float camStartX)
        {
            float mapW = MapMaxX - MapMinX;
            float travel = Mathf.Max(0f, mapW - viewW);
            float width = viewW + (1f - factor.x) * travel + 12f;
            float centerX = camStartX + (1f - factor.x) * travel * 0.5f;

            var go = CreateSprite(name, sprite, parent, order);
            go.transform.position = new Vector3(centerX, bottomY + height * 0.5f, 0f);
            go.drawMode = SpriteDrawMode.Tiled;
            go.tileMode = SpriteTileMode.Continuous;
            go.size = new Vector2(width, height);
            var layer = go.gameObject.AddComponent<ParallaxLayer>();
            layer.Setup(cam, factor);
            return go.transform;
        }

        private static void CreateSolid(string name, Sprite sprite, Transform parent, Vector2 center, Vector2 size, bool oneWay)
        {
            var sr = CreateSprite(name, sprite, parent, 0);
            sr.transform.position = center;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = size;
            var box = sr.gameObject.AddComponent<BoxCollider2D>();
            box.size = size;
            if (oneWay)
            {
                // Chỉ lớp cỏ trên mặt là đứng được; để cả khối thì bục thấp cấn đầu người đứng bên dưới.
                const float top = 0.3f;
                box.size = new Vector2(size.x, top);
                box.offset = new Vector2(0f, (size.y - top) * 0.5f);
                box.usedByEffector = true;
                var effector = sr.gameObject.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true;
                effector.surfaceArc = 160f;
            }
        }

        private static void CreateWall(string name, Transform parent, float x)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(x, 15f, 0f);
            go.AddComponent<BoxCollider2D>().size = new Vector2(1f, 60f);
        }

        private static SpriteRenderer CreateSprite(string name, Sprite sprite, Transform parent, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }

        private static Sprite EnsurePlaceholder(string fileName, PixelCanvas canvas, bool repeat, string dir = ArtDir, int border = 0)
        {
            string path = $"{dir}/{fileName}.png";
            if (!File.Exists(path))
            {
                File.WriteAllBytes(path, canvas.EncodeToPNG());
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = PlaceholderArt.PixelsPerUnit;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                if (border > 0) settings.spriteBorder = new Vector4(border, border, border, border);
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new InvalidOperationException($"Không tải được sprite {path}");
            return sprite;
        }

        /// <summary>Tạo 5 asset hệ (Kim, Mộc, Thủy, Hỏa, Thổ). Asset đã có thì giữ nguyên chỉnh sửa của Hào.</summary>
        private static List<ElementDefinition> EnsureElements()
        {
            EnsureFolder(ElementDataDir);
            EnsureFolder(ElementArtDir);
            var list = new List<ElementDefinition>();
            foreach (ElementType t in Enum.GetValues(typeof(ElementType)))
            {
                string path = $"{ElementDataDir}/Element_{t}.asset";
                var def = AssetDatabase.LoadAssetAtPath<ElementDefinition>(path);
                if (def == null)
                {
                    Sprite fx = EnsurePlaceholder($"FX_Strike_{t}", PlaceholderElementArt.Strike(t), false, ElementArtDir);
                    Sprite icon = EnsurePlaceholder($"Icon_Element_{t}", PlaceholderElementArt.Icon(t), false, ElementArtDir);
                    def = ScriptableObject.CreateInstance<ElementDefinition>();
                    def.Setup(t, PlaceholderElementArt.DisplayName(t), PlaceholderElementArt.EnergyColor(t), fx, icon);
                    AssetDatabase.CreateAsset(def, path);
                }
                if (def.DataVersion < ElementPresets.DataVersion)
                {
                    // Asset cũ theo bảng số trước: cập nhật theo bảng Hào chốt mới nhất.
                    def.SetupCombat(ElementPresets.Combat(t), ElementPresets.Bonus(t), ElementPresets.DataVersion);
                    def.SetupSkill1(ElementPresets.Skill1(t));
                    def.SetupSkill2(ElementPresets.Skill2(t), EnsurePlaceholder($"FX_Skill2_{t}", PlaceholderSkillArt.Projectile(t), false, ElementArtDir));
                    def.SetupSkill3(ElementPresets.Skill3(t), ElementIcon(3, t), t switch
                    {
                        ElementType.Kim => EnsurePlaceholder("FX_Skill3_Kim", PlaceholderSkillIcons.SwordGhost(), false, ElementArtDir),
                        ElementType.Moc => EnsurePlaceholder("FX_Skill3_Moc", PlaceholderSkillIcons.VineRope(), false, ElementArtDir),
                        ElementType.Hoa => EnsurePlaceholder("FX_Skill3_Hoa", PlaceholderSkillIcons.FlameStrip(), true, ElementArtDir),
                        _ => null,
                    });
                    def.SetupSkill4(ElementPresets.Skill4(t), ElementIcon(4, t), t == ElementType.Kim
                        ? EnsurePlaceholder("FX_Skill4_Kim", PlaceholderSkillIcons.NeedleStorm(), true, ElementArtDir)
                        : EnsurePlaceholder("FX_ZoneCircle", PlaceholderSkillIcons.ZoneCircle(), false, ElementArtDir));
                    def.SetupSkill5(ElementPresets.Skill5(t), ElementIcon(5, t), EnsurePlaceholder("FX_ZoneCircle", PlaceholderSkillIcons.ZoneCircle(), false, ElementArtDir));
                    EditorUtility.SetDirty(def);
                }
                if (def.DashFrames == null || def.DashFrames.Length == 0)
                {
                    var frames = new Sprite[3];
                    for (int i = 0; i < frames.Length; i++)
                        frames[i] = EnsurePlaceholder($"FX_Dash_{t}_{i}", PlaceholderElementArt.Dash(t, i), false, ElementArtDir);
                    def.SetupDashFrames(frames);
                }
                def.SetupFrames(LoadFrames($"Hit_{t}"), LoadFrames($"Shot_{t}"), LoadFrames($"Area_{t}", t != ElementType.Kim),
                    LoadFrames($"AreaLoop_{t}", t == ElementType.Hoa), LoadFrames($"Support_{t}", true), LoadFrames($"Drop_{t}").FirstOrDefault());
                EditorUtility.SetDirty(def);
                list.Add(def);
            }
            AssetDatabase.SaveAssets();
            return list;
        }

        /// <summary>Dải khung hình hiệu ứng: Art/Placeholder/Fx/FX_{tên}_{số}.png. Thay hình = ghi đè PNG cùng tên.</summary>
        private static Sprite[] LoadFrames(string name, bool fromGround = false)
        {
            const string dir = "Assets/_Project/Art/Placeholder/Fx";
            EnsureFolder(dir);
            var frames = new List<Sprite>();
            for (int i = 0; File.Exists($"{dir}/FX_{name}_{i}.png"); i++)
                frames.Add(ImportPixelSprite($"{dir}/FX_{name}_{i}.png", new Vector2(0.5f, fromGround ? 0f : 0.5f)));
            return frames.ToArray();
        }

        /// <summary>4 hệ Dị Biến. Asset đã có thì giữ nguyên.</summary>
        private static List<VariantDefinition> EnsureVariants()
        {
            EnsureFolder(VariantDataDir);
            var list = new List<VariantDefinition>();
            foreach (VariantType t in Enum.GetValues(typeof(VariantType)))
            {
                string path = $"{VariantDataDir}/Variant_{t}.asset";
                var def = AssetDatabase.LoadAssetAtPath<VariantDefinition>(path);
                if (def == null)
                {
                    Color32 color = PlaceholderSkillIcons.C(t switch
                    {
                        VariantType.Loi => "#9C7BFF", VariantType.Phong => "#7FE0C0", VariantType.AmAnh => "#8A4BB0", _ => "#5AC8E8",
                    });
                    def = ScriptableObject.CreateInstance<VariantDefinition>();
                    def.Setup(t, VariantPresets.DisplayName(t), color, VariantPresets.KiCostPercent(t), VariantPresets.Attack(t), VariantPresets.Control(t));
                    PixelCanvas fx = t switch
                    {
                        VariantType.Loi => PlaceholderSkillIcons.BoltLine(),
                        VariantType.Phong => PlaceholderSkillIcons.TornadoCone(),
                        VariantType.AmAnh => PlaceholderSkillIcons.DarkRay(),
                        _ => PlaceholderSkillIcons.SpiritBeast(color),
                    };
                    def.SetupArt(
                        EnsurePlaceholder($"Icon_Skill6_{t}", PlaceholderSkillIcons.VariantIcon(6, (int)t, color), false, ElementArtDir),
                        EnsurePlaceholder($"Icon_Skill7_{t}", PlaceholderSkillIcons.VariantIcon(7, (int)t, color), false, ElementArtDir),
                        EnsurePlaceholder($"FX_Skill6_{t}", fx, false, ElementArtDir),
                        t == VariantType.AmAnh
                            ? EnsurePlaceholder("FX_Skill7_AmAnh", PlaceholderSkillIcons.ChainLine(), false, ElementArtDir)
                            : EnsurePlaceholder("FX_ZoneCircle", PlaceholderSkillIcons.ZoneCircle(), false, ElementArtDir));
                    AssetDatabase.CreateAsset(def, path);
                }
                def.SetupFrames(LoadFrames($"Hit_{t}"), LoadFrames($"Loop_{t}", t == VariantType.Phong), LoadFrames($"Strike_{t}", t == VariantType.AmAnh), LoadFrames($"Control_{t}", true));
                EditorUtility.SetDirty(def);
                list.Add(def);
            }
            AssetDatabase.SaveAssets();
            return list;
        }

        /// <summary>Nạp PNG vẽ sẵn thành sprite pixel art (Point, không nén, 32 PPU) với điểm neo cho trước.</summary>
        private static Sprite ImportPixelSprite(string path, Vector2 pivot)
        {
            if (AssetImporter.GetAtPath(path) == null) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (settings.spriteAlignment != (int)SpriteAlignment.Custom || settings.filterMode != FilterMode.Point
                || (settings.spritePivot - pivot).sqrMagnitude > 1e-6f)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.ReadTextureSettings(settings);
                settings.spritePixelsPerUnit = PlaceholderArt.PixelsPerUnit;
                settings.filterMode = FilterMode.Point;
                settings.mipmapEnabled = false;
                settings.alphaIsTransparency = true;
                settings.wrapMode = TextureWrapMode.Clamp;
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>
        /// Animation M1: đọc M1_{động tác}_{số}.png trong Art/Placeholder/M1 (khung 96x96, chân ở hàng thứ 8 từ dưới lên).
        /// Thay hình = ghi đè PNG cùng tên. Tốc độ đã chỉnh trong asset thì giữ nguyên.
        /// </summary>
        private static PlayerAnimationSet EnsurePlayerAnimation()
        {
            const string dir = "Assets/_Project/Art/Placeholder/M1";
            const float frame = 96f, feet = 8f;
            EnsureFolder(dir);
            var set = LoadOrCreate<PlayerAnimationSet>("Assets/_Project/Data/M1Animation.asset");
            var fps = new[] { 7f, 14f, 10f, 8f, 26f, 26f, 22f, 16f, 9f };
            var clips = new List<PlayerAnimationSet.Clip>();
            foreach (PlayerAnim anim in (PlayerAnim[])Enum.GetValues(typeof(PlayerAnim)))
            {
                var frames = new List<Sprite>();
                for (int i = 0; File.Exists($"{dir}/M1_{anim}_{i}.png"); i++)
                {
                    string path = $"{dir}/M1_{anim}_{i}.png";
                    // Điểm neo: chân nằm đúng đáy collider (-0,75 unit = 24px dưới tâm nhân vật).
                    frames.Add(ImportPixelSprite(path, new Vector2(0.5f, (feet + 24f) / frame)));
                }
                PlayerAnimationSet.Clip old = set.Get(anim);
                clips.Add(new PlayerAnimationSet.Clip { Anim = anim, Fps = old != null ? old.Fps : fps[(int)anim], Frames = frames.ToArray() });
            }
            set.Setup(clips.ToArray());
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssets();
            return set;
        }

        /// <summary>Cấu hình cảm giác đòn đánh và âm thanh tạm. Clip đã gán, file WAV đã có thì giữ nguyên.</summary>
        private static SkillFeedbackConfig EnsureFeedback()
        {
            const string path = "Assets/_Project/Data/SkillFeedback.asset", sfxDir = "Assets/_Project/Audio/Placeholder";
            EnsureFolder(sfxDir);
            var config = LoadOrCreate<SkillFeedbackConfig>(path);
            var sounds = (Sfx[])Enum.GetValues(typeof(Sfx));
            var clips = new AudioClip[sounds.Length];
            foreach (Sfx s in sounds)
            {
                AudioClip old = config.Clip(s);
                string wav = $"{sfxDir}/SFX_{s}.wav";
                if (old == null && !File.Exists(wav))
                {
                    File.WriteAllBytes(wav, PlaceholderSfx.Wav(s));
                    AssetDatabase.ImportAsset(wav, ImportAssetOptions.ForceSynchronousImport);
                }
                clips[(int)s] = old != null ? old : AssetDatabase.LoadAssetAtPath<AudioClip>(wav);
            }
            config.SetupClips(clips);
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
            return config;
        }

        /// <summary>3 Lĩnh Vực. Asset đã có thì giữ nguyên.</summary>
        private static List<DomainDefinition> EnsureDomains()
        {
            EnsureFolder(DomainDataDir);
            var list = new List<DomainDefinition>();
            foreach (DomainType t in Enum.GetValues(typeof(DomainType)))
            {
                string path = $"{DomainDataDir}/Domain_{t}.asset";
                var def = AssetDatabase.LoadAssetAtPath<DomainDefinition>(path);
                if (def == null)
                {
                    Color32 color = PlaceholderSkillIcons.C(t switch { DomainType.KhongGian => "#6A7BFF", DomainType.TamLinh => "#E07BD0", _ => "#FFE27A" });
                    def = ScriptableObject.CreateInstance<DomainDefinition>();
                    def.Setup(t, DomainPresets.DisplayName(t), color, DomainPresets.Trait(t),
                        EnsurePlaceholder($"Icon_Skill8_{t}", PlaceholderSkillIcons.DomainIcon((int)t, color), false, ElementArtDir),
                        EnsurePlaceholder("FX_ZoneCircle", PlaceholderSkillIcons.ZoneCircle(), false, ElementArtDir));
                    AssetDatabase.CreateAsset(def, path);
                }
                def.SetupStage(LoadFrames($"Domain_{t}", true), LoadFrames($"DomainEdge_{t}", true), EnsurePlaceholder("UI_White", PlaceholderArt.UiWhite(), false, UiArtDir));
                EditorUtility.SetDirty(def);
                list.Add(def);
            }
            AssetDatabase.SaveAssets();
            return list;
        }

        private static Sprite ElementIcon(int slot, ElementType t) =>
            EnsurePlaceholder($"Icon_Skill{slot}_{t}", PlaceholderSkillIcons.ElementIcon(slot, t), false, ElementArtDir);

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        private static void AddToBuildSettings(string path)
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != path).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        /// <summary>Chụp ảnh scene (để kiểm tra). Tham số dòng lệnh: -shotPath &lt;file.png&gt;</summary>
        public static void CaptureScreenshot()
        {
            string[] args = Environment.GetCommandLineArgs();
            int idx = Array.IndexOf(args, "-shotPath");
            string outPath = idx >= 0 && idx + 1 < args.Length ? args[idx + 1] : "Map_BiaRung.png";

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Camera cam = Camera.main;
            // HUD dạng Overlay không vào Camera.Render: chuyển tạm sang Screen Space - Camera (không lưu scene).
            var hudCanvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
            if (hudCanvas != null)
            {
                hudCanvas.renderMode = RenderMode.ScreenSpaceCamera;
                hudCanvas.worldCamera = cam;
                hudCanvas.planeDistance = 1f;
            }
            RenderShot(cam, outPath);

            // Ảnh quái: dời camera tạm tới chỗ quái, cho một con mất máu và đặt một đống Vàng (không lưu scene)
            Vector3 camPos = cam.transform.position;
            var enemies = UnityEngine.Object.FindObjectsByType<EnemyController>();
            if (enemies.Length > 0)
            {
                foreach (EnemyController e in enemies) if (e.Nameplate != null) e.Nameplate.SetFill(0.6f);
                Vector3 shift = new Vector3(37f - camPos.x, 0f, 0f);
                GameObject parallax = GameObject.Find("Map_BiaRung/Parallax"); // ngoài Play nền không tự chạy theo camera
                cam.transform.position += shift;
                if (parallax != null) parallax.transform.position += shift;
                GoldPickup pile = GoldPickup.Spawn(new Vector3(36f, 0.2f, 0f), 20, null, enemies[0].Definition.GoldSprite);
                // Cho con đang chọn có số liệu và mất máu như khi chơi
                var shown = enemies.OrderBy(e => Mathf.Abs(e.transform.position.x - 33f)).First().GetComponent<FocusTarget>();
                EnemyController shownEnemy = shown.GetComponent<EnemyController>();
                CharacterStats shownStats = shown.Damageable.Stats;
                shownStats.ResetBase(EnemyRules.RollStats(shownEnemy.Definition, false, new System.Random(5)));
                shownStats.TakeDamage(shownStats.MaxHp * 2 / 5);
                var view = UnityEngine.Object.FindAnyObjectByType<TargetFrameView>();
                SpriteRenderer mark = UnityEngine.Object.FindAnyObjectByType<PlayerFocus>().Marker;
                view.Show(shown);
                mark.enabled = true;
                mark.transform.position = shown.MarkerPosition;
                Vector3 at = shown.transform.position;
                GameObject n1 = DamageNumbers.Spawn(at + new Vector3(-1.2f, 0.6f, 0f), 34, false, false).gameObject;
                GameObject n2 = DamageNumbers.Spawn(at + new Vector3(1.5f, 0.6f, 0f), 80, true, false).gameObject;
                RenderShot(cam, Path.ChangeExtension(outPath, null) + "_quai.png");
                view.Show(null);
                mark.enabled = false;
                UnityEngine.Object.DestroyImmediate(n1);
                UnityEngine.Object.DestroyImmediate(n2);
                UnityEngine.Object.DestroyImmediate(pile.gameObject);
                cam.transform.position = camPos;
                if (parallax != null) parallax.transform.position -= shift;
            }

            // Ảnh đạn ô 2 của 5 hệ (không lưu scene)
            var shotElement = UnityEngine.Object.FindAnyObjectByType<PlayerElement>();
            if (shotElement != null)
            {
                var shots = new List<GameObject>();
                for (int i = 0; i < shotElement.Elements.Count; i++)
                {
                    var go = new GameObject("Skill2_Preview");
                    go.transform.position = shotElement.transform.position + new Vector3(-4f + i * 2.2f, 2.6f, 0f);
                    go.transform.localScale = Vector3.one * 1.5f;
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = shotElement.Elements[i].Skill2Sprite;
                    sr.sortingOrder = 30;
                    shots.Add(go);
                }
                RenderShot(cam, Path.ChangeExtension(outPath, null) + "_o2.png");
                foreach (GameObject go in shots) UnityEngine.Object.DestroyImmediate(go);
                shots.Clear();
                // Vùng ô 4 của 5 hệ, đúng cỡ thật
                for (int i = 0; i < shotElement.Elements.Count; i++)
                {
                    ElementDefinition e = shotElement.Elements[i];
                    Vector2 at = (Vector2)cam.transform.position + new Vector2(-8f + i * 4f, i % 2 == 0 ? -1.5f : 2f);
                    Color tint = e.EnergyColor;
                    tint.a = 0.55f;
                    SkillZone zone = e.Skill4.RadiusPixels > 0f
                        ? SkillZone.Circle(shotElement, "Preview", at, e.Skill4.RadiusPixels / 32f, 1f, 1f, null).WithVisual(e.Skill4Fx, tint)
                        : SkillZone.Box(shotElement, "Preview", at, e.Skill4.StripPixels / 32f, 1f, 1f, null).WithVisual(e.Skill4Fx, Color.white);
                    shots.Add(zone.gameObject);
                }
                RenderShot(cam, Path.ChangeExtension(outPath, null) + "_o4.png");
                foreach (GameObject go in shots) UnityEngine.Object.DestroyImmediate(go);
                shots.Clear();
                // Hình và icon ô 6–7 của 4 Dị Biến
                IReadOnlyList<VariantDefinition> variants = shotElement.GetComponent<PlayerVariant>().Choices;
                for (int i = 0; i < variants.Count; i++)
                {
                    Sprite[] row = { variants[i].AttackFx, variants[i].ControlFx, variants[i].AttackIcon, variants[i].ControlIcon };
                    for (int j = 0; j < row.Length; j++)
                    {
                        SpriteRenderer sr = CreateSprite("Preview", row[j], null, 30);
                        sr.transform.position = cam.transform.position + new Vector3(-6f + i * 4f, 3.5f - j * 2f, 10f);
                        if (row[j].name == "FX_ZoneCircle") sr.color = variants[i].Color;
                        if (row[j].rect.height > 64f) sr.transform.localScale = Vector3.one * 0.6f;
                        shots.Add(sr.gameObject);
                    }
                }
                RenderShot(cam, Path.ChangeExtension(outPath, null) + "_o67.png");
                foreach (GameObject go in shots) UnityEngine.Object.DestroyImmediate(go);
                shots.Clear();
                // 3 Lĩnh Vực, đúng cỡ thật
                IReadOnlyList<DomainDefinition> domains = shotElement.GetComponent<PlayerDomain>().Choices;
                for (int i = 0; i < domains.Count; i++)
                {
                    Color tint = domains[i].Color;
                    tint.a = 0.65f;
                    Vector2 at = (Vector2)cam.transform.position + new Vector2(-6f + i * 6f, 0f);
                    shots.Add(SkillZone.Circle(shotElement, "Preview", at, domains[i].Trait.RadiusPixels / 32f, 1f, 1f, null).WithVisual(domains[i].Fx, tint).gameObject);
                    SpriteRenderer sr = CreateSprite("Preview", domains[i].Icon, null, 30);
                    sr.transform.position = at;
                    shots.Add(sr.gameObject);
                }
                RenderShot(cam, Path.ChangeExtension(outPath, null) + "_o8.png");
                foreach (GameObject go in shots) UnityEngine.Object.DestroyImmediate(go);
            }

            // Ảnh so sánh hiệu ứng 5 hệ (đặt tạm cạnh nhân vật, không lưu scene)
            var playerElement = UnityEngine.Object.FindAnyObjectByType<PlayerElement>();
            if (playerElement != null)
            {
                var temp = new System.Collections.Generic.List<GameObject>();
                Vector3 basePos = playerElement.transform.position;
                for (int i = 0; i < playerElement.Elements.Count; i++)
                {
                    ElementDefinition e = playerElement.Elements[i];
                    var go = new GameObject("FX_Preview_" + e.Type);
                    go.transform.position = basePos + new Vector3(-4f + i * 2.2f, 2.6f, 0f);
                    go.transform.localScale = Vector3.one * 1.5f;
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = e.StrikeSprite;
                    sr.sortingOrder = 30;
                    temp.Add(go);
                }
                RenderShot(cam, Path.ChangeExtension(outPath, null) + "_elements.png");
                foreach (GameObject go in temp) UnityEngine.Object.DestroyImmediate(go);
            }

            if (hudCanvas != null)
            {
                Transform menu = hudCanvas.transform.Find("MenuPanel");
                if (menu != null)
                {
                    menu.gameObject.SetActive(true);
                    RenderShot(cam, Path.ChangeExtension(outPath, null) + "_menu.png");
                    var hud = hudCanvas.GetComponent<MaPhap.UI.HudController>();
                    hud.ShowTab(2);
                    RenderShot(cam, Path.ChangeExtension(outPath, null) + "_kynang.png");
                }
                Transform death = hudCanvas.transform.Find("DeathPanel");
                GameObject m1 = GameObject.Find("M1");
                if (death != null && m1 != null)
                {
                    if (menu != null) menu.gameObject.SetActive(false);
                    death.gameObject.SetActive(true);
                    var body = m1.transform.Find("Visual").GetComponent<SpriteRenderer>();
                    var tomb = m1.transform.Find("Tombstone").GetComponent<SpriteRenderer>();
                    Vector3 m1Pos = m1.transform.position;
                    m1.transform.position = new Vector3(m1Pos.x, 0.75f, 0f);
                    body.enabled = false;
                    tomb.enabled = true;
                    RenderShot(cam, Path.ChangeExtension(outPath, null) + "_chet.png");
                    m1.transform.position = m1Pos;
                    body.enabled = true;
                    tomb.enabled = false;
                    death.gameObject.SetActive(false);
                    if (menu != null) menu.gameObject.SetActive(true);
                }
                Transform popup = hudCanvas.transform.Find("UpgradePopup");
                if (popup != null)
                {
                    popup.gameObject.SetActive(true);
                    RenderShot(cam, Path.ChangeExtension(outPath, null) + "_popup.png");
                }
            }
        }

        private static void RenderShot(Camera cam, string outPath)
        {
            Canvas.ForceUpdateCanvases();
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.aspect = 16f / 9f;
            cam.Render();
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            tex.Apply();
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            Debug.Log($"[MaPhap] Đã chụp {outPath}");
        }
    }
}
