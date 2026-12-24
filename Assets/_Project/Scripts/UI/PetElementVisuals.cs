using UnityEngine;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    // One texture per species. Rows are growth stages, columns are animation frames.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class PetElementVisuals : MonoBehaviour
    {
        private static readonly string[] Sheets={"thanh_long","bach_ho","huyen_quy","phuong_hoang"};
        private static readonly Color32[] Hues={new(255,216,98,255),new(112,233,124,255),
            new(80,183,255,255),new(255,103,58,255),new(238,165,80,255)};
        private readonly Sprite[,] _frames=new Sprite[16,5];
        private readonly RectTransform[] _sparks=new RectTransform[16];
        private int _row, _last=-1;
        private Image _body;
        private Outline _outline;
        private bool _hover;

        public Sprite Frame(int species,int stage,int col)
        {
            int row = species*4+stage;
            if (!_frames[row,col])
            {
                var atlas = Resources.Load<Texture2D>("assets/pets/"+Sheets[species]);
                if (!atlas) return Placeholder.BeastArt.Frames(species,stage)[col%4];
                for(int i=0;i<5;i++)
                    _frames[row,i] = Sprite.Create(atlas,new Rect(i*160,(3-stage)*160,160,160),
                        Vector2.one*.5f,32,0,SpriteMeshType.FullRect);
            }
            return _frames[row,col];
        }

        public void Bind(int species,int stage,int element)
        {
            _row=species*4+stage;
            _last=-1;
            _hover=species==0 || species==3;
            var hue=Hues[element];
            if (!_body)
            {
                for(int i=0;i<_sparks.Length;i++)
                    _sparks[i]=Box(transform,"Rune",0,0,i<12?6:3,3,hue).rectTransform;
                _body=Box(transform,"Pet",0,0,170,170,Color.white);
                _outline=_body.gameObject.AddComponent<Outline>();
                _outline.effectDistance=new Vector2(1,-1);
            }
            foreach(var spark in _sparks) spark.GetComponent<Image>().color=hue;
            hue.a=150;
            _outline.effectColor=hue;
            Update();
        }
        private void Update()
        {
            if (!_body) return;
            float t=Time.unscaledTime;
            int frame=(int)(t*(_hover?7:4))%5;
            if (_last!=frame)
            {
                _last=frame;
                _body.sprite=Frame(_row/4,_row%4,frame);
            }
            _body.rectTransform.anchoredPosition=Vector2.up*Mathf.Round(Mathf.Sin(t*3)*(_hover?5:1));
            for(int i=0;i<_sparks.Length;i++)
            {
                float a=t*.65f+i*Mathf.PI/6;
                float y=i<12?-65+Mathf.Sin(a)*12:Mathf.Repeat(t*42+i*39,144)-68;
                _sparks[i].anchoredPosition=new Vector2(Mathf.Round(Mathf.Cos(a)*91),Mathf.Round(y));
            }
        }
        private void OnDestroy()
        {
            foreach(var frame in _frames) if (frame) Destroy(frame);
        }
    }
}
