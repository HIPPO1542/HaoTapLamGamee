using MaPhap.Combat;
using UnityEngine;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    internal sealed class CombatStrip
    {
        private readonly Transform _parent;
        private readonly Placeholder.HudFrames _skin;
        private readonly Image[] _icons = new Image[9], _bars = new Image[9];
        private readonly float[] _durations = new float[14];
        private int _used;
        private StatusEffectState _source;
        internal CombatStrip(Transform parent, Placeholder.HudFrames skin)
        {
            _parent=parent;
            _skin=skin;
        }

        internal bool Refresh(CombatBuffs buffs, StatusEffectState state, float now)
        {
            _used=0;
            if (_source!=state)
            {
                _source=state;
                System.Array.Clear(_durations,0,_durations.Length);
            }
            if (state!=null)
                for(int i=0;i<_durations.Length;i++)
                {
                    float left=state.Remaining(i,now);
                    if (left<=0) { _durations[i]=0; continue; }
                    _durations[i]=Mathf.Max(_durations[i],left);
                    Add(i<5?i*5:20+i,left/_durations[i],GameUiTheme.Warning);
                }
            if (buffs)
                for(int i=0;i<buffs.Active.Count;i++)
                {
                    var b=buffs.Active[i];
                    int stamp=b.Shield>0?24:b.MoveSpeedPercent>0?9:b.AttackSpeedPercent>0?19:4;
                    Add(stamp,(b.Until-now)/Mathf.Max(.01f,b.Duration),b.DamageTakenPercent>0?GameUiTheme.Warning:GameUiTheme.Jade);
                }
            for(int i=_used;i<_icons.Length && _icons[i];i++)
                if(_icons[i].transform.parent.gameObject.activeSelf) _icons[i].transform.parent.gameObject.SetActive(false);
            return _used>0;
        }

        private void Add(int stamp,float value, Color color)
        {
            if (_used==_icons.Length) return;
            int i=_used++;
            if (!_icons[i])
            {
                var badge=Box(_parent,"Status"+i,0,0,33,33,color);
                var rect=badge.rectTransform;
                rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.up;
                rect.anchoredPosition=new Vector2(37*i,0);
                _icons[i]=Box(rect,"Glyph",0,1,29,27,Color.white);
                var bar=Box(rect,"Track",0,-13,29,3,Night);
                _bars[i]=Box(bar.transform,"Time",0,0,0,0,color);
                _bars[i].rectTransform.anchorMin=Vector2.zero;
            }
            var bg=_icons[i].transform.parent;
            if (!bg.gameObject.activeSelf) bg.gameObject.SetActive(true);
            if (_bars[i].color!=color) _bars[i].color=bg.GetComponent<Image>().color=color;
            var sprite=_skin.Skill(stamp);
            if (_icons[i].sprite!=sprite) _icons[i].sprite=sprite;
            float f=Mathf.Ceil(Mathf.Clamp01(value)*29)/29;
            if (_bars[i].rectTransform.anchorMax.x!=f) _bars[i].rectTransform.anchorMax=new Vector2(f,1);
        }
    }
}
