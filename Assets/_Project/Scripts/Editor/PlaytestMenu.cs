using MaPhap.Combat;
using MaPhap.Skills;
using MaPhap.Stats;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MaPhap.Editor
{
    /// <summary>Lệnh hỗ trợ chơi thử, chỉ có trong Unity Editor khi đang Play. Không thuộc game.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class PlaytestMenu
    {
        private const string GainPath = "MaPhap/Chơi thử/Thêm 10 triệu Tinh Lực + Tinh Năng";
        private const string RestorePath = "MaPhap/Chơi thử/Hồi đầy HP và KI (phím F8)";

        private const string AllPath = "MaPhap/Chơi thử/Mở 8 ô và đổi hệ Q R T (F6)";
        private const string AllKey = "MaPhap.Playtest.AllSkills";
        private static SkillUnlocks _preview;
        private static bool AllSkills => EditorPrefs.GetBool(AllKey, true);

        [MenuItem(AllPath, priority = 2)]
        private static void ToggleAll()
        {
            EditorPrefs.SetBool(AllKey, !AllSkills);
            if (_preview != null) _preview.PreviewSkills(AllSkills, FullKi);
        }

        [MenuItem(AllPath, true)]
        private static bool CheckAll()
        {
            Menu.SetChecked(AllPath, AllSkills);
            return true;
        }

        private const string CooldownPath = "MaPhap/Chơi thử/Bỏ hồi chiêu cho nhân vật này (F9)";
        private const string CooldownKey = "MaPhap.Playtest.CooldownProfile";
        private static string _profileKey;

        // Chỉ nhân vật đầu tiên trong phiên Editor được bật sẵn. Không ghi vào save.
        private static bool SkipCooldown => SessionState.GetString(CooldownKey, "") == _profileKey;

        private static void ApplyCooldownMode()
        {
            bool skip = SkipCooldown;
            foreach (var skill in _preview.GetComponents<ActiveSkill>())
                skill.PreviewNoCooldown = skip;
        }

        [MenuItem(CooldownPath, priority = 3)]
        private static void ToggleCooldown()
        {
            if (!_active || !_preview) return;
            SessionState.SetString(CooldownKey, SkipCooldown ? "" : _profileKey);
            ApplyCooldownMode();
            CombatText.Show(_preview.transform.position + Vector3.up,
                SkipCooldown ? "Đã bỏ hồi chiêu" : "Hồi chiêu bình thường", CombatText.Notice);
        }

        [MenuItem(CooldownPath, true)]
        private static bool CheckCooldown()
        {
            bool available = Application.isPlaying && _active && _preview != null;
            Menu.SetChecked(CooldownPath, available && SkipCooldown);
            return available;
        }

        private const string FullKiPath = "MaPhap/Chơi thử/KI tối đa, luôn đầy";
        private const string FullKiKey = "MaPhap.Playtest.FullKi";

        /// <summary>Chỉ số tạm để thử chiêu. Mặc định bật; test tự động không bị ảnh hưởng.</summary>
        private static bool FullKi
        {
            get => EditorPrefs.GetBool(FullKiKey, true);
            set => EditorPrefs.SetBool(FullKiKey, value);
        }

        private const string LevelPath = "MaPhap/Chơi thử/Đổi cấp chiêu 1, 3, 5, 7 (phím F7)";

        /// <summary>Cấp chiêu đang thử, 0 = chưa đổi. Giữ nguyên khi sang map khác.</summary>
        private static int _trialLevel;
        private static MeleeStrikeSkill _leveled;

        private static bool _active = !Application.isBatchMode;
        private static MeleeStrikeSkill _player;
        private static CharacterStats _boosted;

        [InitializeOnLoadMethod]
        private static void ListenKey()
        {
            EditorApplication.update -= CheckKey;
            EditorApplication.update += CheckKey;
        }

        private static int _keyFrame;

        private static void CheckKey()
        {
            if (!Application.isPlaying || MaPhap.World.MapMemory.TrialSession || Time.frameCount == _keyFrame ||
                SessionState.GetBool("MaPhap.TestArena.Active", false)) return;
            _keyFrame = Time.frameCount;
            if (_active && _preview == null && Time.frameCount % 15 == 0)
            {
                var journey = Object.FindAnyObjectByType<World.OriginJourney>();
                if (journey != null && journey.Profile != null)
                {
                    _preview = journey.GetComponent<SkillUnlocks>();
                    _profileKey = $"{(int)journey.Profile.Element}:{journey.Profile.Name}";
                    if (SessionState.GetString(CooldownKey, "unset") == "unset")
                        SessionState.SetString(CooldownKey, _profileKey);
                    ApplyCooldownMode();
                    _preview.PreviewSkills(AllSkills, FullKi);
                }
            }
            if (_active && Keyboard.current != null && Keyboard.current.f6Key.wasPressedThisFrame) ToggleAll();
            if (_active && Keyboard.current != null && Keyboard.current.f9Key.wasPressedThisFrame) ToggleCooldown();
            if (Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame) Restore();
            if (Keyboard.current != null && Keyboard.current.f7Key.wasPressedThisFrame) NextLevel();
            if (_trialLevel > 1 && _leveled == null && Time.frameCount % 15 == 0) ApplyLevel(false);
            if (_active && _bar == null && Time.frameCount % 15 == 0) ShowLevelBar();
            if (_active && FullKi) KeepKiFull();
        }

        private static void KeepKiFull()
        {
            if (_player == null)
            {
                if (Time.frameCount % 15 != 0) return;
                _player = Object.FindAnyObjectByType<MeleeStrikeSkill>();
                if (_player == null) return;
            }
            CharacterStats me = _player.GetComponent<CharacterStatsComponent>().Stats;
            if (!ReferenceEquals(me, _boosted))
            {
                _boosted = me;
                // Never write the temporary 500k base into a saved campaign.
                if (!_player.TryGetComponent<World.OriginJourney>(out _)) RaiseKi(me);
            }
            me.RestoreKi(me.MaxKi);
        }

        /// <summary>Trần KI cao nhất (sau Đột phá lần 2): đủ cho mọi ô ở cấp 7.</summary>
        public const long TrialKi = 500_000;

        /// <summary>Đưa KI gốc lên mức thử chiêu, các chỉ số gốc khác giữ nguyên.</summary>
        public static void RaiseKi(CharacterStats me) => me.ResetBase(new StatSettings
        {
            BaseHp = me.BaseHp,
            BaseKi = System.Math.Max(me.BaseKi, TrialKi),
            BaseCongLuc = me.BaseCongLuc,
            BaseGiap = me.BaseGiap,
            BaseChiMang = me.BaseChiMang,
        });

        [MenuItem(FullKiPath, priority = 0)]
        private static void ToggleFullKi()
        {
            FullKi = !FullKi;
            if (_preview != null) _preview.PreviewSkills(AllSkills, FullKi);
        }

        [MenuItem(FullKiPath, true)]
        private static bool ShowFullKi()
        {
            Menu.SetChecked(FullKiPath, FullKi);
            return true;
        }

        [MenuItem(LevelPath, priority = 1)]
        private static void NextLevel()
        {
            _trialLevel = _trialLevel >= 7 ? 1 : Mathf.Max(1, _trialLevel) + 2;
            ApplyLevel(true);
        }

        // ---------- Thanh chọn cấp chiêu trên màn hình (chỉ khi Play trong Editor) ----------
        private static readonly int[] TrialLevels = { 1, 3, 5, 7 };
        private static readonly Image[] _levelButtons = new Image[4];
        private static GameObject _bar;

        /// <summary>Bốn nút 1, 3, 5, 7 ở giữa mép trên, bấm là đổi cấp cả 8 ô chiêu.</summary>
        public static void ShowLevelBar()
        {
            if (_bar != null || Object.FindAnyObjectByType<MeleeStrikeSkill>() == null) return;
            _bar = new GameObject("ThuCapChieu", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = _bar.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9; // dưới HUD, để bảng Menu che được
            var scaler = _bar.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            Image back = Box(_bar.transform, new Color32(18, 39, 52, 210), 0f, 360f, 40f);
            back.rectTransform.anchorMin = back.rectTransform.anchorMax = back.rectTransform.pivot = new Vector2(0.5f, 1f);
            back.rectTransform.anchoredPosition = new Vector2(0f, -118f);
            Caption(Box(back.transform, Color.clear, -108f, 140f, 36f).transform, "Thử chiêu cấp");
            for (int i = 0; i < TrialLevels.Length; i++)
            {
                int level = TrialLevels[i];
                _levelButtons[i] = Box(back.transform, Color.white, i * 49f, 44f, 31f);
                _levelButtons[i].gameObject.AddComponent<Button>().onClick.AddListener(() =>
                {
                    _trialLevel = level;
                    ApplyLevel(true);
                });
                Caption(_levelButtons[i].transform, level.ToString());
            }
            PaintLevelBar();
        }

        private static Image Box(Transform parent, Color color, float x, float width, float height)
        {
            var image = new GameObject("O", typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.color = color;
            image.rectTransform.sizeDelta = new Vector2(width, height);
            image.rectTransform.anchoredPosition = new Vector2(x, 0f);
            return image;
        }

        private static void Caption(Transform parent, string text)
        {
            var label = new GameObject("Chu", typeof(Text)).GetComponent<Text>();
            label.transform.SetParent(parent, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.sizeDelta = Vector2.zero;
            label.font = World.WorldLabel.Face;
            label.fontSize = 17;
            label.fontStyle = FontStyle.Bold;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
            label.text = text;
        }

        private static void PaintLevelBar()
        {
            if (_bar == null) return;
            for (int i = 0; i < TrialLevels.Length; i++)
                _levelButtons[i].color = TrialLevels[i] == Mathf.Max(1, _trialLevel) ? new Color(0.95f, 0.55f, 0.1f) : new Color(0.2f, 0.3f, 0.55f);
        }

        /// <summary>Đặt thẳng cấp cho cả 8 ô, bỏ qua trần đột phá (chỉ để thử trong Editor).</summary>
        public static void SetLevel(GameObject player, int level)
        {
            foreach (ActiveSkill skill in player.GetComponents<ActiveSkill>())
            {
                var so = new SerializedObject(skill);
                so.FindProperty("_level").intValue = level;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void ApplyLevel(bool announce)
        {
            _leveled = Object.FindAnyObjectByType<MeleeStrikeSkill>();
            if (_leveled == null) return;
            SetLevel(_leveled.gameObject, _trialLevel);
            PaintLevelBar();
            if (announce) CombatText.Show(_leveled.transform.position + Vector3.up, $"Chiêu cấp {_trialLevel}", CombatText.Notice);
        }

        private static CharacterStats Player()
        {
            var skill = Object.FindAnyObjectByType<MeleeStrikeSkill>();
            return skill != null ? skill.GetComponent<CharacterStatsComponent>().Stats : null;
        }

        [MenuItem(GainPath)]
        private static void Gain() => Player()?.GainTinh(10_000_000);

        [MenuItem(RestorePath)]
        private static void Restore() => Player()?.RestoreAll();

        [MenuItem(GainPath, true)]
        [MenuItem(RestorePath, true)]
        [MenuItem(LevelPath, true)]
        private static bool OnlyWhenPlaying() => Application.isPlaying;
    }
}