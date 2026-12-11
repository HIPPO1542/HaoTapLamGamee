using System.Collections.Generic;
using MaPhap.Skills;
using MaPhap.Stats;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MaPhap.UI
{
    /// <summary>
    /// HUD bố cục kiểu MMORPG chibi: khung nhân vật góc trên trái (chân dung, HP, KI, Tinh Lực),
    /// tên map + nút Menu góc trên phải, 8 ô kỹ năng ở dưới, bảng Menu (Nhân vật / Hành trang / Kỹ năng).
    /// Giao diện dựng bằng uGUI (tool Editor tạo), script này chỉ cập nhật số liệu.
    /// </summary>
    public class HudController : MonoBehaviour
    {
        [Header("Nguồn dữ liệu")]
        [SerializeField] private CharacterStatsComponent _player;
        [SerializeField] private MeleeStrikeSkill _skill1;
        [Tooltip("Số ô kỹ năng đã mở (phím 1 có từ đầu)")]
        [SerializeField, Range(0, 8)] private int _unlockedSlots = 1;

        [Header("Khung nhân vật")]
        [SerializeField] private Image _hpFill;
        [SerializeField] private Text _hpText;
        [SerializeField] private Image _kiFill;
        [SerializeField] private Text _kiText;
        [SerializeField] private Text _tinhLucText;

        [Header("Thanh kỹ năng")]
        [SerializeField] private List<SkillSlotView> _slots = new List<SkillSlotView>();

        [Header("Menu")]
        [SerializeField] private GameObject _menuPanel;
        [SerializeField] private Button _menuButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private List<Button> _tabButtons = new List<Button>();
        [SerializeField] private List<GameObject> _tabPages = new List<GameObject>();
        [SerializeField] private Text _menuTinhText;
        [SerializeField] private List<StatRowView> _statRows = new List<StatRowView>();

        private InputAction _menuAction;
        private CharacterStats _stats;
        private int _currentTab;

        public bool MenuOpen => _menuPanel != null && _menuPanel.activeSelf;
        public int CurrentTab => _currentTab;
        public string HpText => _hpText != null ? _hpText.text : "";
        public string KiText => _kiText != null ? _kiText.text : "";
        public float HpFill => _hpFill != null ? _hpFill.fillAmount : 0f;
        public float KiFill => _kiFill != null ? _kiFill.fillAmount : 0f;
        public IReadOnlyList<SkillSlotView> Slots => _slots;
        public IReadOnlyList<StatRowView> StatRows => _statRows;

        /// <summary>Tool Editor gán tham chiếu khi dựng giao diện.</summary>
        public void Bind(CharacterStatsComponent player, MeleeStrikeSkill skill1,
            Image hpFill, Text hpText, Image kiFill, Text kiText, Text tinhLucText,
            List<SkillSlotView> slots, GameObject menuPanel, Button menuButton, Button closeButton,
            List<Button> tabButtons, List<GameObject> tabPages, Text menuTinhText, List<StatRowView> statRows)
        {
            _player = player; _skill1 = skill1;
            _hpFill = hpFill; _hpText = hpText; _kiFill = kiFill; _kiText = kiText; _tinhLucText = tinhLucText;
            _slots = slots; _menuPanel = menuPanel; _menuButton = menuButton; _closeButton = closeButton;
            _tabButtons = tabButtons; _tabPages = tabPages; _menuTinhText = menuTinhText; _statRows = statRows;
        }

        private void Awake()
        {
            _menuAction = new InputAction("Menu", InputActionType.Button);
            _menuAction.AddBinding("<Keyboard>/k"); // phím K theo tổng quan v3
            _menuAction.AddBinding("<Keyboard>/escape");
            _menuAction.AddBinding("<Gamepad>/start");
        }

        private void OnEnable() => _menuAction.Enable();
        private void OnDisable() => _menuAction.Disable();
        private void OnDestroy() => _menuAction.Dispose();

        private void Start()
        {
            if (_player != null)
            {
                _stats = _player.Stats;
                _stats.HpChanged += (_, __) => RefreshBars();
                _stats.KiChanged += (_, __) => RefreshBars();
                _stats.TinhChanged += (_, __) => { RefreshBars(); RefreshMenu(); };
                _stats.StatUpgraded += _ => RefreshMenu();
            }

            if (_menuButton != null) _menuButton.onClick.AddListener(ToggleMenu);
            if (_closeButton != null) _closeButton.onClick.AddListener(() => SetMenuOpen(false));
            for (int i = 0; i < _tabButtons.Count; i++)
            {
                int tab = i;
                _tabButtons[i].onClick.AddListener(() => ShowTab(tab));
            }
            foreach (StatRowView row in _statRows)
            {
                StatType stat = row.Stat;
                row.Add1.onClick.AddListener(() => Upgrade(stat, 1));
                row.Add10.onClick.AddListener(() => Upgrade(stat, 10));
                row.Add100.onClick.AddListener(() => Upgrade(stat, 100));
            }

            for (int i = 0; i < _slots.Count; i++) _slots[i].SetLocked(i >= _unlockedSlots);
            SetMenuOpen(false);
            ShowTab(0);
            RefreshBars();
        }

        private void Update()
        {
            if (_menuAction.WasPressedThisFrame()) ToggleMenu();

            if (_skill1 != null && _skill1.Definition != null && _slots.Count > 0)
            {
                float cd = _skill1.Definition.Cooldown;
                _slots[0].SetCooldown(cd > 0f ? _skill1.CooldownRemaining / cd : 0f);
            }
        }

        public void ToggleMenu() => SetMenuOpen(!MenuOpen);

        public void SetMenuOpen(bool open)
        {
            if (_menuPanel == null) return;
            _menuPanel.SetActive(open);
            if (open) RefreshMenu();
        }

        public void ShowTab(int tab)
        {
            _currentTab = Mathf.Clamp(tab, 0, Mathf.Max(0, _tabPages.Count - 1));
            for (int i = 0; i < _tabPages.Count; i++) _tabPages[i].SetActive(i == _currentTab);
            for (int i = 0; i < _tabButtons.Count; i++) _tabButtons[i].interactable = i != _currentTab;
            RefreshMenu();
        }

        public bool Upgrade(StatType stat, int count)
        {
            if (_stats == null) return false;
            bool ok = _stats.TryUpgrade(stat, count);
            RefreshMenu();
            return ok;
        }

        private void RefreshBars()
        {
            if (_stats == null) return;
            if (_hpFill != null) _hpFill.fillAmount = _stats.MaxHp > 0 ? (float)_stats.Hp / _stats.MaxHp : 0f;
            if (_kiFill != null) _kiFill.fillAmount = _stats.MaxKi > 0 ? (float)_stats.Ki / _stats.MaxKi : 0f;
            if (_hpText != null) _hpText.text = $"{NumberFormat.Full(_stats.Hp)}/{NumberFormat.Full(_stats.MaxHp)}";
            if (_kiText != null) _kiText.text = $"{NumberFormat.Full(_stats.Ki)}/{NumberFormat.Full(_stats.MaxKi)}";
            if (_tinhLucText != null) _tinhLucText.text = $"Tinh Lực: {NumberFormat.Full(_stats.TinhLuc)}";
        }

        private void RefreshMenu()
        {
            if (_stats == null || !MenuOpen) return;
            if (_menuTinhText != null)
                _menuTinhText.text = $"Tinh Lực: {NumberFormat.Full(_stats.TinhLuc)}     Tinh Năng: {NumberFormat.Full(_stats.TinhNang)}";
            foreach (StatRowView row in _statRows) row.Refresh(_stats);
        }
    }
}
