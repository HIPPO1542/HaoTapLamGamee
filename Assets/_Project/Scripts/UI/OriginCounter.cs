using MaPhap.Core;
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
        private RectTransform _window;
        private string _npc;
        private Text _feedback, _balance, _capacity;
        private readonly Text[] _equipment = new Text[5], _items = new Text[OriginBag.Maximum];
        private readonly Text[] _gearTitles = new Text[5], _numbers = new Text[OriginBag.Maximum];
        private readonly Image[] _symbols = new Image[OriginBag.Maximum];
        private static readonly string[] GearLabels = { "Áo", "Quần", "Găng", "Giày", "Ngọc Tinh Cầu" };
        private readonly int[] _ids = new int[OriginBag.Maximum];
        private readonly bool[] _special = new bool[OriginBag.Maximum];
        private RectTransform _bag;
        private int _rows;
        private readonly Text[] _limits = new Text[2];
        private OriginProfile P => _j.Profile;
        private OriginSettings Data => _j.Data;
        public bool Open => _window != null;

        public void Bind(OriginJourney journey, HudController hud)
        {
            _j = journey;
            _hud = hud;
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
                if (name.StartsWith("Equipment_") && int.TryParse(name.Substring(10),out int slot) && slot < 5)
                {
                    _equipment[slot] = child.Find("State").GetComponent<Text>();
                    _gearTitles[slot] = child.Find("Item").GetComponent<Text>();
                    Click(child, () => Use(OriginBag.GearId(P.Element,slot),false));
                }
            }
        }

        private void BindSlot(RectTransform child,int row)
        {
            var cell=child.Find("Cell");
            _numbers[row]=cell.Find("Index").GetComponent<Text>();
            _symbols[row]=Box(cell,"Symbol",0,0,43,43,Color.white);
            _symbols[row].preserveAspect=true;
            _items[row] = Label(child,"",30,0,364,54,16,Ink,TextAnchor.MiddleLeft);
            Click(child, () => Use(_ids[row],true,_special[row]));
        }

        private void ExpandBag(int size)
        {
            while (_rows < size)
            {
                var last = (RectTransform)_bag.Find("BagSlot_"+(_rows-1));
                var row = Instantiate(last,_bag);
                row.name = "BagSlot_"+_rows;
                row.anchoredPosition = last.anchoredPosition+Vector2.down*62;
                _bag.sizeDelta += Vector2.up*62;
                int index = _rows++;
                _numbers[index] = row.Find("Cell/Index").GetComponent<Text>();
                _numbers[index].text = (index+1).ToString();
                _symbols[index] = row.Find("Cell/Symbol").GetComponent<Image>();
                _items[index] = row.Find("Label").GetComponent<Text>();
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
            ExpandBag(bag.Size);
            int row = 0;
            for (int slot=0;slot<5;slot++)
            {
                int id = OriginBag.GearId(P.Element,slot);
                _gearTitles[slot].text=bag.Worn[slot] ? bag.Label(id,(bag.StoredMask & (1 << slot)) == 0) : GearLabels[slot];
                _equipment[slot].text = bag.Worn[slot] ? OriginBag.Detail(id,Data,bag.Upgraded(slot))+" • Tháo" : "Chưa trang bị";
            }
            for (int id=0;id<=OriginBag.BoundOrb;id++)
            {
                int stack = id<=OriginBag.Orb ? 1 : 99;
                for (int n=bag.Count(P,id); n>0 && row<_rows; n-=stack)
                {
                    string hint = id<=OriginBag.Orb ? " • Mặc" : id is OriginBag.Potion or OriginBag.Fruit ? " • Dùng" : "";
                    bool special = id < OriginBag.Orb && id/4 == (int)P.Element &&
                        (bag.StoredMask & (1 << (id%4))) != 0 && n == bag.Count(P,id);
                    _special[row] = special;
                    _ids[row] = id;
                    _numbers[row].enabled=false;
                    _symbols[row].enabled=true;
                    _symbols[row].sprite=_hud.Icons[ItemIcon(id)];
                    _items[row++].text = $"{bag.Label(id,special)}  ×{Mathf.Min(n,stack)}{hint}\n{OriginBag.Detail(id,Data,special && (bag.UpgradedMask & (1 << (id%4))) != 0)}";
                }
            }
            _capacity.text = $"Túi đồ     {row} / {bag.Size} ô";
            while (row<_rows)
            {
                _ids[row] = -1;
                _numbers[row].enabled=true;
                _symbols[row].enabled=false;
                _items[row++].text = "";
            }
        }

        private static HudIcon ItemIcon(int id) => id switch
        {
            < OriginBag.Orb => HudIcon.Coat + id%4,
            OriginBag.Orb => HudIcon.Orb,
            OriginBag.Potion => HudIcon.Potion,
            OriginBag.Fruit => HudIcon.Fruit,
            OriginBag.Hammer or 28 => HudIcon.Hammer,
            _ => HudIcon.Gem
        };

        public void Close()
        {
            if (!Open) return;
            _window.gameObject.SetActive(false);
            Destroy(_window.gameObject);
            _window = null;
        }

        private void Update()
        {
            if (Open && (!_j.Available || _j.ActionText()!=_npc)) Close();
        }

        public void Show(string npc)
        {
            Close();
            _npc = npc;
            _window = CanvasRoot("Bến và chợ",45);
            var shade = Box(_window,"Shade",0,0,0,0,new Color(0.02f,0.06f,0.1f,0.66f));
            shade.rectTransform.anchorMin = Vector2.zero;
            shade.rectTransform.anchorMax = Vector2.one;
            shade.raycastTarget = true;
            Box(_window,"Border",0,0,816,616,Amber);
            var card = Box(_window,"Panel",0,0,810,610,Night).transform;
            Label(card,npc,0,265,636,46,28,Amber);
            Action(card,"Close","Đóng",337,265,100,42,Paper,Close);
            _balance = Label(card,"",0,219,760,38,18,Mint);
            _feedback = Label(card,"",0,-265,755,58,18,Amber);
            if (npc == _j.Lore.Shop || npc == _j.Lore.Smith)
            {
                if (!OriginBag.Served(P))
                {
                    string home = VillageLore.For(P.Element).Name;
                    _balance.text = _j.Lore.Name;
                    Label(card,$"Ta chỉ bán hàng cho người trong làng.\nCon hãy về {home} để mua nhé.",0,50,738,144,24,Paper);
                    Label(card,"Đi đến bến Vân Môn rồi chọn Về quê.",0,-60,740,64,20,Mint);
                    Action(card,"OK","Đã hiểu",0,-157,240,54,Amber,Close);
                    return;
                }
                Shop(card,npc == _j.Lore.Smith);
            }
            else Routes(card);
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

        private void Shop(Transform card, bool smith)
        {
            int count = smith ? 4 : 7;
            for (int i=0;i<count;i++)
            {
                int id = smith ? OriginBag.GearId(P.Element,i) : OriginBag.Orb+i;
                var row = Box(card,"Product"+id,0,164-i*59,750,55,Paper).transform;
                Label(row,OriginBag.Name(id),-251,0,222,48,17,Ink,TextAnchor.MiddleLeft);
                var detail = Label(row,OriginBag.Detail(id,Data),-35,0,229,49,15,Ink,TextAnchor.MiddleLeft);
                if (id>=OriginBag.Guard)
                {
                    _limits[id-OriginBag.Guard] = detail;
                    Action(row,"Crystal",Data.CrystalPrice(id)+" TT",142,0,100,43,Mint,()=>Purchase(id,true));
                }
                Action(row,"Gold",$"{Data.Price(id):N0} Vàng",284,0,164,43,Amber,()=>Purchase(id,false));
            }
            if (smith && P.Step == Lesson.Complete && P.Quests.Stage == Chapter.Forge)
            {
                Label(card,$"MQ-04 • Mạt đồng dính trên nanh này! Ta sẽ giúp con rèn đồ.\nPhiếu bù món thiếu • {Data.PracticeStones} đá và {Data.PracticeFee:N0} Vàng được tài trợ • {Data.PracticeChance}% lên +1",
                    0,-91,750,78,18,Mint);
                Action(card,"PracticeSet","Mặc bộ thực hành",-240,-175,231,54,Amber,()=>Train(-1));
                Action(card,"PracticeGloves","Rèn găng +1",0,-175,214,54,Mint,()=>Train(2));
                Action(card,"PracticeBoots","Rèn giày +1",240,-175,214,54,Mint,()=>Train(3));
            }
            else if (smith)
                Label(card,"Trang bị cấp 1   •   +0   •   0 sao\nMở Hành trang và bấm vào món vừa mua để mặc.",0,-131,720,88,19,Paper);
            _feedback.text = smith ? "Bấm giá để mua một món." : "TT là Tinh Thạch. Mua bằng TT sẽ khóa vật phẩm.";
            Balance();
        }

        private void Train(int slot)
        {
            _feedback.text = _j.Forge(slot);
            Balance();
        }

        private void Balance()
        {
            _balance.text = $"{_j.Lore.Name}    •    {_j.Gold:N0} Vàng    •    {P.Crystals} TT    •    Túi {P.Inventory.Used(P)}/{P.Inventory.Size}";
            for (int i=0;i<2;i++)
            {
                if (_limits[i] == null || _npc != _j.Lore.Shop) continue;
                int id = OriginBag.Guard+i;
                _limits[i].text = $"{OriginBag.Detail(id,Data)}\nVàng hôm nay {P.Inventory.BoughtToday(id,OriginJourney.Now)}/{Data.Limit(id)}";
            }
        }

        private void Purchase(int id, bool crystal)
        {
            string error = _j.Buy(id,crystal);
            _feedback.text = error ?? "Đã mua " + OriginBag.Name(crystal ? id+2 : id) + ".";
            Balance();
        }
    }
}
