using System;
using MaPhap.Core;
using MaPhap.Enemies;
using MaPhap.Placeholder;
using MaPhap.World;
using UnityEngine;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    [DefaultExecutionOrder(120)]
    public sealed class OriginTracker : MonoBehaviour
    {
        private OriginJourney _journey;
        private HudController _hud;
        private RectTransform _canvas;
        private RectTransform _frame, _buffs, _quest, _eat;
        private Text _action, _fruit, _chestCount, _log, _crystals;
        private Text _chapter, _supplies, _place;
        private Button _interact, _capsule;
        private readonly Button[] _stones = new Button[3];
        private Text _tips;
        private QuestSpirit _spirit;
        private Text _status;
        private float _statusUntil;
        private NpcDialogue Dialogue => _hud.Dialogue;
        private Text _reward;
        private bool _firstArrival=true;
        private GameObject _chest;
        private float _nextRefresh;
        private bool _ready;
        private Rect _safeArea;
        private Vector2 _layoutSize;
        private bool _hasBuff;
        private GameObject _clue;
        private string _lastPrompt;
        private int _lastFruit=-1,_lastStored=-1,_lastCrystals=-1;
        private long _lastCooldown=-1;
        private float _clueUntil;

        public void Bind(OriginJourney journey, HudController hud)
        {
            _journey = journey;
            _hud = hud;
            _hud.QuestOpened += ShowJournal;
            // Cùng chế độ 1280 × 720 Expand với canvas Hành trình, kể cả khi đổi Free Aspect.
            hud.GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            _frame = (RectTransform)hud.transform.Find("PlayerFrame");
            _buffs = (RectTransform)hud.transform.Find("Buffs");
            var page = hud.QuestPage;
            foreach (Transform child in page) child.gameObject.SetActive(false);
            var detail = Box(page, "Nhật ký", 0, 0, 448, 490, Paper).transform;
            var band = Box(detail,"Chapter",0,204,432,64,Paper);
            HudFrames.Paint(band,hud.Frames.Wood);
            Box(band.transform,"Book",-181,0,46,46,Color.white,hud.Icons[HudIcon.Book]);
            _chapter=Label(band.transform,"",25,11,348,28,20,Amber,TextAnchor.MiddleLeft);
            _place=Label(band.transform,"",25,-13,348,22,15,Mint,TextAnchor.MiddleLeft);
            var target=Box(detail,"Objective",0,122,426,80,Paper);
            HudFrames.Paint(target,hud.Frames.Well);
            Box(target.transform,"Pin",-182,0,36,36,Color.white,hud.Icons[HudIcon.Quest]);
            _log=Label(target.transform,"",20,0,353,69,19,GameUiTheme.Ink,TextAnchor.MiddleLeft);
            var rail=Box(detail,"Tiến độ Cụm 1",0,74,392,6,GameUiTheme.MutedInk);
            _progress=Box(rail.transform,"Fill",0,0,0,0,GameUiTheme.Power);
            _progress.rectTransform.anchorMin=Vector2.zero;
            Box(detail,"Quà",-177,-123,42,42,Color.white,hud.Icons[HudIcon.Chest]);
            _tips=Label(detail,"",0,10,394,112,17,Ink,TextAnchor.MiddleLeft);
            _tips.lineSpacing=1.12f;
            Box(detail,"Rule",0,-54,396,2,new Color32(197,150,85,255));
            _reward=Label(detail,"Phần thưởng",0,-74,396,26,17,GameUiTheme.MutedInk,TextAnchor.MiddleLeft);
            _supplies=Label(detail,"",26,-127,337,76,17,Ink,TextAnchor.UpperLeft);
            _capsule=Action(detail,"Capsule","Dùng viên nang   +5 ô",0,-127,350,46,Amber,()=>Redeem(-1));
            HudLayout.ButtonFace(_capsule.transform,hud.Frames.Amber);
            for (int i=0;i<_stones.Length;i++)
            {
                int id = OriginBag.BoundArmor+i;
                _stones[i]=Action(detail,"Stone"+i,OriginBag.Name(id-8),136*(i-1),-127,134,46,Amber,()=>Redeem(id));
                HudLayout.ButtonFace(_stones[i].transform,hud.Frames.Amber);
            }
            var back=Action(detail,"CloseLog","Quay lại",-105,-205,195,51,Amber,()=>hud.SetMenuOpen(false));
            var guide=Action(detail,"Guide","Chỉ đường",105,-205,195,51,Mint,()=>
            {
                hud.SetMenuOpen(false);
                _spirit.Notify(Direction()+_journey.Objective);
            });
            HudLayout.ButtonFace(back.transform,hud.Frames.Paper);
            HudLayout.ButtonFace(guide.transform,hud.Frames.Jade);
            var options=hud.transform.Find("MenuPanel/Win_ChucNang");
            var profiles=Action(options,"Profiles","Đổi nhân vật",0,-193,412,55,Mint,journey.Leave);
            Box(profiles.transform,"Book",-166,0,33,33,Color.white,hud.Icons[HudIcon.Book]);
            HudLayout.ButtonFace(profiles.transform,hud.Frames.Jade);
            foreach (Text text in hud.GetComponentsInChildren<Text>(true))
                if (text.name == "Crystals") _crystals = text;
        }

        private void OnDestroy()
        {
            if (_hud) _hud.QuestOpened -= ShowJournal;
        }

        private Image _progress;
        private void ShowJournal()
        {
            if (_ready) RefreshJournal(Direction() + _journey.Objective);
        }

        private void Redeem(int id)
        {
            bool used = _journey.UseCapsule(id);
            Refresh();
            if (!used) _log.text = "Túi đã đầy. Dọn một ô rồi thử lại.";
        }

        public void Rebuild()
        {
            _canvas = CanvasRoot("Hành trình", 15);
            _layoutSize = Vector2.zero;
            _hud.Dialogue=new NpcDialogue(_journey,_hud,_canvas);
            _quest = Box(_canvas,"Quest",0,0,_frame.rect.width,86,Color.clear).rectTransform;
            _quest.anchorMin = _quest.anchorMax = _quest.pivot = Vector2.up;
            _spirit = _quest.gameObject.AddComponent<QuestSpirit>();
            _spirit.Build(_journey,_hud,_firstArrival);
            _firstArrival=false;
            _interact = Action(_canvas, "Talk", "", 0, -231, 288, 46, Amber, BeginInteraction);
            HudLayout.ButtonFace(_interact.transform,_hud.Frames.Amber);
            _action = _interact.GetComponentInChildren<Text>();
            var eat = Action(_canvas, "Eat", "", 0, 0, 166, 38, Mint, _journey.Eat);
            HudLayout.ButtonFace(eat.transform,_hud.Frames.Paper);
            Box(eat.transform,"Fruit",-60,0,29,29,Color.white,InventoryIcons.Bag(OriginBag.Fruit, _hud.Icons)).preserveAspect = true;
            _eat = (RectTransform)eat.transform;
            _eat.anchorMin = _eat.anchorMax = _eat.pivot = Vector2.up;
            _fruit = eat.GetComponentInChildren<Text>();
            _fruit.rectTransform.sizeDelta=new Vector2(120,28);
            _fruit.rectTransform.anchoredPosition=new Vector2(16,0);
            _fruit.resizeTextMaxSize=GameUiTheme.Body;
            var status=Box(_canvas,"Status",0,-155,446,44,Night);
            HudFrames.Paint(status,_hud.Frames.Glass);
            _status=Label(status.transform,"",0,0,420,38,17,Paper);
            _statusUntil=0;
            var chest = Box(_canvas, "Kho", 0, 84, 436, 151, Night);
            _chest = chest.gameObject;
            _chestCount = Label(chest.transform, "", 0, 38, 420, 55, 18, Paper);
            Action(chest.transform, "Deposit", "Cất 1", -105, -28, 190, 48, Amber, () => _journey.StoreFruit(true));
            Action(chest.transform, "Withdraw", "Lấy 1", 105, -28, 190, 48, Mint, () => _journey.StoreFruit(false));
            _chest.SetActive(false);
            _lastPrompt=null;
            _lastFruit=_lastStored=_lastCrystals=-1;
            _ready = true;
            _nextRefresh = 0;
            Refresh();
        }

        public void BeginInteraction() => Dialogue.Begin();

        public void Reply(string message)
        {
            if (Dialogue.Open) Dialogue.Reply(message);
            else Status(message);
        }

        public void Status(string message)
        {
            _status.text=message;
            _statusUntil=Time.unscaledTime+3;
            _nextRefresh=0;
        }

        public void Notify(string message)
        {
            _spirit.Notify(message);
            _nextRefresh = 0;
        }

        public void ShowDenClue(EnemyDefinition boss)
        {
            // Mẩu truyện trong lúc giao chiến. Không bắt người chơi đứng yên giữa bầy tinh anh.
            if (_clue)
            {
                _clue.SetActive(true);
                _clueUntil=Time.unscaledTime+6;
                return;
            }
            var panel = Box(_canvas,"Dấu răng trong đá",0,-106,650,100,Night);
            _clue = panel.gameObject;
            HudFrames.Paint(panel,_hud.Frames.Glass);
            var art = _clue.AddComponent<OriginArt>();
            Box(panel.transform,"Cub",-268,0,78,72,Color.white,boss.Sprite).preserveAspect = true;
            Box(panel.transform,"Pipe",-238,-24,54,25,Color.white,art.BrokenPipe()).preserveAspect = true;
            Label(panel.transform,boss.DisplayName + " • " + _journey.Lore.Name,40,27,508,29,18,Amber,TextAnchor.MiddleLeft);
            Label(panel.transform,"Con non đẩy mẩu ống đồng nát tới chân bạn. Trên cổ con đầu đàn mắc thẻ đồng dính máu của đoàn Thác Bạc.",
                40,-14,508,54,17,Paper,TextAnchor.MiddleLeft);
            _clueUntil = Time.unscaledTime + 6;
        }

        public void ToggleChest()
        {
            _chest.SetActive(!_chest.activeSelf);
            _nextRefresh = 0;
        }

        private bool Visible => !Dialogue.Open && _journey.Available && !(_hud.Counter && _hud.Counter.Open);

        private void Update()
        {
            if (!_ready || _canvas == null) return;
            Dialogue.CheckRange();
            if (_canvas.gameObject.activeSelf == Visible && Time.unscaledTime < _nextRefresh) return;
            _nextRefresh = Time.unscaledTime + 0.1f;
            Refresh();
        }

        private void LateUpdate()
        {
            if (!_ready || !_canvas || !_canvas.gameObject.activeInHierarchy) return;
            Dialogue.Position();
            Rect safe = Screen.safeArea;
            var size = _canvas.rect.size;
            bool buff = _hud.HasConditions || !string.IsNullOrEmpty(_hud.BuffText);
            if (size.y <= 0 || (size == _layoutSize && safe == _safeArea && buff == _hasBuff)) return;
            _safeArea = safe;
            _layoutSize = size;
            _hasBuff = buff;
            float scale = Mathf.Max(0.01f, Screen.height / size.y);
            var corner = new Vector2(12 + safe.xMin / scale, -12 - (Screen.height - safe.yMax) / scale);
            _frame.anchoredPosition = corner;
            corner.y -= _frame.rect.height + 4;
            _buffs.anchoredPosition = corner + Vector2.right * 4;
            if (buff) corner.y -= _buffs.rect.height + 4;
            _quest.anchoredPosition = corner;
            _eat.anchoredPosition = new Vector2(corner.x,-_canvas.rect.height+62+safe.yMin/scale);
        }

        private void Refresh()
        {
            var p = _journey.Profile;
            _canvas.gameObject.SetActive(Visible);
            _status.transform.parent.gameObject.SetActive(Time.unscaledTime<_statusUntil);
            string objective = _journey.Objective;
            string prompt = _journey.ActionText();
            _interact.gameObject.SetActive(prompt.Length != 0);

            if (_journey.Home && prompt == "Hái Linh Thảo")
            {
                p.Grow(OriginJourney.Now, _journey.Data);
                prompt += $"   {p.Ripe}/{_journey.Data.Capacity}";
            }
            if (_lastPrompt!=prompt)
            {
                _lastPrompt=prompt;
                _action.text="F    "+prompt;
            }
            if (_clue && _clue.activeSelf && Time.unscaledTime >= _clueUntil) _clue.SetActive(false);
            string direction = Direction();
            _spirit.Tick(objective,direction,!Visible || (_clue && _clue.activeSelf) || _chest.activeSelf);
            long cooldown = Math.Max(0, p.CanEatAt - OriginJourney.Now);
            if (_lastCooldown!=cooldown || _lastFruit!=p.Fruits)
                _fruit.text = cooldown > 0 ? $"Linh Đan   {cooldown}s" : $"H   Linh Đan ×{p.Fruits}";
            if (prompt != "Rương cá nhân") _chest.SetActive(false);
            if (_lastFruit!=p.Fruits || _lastStored!=p.StoredFruit)
                _chestCount.text = $"Linh Đan     Túi  {p.Fruits}     •     Rương  {p.StoredFruit}";
            if (_crystals && _lastCrystals!=p.Crystals) _crystals.text = "Tinh Thạch: " + p.Crystals;
            _lastCooldown=cooldown;
            _lastFruit=p.Fruits;
            _lastStored=p.StoredFruit;
            _lastCrystals=p.Crystals;
            if (_hud.QuestPage.gameObject.activeInHierarchy) RefreshJournal(direction + objective);
        }

        private void RefreshJournal(string objective)
        {
            var p = _journey.Profile;
            _progress.rectTransform.anchorMax=new Vector2(HudPresenter.ChapterProgress(p.Step,p.Quests.Stage),1);
            _chapter.text=_journey.Title;
            _place.text="Đang ở "+_hud.MapName;
            _log.text=objective;
            bool reward = p.Quests.Capsule;
            bool full = p.Inventory.Size >= OriginBag.Maximum;
            _tips.text=_journey.QuestDetails;
            _reward.text=reward ? "Viên Nang Không Gian" : "Phần thưởng";
            _capsule.gameObject.SetActive(reward && !full);
            foreach (var button in _stones) button.gameObject.SetActive(reward && full);
            _supplies.gameObject.SetActive(!reward);
            if (reward && full) _log.text += "\nTúi 80 ô. Đổi viên nang lấy một đá khóa.";
            _supplies.text=_journey.QuestReward;
        }

        private string Direction()
        {
            if (_journey.Profile.Step==Lesson.Hunt && _journey.Here=="Map_CanhDong") return "";
            float dx=_journey.ObjectiveX()-transform.position.x;
            return dx>1.65f ? "→  " : dx< -1.65f ? "←  " : "";
        }
    }
}
