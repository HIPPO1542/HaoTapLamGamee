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
        private RectTransform _root;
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
        internal static readonly string[] Stage={"Ấu Thú","Linh Thú","Huyền Thú","Thần Thú"};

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
            if(!_root)
            {
                _root=CanvasRoot("LinhThu",180);
                Box(_root,"Veil",0,0,5000,5000,new Color(0,0,0,.58f)).raycastTarget=true;
                Box(_root,"Border",0,0,882,622,Amber);
                Box(_root,"Paper",0,0,876,616,Night);
                _status=Label(_root,"",0,251,715,80,22,Paper);
                _feedback=Label(_root,"",0,-275,836,42,18,Amber);
                Action(_root,"Close","Đóng",378,265,96,44,Amber,Close);
                for(int i=0;i<Tabs.Length;i++)
                {
                    int n=i;
                    Action(_root,"Tab"+i,Tabs[i],(i-2.5f)*140,176,136,46,Paper,()=>Open(n));
                }
            }
            _tab=tab;
            _confirm=0;
            _message="";
            Draw();
        }

        private void OnDestroy() { if(_root) Destroy(_root.gameObject); }
        private void Close()
        {
            if(_root) { _root.gameObject.SetActive(false); Destroy(_root.gameObject); _root=null; }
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
            if(!_hud.MenuOpen || _j.Stats.IsDead || MapTravel.Busy) { Close(); return; }
            if(Time.unscaledTime<_next) return;
            _next=Time.unscaledTime+.3f;
            Header();
        }

        private void Header()
        {
            _status.text=Pet.Owned?
                $"{Pet.Name}  •  {(Actor && Actor.VisualStage != Pet.Stage ? "Dáng thử " + Stage[Actor.VisualStage] : Stage[Pet.Stage])} hệ {Element[(int)Pet.Element]}   /   {Tabs[_tab]}\nHP {Pet.Hp:N0}/{Pet.Total(0):N0}    KI {Pet.Ki:N0}/{Pet.Total(1):N0}    TL {Pet.TL:N0}    TN {Pet.TN:N0}":
                "TỨ ĐẠI LINH THÚ    /    "+Tabs[_tab]+"\nSăn Huyền Thú Thức Tỉnh ở Cụm 2–4";
            _feedback.text=string.IsNullOrEmpty(_message)?$"Khu {P.Zone}   •   {H.Offers.Count} khế ước mới   •   {H.Bones} Linh Cốt   •   {_j.Gold:N0} vàng":_message;
        }

        private void Row(string text,float y,float x=0,float w=800) =>
            Label(_page,text,x,y,w,48,20,Ink);
        private void Key(string title,float x,float y,float width,System.Action click,bool active=false)
        {
            Action(_page,"Lệnh",title,x,y,width,44,active?Mint:Amber,()=>
            {
                if(!_root || MapTravel.Busy) return;
                _message="";
                click();
                if(_root) { _j.Save(); Draw(); }
            });
        }

        private void Draw()
        {
            if(_page) { _page.gameObject.SetActive(false); Destroy(_page.gameObject); }
            _page=Box(_root,"Body",0,-50,840,390,Paper).transform;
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
        private void General()
        {
            for(int i=0;i<5;i++)
            {
                int n=i;
                float y=153-i*48;
                Row($"{Stats[i]}   {Pet.Total(i):N0}",y,-300,195);
                Key(_amount==int.MaxValue?"Tối đa":"+"+_amount,-144,y,100,()=>
                {
                    if(Pet.Buy(n,_amount)==0) _message="Thiếu TN hoặc đã đạt trần";
                    else Actor?.Refresh();
                });
            }
            Key("Số lần  "+(_amount==int.MaxValue?"Max":_amount),-295,-108,190,
                ()=>_amount=_amount switch {1=>10,10=>100,100=>int.MaxValue,_=>1});
            Key(Plan[Pet.Plan],-295,-160,190,()=>Pet.Plan=(Pet.Plan+1)%5);
            for(int i=0;i<4;i++)
            {
                int n=i;
                Key(Mode[i],45+i%2*238,146-i/2*54,224,()=>
                {
                    if(P.Inventory.ActiveContract==0) P.Inventory.TogglePet(OriginBag.AwakenedContract);
                    Pet.Mode=n;
                    _j.SyncPet();
                },Pet.Mode==i && P.Inventory.ActiveContract!=0);
            }
            Key(P.Inventory.ActiveContract==0?"Gọi Pet":"Về nhà",45,36,224,()=>
            {
                P.Inventory.TogglePet(OriginBag.AwakenedContract);
                _j.SyncPet();
            });
            Key(Actor && Actor.Fused?"Tách":"Nhập Thể • "+(Pet.Link+1),283,36,224,()=>
                _message=Actor && Actor.enabled?Actor.ToggleFusion():"Cần gọi Pet trước");
            Row(Pet.ReviveAt>BossHunt.Now?$"Hồi sinh sau {Pet.ReviveAt-BossHunt.Now}s":
                $"Chuyển {R.transfer[Pet.Link]}%  •  Hồi nhập {System.Math.Max(0,H.FusionNext-BossHunt.Now)}s",-15,155,485);
            for(int i=0;i<4;i++)
            {
                int k=i;
                Key(Food[k]+" ×"+H.Food[k],45+k%2*238,-67-k/2*49,224,()=>
                { if(!Actor || !Actor.Eat(k)) _message="Chưa thể dùng"; });
            }
            Key("Tự ăn  "+Pet.Diet+"%",55,-164,235,()=>Pet.Diet=(Pet.Diet+20)%100);
            Key("Tuyệt kỹ",286,-164,210,()=>{ if(Actor) Actor.Order(); });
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
            Row("Khu "+P.Zone+"   •   Tối đa "+HiddenMaps.ZoneCapacity+" người mỗi khu",132);
            for(int i=0;i<HiddenMaps.Zones;i++)
            {
                int z=i+1;
                Key("Khu "+z,(i%5-2)*151,50-i/5*64,142,()=>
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
                "Boss Trùm    04h   •   12h   •   20h",-108);
            Row("Thức tỉnh tự nhiên    23h – 01h",-154);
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
