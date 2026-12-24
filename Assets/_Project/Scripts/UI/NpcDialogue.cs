using MaPhap.Core;
using MaPhap.Placeholder;
using MaPhap.Player;
using MaPhap.World;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    // Các nút trong suốt theo sát hình NPC, không thêm collider vào bản đồ.
    internal sealed class NpcDialogue
    {
        private readonly OriginJourney _j;
        private readonly HudController _hud;
        private readonly RectTransform _canvas;
        private readonly Camera _camera;
        private readonly SpriteRenderer[] _actors;
        private readonly RectTransform[] _hits;
        private SpriteRenderer _actor;
        private GameObject _panel;
        private readonly UiPass _speech = new();
        private RectTransform _window;
        private Text _line;
        private Button _primary, _journal, _close;
        private string _action;
        private readonly PlayerMotor2D _motor;
        private readonly PlayerAutoAttack _attack;
        private readonly AutoFlight _flight;
        private int _jumpSequence;
        private float _deadline, _roofDirection;
        private bool _walking;

        public bool Open => _panel && _panel.activeSelf;
        private VillageLore Lore => _j.Lore;
        private OriginProfile P => _j.Profile;

        internal NpcDialogue(OriginJourney j,HudController hud,RectTransform canvas)
        {
            _j=j;
            _motor=j.GetComponent<PlayerMotor2D>();
            _attack=j.GetComponent<PlayerAutoAttack>();
            _flight=new AutoFlight(_motor);
            _hud=hud;
            _canvas=canvas;
            _camera=Camera.main;
            var people=Object.FindObjectsByType<NpcIdle>();
            _actors=new SpriteRenderer[people.Length];
            _hits=new RectTransform[people.Length];
            for(int i=0;i<people.Length;i++)
            {
                var actor=people[i].GetComponent<SpriteRenderer>();
                _actors[i]=actor;
                var hit=Box(canvas,"TalkTo_"+actor.name,0,0,0,0,Color.clear);
                hit.transform.SetAsFirstSibling();
                hit.raycastTarget=true;
                var button=hit.gameObject.AddComponent<Button>();
                button.navigation=new Navigation {mode=Navigation.Mode.None};
                button.targetGraphic=hit;
                button.onClick.AddListener(()=>Approach(actor));
                _hits[i]=hit.rectTransform;
            }
        }

        internal void Position()
        {
            if (!_camera) return;
            for(int i=0;i<_actors.Length;i++)
            {
                if (!_actors[i]) continue;
                var bounds=_actors[i].bounds;
                Vector2 min=_camera.WorldToScreenPoint(bounds.min);
                Vector2 max=_camera.WorldToScreenPoint(bounds.max);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(_canvas,(min+max)*0.5f,null,out var center);
                var rect=_hits[i];
                if ((rect.anchoredPosition-center).sqrMagnitude>0.0001f)
                    rect.anchoredPosition=center;
                float h=(max.y-min.y)*_canvas.rect.height/Screen.height;
                var size=new Vector2(Mathf.Max(55,h*0.84f),Mathf.Max(60,h));
                if ((rect.sizeDelta-size).sqrMagnitude>0.0001f) rect.sizeDelta=size;
            }
        }

        internal void Begin()
        {
            _motor.GetComponent<PlayerFocus>()?.StopWalking();
            StopWalking();
            if (Open) { Close(); return; }
            if (!_j.Available || _hud.Counter.Open) { _j.Interact(); return; }
            string id=_j.ActionText();
            foreach(var actor in _actors)
                if (actor && Matches(actor.name,id)) { Speak(actor); return; }
            _j.Interact();
        }

        private bool Matches(string name,string id) => name==id ||
            (name==Lore.Mentor && id=="Hồi KI luyện tập");

        private void Approach(SpriteRenderer actor)
        {
            if (!actor || !_j.Available || _hud.Counter.Open || _motor.IsDashing) return;
            _motor.GetComponent<PlayerFocus>()?.StopWalking();
            StopWalking();
            if (_attack) _attack.Stop();
            if (Matches(actor.name,_j.ActionText()))
            {
                float dx=actor.transform.position.x-_motor.transform.position.x;
                if (Mathf.Abs(dx)>0.01f) _motor.Face(dx>0);
                Speak(actor);
                return;
            }
            _actor=actor;
            _walking=true;
            _roofDirection=0;
            _jumpSequence=_motor.JumpSequence;
            _deadline=Time.time+15f;
            _flight.Reset();
            _flight.Land();
            Walk();
        }

        internal void StopWalking()
        {
            if (!_walking) return;
            _walking=false;
            if (!_attack || !_attack.Active) _motor.AutoMove=Vector2.zero;
        }

        private void Walk()
        {
            if (!_actor || !_j.Available || _hud.Counter.Open || _motor.IsDashing ||
                (_attack && _attack.Active) || Time.time>=_deadline || _jumpSequence!=_motor.JumpSequence ||
                (_motor.Input!=null && _motor.Input.Move.sqrMagnitude>0.01f))
            {
                StopWalking();
                return;
            }

            var here=_motor.transform.position;
            float dx=_actor.transform.position.x-here.x;
            var wall=_flight.ClearWall(dx);
            if (wall==AutoFlight.WallStep.Failed) { StopWalking(); return; }
            if (wall==AutoFlight.WallStep.Climbing) return;
            if (wall==AutoFlight.WallStep.Crossed)
            {
                _flight.Land();
                _roofDirection=0;
            }
            // Đi hết mép mái một chiều rồi mới quay lại phía NPC ở dưới.
            if (_j.Village && here.y>_j.Layout.Standing(here.x).y+1f)
            {
                if (_motor.IsGrounded && _roofDirection==0)
                    _roofDirection=Mathf.Abs(dx)>1 ? Mathf.Sign(dx) : here.x>15 ? -1 : 1;
                if (_roofDirection!=0)
                {
                    _motor.AutoMove=Vector2.right*_roofDirection;
                    return;
                }
            }
            else _roofDirection=0;

            bool inRange=Matches(_actor.name,_j.ActionText());
            if (inRange && Mathf.Abs(dx)<=1.55f)
            {
                _motor.AutoMove=Vector2.zero;
                if (!_motor.IsGrounded || Mathf.Abs(_motor.Velocity.x)>0.1f) return;
                StopWalking();
                if (Mathf.Abs(dx)>0.01f) _motor.Face(dx>0);
                Speak(_actor);
                return;
            }
            _motor.AutoMove=Vector2.right*Mathf.Clamp(dx*2f,-1,1);
        }

        internal void CheckRange()
        {
            if (_walking) Walk();
            if (Open && (!_actor || !_j.Available || _hud.Counter.Open || _j.ActionText()!=_action)) Close();
        }

        private void Speak(SpriteRenderer actor)
        {
            if (!actor || !_j.Available || _hud.Counter.Open) return;
            Close();
            _actor=actor;
            _action=_j.ActionText();
            string who=actor.name;
            if (!Matches(who,_action)) return;
            if (!_window) _window=CanvasRoot("Đối thoại",28);
            var frame=_window;
            UiTransition.Show(frame);
            using var pass=_speech.Begin();
            _panel=frame.gameObject;
            var card=Box(frame,"Speech",0,12,936,179,Night);
            card.rectTransform.anchorMin=card.rectTransform.anchorMax=card.rectTransform.pivot=new Vector2(.5f,0);
            HudFrames.Paint(card,_hud.Frames.Wood);
            card.raycastTarget=true;
            var face=Box(card.transform,"Portrait",-375,0,157,153,Paper);
            HudFrames.Paint(face,_hud.Frames.Active);
            Box(face.transform,"NPC",0,0,149,143,Color.white,actor.sprite).preserveAspect=true;
            var paper=Box(card.transform,"Parchment",81,27,744,104,Paper);
            HudFrames.Paint(paper,_hud.Frames.Paper);
            var info=Conversation(who);
            Label(paper.transform,who+"   •   "+info.role,-6,30,686,29,20,
                GameUiTheme.MutedInk,TextAnchor.MiddleLeft);
            _line=Label(paper.transform,info.line,0,-13,698,62,19,Ink,TextAnchor.MiddleLeft);
            _primary=Choice("Choose",info.choice,-151,_hud.Frames.Jade,Choose);
            _journal=Choice("Journal","Xem nhật ký",126,_hud.Frames.Paper,()=>
            {
                Close();
                _hud.SetMenuOpen(true);
                _hud.ShowTab(0);
            });
            _close=Choice("Close","Tạm biệt",348,_hud.Frames.Amber,Close);
            _primary.gameObject.SetActive(info.choice.Length>0);
            if (info.choice.Length==0) Reply(info.line);
        }

        private Button Choice(string id,string caption,float x,Sprite face,UnityAction callback)
        {
            var button=Action(_line.transform.parent.parent,id,caption,x,-54,id=="Choose"?280:209,49,Paper,callback);
            HudLayout.ButtonFace(button.transform,face);
            return button;
        }

        private (string role,string line,string choice) Conversation(string who)
        {
            if (who=="Dã Lang") return ("Thợ luyện thú","Đưa Linh Thú cùng hạ 50 quái, sau đó thử Nhập Thể. Ta cũng đúc trang bị từ Linh Cốt.","Luyện thú");
            if (who=="Trình Khải") return ("Kỹ sư trưởng","Hàn Mặc đã vào Động Sau Thác. Khi đủ 200 triệu TL, hãy nhận lệnh để qua cửa động.","Bí mật sau màn thác");
            bool home=OriginBag.Served(P);
            if (_j.Station)
            {
                if (who=="Vân Chi")
                    return ("Trạm trưởng","Ta giữ sổ huyết ấn nối năm làng. Suốt trăm năm nay chưa từng có chuyến nào bình yên...",_j.SideTurnIn(who)?"Trả nhiệm vụ":"Xem các tuyến");
                return ("Hoa tiêu","Thuyền mây đã neo bến. Ngoài kết giới sương đen đang dày lên — con muốn ghé làng nào?","Chọn điểm đến");
            }
            if (who==Lore.Smith || who==Lore.Shop)
            {
                bool smith=who==Lore.Smith;
                string role=smith?"Thợ rèn":"Chủ tiệm";
                if (!home) return (role,(smith?"Ta chỉ rèn giữ mạng":"Ta chỉ bán giữ mạng")+" cho người cùng huyết mạch. Con về "+VillageLore.For(P.Element).Name+" mà mua.","");
                if (smith && P.Step==Lesson.Complete && P.Quests.Stage==Chapter.Forge)
                    return (role,"Trong kẽ nanh dính mạt đồng gỉ... Đưa phiếu đây, tay không lên Đường Mòn là tự nộp xác.","Rèn và mua bán");
                return (role,smith?"Ta giữ bộ "+OriginBag.Set(P.Element)+" rèn bằng thép sạch cho người quê. Con muốn xem chứ?"
                    :"Ngoài kia ma khí ăn mòn cả da thịt. Con cần thuốc giữ mạng hay muốn bán bớt đồ?","Mua bán");
            }
            if (who==Lore.Courier)
                return _j.SideTurnIn(who)
                    ? ("Coi bến","Đoàn xe thoát chết qua dốc rồi. Mấy chốt gác vẫn còn vết cào máu... cảm ơn con đã giữ đường.","Trả nhiệm vụ")
                    : ("Coi bến","Thuyền mây đi từ đây tới Trạm Vân Môn. Qua bến lạ rồi thì tự lo giữ lấy mạng.","Xem chuyến");
            if (who==Lore.Elder)
                return ("Trưởng làng",P.Step<=Lesson.Mentor ? Lore.Story : "Hồi chuông thứ sáu đã phá tan bình yên giả tạo rồi. Lên gặp "+Lore.Mentor+" trước khi đêm xuống.",P.Step==Lesson.Elder?"Nhận nhiệm vụ":"");
            if (!home) return ("Đạo sư","Ở đây ta không dạy nổi kẻ khác mạch. Con về gặp "+VillageLore.For(P.Element).Mentor+" đi.","");
            return P.Step switch
            {
                Lesson.Mentor => ("Đạo sư",Lore.Training,"Bắt đầu luyện tập"),
                Lesson.Practice => ("Đạo sư",Lore.Training,"Hồi KI"),
                Lesson.Graduate => ("Đạo sư","Khá lắm! Đừng chỉ dựa vào nắm đấm nữa — nhận lấy chiêu thứ hai mà giữ mạng.","Học chiêu 2"),
                Lesson.Report or Lesson.Return => ("Đạo sư","Con vẫn còn sống quay về... Tốt. Đây là phần thưởng cho kẻ không gục ngã.","Trả nhiệm vụ"),
                Lesson.Complete when _j.SideTurnIn(who) || P.Quests.Ready(P.Inventory,_j.Data)
                    => ("Đạo sư","Con đã thấy thứ ẩn sau màn sương chưa? Kể hết cho ta nghe mọi chuyện vừa xảy ra.","Trả nhiệm vụ"),
                Lesson.Complete when P.Quests.Stage==Chapter.Den && !P.Quests.Accepted && _j.Stats.TinhLuc>=_j.Data.DenThreshold
                    => ("Đạo sư","Mạch đen đã dẫn thẳng vào hang thú vương. Bước vào đó là sinh tử tự chịu — con dám nhận không?","Nhận MQ-06"),
                _ => ("Đạo sư",_j.Objective,"")
            };
        }

        private void Choose()
        {
            if (!Open || !_j.Available || _j.ActionText()!=_action) { Close(); return; }
            if (_action is "Dã Lang" or "Trình Khải")
            {
                Close();
                _j.GetComponent<CompanionPanel>().Open(3);
                return;
            }
            _primary.gameObject.SetActive(false);
            _j.Interact();
            if (_hud.Counter.Open) Close();
            else _action=_j.ActionText();
        }

        internal void Reply(string text)
        {
            if (!Open) return;
            _line.text=text;
            _primary.gameObject.SetActive(false);
            ((RectTransform)_journal.transform).anchoredPosition=new Vector2(-36,-54);
            ((RectTransform)_close.transform).anchoredPosition=new Vector2(198,-54);
        }

        internal void Close()
        {
            StopWalking();
            if (!_panel) return;
            UiTransition.Show(_panel.transform,false);

            _panel=null;
        }
    }
}
