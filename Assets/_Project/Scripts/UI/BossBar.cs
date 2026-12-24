using MaPhap.Enemies;
using UnityEngine;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    internal sealed class BossBar
    {
        private readonly Image _plate,_hp,_cast;
        private readonly Text _caption,_message;
        private EnemyController _enemy;
        private long _last=-1, _max;
        internal BossBar(Transform target)
        {
            _plate=Box(target,"BossBar",0,0,446,96,Night);
            _plate.rectTransform.anchorMin=_plate.rectTransform.anchorMax=Vector2.up;
            _plate.rectTransform.anchoredPosition=new Vector2(143,-48);
            Placeholder.HudFrames.Paint(_plate,GameUiTheme.Frame);
            var p=_plate.transform;
            _caption=Label(p,"",0,29,418,30,20,Amber);
            var track=Box(p,"Track",0,2,410,18,Ink);
            _hp=Fill(track,GameUiTheme.Health);
            for(int i=1;i<10;i++) Box(track.transform,"Mark",i*41-205,0,2,18,Night);
            var cast=Box(p,"Cast",0,-25,410,21,Ink);
            _cast=Fill(cast,GameUiTheme.Energy);
            _message=Label(p,"",0,-25,406,25,16,Paper);
        }
        private static Image Fill(Image track,Color color)
        {
            var image=Box(track.transform,"Fill",0,0,0,0,color);
            image.rectTransform.anchorMin=Vector2.zero;
            return image;
        }
        internal void Bind(EnemyController enemy)
        {
            _enemy=enemy;
            _last=-1;
            _plate.gameObject.SetActive(enemy);
            if (enemy) _plate.transform.SetAsLastSibling();
        }
        internal void Tick(string name,string status)
        {
            if (!_enemy) return;
            var s=_enemy.Stats;
            if (_last!=s.Hp || _max!=s.MaxHp)
            {
                _last=s.Hp;
                _max=s.MaxHp;
                _caption.text=$"{name}     {NumberFormat.Full(_last)} / {NumberFormat.Full(_max)}";
                _hp.rectTransform.anchorMax=new Vector2((float)_last/Mathf.Max(1,_max),1);
            }
            bool casting=_enemy.Healing || _enemy.WindingUp;
            if (_cast.transform.parent.gameObject.activeSelf!=casting)
                _cast.transform.parent.gameObject.SetActive(casting);
            string message=casting ? (_enemy.Healing?"GỒNG HỒI MÁU  •  PHÁ GỒNG":"ĐANG RA ĐÒN") : status;
            if (_message.text!=message) _message.text=message;
            if (!casting) return;
            var color=_enemy.Healing ? GameUiTheme.Potential : GameUiTheme.Health;
            if (_cast.color!=(Color)color) _cast.color=color;
            float step=Mathf.Round(_enemy.CastProgress*120)/120;
            if (_cast.rectTransform.anchorMax.x!=step) _cast.rectTransform.anchorMax=new Vector2(step,1);
        }
    }
}
