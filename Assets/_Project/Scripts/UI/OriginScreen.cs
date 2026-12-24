using System;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    public sealed class OriginScreen : MonoBehaviour
    {
        [SerializeField] private OriginSettings _settings;
        private readonly Button[] _buttons = new Button[5];
        private Text _title, _role, _note, _submitLabel, _error;
        private InputField _name;
        private Image _seal, _stripe, _panorama;
        private Button _submit;
        private ElementType _chosen;
        private OriginProfile _profile;
        private bool _loading;
        private bool _persistent;
        private string _draft = "";
        public OriginSettings Settings => _settings;

        private void Start()
        {
            new GameObject("OriginCamera").AddComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
            if (EventSystem.current == null)
                new GameObject("OriginInput", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var canvas = CanvasRoot("Chọn nhân vật", 20);
            var art = Resources.Load<LacVietArt>("LacVietArt");
            var scene = canvas.gameObject.AddComponent<LacVietTitle>();
            var card = scene.Build(art, () =>
            {
                if (_profile != null && _submit.interactable) Enter();
                else scene.Account();
            });
            var left = Box(card, "PortraitField", -304, 0, 312, 396, Color.white).transform;
            left.gameObject.AddComponent<RectMask2D>();
            _panorama = Box(left, "VillageView", 0, 30, 1014, 338, Color.white);
            _stripe = Box(left, "Banner", 0, 44, 128, 298, Amber);
            _seal = Box(left, "Seal", 0, 124, 108, 108, Color.white);
            _seal.preserveAspect = true;
            Box(left, "Portrait", 0, -6, 206, 238, Color.white, _settings.Portrait).preserveAspect = true;
            Box(left, "Village",0,-163,312,70,new Color32(42,24,18,255));
            _title = Label(left, "", 0, -163, 305, 48, 27, Paper);
            Label(card, "HỆ KHỞI ĐẦU", 170, 165, 540, 30, 17, Amber, TextAnchor.MiddleLeft);
            for (int i = 0; i < 5; i++)
            {
                ElementType type = (ElementType)i;
                ElementDefinition element = _settings.Element(type);
                Button button = Action(card, "Pick" + type, element.DisplayName, -49 + i * 110, 104, 102, 68, Paper, () => Select(type));
                _buttons[i] = button;
                Box(button.transform, "Band", 0, 30, 102, 6, element.EnergyColor);
            }
            _role = Label(card, "", 170, 42, 540, 40, 20, Mint, TextAnchor.MiddleLeft);
            var field = Box(card, "CharacterName", 170, -15, 540, 54, Paper);
            field.raycastTarget = true;
            _name = field.gameObject.AddComponent<InputField>();
            _name.textComponent = Label(field.transform, "", 0, 0, 512, 50, 22, Ink, TextAnchor.MiddleLeft);
            _name.placeholder = Label(field.transform, "Nhập tên nhân vật", 0, 0, 512, 50, 20, GameUiTheme.MutedInk, TextAnchor.MiddleLeft);
            _name.characterLimit = 32;
            _name.lineType = InputField.LineType.SingleLine;
            _note = Label(card, "", 170, -74, 540, 44, 16, Paper, TextAnchor.MiddleLeft);
            _submit = art.Plaque(card, "Begin", "", 170, -143, 540, 60, Enter);
            _submitLabel = _submit.GetComponentInChildren<Text>();
            _error = Label(card, "", 0, -209, 940, 36, 18, GameUiTheme.Warning);
#if UNITY_EDITOR
            void Trial() => StartSession(TrialPanel.CreateProfile(_chosen), false);
            art.Plaque(canvas.Find("Title"), "TrialAccount", "Hào Test  •  Không lưu", -366, -298, 320, 48, Trial);
            art.Plaque(card, "TrialSlot", "Hào Test  •  Không lưu", 306, -255, 316, 52, Trial);
#endif
            Label(card, "Mỗi hệ lưu riêng trên máy", -304, -255, 310, 44, 17, Paper);
            Select((ElementType)Mathf.Clamp(PlayerPrefs.GetInt("MaPhap.LastOrigin", 0), 0, 4));
        }

        public void Select(ElementType type)
        {
            if (_loading) return;
            var lore = VillageLore.For(type);
            _chosen = type;
            _title.text = lore.Name;
            _panorama.sprite = _settings.Village(type).panorama;
            _role.text = lore.Role;
            _stripe.color = Color.Lerp(Night, _settings.Element(type).EnergyColor, 0.45f);
            _seal.sprite = _settings.Element(type).Icon;
            for (int i = 0; i < _buttons.Length; i++) _buttons[i].image.color = i == (int)type ? Amber : Paper;
            _error.text = "";
            _submit.interactable = true;
            try { _profile = OriginProfile.Load(type); }
            catch (Exception)
            {
                _submit.interactable = false;
                _error.text = "Không đọc được nhân vật đã lưu. Dữ liệu cũ vẫn được giữ.";
                return;
            }
            if (!_name.readOnly) _draft = _name.text;
            _name.readOnly = _profile != null;
            _name.text = _profile?.Name ?? _draft;
            _note.text = _profile == null ? "2–16 ký tự gồm chữ, số và khoảng trắng. Hệ đã chọn sẽ cố định."
                : $"Tinh Lực  {_profile.Tl:N0}     •     Đã mở {_profile.OpenSlots} chiêu";
            _submitLabel.text = _profile == null ? "Tạo nhân vật và vào làng" : "Tiếp tục hành trình";
        }

        public void Enter()
        {
            if (_loading || !_submit.interactable) return;
            if (_profile == null)
            {
                string displayName = OriginProfile.CleanName(_name.text);
                if (displayName == null) { _error.text = "Tên cần 2–16 ký tự hợp lệ. Không dùng hai dấu cách liền nhau."; return; }
                _profile = new OriginProfile { Name = displayName, Element = _chosen, GrowthFrom = DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
                _profile.Save();
            }
            PlayerPrefs.SetInt("MaPhap.LastOrigin", (int)_chosen);
            PlayerPrefs.Save();
            StartSession(_profile, true);
        }

        public void StartSession(OriginProfile profile, bool persistent)
        {
            if (_loading) return;
            _loading = true;
            _persistent = persistent && !profile.IsTrial;
            _profile = profile;
            MapMemory.BeginCharacter(profile.IsTrial);
            if (profile.OpenedChests != null)
                foreach (string key in profile.OpenedChests)
                    if (!string.IsNullOrEmpty(key)) MapMemory.MarkOpened(OriginRoute.RestoreChest(profile.Element,key));
            _profile.Map = OriginRoute.Resume(_profile);
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += Bind;
            SceneManager.LoadSceneAsync(OriginRoute.Template(_profile.Map));
        }

        private void OnDestroy() => SceneManager.sceneLoaded -= Bind;

        private void Bind(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= Bind;
            var motor = FindAnyObjectByType<PlayerMotor2D>();
            motor.gameObject.AddComponent<OriginJourney>().Begin(_profile, _settings, _persistent);
            Destroy(gameObject);
        }
    }
}
