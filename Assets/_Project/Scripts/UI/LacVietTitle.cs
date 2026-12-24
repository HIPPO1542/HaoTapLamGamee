using MaPhap.Core;
using MaPhap.Placeholder;
using MaPhap.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    internal sealed class LacVietTitle : MonoBehaviour
    {
        private readonly RectTransform[] _lamps = new RectTransform[4];
        private readonly Image[] _lights = new Image[27];
        private RectTransform[] _layers;
        private RectTransform _crest;
        private Image _hero, _pet;
        private PlayerAnimationSet.Clip _idle;
        private Sprite[] _poses;
        private GameObject _home, _dialog;
        private Transform _account;

        internal Transform Build(LacVietArt art, UnityEngine.Events.UnityAction play)
        {
            _layers = new RectTransform[art.Scenery.Length];
            for (int i = 0; i < _layers.Length; i++)
            {
                var sprite = art.Scenery[i];
                _layers[i] = Box(transform,sprite.name,0,0,i is 2 or 3 or 6 ? 1296 : 1280,720,Color.white,sprite).rectTransform;
            }
            Lantern(0, 428, 35, 1);
            Lantern(1, 525, 65, 1.4f);
            Lantern(2, 583, 96, 2);
            Lantern(3, 310, 181, .8f);
            void Lantern(int i, int x, int y, float scale)
            {
                var lamp = Box(transform,"Đèn",2*x-640,360-2*y,40*scale,60*scale,Color.white,art.Lantern);
                lamp.rectTransform.pivot = new Vector2(.5f,1);
                _lamps[i] = lamp.rectTransform;
            }

            for (int i = 0; i < _lights.Length; i++)
                _lights[i] = Box(transform,"Đom đóm",0,0,9,9,Color.white,art.Spark);
            _idle = art.Idle;
            _poses = BeastArt.Frames(3,3);
            _hero = Box(transform,"Lữ khách",336,-157,256,230,Color.white,_idle.Frames[0]);
            _hero.preserveAspect = true;
            _hero.rectTransform.localScale = new Vector3(-1,1,1);
            _pet = Box(transform,"Phượng Hoàng",182,-64,158,158,Color.white,_poses[0]);
            _pet.preserveAspect = true;

            var home = Box(transform,"Title",0,0,0,0,Color.clear).transform;
            _home = home.gameObject;
            _crest = Box(home,"Đông Sơn",-366,209,286,286,new Color(1,1,1,.52f),art.Crest).rectTransform;
            Box(home,"Ma Pháp Huyễn Giới",-366,214,560,224,Color.white,art.Title);
            art.Plaque(home,"Play","Vào Thế Giới",-366,32,364,72,play);
            art.Plaque(home,"ChooseAccount","Chọn Tài Khoản",-366,-54,364,68,Account);
            var settings = Panel("Cài Đặt",540,360);
            art.Plaque(home,"Settings","Cài Đặt",-366,-136,364,68,() => Open(settings));
            var quit = Panel("Thoát trò chơi?",490,276);
            art.Plaque(home,"Exit","Thoát",-366,-218,364,68,() => Open(quit));
            art.Plaque(quit,"ConfirmExit","Thoát",0,0,280,58,Quit);
            var detail = art.Plaque(settings,"Detail","",0,55,430,58,CombatDetail.Next);
            var damage = art.Plaque(settings,"Damage","",0,-20,430,58,
                () => DamageNumbers.ShowOthers = !DamageNumbers.ShowOthers);
            void Refresh()
            {
                detail.GetComponentInChildren<Text>().text = "Hiệu ứng chiến đấu   •   " + CombatDetail.Label;
                damage.GetComponentInChildren<Text>().text = "Sát thương người khác   •   " + (DamageNumbers.ShowOthers ? "Bật" : "Tắt");
            }
            detail.onClick.AddListener(Refresh);
            damage.onClick.AddListener(Refresh);
            Refresh();
            _account = Panel("Chọn quê hương",1010,610);
            return _account;

            Transform Panel(string name, int width, int height)
            {
                var panel = Box(transform,name,0,0,width,height,Color.white);
                art.Frame(panel,2);
                Label(panel.transform,name,0,height/2-50,width-80,52,29,Paper);
                art.Plaque(panel.transform,"Back"+name,"Quay lại",0,50-height/2,240,52,Close);
                panel.gameObject.SetActive(false);
                return panel.transform;
            }
        }

        internal void Account() => Open(_account);

        private void Open(Transform panel)
        {
            _home.SetActive(false);
            _dialog = panel.gameObject;
            _dialog.SetActive(true);
        }

        private void Close()
        {
            _dialog.SetActive(false);
            _dialog = null;
            _home.SetActive(true);
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void Update()
        {
            var keys = Keyboard.current;
            if (_dialog && keys?.escapeKey.wasPressedThisFrame == true) Close();
            var events = UnityEngine.EventSystems.EventSystem.current;
            if (keys != null && events && !events.currentSelectedGameObject &&
                (keys.downArrowKey.wasPressedThisFrame || keys.upArrowKey.wasPressedThisFrame))
                (_dialog ? _dialog : _home).GetComponentInChildren<Button>().Select();
            float t = Time.unscaledTime;
            float drift = Mathf.Sin(t*.24f);
            for (int i=1; i<_layers.Length; i++)
            {
                float x = i == 1 ? 32*Mathf.Sin(t*.13f) : (i == 5 ? 0 : i*drift);
                _layers[i].anchoredPosition = Vector2.right * Mathf.Round(x);
            }
            for (int i=0; i<_lamps.Length; i++)
                _lamps[i].localRotation = Quaternion.Euler(0,0,6*Mathf.Sin(1.8f*t+i));
            for (int i=0; i<_lights.Length; i++)
            {
                float phase = t + i*17;
                float x = -180 + i*197%793 + 22*Mathf.Cos(phase*.56f);
                float y = -212 + i*61%315 + 17*Mathf.Sin(phase*.8f);
                _lights[i].rectTransform.anchoredPosition = new Vector2(Mathf.Round(x),Mathf.Round(y));
                _lights[i].canvasRenderer.SetAlpha(.58f+.41f*Mathf.Sin(phase*1.6f));
            }
            _crest.localRotation = Quaternion.Euler(0,0,t*3);
            _hero.sprite = _idle.Frames[(int)(t*_idle.Fps)%_idle.Frames.Length];
            float breath = 1+.012f*Mathf.Sin(t*2.7f);
            _hero.rectTransform.localScale = new Vector3(-1,breath,1);
            _pet.sprite = _poses[(int)(t*7)%_poses.Length];
            _pet.rectTransform.anchoredPosition = new Vector2(116+9*drift,-71+10*Mathf.Sin(2*t));
        }
    }
}
