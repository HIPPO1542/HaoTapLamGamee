using MaPhap.Placeholder;
using MaPhap.World;
using UnityEngine;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    // Tinh linh chỉ hiện và nhận thao tác khi đang chuyển lời.
    internal sealed class QuestSpirit : MonoBehaviour
    {
        private SpiritArt _art;
        private Image _icon;
        private Text _title, _body;
        private GameObject _bubble;
        private float _until, _next, _hold;
        private string _progress, _pending, _event, _chapter;
        private const float FlyIn=0.42f, FlyOut=0.35f;
        private float _arriveAt;
        private bool _greeting;
        private OriginJourney _journey;
        private HudController _hud;

        public void Build(OriginJourney journey,HudController hud,bool greeting)
        {
            _hud=hud;
            _journey=journey;
            _art=new SpiritArt(journey.Data.Element(journey.Profile.Element).EnergyColor);
            _icon=Box(transform,"Đốm Ngọc",-125,2,72,72,Color.white,_art[0]);
            Link(_icon);
            var speech=Box(transform,"Bubble",58,0,284,86,Paper);
            _bubble=speech.gameObject;
            HudFrames.Paint(speech,hud.Frames.Paper);
            Link(speech);
            var tail=Box(speech.transform,"Tail",-139,0,12,12,Paper).rectTransform;
            tail.localRotation=Quaternion.Euler(0,0,45);
            _title=Label(speech.transform,"",0,26,252,24,16,new Color32(12,92,93,255),TextAnchor.MiddleLeft);
            _body=Label(speech.transform,"",0,-10,252,51,17,Ink,TextAnchor.MiddleLeft);
            _progress=journey.Objective;
            _chapter=journey.Title;
            _greeting=greeting;
            Hide();
        }

        private void Link(Image image)
        {
            image.raycastTarget=true;
            var button=image.gameObject.AddComponent<Button>();
            button.navigation=new Navigation {mode=Navigation.Mode.None};
            button.targetGraphic=image;
            button.onClick.AddListener(() =>
            {
                _hud.SetMenuOpen(true);
                _hud.ShowTab(0);
            });
        }

        public void Notify(string message)
        {
            _event=message;
            _pending=null;
        }

        // Gộp nhiều lần hạ quái liên tiếp. Lời NPC, thưởng và truyện trong hang được đọc trước.
        public void Tick(string objective,string direction,bool blocked)
        {
            float now=Time.unscaledTime;
            if (objective!=_progress || _chapter!=_journey.Title)
            {
                _progress=objective;
                _pending=objective;
                _chapter=_journey.Title;
            }
            if (blocked)
            {
                if (enabled) Hide();
                return;
            }
            if (_greeting)
            {
                _greeting=false;
                if (_event==null && _pending==null)
                    Show("Chào "+_journey.Profile.Name+"!",objective,4f);
            }
            if (_event!=null)
            {
                Show("Đốm Ngọc",_event,Mathf.Clamp(_event.Length/21f,3.2f,7));
                _hold=Mathf.Min(_until,_arriveAt+4.5f);
                _event=null;
            }
            else if (_pending!=null && now>=_hold && now>=_next)
            {
                Show(_chapter,direction+_pending,3.6f);
                _pending=null;
            }
        }

        private void Show(string title,string message,float duration)
        {
            _title.text=title;
            _body.text=message;
            float extra=message.Length>105 ? 64 : message.Length>65 ? 36 : 0;
            var panel=(RectTransform)_bubble.transform;
            panel.sizeDelta=new Vector2(284,86+extra);
            panel.anchoredPosition=new Vector2(58,-extra/2);
            _title.rectTransform.anchoredPosition=new Vector2(0,26+extra/2);
            _body.rectTransform.sizeDelta=new Vector2(252,51+extra);
            float now=Time.unscaledTime;
            // Nếu có tin mới khi đang rời đi, quay lại ngay từ vị trí hiện tại.
            float remaining=!enabled ? 1 : now<_arriveAt ? (_arriveAt-now)/FlyIn
                : Mathf.Clamp01((now-_until)/FlyOut);
            _arriveAt=now+FlyIn*remaining;
            _until=_arriveAt+duration;
            _next=_arriveAt+0.65f;
            enabled=true;
            _icon.gameObject.SetActive(true);
            Animate(now);
        }

        private void Hide()
        {
            _bubble.SetActive(false);
            _icon.gameObject.SetActive(false);
            _next=_hold=0;
            enabled=false;
        }

        private void Update() => Animate(Time.unscaledTime);

        private void Animate(float t)
        {
            bool arriving=t<_arriveAt;
            bool leaving=t>=_until && _pending==null && _event==null;
            float travel=arriving ? (_arriveAt-t)/FlyIn : leaving ? (t-_until)/FlyOut : 0;
            if (leaving && travel>=1) { Hide(); return; }

            bool speaking=!arriving && !leaving;
            if (_bubble.activeSelf!=speaking) _bubble.SetActive(speaking);
            _icon.raycastTarget=speaking;
            int phase=(int)(t*(speaking ? 10 : 18))%6;
            _icon.sprite=_art[speaking && t%4.3f<0.16f ? 4 : phase<=3 ? phase : 6-phase];

            var area=(RectTransform)transform;
            float offscreen=-(area.rect.width/2+area.anchoredPosition.x+48);
            float x=Mathf.Lerp(-125,offscreen,travel*travel);
            float y=2+3.5f*Mathf.Sin(t*3.3f)-travel*(leaving ? 43 : 30)+11*Mathf.Sin(travel*Mathf.PI);
            _icon.rectTransform.anchoredPosition=new Vector2(Mathf.Round(x),Mathf.Round(y));
            _icon.rectTransform.localRotation=Quaternion.Euler(0,0,travel*(leaving ? 16 : -12));
        }

        private void OnDestroy() => _art?.Release();
    }
}
