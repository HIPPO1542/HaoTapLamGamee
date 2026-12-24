using System;
using System.Collections.Generic;
using MaPhap.Core;
using MaPhap.Placeholder;
using MaPhap.World;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    // Hai mép màn hình dành cho danh sách. Khoảng giữa chỉ có hộp xác nhận khi cần.
    internal sealed class CounterPanels
    {
        private readonly OriginJourney _journey;
        private readonly HudController _hud;
        private readonly Transform _root, _left, _right;
        private readonly bool _trade, _smith;
        private readonly UnityAction _close;
        private readonly Dictionary<(int id,bool special),int> _offer=new();
        private long _gold;
        private bool _locked, _second;
        private Button _lock;
        private GameObject _dialog;
        private Text _feedback,_balance,_amount;
        private Image _firstTab,_secondTab;
        private RectTransform _list;
        private readonly UiPass _rowsPass,_dialogPass;
        private readonly Text[] _limits=new Text[2];
        private OriginProfile P => _journey.Profile;
        private OriginBag Bag => P.Inventory;
        private OriginSettings Data => _journey.Data;
        private HudFrames Skin => _hud.Frames;
        private static Color Green => GameUiTheme.GreenInk;
        private static Color Muted => GameUiTheme.MutedInk;

        public CounterPanels(RectTransform root,OriginJourney journey,HudController hud,string npc,UnityAction close,UiPass rows,UiPass dialog)
        {
            _rowsPass=rows; _dialogPass=dialog;
            _root=root;
            _journey=journey;
            _hud=hud;
            _close=close;
            _trade=npc==null;
            _smith=npc==journey.Lore.Smith;
            _left=Panel(false);
            _right=Panel(true);
            if (_trade) Trade();
            else Shop(npc);
            var side=_trade ? _left : _right;
            _firstTab=Key(side,"Items","Hành trang",-104,218,204,48,Skin.Jade,()=>Select(false)).image;
            _secondTab=Key(side,"Other",_trade ? "Bạn đưa" : "Đang mặc",104,218,204,48,Skin.Paper,()=>Select(true)).image;
            _list=Scroll(side);
            Select(false);
            Balance();
        }

        private Transform Panel(bool right)
        {
            var panel=Box(_root,right?"Right":"Left",0,0,428,720,Night).rectTransform;
            HudFrames.Paint(panel.GetComponent<Image>(),Skin.Wood);
            panel.anchorMin=panel.anchorMax=panel.pivot=new Vector2(right?1:0,0.5f);
            Plate(panel,"Paper",0,-53,420,488,Skin.Paper);
            Plate(panel,"Foot",0,-328,424,60,Skin.Wood);
            return panel;
        }

        private Transform Plate(Transform parent,string id,float x,float y,float width,float height,Sprite frame)
        {
            var bg=Box(parent,id,x,y,width,height,Color.white);
            HudFrames.Paint(bg,frame);
            return bg.transform;
        }

        private Button Key(Transform parent,string id,string text,float x,float y,float w,float h,Sprite frame,UnityAction click)
        {
            var button=OriginUi.Action(parent,id,text,x,y,w,h,Paper,click);
            HudLayout.ButtonFace(button.transform,frame);
            button.GetComponentInChildren<Text>().resizeTextMaxSize=GameUiTheme.Body;
            return button;
        }

        private static RectTransform Scroll(Transform side)
        {
            var view=Box(side,"List",0,-53,410,478,Color.clear);
            view.raycastTarget=true;
            if (!view.GetComponent<RectMask2D>()) view.gameObject.AddComponent<RectMask2D>();
            if (!view.TryGetComponent<ScrollRect>(out var area)) area=view.gameObject.AddComponent<ScrollRect>();
            area.viewport=view.rectTransform;
            var list=Box(view.transform,"Content",0,0,410,478,Color.clear).rectTransform;
            list.pivot=list.anchorMin=list.anchorMax=new Vector2(.5f,1);
            area.content=list;
            area.horizontal=false;
            area.scrollSensitivity=48;
            area.movementType=ScrollRect.MovementType.Clamped;
            return list;
        }

        private void Header(Transform side,Sprite portrait,string title,string description,bool close)
        {
            var head=Plate(side,"Header",0,302,422,108,Skin.Wood);
            var ring=Plate(head,"Seal",-156,0,87,87,Skin.Active);
            Box(ring,"Portrait",0,0,78,78,Color.white,portrait).preserveAspect=true;
            Label(head,title,28,22,250,33,22,Amber,TextAnchor.MiddleLeft);
            Label(head,description,44,-15,284,46,16,Paper,TextAnchor.MiddleLeft);
            if (close) Key(head,"Close","×",180,26,46,44,Skin.Amber,_close);
        }

        private void Shop(string npc)
        {
            var portrait=_hud.Icons[_smith?HudIcon.Hammer:HudIcon.Bag];
            foreach(var actor in UnityEngine.Object.FindObjectsByType<NpcIdle>())
                if (actor.name==npc) { portrait=actor.GetComponent<SpriteRenderer>().sprite; break; }
            Header(_left,portrait,npc,
                (_smith?"Thợ rèn":"Chủ tiệm")+"  •  "+_journey.Lore.Name,false);
            Header(_right,Data.Portrait,P.Name,
                $"HP  {NumberFormat.Full(_journey.Stats.Hp)}     KI  {NumberFormat.Full(_journey.Stats.Ki)}\nSức đánh  {NumberFormat.Full(_journey.Stats.CongLuc)}     Giáp  {NumberFormat.Full(_journey.Stats.Giap)}",true);
            Label(_left,_smith ? "Trang bị  •  "+OriginBag.Set(P.Element) : "Vật phẩm và nguyên liệu",0,218,400,46,19,Amber);
            _feedback=Label(_left,"Chọn giá mua hoặc chọn món trong túi để bán.",0,-328,392,48,16,Paper);
            _balance=Label(_right,"",0,-328,394,48,16,Amber);
            int count=_smith?4:7;
            for (int i=0;i<count;i++)
            {
                int id=_smith ? OriginBag.GearId(P.Element,i) : OriginBag.Orb+i;
                var row=Row(_left,"Product"+id,i,151,id,OriginBag.Name(id),OriginBag.Detail(id,Data),id>=OriginBag.Guard?157:202);
                if (id>=OriginBag.Guard)
                {
                    _limits[id-OriginBag.Guard]=row.Find("Detail").GetComponent<Text>();
                    Key(row,"Crystal",Data.CrystalPrice(id)+" TT",159,0,77,46,Skin.Jade,()=>Confirm(id,true,false,false));
                }
                Key(row,"Gold",NumberFormat.Full(Data.Price(id))+" Vàng",id>=OriginBag.Guard?70:131,0,
                    id>=OriginBag.Guard?96:126,46,Skin.Amber,()=>Confirm(id,false,false,false));
            }
            if (!_smith) return;
            if (P.Step==Lesson.Complete && P.Quests.Stage==Chapter.Forge)
            {
                Label(_left,$"MQ-04   •   Rèn thực hành\nPhiếu tài trợ {Data.PracticeStones} đá và {NumberFormat.Full(Data.PracticeFee)} Vàng\nTỉ lệ lên +1 là {Data.PracticeChance}%",0,-135,388,81,17,Green);
                Key(_left,"PracticeSet","Mặc bộ thực hành",0,-201,390,48,Skin.Amber,()=>Train(-1));
                Key(_left,"PracticeGloves","Rèn găng +1",-99,-257,190,48,Skin.Jade,()=>Train(2));
                Key(_left,"PracticeBoots","Rèn giày +1",99,-257,190,48,Skin.Jade,()=>Train(3));
            }
            else
            {
                Box(_left,"Set",0,-151,72,72,Color.white,Data.Element(P.Element).Icon).preserveAspect=true;
                Label(_left,"Trang bị cấp 1   •   +0   •   0 sao\nMặc đồ tại Menu  →  Hành trang",0,-226,381,70,17,Muted);
            }
        }

        private Transform Row(Transform parent,string name,int i,float top,int itemId,string title,string detail,int width)
        {
            var row=Box(parent,name,0,top-i*67,406,65,i%2==0?Paper:GameUiTheme.AlternatePaper).transform;
            if (parent==_list)
            {
                var rect=(RectTransform)row;
                rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);
            }
            var cell=Plate(row,"Cell",-170,0,54,54,GameUiTheme.RarityRim);
            cell.GetComponent<Image>().color=InventoryIcons.Border(itemId);
            Plate(cell,"Mount",0,0,48,48,Skin.Well);
            Box(cell,"Icon",0,0,43,43,Color.white,InventoryIcons.Bag(itemId, _hud.Icons)).preserveAspect=true;
            bool hasLimit = parent == _left && itemId >= OriginBag.Guard;
            Label(row,title,width/2f-135,hasLimit ? 20 : 14,width,26,17,Green,TextAnchor.MiddleLeft);
            var info = Label(row,detail,width/2f-135,hasLimit ? -10 : -14,width,
                hasLimit ? 43 : 33,GameUiTheme.Tag,Ink,TextAnchor.MiddleLeft);
            info.name = "Detail";
            if (hasLimit) info.lineSpacing = .92f;
            return row;
        }

        private void Balance()
        {
            _balance.text=$"{NumberFormat.Full(_journey.Gold)} Vàng    •    {P.Crystals} Tinh Thạch\nTúi  {Bag.Used(P)} / {Bag.Size} ô";
            for(int i=0;i<2;i++)
            {
                if (!_limits[i]) continue;
                int id=OriginBag.Guard+i;
                _limits[i].text=$"{OriginBag.Detail(id,Data)}\nMua bằng Vàng  {Bag.BoughtToday(id,OriginJourney.Now)}/{Data.Limit(id)}";
            }
        }

        private void Train(int slot)
        {
            _feedback.text=_journey.Forge(slot);
            Select(true);
            Balance();
        }

        private void Select(bool second,bool preserve=false)
        {
            _second=second;
            _firstTab.sprite=second?Skin.Paper:GameUiTheme.Active;
            _secondTab.sprite=second?GameUiTheme.Active:Skin.Paper;
            _list.parent.GetComponent<ScrollRect>().StopMovement();
            if (!preserve) _list.anchoredPosition=Vector2.zero;
            using var pass = _rowsPass.Begin();
            int n=0;
            if (!second)
            {
                for(int id=0;id<=OriginBag.LastGem;id++)
                {
                    int count=Bag.Count(P,id);
                    if (count<=0) continue;
                    if (Bag.HasStoredGear(P,id))
                    {
                        Item(id,n++,true,1,false);
                        count--;
                    }
                    if (count>0) Item(id,n++,false,count,false);
                }
#if UNITY_EDITOR
                if (P.IsTrial)
                    foreach (int sample in Bag.TrialSamples)
                    {
                        var entry = MaPhap.Player.CharacterCatalog.Shared.Item(sample);
                        if (entry != null)
                            Row(_list, "Sample"+sample, n++, -34, sample, entry.name, "Mẫu thử", 320);
                    }
#endif
                if(n==0) Empty(_list,"Túi đang trống",_trade?"Bạn có thể đưa Vàng.":"Món vừa mua sẽ hiện ở đây.");
            }
            else if (_trade)
            {
                foreach(var pair in _offer) Item(pair.Key.id,n++,pair.Key.special,pair.Value,true);
                if(n==0) Empty(_list,"Chưa đặt vật phẩm","Chọn món từ Hành trang.");
            }
            else
            {
                for(int slot=0;slot<5;slot++)
                {
                    int id=OriginBag.GearId(P.Element,slot);
                    if (Bag.SampleAt(slot) is MaPhap.Player.CharacterItem sample)
                    {
                        Row(_list, "Worn"+slot, n++, -34, sample.id, sample.name, sample.GearDetail, 320);
                        continue;
                    }
                    bool on=Bag.Worn[slot];
                    bool special=on && (Bag.StoredMask & (1<<slot))==0;
                    Row(_list,"Worn"+slot,n++,-34,id,Bag.Label(id,special),
                        on ? OriginBag.Detail(id,Data,Bag.Upgraded(slot)) : "Chưa trang bị",320);
                }
                if (Bag.SampleAt(5) is MaPhap.Player.CharacterItem costume)
                    Row(_list, "Worn5", n++, -34, costume.id, costume.name, costume.GearDetail, 320);
            }
            _list.sizeDelta=new Vector2(410,Mathf.Max(478,n*67));
            if (_trade) UpdateOffer();
        }

        private void Empty(Transform list,string title,string hint)
        {
            Box(list,"Bag",0,75,82,82,Color.white,_hud.Icons[HudIcon.Bag]);
            Label(list,title,0,7,375,42,20,Green);
            Label(list,hint,0,-36,375,50,16,Muted);
        }

        private void Item(int id,int index,bool special,int count,bool inOffer)
        {
            int available=Bag.Transferable(P,id,special);
            string detail=OriginBag.Detail(id,Data,special && (Bag.UpgradedMask & (1<<(id%4)))!=0);
            string label=Bag.Label(id,special);
            var row=Row(_list,"Item"+id,index,-34,id,
                label+(count>1?"  ×"+count:""),detail,221);
            if (available==0)
            {
                Label(row,"Khóa",144,0,105,45,16,Muted);
                return;
            }
            if (_trade)
            {
                _offer.TryGetValue((id,special),out int given);
                var key=Key(row,inOffer?"Remove":"Give",inOffer?"Bỏ bớt":given>0?$"Đã đặt {given}":"Đặt",144,0,105,44,
                    inOffer?Skin.Paper:Skin.Jade,()=>Change(id,special,inOffer?-1:1));
                key.interactable=!_locked && (inOffer || given<available);
            }
            else Key(row,"Sell","Bán",144,0,105,44,Skin.Amber,()=>Confirm(id,false,true,special));
        }

        public bool Dismiss()
        {
            if (!_dialog) return false;
            _dialog.SetActive(false);

            _dialog=null;
            return true;
        }

        private void Confirm(int id,bool crystal,bool sell,bool special)
        {
            if (_dialog) return;
            using var pass = _dialogPass.Begin();
            var shield=Box(_root,"Confirm",0,0,0,0,new Color(0.04f,0.08f,0.14f,0.44f));
            _dialog=shield.gameObject;
            shield.rectTransform.anchorMin=Vector2.zero;
            shield.rectTransform.anchorMax=Vector2.one;
            shield.raycastTarget=true;
            var card=Plate(shield.transform,"Card",0,0,400,316,Skin.Paper);
            var cell=Plate(card,"Cell",0,103,76,76,Skin.Active);
            Box(cell,"Item",0,0,57,57,Color.white,InventoryIcons.Bag(id, _hud.Icons)).preserveAspect=true;
            string name=Bag.Label(id,special);
            Label(card,name,0,42,364,32,22,Green);
            bool upgraded=special && (Bag.UpgradedMask & (1<<(id%4)))!=0;
            Label(card,OriginBag.Detail(id,Data,upgraded),0,9,364,30,17,Ink);
            int cost=sell?Data.ResalePrice(id):crystal?Data.CrystalPrice(id):Data.Price(id);
            string money=NumberFormat.Full(cost)+(crystal?" Tinh Thạch":" Vàng");
            string action=sell?"Bán":"Mua";
            string hint=sell?"Bạn sẽ nhận "+money:crystal?"Vật phẩm sẽ khóa khi mua.":"Mua 1 món với giá "+money+"?";
            Label(card,crystal ? money+"\n"+hint : hint,0,-44,365,60,18,Muted);
            Key(card,"Cancel","Hủy",-94,-110,171,54,Skin.Paper,()=>Dismiss());
            Key(card,"Accept",action+"  ×1",94,-110,171,54,Skin.Jade,()=>
            {
                if (_dialog!=shield.gameObject) return;
                Dismiss();
                string error=sell?_journey.Sell(id,special):_journey.Buy(id,crystal);
                _feedback.color = error == null ? GameUiTheme.Jade : GameUiTheme.Warning;
                _feedback.text=error ?? (sell?$"Đã bán {name}  •  +{money}":$"Đã mua {name}  •  −{money}");
                if (error==null) Select(false,sell);
                Balance();
            });
        }

        // Bản xem thử cục bộ. Chỉ thay đổi danh sách đề nghị, không trừ túi hoặc ví.
        private void Trade()
        {
            Header(_left,Data.Portrait,P.Name,"Giao dịch  •  Xem thử\nChưa kết nối máy chủ",false);
            Header(_right,_hud.Icons[HudIcon.Members],"Đối phương","Đang chơi đơn",true);
            Label(_right,"Bạn nhận",0,218,390,46,19,Mint);
            Box(_right,"TradeIcon",0,79,86,86,Color.white,_hud.Icons[HudIcon.Chest]);
            Label(_right,"Chưa có người giao dịch",0,5,386,45,21,Green);
            Label(_right,"Bạn có thể thử đặt đồ và khóa đề nghị.\nĐóng bảng sẽ xóa đề nghị, toàn bộ đồ và Vàng vẫn ở trong túi.",0,-68,350,96,17,Ink);
            Box(_right,"Line",0,-138,356,2,new Color32(189,149,97,255));
            Label(_right,$"Người nhận chịu {Data.TradeTax}% thuế Vàng.\nChỉ đổi vật phẩm mất {Data.ItemTradeFee:N0} Vàng/lần.",0,-200,362,97,17,Muted);
            Label(_right,"0 Vàng    •    Chưa khóa",0,-260,377,40,17,Muted);
            Key(_right,"ConfirmTrade","Xác nhận giao dịch",0,-328,390,48,Skin.Paper,()=>{}).interactable=false;
            _balance=Label(_left,"",0,-328,395,48,16,Amber);
            var center=Plate(_root,"Draft",0,151,362,307,Skin.Wood);
            Label(center,"Đề nghị của bạn",0,118,316,37,20,Amber);
            _amount=Label(center,"",0,71,318,51,18,Paper);
            Key(center,"Minus","−1.000",-108,14,99,46,Skin.Paper,()=>ChangeGold(-1000));
            Key(center,"Plus","+1.000",0,14,99,46,Skin.Amber,()=>ChangeGold(1000));
            Key(center,"Max","Tất cả",108,14,99,46,Skin.Paper,()=>ChangeGold(_journey.Gold-_gold));
            _lock=Key(center,"Lock","Khóa",0,-48,310,49,Skin.Jade,()=>
            {
                _locked=!_locked;
                Select(_locked);
            });
            _feedback=Label(center,"",0,-109,320,55,16,Mint);
        }

        private void ChangeGold(long delta)
        {
            if (_locked) return;
            _gold+=Math.Max(-_gold,Math.Min(_journey.Gold-_gold,delta));
            UpdateOffer();
        }

        private void Change(int id,bool special,int delta)
        {
            if (_locked) return;
            var key=(id,special);
            _offer.TryGetValue(key,out int count);
            int next=Mathf.Clamp(count+delta,0,Bag.Transferable(P,id,special));
            if(next==0) _offer.Remove(key);
            else _offer[key]=next;
            Select(_second,true);
        }

        private void UpdateOffer()
        {
            int n=0;
            foreach(var pair in _offer) n+=pair.Value;
            _amount.text=$"{NumberFormat.Full(_gold)} Vàng    •    {n} vật phẩm";
            _lock.interactable=_gold>0 || n>0 || _locked;
            _lock.GetComponentInChildren<Text>().text=_locked?"Mở khóa":"Khóa đề nghị";
            _feedback.text=_locked ? "Đã khóa bản xem thử.\nCần hai người để xác nhận." : "Chọn đồ hoặc thêm Vàng.";
            foreach(Transform button in _lock.transform.parent)
                if (button.name is "Minus" or "Plus" or "Max") button.GetComponent<Button>().interactable=!_locked;
        }
    }
}
