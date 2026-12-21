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
    public sealed class OriginTracker : MonoBehaviour
    {
        private OriginJourney _journey;
        private HudController _hud;
        private RectTransform _canvas;
        private RectTransform _frame, _buffs, _quest, _eat;
        private Text _title, _task, _action, _fruit, _notice, _chestCount, _log, _crystals;
        private Text _chapter, _supplies, _place;
        private Button _interact, _capsule;
        private readonly Button[] _stones = new Button[3];
        private Text _tips;
        private string _controls;
        private GameObject _chest;
        private float _noticeUntil, _nextRefresh;
        private bool _ready;
        private GameObject _clue;
        private float _clueUntil;

        public void Bind(OriginJourney journey, HudController hud)
        {
            _journey = journey;
            _hud = hud;
            // Cùng chế độ 1280 × 720 Expand với canvas Hành trình, kể cả khi đổi Free Aspect.
            hud.GetComponent<CanvasScaler>().screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            _frame = (RectTransform)hud.transform.Find("PlayerFrame");
            _buffs = (RectTransform)hud.transform.Find("Buffs");
            var page = hud.QuestPage;
            foreach (Transform child in page) child.gameObject.SetActive(false);
            var detail = Box(page, "Nhật ký", 0, 0, 448, 490, Paper).transform;
            var band = Box(detail,"Chapter",0,205,436,66,Paper);
            HudFrames.Paint(band,hud.Frames.Paper);
            Box(band.transform,"Book",-183,0,46,46,Color.white,hud.Icons[HudIcon.Book]);
            _chapter=Label(band.transform,"",26,0,350,48,20,Ink,TextAnchor.MiddleLeft);
            _place=Label(detail,"",0,143,396,34,17,new Color32(130,67,26,255),TextAnchor.MiddleLeft);
            _log=Label(detail,"",0,77,396,94,20,new Color32(21,95,55,255),TextAnchor.UpperLeft);
            Box(detail,"Rule",0,18,402,2,new Color32(205,159,88,255));
            _supplies=Label(detail,"",0,-22,396,70,17,Ink,TextAnchor.MiddleLeft);
            var tips=Box(detail,"Tips",0,-119,410,112,Paper);
            HudFrames.Paint(tips,hud.Frames.Well);
            _tips = Label(tips.transform,"A / D    Di chuyển               F    Tương tác\nTab      Đổi mục tiêu           1    Tấn công\nH          Dùng Linh Đan        K    Mở menu",
                0,0,372,94,16,Ink,TextAnchor.MiddleLeft);
            _controls = _tips.text;
            _capsule = Action(detail,"Capsule","Dùng viên nang   +5 ô",0,-34,330,40,Amber,()=>Redeem(-1));
            for (int i=0;i<_stones.Length;i++)
            {
                int id = OriginBag.BoundArmor+i;
                _stones[i] = Action(detail,"Stone"+i,OriginBag.Name(id-8),130*(i-1),-34,126,40,Amber,()=>Redeem(id));
            }
            var back=Action(detail,"CloseLog","Quay lại",-105,-208,198,48,Amber,()=>hud.SetMenuOpen(false));
            var profiles=Action(detail,"Profiles","Đổi nhân vật",105,-208,198,48,Mint,journey.Leave);
            HudLayout.ButtonFace(back.transform,hud.Frames.Amber);
            HudLayout.ButtonFace(profiles.transform,hud.Frames.Jade);
            foreach (Text text in hud.GetComponentsInChildren<Text>(true))
                if (text.name == "Crystals") _crystals = text;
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
            var panel = Box(_canvas, "Quest", 0, 0, _frame.rect.width, 72, Night);
            HudFrames.Paint(panel,_hud.Frames.Glass);
            _quest = panel.rectTransform;
            _quest.anchorMin = _quest.anchorMax = _quest.pivot = Vector2.up;
            Box(panel.transform, "QuestIcon", -132, 13, 32, 32, Color.white,_hud.Icons[HudIcon.Quest]);
            _title = Label(panel.transform, "", 15, 18, 254, 24, 17, Amber, TextAnchor.MiddleLeft);
            _task = Label(panel.transform, "", 15, -11, 254, 39, 16, Paper, TextAnchor.MiddleLeft);
            panel.raycastTarget = true;
            var open = panel.gameObject.AddComponent<Button>();
            open.navigation = new Navigation { mode = Navigation.Mode.None };
            open.onClick.AddListener(() => { _hud.SetMenuOpen(true); _hud.ShowTab(0); });
            _interact = Action(_canvas, "Talk", "", 0, -231, 288, 46, Amber, _journey.Interact);
            HudLayout.ButtonFace(_interact.transform,_hud.Frames.Amber);
            _action = _interact.GetComponentInChildren<Text>();
            var eat = Action(_canvas, "Eat", "", 0, 0, 166, 38, Mint, _journey.Eat);
            HudLayout.ButtonFace(eat.transform,_hud.Frames.Paper);
            Box(eat.transform,"Fruit",-60,0,29,29,Color.white,_hud.Icons[HudIcon.Fruit]);
            _eat = (RectTransform)eat.transform;
            _eat.anchorMin = _eat.anchorMax = _eat.pivot = Vector2.up;
            _fruit = eat.GetComponentInChildren<Text>();
            _fruit.rectTransform.sizeDelta=new Vector2(120,28);
            _fruit.rectTransform.anchoredPosition=new Vector2(16,0);
            _fruit.resizeTextMaxSize=16;
            var notice = Box(_canvas, "Message", 0, -109, 632, 68, Night);
            _notice = Label(notice.transform, "", 0, 0, 606, 64, 18, Paper);
            _noticeUntil = 0;
            var chest = Box(_canvas, "Kho", 0, 84, 436, 151, Night);
            _chest = chest.gameObject;
            _chestCount = Label(chest.transform, "", 0, 38, 420, 55, 18, Paper);
            Action(chest.transform, "Deposit", "Cất 1", -105, -28, 190, 48, Amber, () => _journey.StoreFruit(true));
            Action(chest.transform, "Withdraw", "Lấy 1", 105, -28, 190, 48, Mint, () => _journey.StoreFruit(false));
            _chest.SetActive(false);
            _ready = true;
            _nextRefresh = 0;
            Refresh();
        }

        public void Notify(string message)
        {
            _notice.text = message;
            _noticeUntil = Time.unscaledTime + 4.5f;
            _nextRefresh = 0;
        }

        public void ShowDenClue(EnemyDefinition boss)
        {
            // Mẩu truyện trong lúc giao chiến. Không bắt người chơi đứng yên giữa bầy tinh anh.
            var panel = Box(_canvas,"Dấu răng trong đá",0,-106,650,100,Night);
            _clue = panel.gameObject;
            HudFrames.Paint(panel,_hud.Frames.Glass);
            var art = _clue.AddComponent<OriginArt>();
            Box(panel.transform,"Cub",-268,0,78,72,Color.white,boss.Sprite).preserveAspect = true;
            Box(panel.transform,"Pipe",-238,-24,54,25,Color.white,art.BrokenPipe()).preserveAspect = true;
            Label(panel.transform,boss.DisplayName + " • " + _journey.Lore.Name,40,27,508,29,18,Amber,TextAnchor.MiddleLeft);
            Label(panel.transform,"Một con non kéo mẩu ống đồng tới chân bạn. Trên cổ con đầu đàn còn mắc thẻ của đoàn khảo sát Thác Bạc.",
                40,-14,508,54,17,Paper,TextAnchor.MiddleLeft);
            _clueUntil = Time.unscaledTime + 6;
            _noticeUntil = 0;
        }

        public void ToggleChest()
        {
            _chest.SetActive(!_chest.activeSelf);
            _nextRefresh = 0;
        }

        private void Update()
        {
            if (!_ready || _canvas == null) return;
            if (_canvas.gameObject.activeSelf == _journey.Available && Time.unscaledTime < _nextRefresh) return;
            _nextRefresh = Time.unscaledTime + 0.1f;
            Refresh();
        }

        private void LateUpdate()
        {
            if (!_ready || !_canvas || !_canvas.gameObject.activeInHierarchy) return;
            Rect safe = Screen.safeArea;
            float scale = Mathf.Max(0.01f, Screen.height / _canvas.rect.height);
            var corner = new Vector2(12 + safe.xMin / scale, -12 - (Screen.height - safe.yMax) / scale);
            _frame.anchoredPosition = corner;
            corner.y -= _frame.rect.height + 4;
            _buffs.anchoredPosition = corner + Vector2.right * 4;
            if (!string.IsNullOrEmpty(_hud.BuffText)) corner.y -= _buffs.rect.height + 4;
            _quest.anchoredPosition = corner;
            _eat.anchoredPosition = corner - Vector2.up * (_quest.rect.height + 5);
        }

        private void Refresh()
        {
            var p = _journey.Profile;
            _canvas.gameObject.SetActive(_journey.Available);
            string objective = _journey.Objective;
            string prompt = _journey.ActionText();
            _interact.gameObject.SetActive(prompt.Length != 0);
            _action.text = "F    " + prompt;
            if (_journey.Home && prompt == "Hái Linh Thảo")
            {
                p.Grow(OriginJourney.Now, _journey.Data);
                _action.text += $"   {p.Ripe}/{_journey.Data.Capacity}";
            }
            _title.text = _journey.Title;
            float dx = _journey.ObjectiveX() - transform.position.x;
            string direction = dx > 1.65f ? "→  " : dx < -1.65f ? "←  " : "";
            if (p.Step == Lesson.Hunt && _journey.Here == "Map_CanhDong") direction = "";
            _task.text = direction + objective;
            long cooldown = Math.Max(0, p.CanEatAt - OriginJourney.Now);
            _fruit.text = cooldown > 0 ? $"Linh Đan   {cooldown}s" : $"H   Linh Đan ×{p.Fruits}";
            if (_clue && Time.unscaledTime >= _clueUntil) Destroy(_clue);
            _notice.transform.parent.gameObject.SetActive(!_clue && Time.unscaledTime < _noticeUntil);
            if (prompt != "Rương cá nhân") _chest.SetActive(false);
            _chestCount.text = $"Linh Đan     Túi  {p.Fruits}     •     Rương  {p.StoredFruit}";
            if (_crystals != null) _crystals.text = "Tinh Thạch: " + p.Crystals;
            _chapter.text=_journey.Title;
            _place.text=_hud.MapName;
            _log.text=objective;
            bool reward = p.Quests.Capsule;
            bool full = p.Inventory.Size >= OriginBag.Maximum;
            _tips.text = p.Step == Lesson.Complete ? _journey.Journal : _controls;
            _tips.lineSpacing = p.Step == Lesson.Complete ? 1.02f : 1.35f;
            _capsule.gameObject.SetActive(reward && !full);
            foreach (var button in _stones) button.gameObject.SetActive(reward && full);
            _supplies.gameObject.SetActive(!reward);
            if (reward && full) _log.text += "\nTúi 80 ô. Đổi viên nang lấy một đá khóa.";
            _supplies.text=$"Đã mở {p.OpenSlots} / 8 chiêu\nLinh Đan  {p.Fruits}      •      Dược Thủy  {p.Potions}";
        }
    }
}
