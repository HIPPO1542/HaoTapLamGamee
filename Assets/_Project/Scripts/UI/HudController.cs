using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Placeholder;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace MaPhap.UI
{
    /// <summary>
    /// HUD bố cục kiểu MMORPG chibi: khung nhân vật góc trên trái (chân dung, HP, KI, Tinh Lực),
    /// tên map + nút Menu góc trên phải, 8 ô kỹ năng ở dưới, bảng Menu bên trái màn hình
    /// gồm năm tab và bảng nhỏ cộng điểm.
    /// Giao diện dựng bằng uGUI (tool Editor tạo), script này chỉ cập nhật số liệu.
    /// </summary>
    public class HudController : MonoBehaviour
    {
        private static readonly Unity.Profiling.ProfilerMarker MeasureHUD = new Unity.Profiling.ProfilerMarker("MaPhap.HUD");
        [Header("Nguồn dữ liệu")]
        [SerializeField] private CharacterStatsComponent _player;
        [SerializeField] private MeleeStrikeSkill _skill1;
        [Tooltip("Ô 2 trở đi")]
        [SerializeField] private List<ActiveSkill> _skills = new List<ActiveSkill>();
        [SerializeField] private SkillUnlocks _unlocks;

        [Header("Khung nhân vật")]
        [SerializeField] private Image _hpFill;
        [SerializeField] private Text _hpText;
        [SerializeField] private Image _kiFill;
        [SerializeField] private Text _kiText;
        [SerializeField] private Text _tinhLucText;
        [SerializeField] private PlayerElement _element;
        [SerializeField] private Image _elementIcon;
        [SerializeField] private Text _elementText;
        [SerializeField] private Text _skillInfoText;

        [SerializeField] private PlayerVariant _variant;
        [SerializeField] private PlayerDomain _domain;
        [SerializeField] private CombatBuffs _buffs;
        [SerializeField] private Text _buffText;

        [SerializeField] private PlayerWallet _wallet;
        [SerializeField] private Text _goldText;
        [SerializeField] private Text _mapText;

        [Header("Bảng hồi sinh (hiện khi chết)")]
        [SerializeField] private PlayerRespawn _respawn;
        [SerializeField] private GameObject _deathPanel;
        [SerializeField] private Button _goHomeButton;

        [Header("Thanh kỹ năng")]
        [SerializeField] private List<SkillSlotView> _slots = new List<SkillSlotView>();

        [Header("Menu")]
        [SerializeField] private GameObject _menuPanel;
        [SerializeField] private Button _menuButton;
        [SerializeField] private Button _switchButton;
        [SerializeField] private PlayerFocus _focus;
        [SerializeField] private Button _closeButton;
        [SerializeField] private List<Button> _tabButtons = new List<Button>();
        [SerializeField] private List<GameObject> _tabPages = new List<GameObject>();
        [SerializeField] private Text _menuTinhText;
        [SerializeField] private List<StatRowView> _statRows = new List<StatRowView>();
        [SerializeField] private UpgradePopupView _popup;

        private const int BagTab = 1, SkillTab = 2;
        [SerializeField] private Button _avatar;
        [SerializeField] private Text _bagGold;
        [SerializeField] private List<Image> _icons;
        [SerializeField] private List<Text> _levels;
        [SerializeField] private List<Text> _skillNames;
        [SerializeField] private List<Text> _costs;
        [SerializeField] private List<Button> _details;
        [SerializeField] private Button _dismiss;
        [SerializeField] private ScrollRect _bagScroll;
        [SerializeField] private ScrollRect _skillScroll;
        private int _selectedSkill = -1;
        internal HudIcons Icons { get; private set; }
        internal HudFrames Frames { get; private set; }
        private HudLayout _layout;

        public void BindMenu(Button avatar, Text bagGold, List<Image> icons, List<Text> levels,
            List<Text> names, List<Text> costs, List<Button> details, Button dismiss,
            ScrollRect bagScroll, ScrollRect skillScroll)
        {
            _avatar = avatar;
            _bagGold = bagGold;
            _icons = icons;
            _levels = levels;
            _skillNames = names;
            _costs = costs;
            _details = details;
            _dismiss = dismiss;
            _bagScroll = bagScroll;
            _skillScroll = skillScroll;
        }

        private InputAction _menuAction;
        private CharacterStats _stats;
        private int _currentTab;
        private StatType _popupStat;
        private string _popupLabel = "";

        private string _characterName;
        internal NpcDialogue Dialogue { get; set; }
        internal OriginCounter Counter { get; set; }
        internal event System.Action QuestOpened;
        public Transform QuestPage => _tabPages[0].transform;
        public Transform BagPage => _tabPages[1].transform;
        public void SetCharacterName(string value)
        {
            _characterName = value;
            var title = transform.Find("PlayerFrame/Name");
            if (title != null) title.GetComponent<Text>().text = value;
        }

        private string CharacterHeader()
        {
            string title = HeaderText(_stats, _currentTab);
            return _characterName != null && title.StartsWith("M1") ? _characterName + title.Substring(2) : title;
        }

        private bool _leftOpen;
        private Transform _modal;
        public bool MenuOpen => _leftOpen || (_modal && _modal.gameObject.activeSelf);
        internal bool OwnsModal(Transform panel) => _modal==panel && panel.gameObject.activeSelf;
        internal void OwnModal(Transform panel)
        {
            if (_modal && _modal != panel) _modal.gameObject.SetActive(false);
            _leftOpen = false;
            _menuPanel.SetActive(false);
            _modal = panel;
            UiTransition.Show(panel);
        }
        public int CurrentTab => _currentTab;
        public string HpText => _hpText != null ? _hpText.text : "";
        public string KiText => _kiText != null ? _kiText.text : "";
        public float HpFill => _hpFill != null ? _hpFill.fillAmount : 0f;
        public float KiFill => _kiFill != null ? _kiFill.fillAmount : 0f;
        public IReadOnlyList<SkillSlotView> Slots => _slots;
        public IReadOnlyList<StatRowView> StatRows => _statRows;
        public UpgradePopupView Popup => _popup;
        public string ElementText => _elementText != null ? _elementText.text : "";
        public bool PopupOpen => _popup != null && _popup.IsOpen;

        /// <summary>Tool Editor gán tham chiếu khi dựng giao diện.</summary>
        public void Bind(CharacterStatsComponent player, MeleeStrikeSkill skill1,
            Image hpFill, Text hpText, Image kiFill, Text kiText, Text tinhLucText,
            List<SkillSlotView> slots, GameObject menuPanel, Button menuButton, Button closeButton,
            List<Button> tabButtons, List<GameObject> tabPages, Text menuTinhText, List<StatRowView> statRows,
            UpgradePopupView popup)
        {
            _player = player; _skill1 = skill1;
            _hpFill = hpFill; _hpText = hpText; _kiFill = kiFill; _kiText = kiText; _tinhLucText = tinhLucText;
            _slots = slots; _menuPanel = menuPanel; _menuButton = menuButton; _closeButton = closeButton;
            _tabButtons = tabButtons; _tabPages = tabPages; _menuTinhText = menuTinhText; _statRows = statRows;
            _popup = popup;
        }

        /// <summary>Tool Editor gán phần hiển thị hệ nguyên tố.</summary>
        public void BindElement(PlayerElement element, Image icon, Text text, Text skillInfo)
        {
            _element = element;
            _elementIcon = icon;
            _elementText = text;
            _skillInfoText = skillInfo;
        }

        /// <summary>Tool Editor gán các ô 2 trở đi và trạng thái khóa/mở ô.</summary>
        public void BindSkills(List<ActiveSkill> skills, SkillUnlocks unlocks)
        {
            _skills = skills;
            _unlocks = unlocks;
        }

        /// <summary>Tool Editor gán Dị Biến và Lĩnh Vực đang chọn, để đổi icon ô 6–8.</summary>
        public void BindChoices(PlayerVariant variant, PlayerDomain domain)
        {
            _variant = variant;
            _domain = domain;
        }

        /// <summary>Tool Editor gán dòng buff.</summary>
        public void BindBuffs(CombatBuffs buffs, Text text)
        {
            _buffs = buffs;
            _buffText = text;
        }

        /// <summary>Tool Editor gán phần Vàng.</summary>
        public void BindSwitchTarget(PlayerFocus focus, Button button)
        {
            _focus = focus;
            _switchButton = button;
        }

        public void BindWallet(PlayerWallet wallet, Text goldText)
        {
            _wallet = wallet;
            _goldText = goldText;
        }

        /// <summary>Tool Editor gán bảng hồi sinh.</summary>
        public void BindDeath(PlayerRespawn respawn, GameObject panel, Button goHome)
        {
            _respawn = respawn;
            _deathPanel = panel;
            _goHomeButton = goHome;
        }

        public string BuffText => _buffText != null ? _buffText.text : "";
        public string MapName => _mapText != null ? _mapText.text : "";
        public void BindMapName(Text text) => _mapText = text;
        public void SetMapName(string mapName) { if (_mapText != null) _mapText.text = mapName; }
        public string GoldText => _goldText != null ? _goldText.text : "";
        public bool DeathPanelOpen => _deathPanel != null && _deathPanel.activeSelf;
        public Button GoHomeButton => _goHomeButton;
        public string SkillInfoText => SkillInfo(_skill1, _element, _skills);

        private void Awake()
        {
            _menuAction = new InputAction("Menu", InputActionType.Button);
            _menuAction.AddBinding("<Keyboard>/k"); // phím K theo tổng quan v3
            _menuAction.AddBinding("<Keyboard>/escape");
            _menuAction.AddBinding("<Gamepad>/start");
            Icons = Resources.Load<HudIcons>("HudIcons");
            Frames = new HudFrames();
            _layout = new HudLayout(transform, Icons, Frames);
        }

        private void OnEnable() => _menuAction.Enable();
        private void OnDisable() => _menuAction.Disable();
        private void OnDestroy()
        {
            if (PlayerMotor2D.Local == _player) PlayerMotor2D.Local = null;
            _menuAction?.Dispose();
            Frames?.Release();
        }

        private void Start()
        {
            World.WorldLabel.ApplyMap(gameObject.scene);
            if (_player != null)
            {
                PlayerMotor2D.Local = _player;
                _stats = _player.Stats;
                _stats.HpChanged += (_, __) => RefreshBars();
                _stats.KiChanged += (_, __) => RefreshBars();
                _stats.TinhChanged += (_, __) => { RefreshBars(); RefreshMenu(); };
                _stats.StatUpgraded += _ => RefreshMenu();
            }

            if (_wallet != null) _wallet.Changed += RefreshGold;
            RefreshGold(_wallet != null ? _wallet.Gold : 0);

            if (_element != null) _element.Changed += _ => RefreshElement();
            if (_variant != null) _variant.Changed += RefreshSkills;
            if (_domain != null) _domain.Changed += RefreshSkills;
            RefreshElement();

            if (_goHomeButton != null && _respawn != null) _goHomeButton.onClick.AddListener(() => _respawn.GoHome());
            if (_switchButton != null && _focus != null) _switchButton.onClick.AddListener(_focus.FocusNext);
            FitMenu();
            _avatar.onClick.AddListener(() => OpenPage(SkillTab));
            _dismiss.onClick.AddListener(() => ShowSkill(-1));
            for (int i = 0; i < _details.Count; i++)
            {
                int index = i;
                _details[i].onClick.AddListener(() => ShowSkill(index));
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
                row.Open.onClick.AddListener(() => OpenUpgrade(stat));
            }
            if (_popup != null)
            {
                for (int i = 0; i < UpgradePopupView.Counts.Length; i++)
                {
                    int n = UpgradePopupView.Counts[i];
                    _popup.GetButton(i).onClick.AddListener(() => Upgrade(_popupStat, n));
                }
                _popup.Close.onClick.AddListener(CloseUpgrade);
            }

            if (_unlocks != null) _unlocks.Changed += RefreshLocks;
            RefreshLocks();
            SetMenuOpen(false);
            ShowTab(BagTab);
            RefreshBars();
        }

        private int _shownBuffCount, _shownMarks;
        private float _nextBuffText, _nextStrip;
        private CombatStrip _strip;
        private StatusEffects _conditions;
        public bool HasConditions { get; private set; }

        private void Update()
        {
            using var measurement = MeasureHUD.Auto();
            if (_menuAction.WasPressedThisFrame())
            {
                if (Dialogue?.Open==true) Dialogue.Close();
                else if (Counter && Counter.Open) Counter.Back();
                else if (PopupOpen) CloseUpgrade(); // K/Esc đóng bảng cộng điểm trước, rồi mới đóng menu
                else if (MenuOpen && _selectedSkill >= 0) ShowSkill(-1);
                else ToggleMenu();
            }

            if (_buffText && _player && Time.time>=_nextStrip)
            {
                if (_strip==null)
                {
                    _strip=new CombatStrip(_buffText.transform,Frames);
                    _conditions=_player.GetComponent<StatusEffects>();
                    _buffText.alignment=TextAnchor.LowerLeft;
                }
                _nextStrip=Time.time+.1f;
                HasConditions=_strip.Refresh(_buffs,_conditions?_conditions.State:null,Time.time);
            }
            int marks = _variant ? _variant.Marks : 0;
            if (_buffs && _buffText && (marks != _shownMarks || _shownBuffCount != _buffs.Active.Count ||
                (_shownBuffCount > 0 && Time.time >= _nextBuffText)))
            {
                _shownBuffCount = _buffs.Active.Count;
                _nextBuffText = Time.time + 0.25f;
                _shownMarks = marks;
                string buffs = _buffs.Describe();
                _buffText.text = marks > 0 ? $"Điện Ấn ×{marks}  {buffs}" : buffs;
            }
            ShowCooldown(_skill1);
            foreach (ActiveSkill s in _skills) ShowCooldown(s);
        }

        private void ShowCooldown(ActiveSkill skill)
        {
            if (skill == null || skill.Definition == null || skill.Definition.Slot > _slots.Count) return;
            float cd = skill.CurrentCooldown;
            _slots[skill.Definition.Slot - 1].SetCooldown(cd > 0f ? skill.CooldownRemaining / cd : 0f, skill.CooldownRemaining);
        }

        private void RefreshLocks()
        {
            for (int i = 0; i < _slots.Count; i++) _slots[i].SetLocked(_unlocks != null ? !_unlocks.IsUnlocked(i + 1) : i > 0);
            if (MenuOpen && _currentTab == SkillTab) RefreshSkills();
        }

        public void ToggleMenu() => SetMenuOpen(!MenuOpen);

        public void SetMenuOpen(bool open)
        {
            if (_menuPanel == null) return;
            if (_modal)
            {
                UiTransition.Show(_modal,false);
                _modal = null;
            }
            _leftOpen = open;
            if (open || _menuPanel.activeSelf) UiTransition.Show(_menuPanel.transform,open);
            _avatar.transform.parent.gameObject.SetActive(!open);
            _buffText.gameObject.SetActive(!open);
            _switchButton.gameObject.SetActive(!open);
            _layout?.ShowWorld(!open);
            _goldText.gameObject.SetActive(!open);
            if (!open) CloseUpgrade();
            else ShowTab(BagTab);
        }

        private void OpenPage(int index)
        {
            SetMenuOpen(true);
            ShowTab(index);
        }

        private void OnRectTransformDimensionsChange() => FitMenu();

        private void FitMenu()
        {
            if (_menuPanel == null || !(transform is RectTransform canvas)) return;
            var panel = (RectTransform)_menuPanel.transform;
            if (canvas.rect.height > 0 && canvas.rect.width > 0)
                panel.localScale = Vector3.one * Mathf.Min((canvas.rect.height-2*GameUiTheme.Inset)/panel.rect.height,
                    canvas.rect.width*0.72f/panel.rect.width);
        }

        public void ShowTab(int tab)
        {
            _currentTab = Mathf.Clamp(tab, 0, _tabPages.Count - 1);
            _layout?.Select(_currentTab);
            ShowSkill(-1);
            if (_currentTab == SkillTab) RefreshSkills();
            for (int i = 0; i < _tabPages.Count; i++) _tabPages[i].SetActive(i == _currentTab);
            for (int i = 0; i < _tabButtons.Count; i++) _tabButtons[i].interactable = i != _currentTab;
            if (_currentTab == 0 && MenuOpen) QuestOpened?.Invoke();
            var list = _currentTab == SkillTab ? _skillScroll : _currentTab == BagTab ? _bagScroll : null;
            if (list != null)
            {
                list.StopMovement();
                list.content.anchoredPosition = Vector2.zero;
            }
            CloseUpgrade();
            RefreshMenu();
        }

        /// <summary>Mở bảng cộng điểm cho một chỉ số (bấm nút + trên dòng chỉ số).</summary>
        public void OpenUpgrade(StatType stat)
        {
            if (_popup == null) return;
            _popupStat = stat;
            _popupLabel = stat.ToString();
            foreach (StatRowView row in _statRows) if (row.Stat == stat) _popupLabel = row.Label;
            _popup.SetOpen(true);
            RefreshMenu();
        }

        public void CloseUpgrade()
        {
            if (_popup != null) _popup.SetOpen(false);
        }

        public bool Upgrade(StatType stat, int count)
        {
            if (_stats == null) return false;
            bool ok = _stats.TryUpgrade(stat, count);
            RefreshMenu();
            return ok;
        }

        private void RefreshElement()
        {
            ElementDefinition el = _element != null ? _element.Current : null;
            if (_elementIcon != null)
            {
                _elementIcon.sprite = el != null ? el.Icon : null;
                _elementIcon.enabled = el != null && el.Icon != null;
            }
            if (_elementText != null)
            {
                _elementText.text = el != null ? "Hệ " + el.DisplayName : "";
                if (el != null) _elementText.color = GameUiTheme.Sand;
            }
            RefreshSkills();
            RefreshMenu();
        }

        private void RefreshSkills()
        {
            for (int slot=0;slot<_slots.Count;slot++)
            {
                int stamp=slot switch
                {
                    <5 when _element && _element.Current => 5*(int)_element.Current.Type+slot,
                    5 or 6 when _variant && _variant.Current => 25+2*(int)_variant.Current.Type+slot-5,
                    7 when _domain && _domain.Current => 33+(int)_domain.Current.Type,
                    _ => -1
                };
                var skill=SkillAt(slot);
                Sprite source=slot==0 ? _slots[slot].IconSprite : skill ? skill.Icon : null;
                _slots[slot].SetIcon(source,stamp>=0 ? Frames.Skill(stamp) : null);
            }
            for (int i = 0; i < _icons.Count; i++)
            {
                _icons[i].sprite = _slots[i].DisplayIcon;
                _icons[i].enabled = _icons[i].sprite != null;
                _icons[i].color = _slots[i].Locked ? GameUiTheme.MutedInk : Color.white;
                ActiveSkill skill = SkillAt(i);
                _levels[i].text = skill == null || _slots[i].Locked ? "Khóa" : $"Cấp {skill.Level}/7";
                _skillNames[i].text = SkillName(i, skill);
                _costs[i].text = skill == null ? "" : $"{skill.CurrentKiCost} KI    •    Hồi {skill.CurrentCooldown:0.##} giây";
            }
            if (_selectedSkill >= 0) ShowSkill(_selectedSkill);
        }

        private ActiveSkill SkillAt(int index) =>
            index == 0 ? _skill1 : _skills.Find(s => s != null && s.Definition != null && s.Definition.Slot == index + 1);

        private static string SkillName(int index, ActiveSkill skill) =>
            index == 0 ? "Đấm đá nguyên tố" : skill != null ? skill.Title : "Chưa học";

        private void ShowSkill(int index)
        {
            _selectedSkill = index;
            _dismiss.transform.parent.gameObject.SetActive(index >= 0);
            if (index < 0) return;
            var skill = SkillAt(index);
            if (skill == null) { _skillInfoText.text = "Chưa học"; return; }
            var scroll = _skillInfoText.GetComponentInParent<ScrollRect>(true);
            scroll.StopMovement();
            _skillInfoText.rectTransform.anchoredPosition = Vector2.zero;
            string description = index == 0 ? SkillInfo(_skill1, _element) : skill.Describe();
            _skillInfoText.text = $"{GameUiTheme.InkTag}{SkillName(index, skill)}</color>     {_levels[index].text}\n" +
                $"{GameUiTheme.GreenTag}{_costs[index].text}</color>\n\n{description}";
        }

        private void RefreshGold(long gold)
        {
            _bagGold.text = $"Vàng: {NumberFormat.Full(gold)}";
            if (_goldText != null) _goldText.text = $"Vàng: {NumberFormat.Full(gold)}";
        }

        private long _lastHp=-1, _lastMaxHp=-1, _lastKi=-1, _lastMaxKi=-1, _lastShield=-1, _lastTinh=-1, _lastPotential=-1;

        private void RefreshBars()
        {
            if (_stats == null) return;
            if (MenuOpen) _menuTinhText.text = CharacterHeader();
            if (_deathPanel && _deathPanel.activeSelf != _stats.IsDead) _deathPanel.SetActive(_stats.IsDead);
            if (_hpFill && (_lastHp!=_stats.Hp || _lastMaxHp!=_stats.MaxHp)) _hpFill.fillAmount = _stats.MaxHp > 0 ? (float)_stats.Hp / _stats.MaxHp : 0f;
            if (_kiFill && (_lastKi!=_stats.Ki || _lastMaxKi!=_stats.MaxKi)) _kiFill.fillAmount = _stats.MaxKi > 0 ? (float)_stats.Ki / _stats.MaxKi : 0f;
            if (_hpText && (_lastHp != _stats.Hp || _lastMaxHp != _stats.MaxHp || _lastShield != _stats.Shield))
                _hpText.text = $"{NumberFormat.Full(_stats.Hp)}/{NumberFormat.Full(_stats.MaxHp)}" + (_stats.Shield > 0 ? $"  +{NumberFormat.Full(_stats.Shield)} khiên" : "");
            if (_kiText && (_lastKi != _stats.Ki || _lastMaxKi != _stats.MaxKi))
                _kiText.text = $"{NumberFormat.Full(_stats.Ki)}/{NumberFormat.Full(_stats.MaxKi)}";
            if (_tinhLucText && (_lastTinh != _stats.TinhLuc || _lastPotential != _stats.TinhNang))
            {
                _lastPotential = _stats.TinhNang;
                _tinhLucText.supportRichText = true;
                _tinhLucText.text = HudPresenter.Progress(_stats.TinhLuc,_stats.TinhNang);
            } // số đầy đủ ở menu K
            _lastHp = _stats.Hp; _lastMaxHp = _stats.MaxHp; _lastShield = _stats.Shield;
            _lastKi = _stats.Ki; _lastMaxKi = _stats.MaxKi; _lastTinh = _stats.TinhLuc;
        }

        public static string HeaderText(CharacterStats s, int tab)
        {
            string tl = NumberFormat.Full(s.TinhLuc), tn = NumberFormat.Full(s.TinhNang);
            if (tab == BagTab)
                return $"HP  {NumberFormat.Full(s.Hp)} / {NumberFormat.Full(s.MaxHp)}\n" +
                    $"KI   {NumberFormat.Full(s.Ki)} / {NumberFormat.Full(s.MaxKi)}\n" +
                    $"Sức đánh  {NumberFormat.Full(s.CongLuc)}\nGiáp  {NumberFormat.Full(s.Giap)}    Chí mạng  {s.CritChance:0.#}%\n" +
                    $"{GameUiTheme.GoldTag}TL {NumberFormat.Short(s.TinhLuc)}    TN {NumberFormat.Short(s.TinhNang)}</color>";
            if (tab == SkillTab) return $"M1   •   Tiềm năng\n{GameUiTheme.GoldTag}Tinh Năng: {tn}</color>\nTinh Lực: {tl}";
            return $"M1\n{s.StageName}\n{GameUiTheme.GoldTag}Tinh Lực: {tl}</color>";
        }

        private void RefreshMenu()
        {
            if (_stats == null || !MenuOpen) return;
            _menuTinhText.text = CharacterHeader();
            foreach (StatRowView row in _statRows) row.Refresh(_stats);
            if (PopupOpen) _popup.Refresh(_stats, _popupStat, _popupLabel);
        }

        /// <summary>Nội dung tab Kỹ năng: Chiêu 1 theo hệ đang dùng và bảng so sánh 5 hệ.</summary>
        public static string SkillInfo(MeleeStrikeSkill skill1, PlayerElement element, IReadOnlyList<ActiveSkill> skills = null)
        {
            var sb = new System.Text.StringBuilder();
            SkillDefinition def = skill1 != null ? skill1.Definition : null;
            ElementDefinition cur = element != null ? element.Current : null;
            if (def != null)
            {
                float basePct = skill1.CurrentDamagePercent * (100 + (cur != null ? cur.Bonus.DamagePercent : 0)) / 100f;
                var parts = new System.Collections.Generic.List<string>();
                for (int i = 0; i < def.ComboLength; i++) parts.Add(Mathf.RoundToInt(basePct * def.ComboPercent(i) / 100f).ToString());
                sb.Append($"1. Đấm, đá, đòn kết tay không bọc nguyên tố (cấp {skill1.Level}/7): {string.Join("/", parts)}% Công Lực, mỗi đòn tốn {skill1.CurrentKiCost} KI, hồi {skill1.CurrentCooldown:0.0#} giây\n");
            }
            if (skills != null)
                foreach (ActiveSkill s in skills)
                    sb.Append($"{s.Definition.Slot}. {s.Title} (cấp {s.Level}/7): {s.Describe()}. Tốn {s.CurrentKiCost} KI, hồi {s.CurrentCooldown:0.0#} giây\n");
            sb.Append("Cách mở: ô 2 – 5 học ở NPC Đạo Sư, ô 6 – 7 Đột phá lần 1, ô 8 Đột phá lần 2\nBản thử mở sẵn, phím R đổi Dị Biến, phím T đổi Lĩnh Vực\nBấm chuột vào quái để chọn, bấm lần nữa để tự đánh bằng ô 1\n\n");
            if (element != null)
            {
                sb.Append("Các hệ (bản thử: Q đổi hệ)\n");
                foreach (ElementDefinition e in element.Elements)
                {
                    if (e == null) continue;
                    string mark = e == cur ? "→ " : "   ";
                    sb.Append($"{mark}{e.DisplayName}: {e.Combat.ProcChance}% gây {e.Combat.DescribeEffect()}. Buff {e.Bonus.Describe()}. Chiêu 1: {e.Skill1.Describe()}\n");
                }
            }
            return sb.ToString().TrimEnd();
        }

        public static string MenuTinhText(CharacterStats s) =>
            $"Tinh Lực: {NumberFormat.Full(s.TinhLuc)}\nTinh Năng: {NumberFormat.Full(s.TinhNang)}\nCảnh giới: {s.StageName}";
    }
}
