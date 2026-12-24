#if UNITY_EDITOR
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.World;
using UnityEngine;
using UnityEngine.InputSystem;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    // Chỉ tạo từ màn chọn nhân vật trong Editor. Không đọc hồ sơ cùng hệ.
    public sealed class TrialPanel : MonoBehaviour
    {
        private static readonly string[] LocalMaps = { "Map_Nha", "Map_Lang", "Map_CanhDong",
            "Map_BiaRung", "Map_DuongMon", "Map_HangSoi", "Map_TanTich" };
        private OriginJourney _journey;
        private HudController _hud;
        private PlayerElement _element;
        private RectTransform _root, _cache;
        private readonly UiPass _views = new();
        private int _tab;
        private static readonly string[] Titles = {"Nhân vật & Hệ","Thần Thú","Dịch chuyển Map"};

        private Transform Page(Transform parent, int tab, float shift)
        {
            var view = Box(parent,"Page"+tab,0,shift,940,438,Color.clear);
            if (!view.TryGetComponent<CanvasGroup>(out var group)) group=view.gameObject.AddComponent<CanvasGroup>();
            group.alpha = tab==_tab ? 1 : 0;
            group.interactable = group.blocksRaycasts = tab==_tab;
            return view.transform;
        }
        private ElementType _region;
        private int _cluster = 1;
        private Companion[] _pets;

        private void PreparePets()
        {
            var rules = CompanionRules.Data;
            _pets = new Companion[rules.names.Length];
            var rng = new System.Random();
            for (int i = 0; i < _pets.Length; i++)
            {
                var pet = Companion.Roll(i, rng);
                pet.TL = rules.power[^1];
                pet.Learn(rng);
                System.Array.Fill(pet.Points, rules.levels[^1]);
                pet.Hp = pet.Total(0);
                pet.Ki = pet.Total(1);
                pet.Mode = 2; // Tấn công theo mục tiêu của chủ
                _pets[i] = pet;
            }
            _journey.Profile.Pass.Training = 4;
            _journey.Profile.Inventory.UnlockPet(OriginBag.AwakenedContract);
            CallPet(_pets[0]);
        }

        private void CallPet(Companion pet)
        {
            var profile = _journey.Profile;
            if (profile.Pass.Pet != pet) profile.Pass.Pet.RestAt = BossHunt.Now;
            profile.Pass.Pet = pet;
            if (profile.Inventory.ActiveContract == 0)
                profile.Inventory.TogglePet(OriginBag.AwakenedContract);
            _journey.SyncPet();
        }

        internal static OriginProfile CreateProfile(ElementType type)
        {
            var caps = StatCaps.DefaultTiers[^1];
            var stats = StatSettings.Default;
            stats.BaseHp = caps.MaxHp;
            stats.BaseKi = caps.MaxKi;
            return new OriginProfile
            {
                IsTrial = true, Name = "Hào Test", Element = type, Base = stats,
                Step = Lesson.Complete, Mq06TurnedIn = true, Map = "Map_Lang"
            };
        }

        internal void Bind(OriginJourney journey, HudController hud)
        {
            _journey = journey;
            _hud = hud;
            _region = journey.Profile.Local;
            _element = GetComponent<PlayerElement>();
            journey.Stats.SetCapTier(StatCaps.DefaultTiers.Length - 1);
            foreach (var skill in GetComponents<ActiveSkill>()) skill.SetLevel(SkillLevelRules.MaxLevel);
            journey.Stats.RestoreAll();
            PreparePets();
            var button = Action(hud.transform, "TrialOpen", "TEST   F7", 0, 0, 120, 38, Mint, Toggle);
            HudLayout.ButtonFace(button.transform,hud.Frames.Amber);
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = Vector2.one;
            rect.anchoredPosition = new Vector2(-74, -122);
        }

        private void Update()
        {
            if (_root && !_hud.OwnsModal(_root)) _root=null;
            if (_root && (!_hud.MenuOpen || _journey.Stats.IsDead || MapTravel.Busy)) Close();
            if (Keyboard.current?.f7Key.wasPressedThisFrame == true) Toggle();
        }

        private void Toggle()
        {
            if (_root) { Close(); return; }
            if (_journey.Stats.IsDead || MapTravel.Busy || _hud.Counter.Open) return;
            _hud.SetMenuOpen(true);
            _tab=0;
            Draw();
        }

        private void Close()
        {
            if (!_root) return;
            _root = null;
            if (_hud) _hud.SetMenuOpen(false);
        }

        private void OnDestroy()
        {
            if (_cache) Destroy(_cache.gameObject);
        }

        private void Draw()
        {
            if (!_cache) _cache=CanvasRoot("TrialMenu",205);
            if (!_root) { _root=_cache; _hud.OwnModal(_root); }
            using var pass=_views.Begin();
            Box(_root,"Shade",0,0,5000,5000,GameUiTheme.Dim).raycastTarget=true;
            var surface=Box(_root,"Panel",0,0,980,580,Night);
            Placeholder.HudFrames.Paint(surface,GameUiTheme.Frame);
            var panel=surface.transform;
            for (int i=0;i<Titles.Length;i++)
            {
                int tabIndex=i;
                var b=Action(panel,"TrialTab"+i,Titles[i],(i-1)*306,180,296,52,
                    _tab==i ? Amber : Paper,()=>{_tab=tabIndex; Draw();});
                Box(b.transform,"Emblem",-118,0,32,32,Color.white,
                    _hud.Icons[i==0 ? HudIcon.Fist : i==1 ? HudIcon.Orb : HudIcon.Map]);
            }
            Label(panel, "HÀO TEST   •   Không lưu", -302, 246, 294, 46, 21, Paper, TextAnchor.MiddleLeft);
            Action(panel, "TrialItems", "Nhận đồ mẫu", -23, 246, 224, 48, Amber, GiveSamples);
            Action(panel, "Refill", "Hồi đầy HP và KI", 235, 246, 225, 48, Mint, () => { _journey.Stats.RestoreAll(); Close(); });
            Action(panel, "TrialClose", "Đóng", 411, 246, 94, 48, Paper, Close);
            var shell=panel;
            panel=Page(shell,0,-232);
            Label(panel,"NGŨ HÀNH  •  Chọn hệ để thử bộ chiêu",0,316,800,48,21,Amber);
            for(int k=0;k<8;k++)
                Box(panel,"Skill"+k,(k-3.5f)*90,58,64,64,Color.white,_hud.Slots[k].DisplayIcon);
            Label(panel, "Hệ chiến đấu", -374, 232, 175, 42, 18, Amber);
            foreach (var item in _element.Elements)
            {
                var type = item.Type;
                Action(panel, "Combat" + type, item.DisplayName, -204 + 146*(int)type, 232, 135, 47,
                    item == _element.Current ? Mint : Paper, () => { _element.Set(type); Draw(); });
            }
            var variant = GetComponent<PlayerVariant>();
            var domain = GetComponent<PlayerDomain>();
            Action(panel, "TrialVariant", "Dị biến   •   " + variant.Current.DisplayName + "   ›", -230, 175, 445, 45, Paper,
                () => { Cycle(variant); Draw(); });
            Action(panel, "TrialDomain", "Lĩnh vực   •   " + domain.Current.DisplayName + "   ›", 230, 175, 445, 45, Paper,
                () => { Cycle(domain); Draw(); });
            panel=Page(shell,1,-305);
            var actor = GetComponent<ContractPet>();
            if (actor && _journey.Profile.Pass.Pet != null)
                Action(panel, "TrialStage", CompanionPanel.Stage[actor.VisualStage] + "  ›", -374, 118, 175, 45,
                    Amber, () => { actor.PreviewStage((actor.VisualStage + 1) % 4); Draw(); });
            else Label(panel, "Chọn linh thú", -374, 118, 175, 42, 18, Amber);
            foreach (var pet in _pets)
            {
                bool selected = _journey.Profile.Pass.Pet == pet && _journey.Profile.Inventory.ActiveContract != 0;
                Action(panel, "TrialPet" + pet.Species, pet.Name, -187 + pet.Species*183, 118, 173, 45,
                    selected ? Mint : Paper, () => { CallPet(pet); Draw(); });
            }
            for (int i=0;i<4;i++)
            {
                var pet=_pets[i];
                int stage=actor && pet==_journey.Profile.Pass.Pet ? actor.VisualStage : pet.Stage;
                Box(panel,"Pet"+i,-187+i*183,286,154,154,Color.white,Placeholder.BeastArt.Frames(i,stage)[0]).preserveAspect=true;
                Label(panel,CompanionPanel.Stage[stage],-187+i*183,166,176,32,17,Amber);
            }
            panel=Page(shell,2,50);
            for (int c = 1; c <= 5; c++)
            {
                int index = c;
                Action(panel, "Cluster" + c, "Cụm " + c, (c-3)*184, 46, 172, 48, c == _cluster ? Amber : Paper,
                    () => { _cluster = index; Draw(); });
            }
            int n = 0;
            if (_cluster == 1)
            {
                Label(panel, "Tuyến làng", -374, -18, 175, 42, 18, Amber);
                foreach (var item in _element.Elements)
                {
                    var type = item.Type;
                    Action(panel, "Region" + type, item.DisplayName, -204 + 146*(int)type, -18, 135, 43,
                        type == _region ? Mint : Paper, () => { _region = type; Draw(); });
                }
                foreach (var map in LocalMaps) Destination(panel, n++, map, OriginRoute.Name(_region,map));
                Destination(panel, n, "Map_Lang", "Trạm Vân Môn", true);
            }
            else
            {
                Label(panel, "Chọn điểm đến để dịch chuyển ngay", 0, -18, 800, 40, 18, Mint);
                for (int i = WorldAtlas.First; i <= WorldAtlas.Last; i++)
                    if (WorldAtlas.Cluster(i) == _cluster) Destination(panel, n++, WorldAtlas.Key(i), WorldAtlas.Name(i));
            }
        }

        private void GiveSamples()
        {
            var profile = _journey.Profile;
            if (!profile.IsTrial) return;
            var catalog = CharacterCatalog.Shared;
            var bag = profile.Inventory;
            var pack = new System.Collections.Generic.List<int>();
            void Add(string code)
            {
                var item = catalog.Item(code);
                if (item != null) pack.Add(item.id);
            }
            string element = _element.Current.Type.ToString().ToLowerInvariant();
            foreach (string slot in new[] { "ao", "quan", "gang", "giay" })
            {
                Add($"{element}_{slot}_cap1");
                Add($"{element}_{slot}_cap5");
            }
            foreach (string code in new[] {
                "ngoc_tinh_cau_1", "ngoc_tinh_cau_5", "ngoc_tinh_cau_10",
                "da_ho_the", "da_chien_than", "da_tinh_tu", "da_bao_ve", "bua_duc_lo",
                "da_vang", "da_tinh_nang", "da_hut_hp", "da_hut_ki", "da_phan_don",
                "da_suc_danh", "da_sinh_luc", "da_noi_luc", "da_phong_thu",
                "linh_dan_1", "linh_dan_10", "duoc_thuy_1", "duoc_thuy_5",
                "cai_trang_than_thoai", "ruong_chien_cong" }) Add(code);

            // Replace the previous pack so repeated requests can switch element.
            int occupied = bag.Used(profile) - bag.TrialSamples.Length;
            int count = Mathf.Min(pack.Count, Mathf.Max(0, OriginBag.Maximum - occupied));
            bag.TrialSamples = pack.GetRange(0, count).ToArray();
            _journey.TrySample();
            Close();
            GetComponent<OriginCounter>().OpenSamples();
        }

        private static void Cycle<T>(SwitchableChoice<T> picker) where T : ScriptableObject
        {
            for (int i = 0; i < picker.Choices.Count; i++)
                if (picker.Choices[i] == picker.Current) { picker.Select(i+1); return; }
        }

        private void Destination(Transform panel, int index, string map, string title, bool station = false)
        {
            Action(panel, station ? "Station" : "Jump" + map, title, (index%3-1)*307, -93-69*(index/3),
                294, 56, Paper, () =>
                {
                    var profile = _journey.Profile;
                    int village = _cluster == 1 ? (int)_region + 1 : profile.LastVillage;
                    if (MapTravel.TrialJump(GetComponent<PlayerMotor2D>(), map, village, station)) Close();
                });
        }
    }
}
#endif
