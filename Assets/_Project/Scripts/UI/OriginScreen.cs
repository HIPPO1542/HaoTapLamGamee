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
            var bg = Box(canvas, "Backdrop", 0, 0, 0, 0, new Color32(49, 77, 85, 255)).rectTransform;
            bg.anchorMin = Vector2.zero;
            bg.anchorMax = Vector2.one;
            _panorama = Box(canvas, "Hills", 0, 0, 2736, 912, Color.white);
            Box(canvas, "Shade", 0, -64, 2600, 1440, new Color(0.05f,0.1f,0.16f,0.49f));
            Label(canvas, "M A   P H Á P    •    H U Y Ễ N   G I Ớ I", 0, 288, 860, 42, 21, Amber);
            Label(canvas, "Chọn quê hương", 0, 234, 840, 72, 46, Paper);
            Box(canvas, "Border", 0, -24, 970, 424, Amber);
            var card = Box(canvas, "Panel", 0, -24, 964, 418, Night).transform;
            var left = Box(card, "PortraitField", -304, 0, 340, 402, new Color32(48,62,71,255)).transform;
            _stripe = Box(left, "Banner", 0, 44, 154, 314, Amber);
            _seal = Box(left, "Seal", 0, 124, 108, 108, Color.white);
            _seal.preserveAspect = true;
            Box(left, "Portrait", 0, -6, 206, 238, Color.white, _settings.Portrait).preserveAspect = true;
            _title = Label(left, "", 0, -148, 325, 48, 27, Paper);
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
            _name.placeholder = Label(field.transform, "Nhập tên nhân vật", 0, 0, 512, 50, 20, Color.gray, TextAnchor.MiddleLeft);
            _name.characterLimit = 32;
            _name.lineType = InputField.LineType.SingleLine;
            _note = Label(card, "", 170, -74, 540, 44, 16, Paper, TextAnchor.MiddleLeft);
            _submit = Action(card, "Begin", "", 170, -143, 540, 60, Amber, Enter);
            _submitLabel = _submit.GetComponentInChildren<Text>();
            _error = Label(canvas, "", 0, -268, 980, 44, 20, Amber);
#if UNITY_EDITOR
            Label(canvas, "Lưu trên máy này   •   Mỗi hệ có một nhân vật riêng", -185, -314, 540, 38, 16, Paper);
            Action(canvas, "TrialAccount", "Hào Test  •  Không lưu", 290, -312, 310, 48, Mint,
                () => StartSession(TrialPanel.CreateProfile(_chosen), false));
#else
            Label(canvas, "Lưu trên máy này   •   Mỗi hệ có một nhân vật riêng", 0, -314, 950, 38, 16, Paper);
#endif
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
