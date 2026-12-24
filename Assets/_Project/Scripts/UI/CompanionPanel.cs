using MaPhap.Core;
using MaPhap.Player;
using MaPhap.World;
using UnityEngine;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    public sealed class CompanionPanel : MonoBehaviour
    {
        private OriginJourney _j;
        private HudController _hud;
        private RectTransform _root,_cache;
        private PetElementVisuals _preview;
        private readonly UiPass _body = new();
        private readonly Image[] _tabs = new Image[6];
        private Image _growth;
        private Text _power;
        private long _shownPower=-1;
        private int _stage = -1;
        private Transform _page;
        private Text _status,_feedback;
        private Image _shortcut;
        private Text _badge;
        private float _nextIcon;
        private int _tab,_confirm,_amount=1,_tier=1,_slot;
        private bool _guard;
        private float _next;
        private string _message;
        private OriginProfile P=>_j.Profile;
        private HuntProgress H=>P.Pass;
        private Companion Pet=>H.Pet;
        private ContractPet Actor=>GetComponent<ContractPet>();
        private static CompanionRules R=>CompanionRules.Data;
        private static readonly string[] Tabs={"Đồng hành","Kỹ năng","Trang bị","Luyện thú","Khế ước","Đổi khu"};
        private static readonly string[] Mode={"Đi theo","Bảo vệ","Tấn công","Luyện tập"};
        private static readonly string[] Stats={"HP","KI","Công lực","Giáp","Chí mạng"};
        private static readonly string[] Plan={"Thủ công","Tấn công","Phòng thủ","Hỗ trợ","Cân bằng"};
        private static readonly string[] Gear={"Nanh • Vuốt","Giáp lưng","Mào • Sừng","Linh hạch"};
        private static readonly string[] Food={"Linh Thảo","Linh Quả","Linh Đan","Linh Thực"};
        private static readonly string[] Element={"Kim","Mộc","Thủy","Hỏa","Thổ"};
        internal static readonly string[] Stage={"Ấu Thú","Linh Thú","Huyền Thú","Thức Tỉnh"};

        public void Bind(OriginJourney journey,HudController hud)
        {
            _j=journey;
            _hud=hud;
            var frame=hud.transform.Find("PlayerFrame");
            if(frame)
            {
                _shortcut=Box(frame,"PetAvatar",-124,-29,38,35,Color.white);
                _shortcut.preserveAspect=true;
                _shortcut.raycastTarget=true;
                var button=_shortcut.gameObject.AddComponent<Button>();
                button.targetGraphic=_shortcut;
                button.onClick.AddListener(()=>Open(H.Offers.Count>0 || !Pet.Owned?4:0));
                _badge=Label(_shortcut.transform,"!",14,13,22,26,20,Amber);
                _shortcut.gameObject.SetActive(false);
            }
            var menu=hud.transform.Find("MenuPanel/Win_ChucNang");
            var pet=Action(menu,"LinhThu","Linh Thú",106,-129,202,53,Amber,()=>Open(H.Offers.Count>0?4:0));
            Box(pet.transform,"Orb",-75,0,27,27,Color.white,hud.Icons[HudIcon.Orb]);
            HudLayout.ButtonFace(pet.transform,hud.Frames.Paper);
            var gate=menu.Find("Entry_2");
            if(gate)
            {
                var button=gate.GetComponent<Button>() ?? gate.gameObject.AddComponent<Button>();
                button.targetGraphic=gate.GetComponent<Image>();
                if(button.targetGraphic) button.targetGraphic.raycastTarget=true;
                gate.Find("Label").GetComponent<Text>().text="Đổi khu";
                gate.Find("State").GetComponent<Text>().text="Khu "+P.Zone;
                button.onClick.AddListener(()=>Open(5));
            }
        }

        public void Open(int tab)
        {
            if(MapTravel.Busy || _j.Stats.IsDead) return;
            if(!_hud.MenuOpen) _hud.SetMenuOpen(true);
            if(!_cache)
            {
                _cache=_root=CanvasRoot("LinhThu",180);
                Box(_root,"Veil",0,0,5000,5000,GameUiTheme.Dim).raycastTarget=true;
                Placeholder.HudFrames.Paint(Box(_root,"Paper",0,0,884,624,Night),GameUiTheme.Frame);
                _status=Label(_root,"",0,251,715,80,22,Paper);
                _feedback=Label(_root,"",0,-275,836,42,18,Amber);
                Action(_root,"Close","Đóng",378,265,96,44,Amber,Close);
                for(int i=0;i<Tabs.Length;i++)
                {
                    int n=i;
                    _tabs[i]=Action(_root,"Tab"+i,Tabs[i],(i-2.5f)*140,176,136,46,Paper,()=>Open(n)).image;
                }
            }
            if (!_root || !_root.gameObject.activeSelf) _root=_cache;
            if (!_hud.OwnsModal(_root)) _hud.OwnModal(_root);
            _tab=tab;
            _confirm=0;
            _message="";
            Draw();
        }

        private void OnDestroy() { if(_cache) Destroy(_cache.gameObject); }
        private void Close()
        {
            if(_root) _root=null;
            if(_hud) _hud.SetMenuOpen(false);
        }
        private void Update()
        {
            if(_shortcut && Time.unscaledTime>=_nextIcon)
            {
                _nextIcon=Time.unscaledTime+.25f;
                bool available=H.Offers.Count>0 || P.Inventory.OwnsPet(OriginBag.AwakenedContract);
                _shortcut.gameObject.SetActive(available);
                if(available)
                {
                    var pet=H.Offers.Count>0?H.Offers[0]:Pet;
                    _shortcut.sprite=Placeholder.BeastArt.Frames(pet.Species,Actor ? Actor.VisualStage : pet.Stage)[0];
                    _badge.enabled=H.Offers.Count>0 || !Pet.Owned;
                }
            }
            if(!_root) return;
            if(!_hud.OwnsModal(_root)) { _root=null; return; }
            if(!_hud.MenuOpen || _j.Stats.IsDead || MapTravel.Busy) { Close(); return; }
            if(Time.unscaledTime<_next) return;
            _next=Time.unscaledTime+.3f;
            if (_tab==0 && Pet.Owned && _stage!=Pet.Stage) { Draw(); return; }
            if (_tab==0 && _growth && Pet.Owned) Growth();
            Header();
        }

        private void Header()
        {
            if (_tab==5)
            {
                _status.text="ĐỔI KHU    •    "+_hud.MapName;
                _feedback.text=string.IsNullOrEmpty(_message)?"Chọn một khu để di chuyển":_message;
                return;
            }
            _status.text=Pet.Owned?
                $"{Pet.Name}  •  {(Actor && Actor.VisualStage != Pet.Stage ? "Dáng thử " + Stage[Actor.VisualStage] : Stage[Pet.Stage])} hệ {Element[(int)Pet.Element]}   /   {Tabs[_tab]}\nHP {Pet.Hp:N0}/{Pet.Total(0):N0}    KI {Pet.Ki:N0}/{Pet.Total(1):N0}    TL {Pet.TL:N0}    TN {Pet.TN:N0}":
                "TỨ ĐẠI LINH THÚ    /    "+Tabs[_tab]+"\nSăn Huyền Thú Thức Tỉnh ở Cụm 2–4";
            _feedback.text=string.IsNullOrEmpty(_message)?$"Khu {P.Zone}   •   {H.Offers.Count} khế ước mới   •   {H.Bones} Linh Cốt   •   {_j.Gold:N0} vàng":_message;
        }

        private void Row(string text,float y,float x=0,float w=800) =>
            Label(_page,text,x,y,w,48,20,Ink);
        private void Key(string title,float x,float y,float width,System.Action click,bool active=false)
        {
            Action(_page,"Lệnh",title,x,y,width,44,active?Amber:Paper,()=>
            {
                if(!_root || MapTravel.Busy) return;
                _message="";
                click();
                if(_root) { _j.Save(); Draw(); }
            });
        }

        private void Draw()
        {
            for(int i=0;i<_tabs.Length;i++) _tabs[i].sprite=_tab==i?GameUiTheme.Active:GameUiTheme.Normal;
            if(!_preview)
                _preview=Box(_root,"Live",0,-10,184,174,Color.clear).gameObject.AddComponent<PetElementVisuals>();
            _preview.gameObject.SetActive(_tab==0 && Pet.Owned);
            if(_preview.gameObject.activeSelf) _preview.Bind(Pet.Species,Actor ? Actor.VisualStage : Pet.Stage,(int)Pet.Element);
            using var pass=_body.Begin();
            bool zones=_tab==5;
            var background=(RectTransform)_root.Find("Paper");
            background.sizeDelta=new Vector2(884,zones?476:624);
            _status.rectTransform.anchoredPosition=new Vector2(-30,zones?196:251);
            _feedback.rectTransform.anchoredPosition=new Vector2(0,zones?-204:-275);
            ((RectTransform)_root.Find("Close")).anchoredPosition=new Vector2(378,zones?196:265);
            foreach (var tab in _tabs)
                tab.rectTransform.anchoredPosition=new Vector2(tab.rectTransform.anchoredPosition.x,zones?132:176);
            _page=Box(_root,"Body",0,zones?-37:-50,840,zones?264:390,Paper).transform;
            Placeholder.HudFrames.Paint(_page.GetComponent<Image>(),GameUiTheme.Parchment);
            _preview.transform.SetAsLastSibling();
            Header();
            if(_tab==5) Zones();
            else if(_tab==4) Offers();
            else if(_tab==3) Missions();
            else if(!Pet.Owned)
            {
                Row("Đưa thú non xuống dưới 20% HP mười lần. Đợi hồi đến 90% giữa các lượt.",95);
                Row("Giết thú non không có thưởng. Từ 23h đến 01h có thêm đợt tự thức tỉnh.",35);
                Row("Kết liễu dạng thức tỉnh để nhận khế ước. Xem nhiệm vụ ở Luyện thú.",-25);
                Key("Xem khế ước",0,-108,280,()=>Open(4));
            }
            else if(_tab==0) General();
            else if(_tab==1) Skills();
            else Equipment();
        }

        private void Growth()
        {
            if (_shownPower==Pet.TL) return;
            _shownPower=Pet.TL;
            _power.text="TL   "+NumberFormat.Short(Pet.TL);
            int stage=Pet.Stage;
            long start=R.power[stage];
            long end=R.power[Mathf.Min(3,stage+1)];
            float f=end<=start?1:Mathf.Clamp01((float)(Pet.TL-start)/(end-start));
            _growth.rectTransform.anchorMax=new Vector2(f,1);
        }
        private void General()
        {
            _stage=Pet.Stage;
            var stage=Actor?Actor.VisualStage:Pet.Stage;
            Placeholder.HudFrames.Paint(Box(_page,"Sanctum",0,54,336,250,Night),GameUiTheme.Frame);
            Box(_page,"Element",-129,151,35,35,Color.white,_j.Data.Element(Pet.Element).Icon);
            Label(_page,Stage[stage]+"  •  "+Element[(int)Pet.Element],9,151,216,38,21,Amber);
            var meter=Box(_page,"Power",0,-48,300,26,Night);
            _growth=Box(meter.transform,"Progress",0,0,0,0,GameUiTheme.Power);
            _growth.rectTransform.anchorMin=Vector2.zero;
            _power=Label(meter.transform,"",0,0,288,26,16,Paper);
            _shownPower=-1;
            Growth();
            for(int i=0;i<5;i++)
            {
                int n=i;
                float y=152-i*50;
                Row($"{Stats[i]}  {NumberFormat.Short(Pet.Total(i))}",y,-338,146);
                Key(_amount==int.MaxValue?"Max":"+"+_amount,-215,y,72,()=>
                {
                    if(Pet.Buy(n,_amount)==0) _message="Thiếu TN hoặc đã đạt trần";
                    else Actor?.Refresh();
                });
            }
            Key("Số lần  "+(_amount==int.MaxValue?"Max":_amount),-294,-99,216,
                ()=>_amount=_amount switch {1=>10,10=>100,100=>int.MaxValue,_=>1});
            Key(Plan[Pet.Plan],-294,-153,216,()=>Pet.Plan=(Pet.Plan+1)%5);
            for(int i=0;i<4;i++)
            {
                int k=i;
                float x=i%2==0?-131:131;
                var gear=Action(_page,"Gear"+i,"",x,92-i/2*73,50,55,Paper,()=>{ _slot=k; Open(2); });
                var symbol=Box(gear.transform,"GearIcon",0,5,32,32,Color.white,_hud.Icons[HudIcon.Coat+i]);
                if(Pet.Gear[i]==0) symbol.color=GameUiTheme.MutedInk;
                Label(gear.transform,Pet.Gear[i]>0?"+"+Pet.Plus[i]:"—",0,-18,47,18,15,Ink);
                var skill=Action(_page,"Move"+i,"",(i-1.5f)*81,-111,74,64,Paper,()=>Open(1));
                var icon=Box(skill.transform,"Glyph",0,8,38,38,Color.white,_hud.Frames.Skill((int)Pet.Element*5+i));
                if(i>Pet.Stage) icon.color=GameUiTheme.MutedInk;
                Label(skill.transform,i>Pet.Stage?"Khóa":"Cấp "+Pet.Level(i)+"/7",0,-20,68,22,15,Ink);
                Key(Food[k]+" ×"+H.Food[k],237+k%2*112,-46-k/2*50,108,()=>
                { if(!Actor || !Actor.Eat(k)) _message="Chưa thể dùng"; });
            }
            Row(Pet.ReviveAt>BossHunt.Now?$"Hồi sinh sau {Pet.ReviveAt-BossHunt.Now}s":
                $"Chuyển {R.transfer[Pet.Link]}%   •   Hồi nhập {System.Math.Max(0,H.FusionNext-BossHunt.Now)}s",-167,0,340);
            for(int i=0;i<4;i++)
            {
                int n=i;
                Key(i==0?"Đồng Hành":i==2?"Chiến Đấu":Mode[i],237+i%2*112,152-i/2*49,108,()=>
                {
                    if(P.Inventory.ActiveContract==0) P.Inventory.TogglePet(OriginBag.AwakenedContract);
                    Pet.Mode=n;
                    _j.SyncPet();
                },Pet.Mode==i && P.Inventory.ActiveContract!=0);
            }
            Key(P.Inventory.ActiveContract==0?"Gọi Pet":"Về nhà",237,54,108,()=>
            {
                P.Inventory.TogglePet(OriginBag.AwakenedContract);
                _j.SyncPet();
            });
            Key(Actor && Actor.Fused?"Tách":"Nhập Thể",349,54,108,()=>
                _message=Actor && Actor.enabled?Actor.ToggleFusion():"Cần gọi Pet trước",Actor && Actor.Fused);
            Key("Tự ăn  "+Pet.Diet+"%",293,4,220,()=>Pet.Diet=(Pet.Diet+20)%100);
            Key("Tuyệt kỹ",293,-151,220,()=>{ if(Actor) Actor.Order(); });
        }

        private void Skills()
        {
            for(int i=0;i<4;i++)
            {
                int lv=Pet.Level(i);
                Row((i+1)+".  "+Pet.Move(i),137-i*68,-232,300);
                Row(i>Pet.Stage?$"Cần {R.power[i]:N0} TL":$"Cấp {lv}   •   "+(lv==7?"Tối đa":$"{Pet.Points[i]}/{R.levels[lv]} thông thạo"),137-i*68,160,450);
            }
            Row("Kỹ năng 2 và nội tại chỉ mở một lần. Muốn đổi phải săn Pet mới.",-117);
            Key(Pet.AutoSpecial?"Tự dùng tuyệt kỹ":"Giữ tuyệt kỹ",0,-162,360,()=>Pet.AutoSpecial=!Pet.AutoSpecial);
        }

        private void Offers()
        {
            if(!Pet.Owned && P.Inventory.OwnsPet(OriginBag.AwakenedContract))
            {
                Row("Khế ước cũ • Chọn một loài miễn phí một lần",98);
                for(int i=0;i<4;i++)
                {
                    int k=i;
                    Key(R.names[i],(k-1.5f)*201,0,190,()=>
                    {
                        H.Pet=Companion.Roll(k,new System.Random());
                        if(P.Inventory.ActiveContract==0) P.Inventory.TogglePet(OriginBag.AwakenedContract);
                        _j.SyncPet();
                    });
                }
                return;
            }
            if(H.Offers.Count==0) { Row("Chưa có khế ước mới",20); return; }
            string Summary(Companion p)=>p.Name+" • "+Element[(int)p.Element]+"    "+string.Join("   /   ",p.Base);
            Row("HP   /   KI   /   Công   /   Giáp   /   Chí mạng",140);
            Row("Mới     "+Summary(H.Offers[0]),82);
            Row(Pet.Owned?"Đang nuôi     "+Summary(Pet):"Chưa có Linh Thú",26);
            Row(Pet.Owned?"Thay Pet sẽ mất Pet cũ, TL, TN, chiêu và thông thạo. Trang bị được cất lại.":"Hai kỹ năng ngẫu nhiên sẽ mở khi đủ TL.",-38);
            Key(!Pet.Owned?"Nhận Pet":_confirm==0?"Thay Pet":_confirm==1?"Xác nhận lần 1":"Xác nhận lần cuối",-178,-130,320,()=>
            {
                if(Pet.Owned && ++_confirm<3) return;
                if(Actor && Actor.Fused) Actor.ToggleFusion();
                H.Decide(P,true);
                _j.SyncPet();
                Open(0);
            });
            if(Pet.Owned) Key("Giữ Pet và lấy rương",175,-130,320,()=>{ H.Decide(P,false); _confirm=0; });
        }

        private void Zones()
        {
            Row("Khu "+P.Zone+"   •   Tối đa "+HiddenMaps.ZoneCapacity+" người mỗi khu",104);
            for(int i=0;i<HiddenMaps.Zones;i++)
            {
                int z=i+1;
                Key("Khu "+z,(i%5-2)*151,50-i/5*52,142,()=>
                {
                    if(P.Zone==z) return;
                    if(MapTravel.Go(GetComponent<PlayerMotor2D>(),_j.Here,zone:z))
                    {
                        _hud.transform.Find("MenuPanel/Win_ChucNang/Entry_2/State").GetComponent<Text>().text="Khu "+z;
                        Close();
                    }
                    else _message="Không thể đổi khu. Kiểm tra điều kiện vào map.";
                },P.Zone==z);
            }
            long window=BossHunt.Current;
            Row(window>0 && !BossHunt.Killed(window)?BossHunt.Pick(window).title+" • Khu "+BossHunt.Zone(window):
                "Boss Trùm    04h   •   12h   •   20h",-58);
            Row("Thức tỉnh tự nhiên    23h – 01h",-99);
        }

        private void Missions()
        {
            string name=_j.Here;
            Row("Vân Chi   •   "+(H.Returned?"Đã trả":H.Rubbing?"Đã chà bản khắc":H.Paper?"Tới Tàn Tích quê nhà":"Nhận giấy than tại Trạm"),148,-117,540);
            Key("Ngoại truyện",273,148,226,()=>
            {
                if(H.Returned) return;
                if(_j.Station && P.Step==Lesson.Complete && P.Quests.Stage>=Chapter.Forge)
                {
                    if(H.Rubbing) H.Returned=true;
                    else H.Paper=true;
                }
                else if(name=="Map_TanTich" && H.Allows(name,P.Local,P.Element)) H.Rubbing=true;
                else _message="Gặp Vân Chi tại trạm sau MQ-03 hoặc chà bản khắc trong Tàn Tích";
            });
            Row(H.Reported?"MQ-12  •  Đã mở Cầu Đá":H.Cave?
                $"MQ-12    Cua {H.Crabs}/10   Dơi {H.Bats}/40   Thủ Lĩnh {(H.Leader?1:0)}/1":"Trình Khải   •   Thác Bạc   •   200 triệu TL",88,-117,540);
            Key(H.Ready?"Trả MQ-12":"Nhận MQ-12",273,88,226,()=>
            {
                if(H.Reported) return;
                if(!_j.Town || _j.Stats.TinhLuc<200000000 || !P.CanEnterClusterTwo)
                { _message="Tới Thác Bạc khi đủ 200 triệu TL"; return; }
                if(!H.Cave) { H.Cave=true; _message="Đã nhận MQ-12 • Tới Chân Thác Bạc và vào động"; }
                else if(H.Ready)
                {
                    H.Reported=true;
                    _j.Stats.GainTinh(8000000);
                    GetComponent<PlayerWallet>().Add(12000);
                    P.Crystals+=3;
                }
                else _message="Vào Động Sau Thác từ Chân Thác Bạc";
            });
            Row(H.Training switch {0=>"Dã Lang  •  Học khế ước tại Cầu Đá",1=>"KT-02  •  Thu phục một Pet rồi về gặp Dã Lang",3=>$"KT-03   •   Hạ {H.Kills}/50 quái rồi thử Nhập Thể",_=>"Đã mở Nhập Thể"},26,-117,540);
            Key("Dã Lang",273,26,226,()=>
            {
                if(name!="Map_W13" || !H.Reported) { _message="Tới Pháo Đài Cầu Đá sau MQ-12"; return; }
                H.Bridge=true;
                if(H.Training==0) {H.Training=1; _message="Đã học khế ước • Gặp Dã Lang khi có Pet";}
                else if(H.Training==1 && Pet.Owned) H.Training=3;
            });
            Row("Phần thưởng săn Huyền Thú",-45);
            Key("Top 1 ×"+H.Champion,-260,-120,238,()=>Reward(0));
            Key("Tham gia ×"+H.Participation,0,-120,238,()=>Reward(1));
            Key("Linh Thú ×"+H.Chests,260,-120,238,()=>Reward(2));
        }

        private void Reward(int index)
        {
            if(index==0 && H.Champion<=0 || index==1 && H.Participation<=0 || index==2 && H.Chests<=0) return;
            var bag=P.Inventory;
            int id=index==0?Random.Range(33,42):Random.Range(22,25);
            if(index!=2)
            {
                if(!bag.GiveDrop(P,id)) { _message="Túi đầy";return; }
                if(index==0 && !bag.GiveDrop(P,OriginBag.Guard))
                {
                    // Hoàn viên đã cấp khi không đủ chỗ cho toàn bộ phần thưởng.
                    bag.UndoGem(id);
                    _message="Cần thêm chỗ trống";
                    return;
                }
            }
            if(index==0) H.Champion--;
            else if(index==1) H.Participation--;
            else H.Chests--;
            int n=index==0?Random.Range(3,6):Random.Range(1,3);
            H.Bones+=n;
            H.Food[Random.Range(0,4)]++;
            GetComponent<PlayerWallet>().Add(R.reward[index]);
            _message=$"+{n} Linh Cốt • +{R.reward[index]} vàng • Thức ăn";
            if(index!=2 && Random.Range(0,100)<(index==0?20:5))
            {
                H.Store(Random.Range(0,4),Random.Range(1,4));
                _message+=" • Trang bị thú";
            }
        }

        private void Equipment()
        {
            for(int i=0;i<4;i++)
            {
                int k=i;
                int tier=Pet.Gear[i];
                Key(Gear[i]+(tier==0?"  —":$"   B{tier} +{Pet.Plus[i]}"),-243,148-i*54,302,()=>_slot=k,i==_slot);
                Key("Cất", -28,148-i*54,95,()=>{H.Swap(k,0);Actor?.Refresh();});
            }
            for(int i=1;i<=3;i++)
            {
                int t=i;
                Key($"Bậc {t}  ×{H.Stored[(t-1)*4+_slot]}",92+(i-1)*127,148,120,()=>_tier=t,_tier==t);
            }
            Key("Mặc đồ đã cất",222,92,356,()=>
            {
                if(!H.Swap(_slot,_tier)) _message="Thiếu đồ hoặc Pet chưa đủ TL";
                else Actor?.Refresh();
            });
            int cost=R.bones[_tier-1], price=R.forgeGold[_tier-1];
            Key($"Đúc • {cost} cốt + {price:N0} vàng",222,37,356,()=>
            {
                if(_j.Here!="Map_W13") { _message="Gặp Dã Lang tại Cầu Đá"; return; }
                if(H.Bones<cost || !GetComponent<PlayerWallet>().Spend(price)) { _message="Không đủ nguyên liệu";return; }
                H.Bones-=cost;
                H.Store(_slot,_tier);
            });
            int b=Pet.Gear[_slot], plus=Pet.Plus[_slot];
            if(b==0 || plus==5) { Row(b==0?"Chọn ô và bậc trang bị":"Đã đạt +5",-106);return; }
            int stone=_slot switch {0=>23,3=>24,_=>22};
            int count=(R.stone[plus]*(b+1)+1)/2;
            int fee=R.gold[plus]*R.multiplier[b-1];
            bool safe=plus>=3 && _guard;
            Row($"+{plus+1}  •  {R.chance[plus]}%    {OriginBag.Name(stone)} ×{count}   {fee:N0} vàng   •   Trượt còn +{(plus>=3 && !safe?plus-1:plus)}",-82);
            if(plus>=3) Key("Bảo vệ • "+(safe?"Bật":"Tắt"),-165,-148,265,()=>_guard=!_guard,safe);
            Key("Cường hóa",160,-148,268,()=>
            {
                var bag=P.Inventory.Counts;
                if(bag[stone]<count || safe && bag[25]==0 || !GetComponent<PlayerWallet>().Spend(fee))
                { _message="Thiếu đá hoặc vàng"; return; }
                bag[stone]-=count;
                if(safe) bag[25]--;
                bool win=Random.Range(0,100)<R.chance[plus];
                Pet.Plus[_slot]+=win?1:plus>=3 && !safe?-1:0;
                _message=win?"Cường hóa thành công":"Cường hóa thất bại";
                Actor?.Refresh();
            });
        }
    }
}
