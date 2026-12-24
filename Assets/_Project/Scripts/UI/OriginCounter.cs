using MaPhap.Core;
using MaPhap.Player;
using MaPhap.Elements;
using MaPhap.World;
using UnityEngine;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    public sealed class OriginCounter : MonoBehaviour
    {
        private OriginJourney _j;
        private HudController _hud;
        private RectTransform _window, _cachedWindow;
        private readonly UiPass _shop = new(), _rowsPass = new(), _dialogPass = new(), _samples = new();
        private readonly UiPool<RectTransform> _extra = new();
        private string _npc;
        private Text _feedback, _balance, _capacity;
        private readonly Text[] _equipment = new Text[6], _items = new Text[OriginBag.Maximum + 1];
        private readonly Text[] _gearTitles = new Text[6], _numbers = new Text[OriginBag.Maximum + 1];
        private readonly Image[] _wornIcons = new Image[6];
        private readonly Image[] _symbols = new Image[OriginBag.Maximum + 1];
        private static readonly string[] GearLabels = { "Áo", "Quần", "Găng", "Giày", "Ngọc Tinh Cầu", "Cải Trang" };
        private readonly int[] _ids = new int[OriginBag.Maximum + 1];
        private readonly bool[] _special = new bool[OriginBag.Maximum + 1];
        private RectTransform _bag;
        private int _rows;
        private CounterPanels _panels;
        private OriginProfile P => _j.Profile;
        private OriginSettings Data => _j.Data;
        public bool Open => _window != null;

        public void Bind(OriginJourney journey, HudController hud)
        {
            _j = journey;
            _hud = hud;
            _hud.Counter=this;
            var options=hud.transform.Find("MenuPanel/Win_ChucNang");
            var preview=Action(options,"Trade","Giao dịch   •   Xem thử",-106,-129,202,53,Paper,()=>
            {
                _hud.SetMenuOpen(false);
                Show(null);
            });
            Box(preview.transform,"Coin",-81,0,24,24,Color.white,hud.Icons[HudIcon.Gold]);
            preview.GetComponentInChildren<Text>().rectTransform.sizeDelta=new Vector2(143,42);
            HudLayout.ButtonFace(preview.transform,hud.Frames.Paper);
            foreach (var child in hud.BagPage.GetComponentsInChildren<RectTransform>(true))
            {
                string name = child.name;
                if (name == "Capacity") _capacity = child.GetComponent<Text>();
                if (name.StartsWith("BagSlot_") && int.TryParse(name.Substring(8),out int row) && row < _items.Length)
                {
                    _bag = (RectTransform)child.parent;
                    _rows = Mathf.Max(_rows,row+1);
                    BindSlot(child,row);
                }
                if (name.StartsWith("Equipment_") && int.TryParse(name.Substring(10),out int slot) && slot < GearLabels.Length)
                {
                    _wornIcons[slot] = child.Find("Slot/Symbol").GetComponent<Image>();
                    _equipment[slot] = child.Find("State").GetComponent<Text>();
                    _gearTitles[slot] = child.Find("Item").GetComponent<Text>();
                    Click(child, () =>
                    {
#if UNITY_EDITOR
                        if (P.Inventory.SampleAt(slot) is CharacterItem sample) { _j.TrySample(sample); return; }
#endif
                        if (slot < 5) Use(OriginBag.GearId(P.Element,slot),false);
                    });
                }
            }
        }

        private void BindSlot(RectTransform child,int row)
        {
            var cell=child.Find("Cell");
            _numbers[row]=cell.Find("Index").GetComponent<Text>();
            _symbols[row]=Box(cell,"Symbol",0,0,43,43,Color.white);
            _symbols[row].preserveAspect=true;
            _items[row] = Label(child,"",0,-21,60,22,15,GameUiTheme.Ivory,TextAnchor.MiddleRight);
            child.gameObject.AddComponent<BagHint>().Bind(_hud.BagPage);
            Click(child, () => Use(_ids[row],true,_special[row]));
        }

        private void ExpandBag(int size)
        {
            while (_rows < size)
            {
                var last = (RectTransform)_bag.Find("BagSlot_"+(_rows-1));
                var row = _extra.Take(()=>Instantiate(last,_bag));
                row.name = "BagSlot_"+_rows;
                HudLayout.GridCell(row,_rows);
                _bag.sizeDelta = HudLayout.GridSize(_rows+1);
                int index = _rows++;
                _numbers[index] = row.Find("Cell/Index").GetComponent<Text>();
                _numbers[index].text = (index+1).ToString();
                _symbols[index] = row.Find("Cell/Symbol").GetComponent<Image>();
                _items[index] = row.Find("Label").GetComponent<Text>();
                row.GetComponent<BagHint>().Bind(_hud.BagPage);
                var button = row.GetComponent<Button>();
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(()=>Use(_ids[index],true,_special[index]));
            }
        }

        private static void Click(RectTransform target, UnityEngine.Events.UnityAction action)
        {
            var image = target.GetComponent<Image>();
            image.raycastTarget = true;
            var btn = target.gameObject.AddComponent<Button>();
            btn.targetGraphic = image;
            btn.navigation = new Navigation { mode = Navigation.Mode.None };
            btn.onClick.AddListener(action);
        }

        private void Use(int id, bool equip, bool special = false)
        {
            if (id < 0 || !_hud.MenuOpen) return;
#if UNITY_EDITOR
            if (P.IsTrial && id > OriginBag.AwakenedContract)
            {
                ShowSample(CharacterCatalog.Shared.Item(id));
                return;
            }
#endif
            if (id == OriginBag.AwakenedContract)
            {
                if (!P.Pass.Pet.Owned) { GetComponent<CompanionPanel>().Open(4); return; }
                if (P.Inventory.TogglePet(id))
                {
                    _j.SyncPet();
                    _j.Save();
                    RefreshBag();
                }
                return;
            }
            if (id <= OriginBag.Orb)
            {
                int slot = id==OriginBag.Orb ? 4 : id%4;
                if (!equip && !P.Inventory.Worn[slot]) return;
                if (!_j.ToggleGear(id,equip,special))
                    _capacity.text = OriginJourney.Now < P.CombatUntil ? "Đang giao chiến" : equip ? "Đã mặc món này" : "Túi đã đầy";
            }
            else if (id == OriginBag.Potion)
            {
                if (OriginJourney.Now < P.NextPotion) _capacity.text = $"Chờ {P.NextPotion-OriginJourney.Now}s";
                else _j.Drink();
            }
            else if (id == OriginBag.Fruit) { _hud.SetMenuOpen(false); _j.Eat(); }
        }

        public void RefreshBag()
        {
            if (_capacity == null) return;
            var bag = P.Inventory;
            int contracts = bag.Count(P, OriginBag.AwakenedContract);
            ExpandBag(bag.Size + contracts);
            int row = 0;
            for (int slot=0;slot<GearLabels.Length;slot++)
            {
                if (!_equipment[slot]) continue;
                _wornIcons[slot].transform.parent.GetComponent<Image>().color = GameUiTheme.Sand;
                if (bag.SampleAt(slot) is CharacterItem worn)
                {
                    _wornIcons[slot].transform.parent.GetComponent<Image>().color = GameUiTheme.Rarity(worn.rarity);
                    _wornIcons[slot].sprite = InventoryIcons.Bag(worn.id, _hud.Icons);
                    _gearTitles[slot].text = worn.name;
                    _equipment[slot].text = worn.GearDetail + " • Tháo";
                    continue;
                }
                if (slot == 5)
                {
                    _wornIcons[slot].sprite = InventoryIcons.ByCode("cai_trang_thuong", _hud.Icons[HudIcon.Mask]);
                    _gearTitles[slot].text = GearLabels[slot];
                    _equipment[slot].text = "Chưa trang bị";
                    continue;
                }
                int id = OriginBag.GearId(P.Element,slot);
                if (bag.Worn[slot]) _wornIcons[slot].transform.parent.GetComponent<Image>().color=InventoryIcons.Border(id);
                _wornIcons[slot].sprite = InventoryIcons.Bag(id, _hud.Icons);
                _wornIcons[slot].preserveAspect = true;
                _gearTitles[slot].text=bag.Worn[slot] ? bag.Label(id,(bag.StoredMask & (1 << slot)) == 0) : GearLabels[slot];
                _equipment[slot].text = bag.Worn[slot] ? OriginBag.Detail(id,Data,bag.Upgraded(slot))+" • Tháo" : "Chưa trang bị";
            }
#if UNITY_EDITOR
            if (P.IsTrial)
            {
                foreach (int sample in bag.TrialSamples)
                {
                    var item = CharacterCatalog.Shared.Item(sample);
                    if (item == null || row >= _rows) continue;
                    string hint = bag.SampleAt(item.GearSlot) == item ? "Đang mặc" : item.GearSlot >= 0 ? "Mặc thử" : "Xem mẫu";
                    FillRow(row++, sample, false, $"{item.name}  •  {hint}\n{item.GearDetail}");
                }
            }
#endif
            for (int id=0;id<=OriginBag.AwakenedContract;id++)
            {
                int stack = id<=OriginBag.Orb ? 1 : 99;
                for (int n=bag.Count(P,id); n>0 && row<_rows; n-=stack)
                {
                    string hint = id >= OriginBag.AwakenedContract ? (bag.ActiveContract == id ? " • Thu về" : " • Gọi") : id<=OriginBag.Orb ? " • Mặc" : id is OriginBag.Potion or OriginBag.Fruit ? " • Dùng" : "";
                    bool special = id < OriginBag.Orb && id/4 == (int)P.Element &&
                        (bag.StoredMask & (1 << (id%4))) != 0 && n == bag.Count(P,id);
                    FillRow(row++, id, special, $"{bag.Label(id,special)}  ×{Mathf.Min(n,stack)}{hint}\n{OriginBag.Detail(id,Data,special && (bag.UpgradedMask & (1 << (id%4))) != 0)}");
                }
            }
            _capacity.text = $"Túi đồ     {row - contracts} / {bag.Size} ô";
            while (row<_rows)
            {
                _ids[row] = -1;
                _numbers[row].enabled=true;
                _symbols[row].enabled=false;
                _items[row].transform.parent.GetComponent<Image>().color = GameUiTheme.Sand;
                _items[row].transform.parent.GetComponent<BagHint>().Caption = "";
                _items[row++].text = "";
            }
        }

        private void FillRow(int row, int id, bool special, string caption)
        {
            _special[row] = special;
            _ids[row] = id;
            _numbers[row].enabled = false;
            _symbols[row].enabled = true;
            _symbols[row].sprite = InventoryIcons.Bag(id, _hud.Icons);
            _symbols[row].transform.parent.parent.GetComponent<Image>().color = InventoryIcons.Border(id);
            int start = caption.IndexOf('×');
            _items[row].text = start < 0 ? "" : caption.Substring(start).Split(' ','\n')[0];
            _items[row].transform.parent.GetComponent<BagHint>().Caption = caption;
        }

#if UNITY_EDITOR
        private GameObject _sampleCard;

        internal void OpenSamples()
        {
            if (!P.IsTrial) return;
            _hud.SetMenuOpen(true);
            _hud.ShowTab(1);
            RefreshBag();
            _hud.BagPage.Find("Items").GetComponent<Button>().onClick.Invoke();
        }

        private void ShowSample(CharacterItem item)
        {
            if (item == null || _sampleCard) return;
            using var pass = _samples.Begin();
            var card = Box(_hud.BagPage, "SampleDetail", 0, -20, 436, 440, Night);
            card.raycastTarget = true;
            _sampleCard = card.gameObject;
            MaPhap.Placeholder.HudFrames.Paint(card,GameUiTheme.Frame);
            Color rim = GameUiTheme.Rarity(item.rarity);
            Box(card.transform, "Rim", 0, 109, 124, 124, rim);
            Box(card.transform, "Inset", 0, 109, 120, 120, Ink);
            Box(card.transform, "Item", 0, 109, 96, 96, Color.white,
                InventoryIcons.Bag(item.id, _hud.Icons)).preserveAspect = true;
            Label(card.transform, item.name, 0, 5, 405, 45, 23, rim);
            Label(card.transform, item.GearDetail, 0, -48, 405, 54, 17, Paper);
            Label(card.transform, "Mẫu thử  •  Không lưu", 0, -102, 400, 30, 16, Mint);
            bool wearable = item.GearSlot >= 0;
            Action(card.transform, "CloseSample", "Đóng", wearable ? -94 : 0, -162, 158, 46, Paper, CloseSample);
            if (!wearable) return;
            bool on = P.Inventory.SampleAt(item.GearSlot) == item;
            Action(card.transform, "WearSample", on ? "Tháo" : "Mặc thử", 94, -162, 158, 46, Mint, () =>
            {
                if (!_j.TrySample(item)) return;
                CloseSample();
            });
        }

        private void CloseSample()
        {
            _sampleCard.SetActive(false);

            _sampleCard = null;
        }
#endif

        public void Close()
        {
            if (!Open) return;
            _hud.GetComponent<Canvas>().enabled=true;
            _panels=null;
            UiTransition.Show(_window,false);

            _window = null;
        }

        public void Back()
        {
            if (_panels==null || !_panels.Dismiss()) Close();
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (_sampleCard && !_sampleCard.activeInHierarchy) CloseSample();
#endif
            if (Open && (!_j.Available || _npc!=null && _j.ActionText()!=_npc)) Close();
        }

        public void Show(string npc)
        {
            Close();
            _npc = npc;
            _hud.GetComponent<Canvas>().enabled=false;
            if (_hud.MenuOpen) _hud.SetMenuOpen(false);
            if (!_cachedWindow) _cachedWindow = CanvasRoot("Bến và chợ",45);
            _window = _cachedWindow;
            UiTransition.Show(_window);
            using var pass = _shop.Begin();
            using (_rowsPass.Begin()) { }
            using (_dialogPass.Begin()) { }
            var shade = Box(_window,"Shade",0,0,0,0,GameUiTheme.Dim);
            shade.rectTransform.anchorMin = Vector2.zero;
            shade.rectTransform.anchorMax = Vector2.one;
            shade.raycastTarget = true;
            if (npc==null || ((npc==_j.Lore.Shop || npc==_j.Lore.Smith) && OriginBag.Served(P)))
            {
                _panels=new CounterPanels(_window,_j,_hud,npc,Close,_rowsPass,_dialogPass);
                return;
            }
            var card = Box(_window,"Panel",0,0,810,610,Night).transform;
            MaPhap.Placeholder.HudFrames.Paint(card.GetComponent<Image>(),_hud.Frames.Wood);
            Label(card,npc,0,265,636,46,28,Amber);
            Action(card,"Close","Đóng",337,265,100,42,Paper,Close);
            _balance = Label(card,"",0,219,760,38,18,Mint);
            _feedback = Label(card,"",0,-265,755,58,18,Amber);
            if (npc == _j.Lore.Shop || npc == _j.Lore.Smith)
            {
                string home = VillageLore.For(P.Element).Name;
                _balance.text = _j.Lore.Name;
                Label(card,$"Ta chỉ bán hàng cho người trong làng.\nCon hãy về {home} để mua nhé.",0,50,738,144,24,Paper);
                Label(card,"Đi đến bến Vân Môn rồi chọn Về quê.",0,-60,740,64,20,Mint);
                Action(card,"OK","Đã hiểu",0,-157,240,54,Amber,Close);
            }
            else Routes(card);
            foreach(var button in card.GetComponentsInChildren<Button>())
                HudLayout.ButtonFace(button.transform,button.name=="Close"?_hud.Frames.Paper:_hud.Frames.Amber);
        }

        private void Routes(Transform card)
        {
            bool pilot = _j.Station && _npc == "Lâm Phong";
            bool unlocked = P.Step == Lesson.Complete;
            _balance.text = pilot ? "Chọn điểm đến   •   Miễn phí" : "Năm tuyến thuyền mây   •   Trạm Vân Môn";
            for (int i=0;i<5;i++)
            {
                var type = (ElementType)i;
                var element = Data.Element(type);
                float y = 157-69*i;
                var row = Box(card,"Route",0,y,750,62,Paper).transform;
                Box(row,"Seal",-338,0,44,44,Color.white,element.Icon).preserveAspect = true;
                string home = type == P.Element ? "  •  Quê nhà" : "";
                Label(row,VillageLore.For(type).Name+home,-114,0,378,54,19,Ink,TextAnchor.MiddleLeft);
                Label(row,element.DisplayName+" • "+OriginBag.Set(type),127,0,192,50,16,Ink);
                if (pilot) Action(row,"Board"+i,"Lên thuyền",296,0,138,46,Amber,()=>Travel(type));
            }
            if (!unlocked) _feedback.text = "Đường chưa an toàn. Trả MQ-02 tại Đạo Sư để mở bến.";
            else if (_j.Station) _feedback.text = pilot ? "Hai quầy chỉ bán cho người cùng quê." : "Gặp hoa tiêu Lâm Phong ở bên phải để lên thuyền.";
            else
            {
                bool guest = P.Element != P.Local;
                Action(card,"Station","Đến Trạm Vân Môn",guest ? -156 : 0,-194,287,54,Amber,()=>Travel(null));
                if (guest) Action(card,"Home","Về quê",156,-194,287,54,Mint,()=>Travel(P.Element));
                _feedback.text = "Miễn phí cả hai chiều";
            }
        }

        private void Travel(ElementType? type)
        {
            if (!_j.Board(type)) _feedback.text = "Chờ hết giao chiến hoặc dừng lướt rồi thử lại.";
        }

    }
}
