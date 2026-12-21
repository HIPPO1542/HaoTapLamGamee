using MaPhap.Placeholder;
using MaPhap.World;
using UnityEngine;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    // Bóng thoại tạm thời. Khi ẩn chỉ có tinh linh nhận thao tác chuột.
    internal sealed class QuestSpirit : MonoBehaviour
    {
        private SpiritArt _art;
        private Image _icon;
        private Text _title, _body;
        private GameObject _bubble;
        private float _until, _next, _hold;
        private string _progress, _pending, _event, _chapter;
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
            Show(greeting ? "Chào "+journey.Profile.Name+"!" : journey.Title,_progress,5f);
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
            if (blocked) { _bubble.SetActive(false); return; }
            if (_event!=null)
            {
                Show("Đốm Ngọc",_event,Mathf.Clamp(_event.Length/21f,3.2f,7));
                _hold=now+Mathf.Min(4.5f,_until-now);
                _event=null;
            }
            else if (_pending!=null && now>=_hold && now>=_next)
            {
                Show(_chapter,direction+_pending,3.6f);
                _pending=null;
            }
            else _bubble.SetActive(now<_until);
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
            _until=Time.unscaledTime+duration;
            _next=Time.unscaledTime+0.65f;
            _bubble.SetActive(true);
        }

        private void Update()
        {
            float t=Time.unscaledTime;
            int phase=(int)(t*10)%6;
            _icon.sprite=_art[t%4.3f<0.16f ? 4 : phase<=3 ? phase : 6-phase];
            _icon.rectTransform.anchoredPosition=new Vector2(-125,2+Mathf.Round(3.5f*Mathf.Sin(t*3.3f)));
        }

        private void OnDestroy() => _art?.Release();
    }
}
