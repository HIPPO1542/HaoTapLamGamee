using System;
using MaPhap.Core;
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
        private Button _interact;
        private GameObject _chest;
        private float _noticeUntil, _nextRefresh;
        private bool _ready;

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
            var detail = Box(page, "Nhật ký", 0, 0, 440, 480, Paper).transform;
            Label(detail, "NHẬT KÝ HÀNH TRÌNH", 0, 204, 418, 42, 20, Ink);
            _log = Label(detail, "", 0, 32, 393, 292, 18, Ink, TextAnchor.UpperLeft);
            Action(detail, "CloseLog", "Quay lại", -104, -189, 188, 52, Amber, () => hud.SetMenuOpen(false));
            Action(detail, "Profiles", "Đổi nhân vật", 104, -189, 188, 52, Mint, journey.Leave);
            foreach (Text text in hud.GetComponentsInChildren<Text>(true))
                if (text.name == "Crystals") _crystals = text;
        }

        public void Rebuild()
        {
            _canvas = CanvasRoot("Hành trình", 15);
            var panel = Box(_canvas, "Quest", 0, 0, _frame.rect.width, 78, Night);
            _quest = panel.rectTransform;
            _quest.anchorMin = _quest.anchorMax = _quest.pivot = Vector2.up;
            Box(panel.transform, "Accent", -178, 0, 4, 78, Amber);
            _title = Label(panel.transform, "", 2, 20, 330, 27, 19, Amber, TextAnchor.MiddleLeft);
            _task = Label(panel.transform, "", 2, -12, 330, 43, 17, Paper, TextAnchor.MiddleLeft);
            panel.raycastTarget = true;
            var open = panel.gameObject.AddComponent<Button>();
            open.navigation = new Navigation { mode = Navigation.Mode.None };
            open.onClick.AddListener(() => { _hud.SetMenuOpen(true); _hud.ShowTab(0); });
            _interact = Action(_canvas, "Talk", "", 0, -177, 346, 52, Amber, _journey.Interact);
            _action = _interact.GetComponentInChildren<Text>();
            var eat = Action(_canvas, "Eat", "", 0, 0, 176, 43, Mint, _journey.Eat);
            _eat = (RectTransform)eat.transform;
            _eat.anchorMin = _eat.anchorMax = _eat.pivot = Vector2.up;
            _fruit = eat.GetComponentInChildren<Text>();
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

        public void ToggleChest()
        {
            _chest.SetActive(!_chest.activeSelf);
            _nextRefresh = 0;
        }

        private void Update()
        {
            if (!_ready || _canvas == null || Time.unscaledTime < _nextRefresh) return;
            _nextRefresh = Time.unscaledTime + 0.1f;
            Refresh();
        }

        private void LateUpdate()
        {
            if (!_ready || !_canvas || !_canvas.gameObject.activeInHierarchy) return;
            Rect safe = Screen.safeArea;
            float scale = Mathf.Max(0.01f, Screen.height / _canvas.rect.height);
            var corner = new Vector2(16 + safe.xMin / scale, -16 - (Screen.height - safe.yMax) / scale);
            _frame.anchoredPosition = corner;
            corner.y -= _frame.rect.height + 8;
            _buffs.anchoredPosition = corner + Vector2.right * 4;
            if (!string.IsNullOrEmpty(_hud.BuffText)) corner.y -= _buffs.rect.height + 4;
            _quest.anchoredPosition = corner;
            _eat.anchoredPosition = corner - Vector2.up * (_quest.rect.height + 8);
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
            if (p.Step == Lesson.Hunt && _journey.Here == "Map_CanhDong" || p.Step == Lesson.Complete && !_journey.Village && !_journey.Station) direction = "";
            _task.text = direction + objective;
            long cooldown = Math.Max(0, p.CanEatAt - OriginJourney.Now);
            _fruit.text = cooldown > 0 ? $"Linh Đan   {cooldown}s" : $"H   Linh Đan ×{p.Fruits}";
            _notice.transform.parent.gameObject.SetActive(Time.unscaledTime < _noticeUntil);
            if (prompt != "Rương cá nhân") _chest.SetActive(false);
            _chestCount.text = $"Linh Đan     Túi  {p.Fruits}     •     Rương  {p.StoredFruit}";
            if (_crystals != null) _crystals.text = "Tinh Thạch: " + p.Crystals;
            _log.text = $"{p.Name}    •    {_journey.Lore.Name}\n\n{_journey.Title}\n{objective}\n\n" +
                $"Đã mở {p.OpenSlots} chiêu    •    Tinh Thạch  {p.Crystals}\nLinh Đan  {p.Fruits}    •    Dược Thủy  {p.Potions}\n\n" +
                "A / D  Di chuyển     F  Tương tác\nTab  Chọn mục tiêu     1  Đánh\nH  Dùng Linh Đan     K  Mở menu";
        }
    }
}
