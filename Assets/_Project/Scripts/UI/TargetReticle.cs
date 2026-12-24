using MaPhap.Combat;
using UnityEngine;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    // Pixel corners are in canvas units, so zoom changes only the space around the target.
    internal sealed class TargetReticle
    {
        private readonly RectTransform _root;
        private readonly Canvas _canvas;
        private Camera _camera;
        internal TargetReticle(Canvas canvas)
        {
            _canvas=canvas;
            _root=Box(canvas.transform,"TargetLock",0,0,0,0,Color.clear).rectTransform;
            _root.SetAsFirstSibling();
            for(int i=0;i<4;i++)
            {
                var a=new Vector2(i%2,i/2);
                for(int j=0;j<2;j++)
                {
                    var corner=Box(_root,"Corner",0,0,j==0?10:2,j==1?10:2,GameUiTheme.Power);
                    var r=corner.rectTransform;
                    r.anchorMin=r.anchorMax=r.pivot=a;
                    var shadow=corner.gameObject.AddComponent<UnityEngine.UI.Shadow>();
                    shadow.effectColor=GameUiTheme.Underlay;
                    shadow.effectDistance=new Vector2(1,-1);
                }
            }
        }

        internal void Tick(FocusTarget target, bool visible)
        {
            if (!visible)
            {
                if (_root.gameObject.activeSelf) _root.gameObject.SetActive(false);
                return;
            }
            if (!_camera) _camera=Camera.main;
            if (!_camera || !_camera.orthographic) return;
            if (!_root.gameObject.activeSelf) _root.gameObject.SetActive(true);
            Bounds bounds=target.Bounds;
            Vector2 screen=_camera.WorldToScreenPoint(bounds.center);
            float scale=_canvas.scaleFactor;
            _root.position=new Vector3(Mathf.Round(screen.x),Mathf.Round(screen.y),0);
            float unit=_camera.pixelHeight/(2*_camera.orthographicSize*scale);
            var extent=(Vector2)bounds.size*unit+Vector2.one*(14+Mathf.Sin(Time.time*5)*4);
            var size=new Vector2(Mathf.Round(extent.x),Mathf.Round(extent.y));
            if (_root.sizeDelta!=size) _root.sizeDelta=size;
        }
    }
}
