using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Editor
{
    /// <summary>Sprite giao diện (hình tạm, thay được bằng cách ghi đè PNG).</summary>
    public struct HudSprites
    {
        public Sprite White;
        public Sprite Panel;
        public Sprite Button;
        public Sprite Slot;
        public Sprite Wood;
        public Sprite Paper;
        public Sprite Portrait;
        public Sprite Skill1Icon;
        public Sprite Lock;
        public Sprite[] MenuIcons;
    }

    /// <summary>Dựng HUD + Menu bằng uGUI, bố cục kiểu MMORPG chibi cổ điển. Gọi từ BiaRungSceneBuilder.</summary>
    [NoAutoStaticsCleanup]
    public static class HudBuilder
    {
        private static Font _font;
        private static readonly Color Gold = new Color32(0xFF, 0xE0, 0x6A, 0xFF);
        private static readonly Color HpRed = new Color32(0xE8, 0x3A, 0x30, 0xFF);
        private static readonly Color KiBlue = new Color32(0x3A, 0x8C, 0xF0, 0xFF);
        private static readonly Color BarBack = new Color32(0x0A, 0x0E, 0x1C, 0xE6);
        private static readonly Color Ink = new Color32(0x4A, 0x2A, 0x10, 0xFF);
        private static readonly Color InkSoft = new Color32(0x86, 0x5E, 0x36, 0xFF);
        private static readonly Color RowLight = new Color32(0xFF, 0xF6, 0xDC, 0xFF);
        private static readonly Color RowDark = new Color32(0xEF, 0xDB, 0xAE, 0xFF);

        private static readonly (StatType type, string label)[] StatLabels =
        {
            (StatType.Hp, "HP gốc"),
            (StatType.Ki, "KI gốc"),
            (StatType.CongLuc, "Sức đánh gốc"),
            (StatType.Giap, "Giáp gốc"),
            (StatType.ChiMang, "Chí Mạng gốc"),
        };

        public static HudController Build(CharacterStatsComponent player, MeleeStrikeSkill skill1, PlayerElement element, string mapName, HudSprites sp)
        {
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();

            var root = new GameObject("HUD");
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            var hud = root.AddComponent<HudController>();
            Transform r = root.transform;

            // ---------- Khung nhân vật (trên trái) ----------
            RectTransform frame = Img("PlayerFrame", r, sp.Panel, Color.white, true).rectTransform;
            Place(frame, new Vector2(0, 1), new Vector2(10, -10), new Vector2(360, 108));

            RectTransform portraitFrame = Img("PortraitFrame", frame, sp.Slot, Color.white, true).rectTransform;
            Place(portraitFrame, new Vector2(0, 1), new Vector2(10, -10), new Vector2(88, 88));
            var mask = Node("PortraitMask", portraitFrame);
            Stretch(mask, 5);
            mask.gameObject.AddComponent<RectMask2D>();
            Image portrait = Img("Portrait", mask, sp.Portrait, Color.white, false);
            Place(portrait.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 6), new Vector2(96, 144), new Vector2(0.5f, 1));

            Text name = Txt("Name", frame, "M1", 18, Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            Place(name.rectTransform, new Vector2(0, 1), new Vector2(108, -8), new Vector2(240, 22));

            Bar("HP", frame, new Vector2(108, -34), HpRed, sp, out Image hpFill, out Text hpText);
            Bar("KI", frame, new Vector2(108, -58), KiBlue, sp, out Image kiFill, out Text kiText);

            Text tinhLuc = Txt("TinhLuc", frame, "Tinh Lực: 0", 14, Color.white, TextAnchor.MiddleLeft, FontStyle.Normal);
            Place(tinhLuc.rectTransform, new Vector2(0, 1), new Vector2(108, -82), new Vector2(136, 20));

            // Hệ đang dùng (bản thử: phím Q đổi hệ)
            ElementDefinition el = element != null ? element.Current : null;
            Image elementIcon = Img("ElementIcon", frame, el != null ? el.Icon : null, Color.white, false);
            Place(elementIcon.rectTransform, new Vector2(0, 1), new Vector2(250, -81), new Vector2(20, 20));
            elementIcon.preserveAspect = true;
            Text elementText = Txt("ElementName", frame, el != null ? "Hệ " + el.DisplayName : "", 14,
                el != null ? el.EnergyColor : Color.white, TextAnchor.MiddleLeft, FontStyle.Bold);
            Place(elementText.rectTransform, new Vector2(0, 1), new Vector2(274, -82), new Vector2(80, 20));

            // Buff đang có, ngay dưới khung nhân vật
            Text buffText = Txt("Buffs", r, "", 14, Gold, TextAnchor.UpperLeft, FontStyle.Bold);
            Place(buffText.rectTransform, new Vector2(0, 1), new Vector2(16, -122), new Vector2(440, 40));
            hud.BindChoices(player.GetComponent<PlayerVariant>(), player.GetComponent<PlayerDomain>());
            hud.BindBuffs(player.GetComponent<CombatBuffs>(), buffText);

            // ---------- Tên map + nút Menu (trên phải) ----------
            RectTransform mapPanel = Img("MapName", r, sp.Panel, Color.white, true).rectTransform;
            Place(mapPanel, new Vector2(1, 1), new Vector2(-112, -10), new Vector2(200, 38), new Vector2(1, 1));
            Text mapText = Txt("Text", mapPanel, mapName, 16, Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(mapText.rectTransform, 0);
            hud.BindMapName(mapText);
            Button menuButton = Btn("MenuButton", r, "Menu", sp.Button);
            Place((RectTransform)menuButton.transform, new Vector2(1, 1), new Vector2(-10, -10), new Vector2(94, 38), new Vector2(1, 1));

            Text goldText = Txt("Gold", r, "Vàng: 0", 16, Gold, TextAnchor.MiddleRight, FontStyle.Bold);
            Place(goldText.rectTransform, new Vector2(1, 1), new Vector2(-14, -52), new Vector2(300, 24), new Vector2(1, 1));
            hud.BindWallet(player.GetComponent<PlayerWallet>(), goldText);

            // ---------- Khung quái đang chọn (trên phải, dưới tên map và dòng Vàng) ----------
            RectTransform target = Img("TargetFrame", r, sp.Panel, Color.white, true).rectTransform;
            Place(target, new Vector2(1, 1), new Vector2(-10, -80), new Vector2(302, 94), new Vector2(1, 1));
            RectTransform tSlot = Img("PortraitFrame", target, sp.Slot, Color.white, true).rectTransform;
            Place(tSlot, new Vector2(0, 1), new Vector2(9, -11), new Vector2(72, 72));
            Image tPortrait = Img("Portrait", tSlot, null, Color.white, false);
            Stretch(tPortrait.rectTransform, 7);
            tPortrait.preserveAspect = true;
            Text tName = Txt("Name", target, "", 15, Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            Place(tName.rectTransform, new Vector2(0, 1), new Vector2(88, -8), new Vector2(206, 20));
            tName.resizeTextForBestFit = true; // tên Siêu Quái dài
            tName.resizeTextMinSize = 10;
            tName.resizeTextMaxSize = 15;
            Bar("HP", target, new Vector2(88, -30), HpRed, sp, out Image tFill, out Text tHp);
            ((RectTransform)tFill.transform.parent).sizeDelta = new Vector2(204, 20);
            Text tInfo = Txt("Info", target, "", 13, Color.white, TextAnchor.MiddleLeft, FontStyle.Normal);
            Place(tInfo.rectTransform, new Vector2(0, 1), new Vector2(88, -52), new Vector2(206, 18));
            Text tStatus = Txt("Status", target, "", 13, new Color(0.75f, 0.9f, 1f), TextAnchor.MiddleLeft, FontStyle.Normal);
            Place(tStatus.rectTransform, new Vector2(0, 1), new Vector2(88, -70), new Vector2(206, 18));
            root.AddComponent<TargetFrameView>().Bind(player.GetComponent<PlayerFocus>(), element, target.gameObject, tPortrait, tName, tFill, tHp, tInfo, tStatus);
            target.gameObject.SetActive(false);
            root.AddComponent<DamageNumbers>();

            // ---------- Thanh kỹ năng (dưới giữa) ----------
            // Ô 2 trở đi, xếp theo số ô.
            var skills = new List<ActiveSkill>();
            foreach (ActiveSkill other in player.GetComponents<ActiveSkill>()) if (other != skill1) skills.Add(other);
            skills.Sort((a, b) => a.Definition.Slot.CompareTo(b.Definition.Slot));
            var unlocks = player.GetComponent<SkillUnlocks>();
            hud.BindSkills(skills, unlocks);
            const int slotCount = 8, slotSize = 60, gap = 6, pad = 8;
            float barW = slotCount * slotSize + (slotCount - 1) * gap + pad * 2;
            RectTransform skillBar = Img("SkillBar", r, sp.Panel, Color.white, true).rectTransform;
            Place(skillBar, new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(barW, slotSize + pad * 2), new Vector2(0.5f, 0));
            var slots = new List<SkillSlotView>();
            for (int i = 0; i < slotCount; i++)
            {
                RectTransform slot = Img($"Slot_{i + 1}", skillBar, sp.Slot, Color.white, true).rectTransform;
                Place(slot, new Vector2(0, 0), new Vector2(pad + i * (slotSize + gap), pad), new Vector2(slotSize, slotSize), Vector2.zero);

                bool open = unlocks != null ? unlocks.IsUnlocked(i + 1) : i == 0;
                Image icon = Img("Icon", slot, i == 0 ? sp.Skill1Icon : skills.Find(k => k.Definition.Slot == i + 1)?.Icon, Color.white, false);
                Stretch(icon.rectTransform, 7);
                icon.preserveAspect = true;
                icon.enabled = open && icon.sprite != null;

                Image cd = Img("Cooldown", slot, sp.White, new Color(0f, 0f, 0f, 0.6f), false);
                Stretch(cd.rectTransform, 4);
                cd.type = Image.Type.Filled;
                cd.fillMethod = Image.FillMethod.Radial360;
                cd.fillOrigin = (int)Image.Origin360.Top;
                cd.fillClockwise = false;
                cd.fillAmount = 0f;
                cd.enabled = false;

                Image lockBg = Img("Lock", slot, sp.White, new Color(0f, 0f, 0f, 0.55f), false);
                Stretch(lockBg.rectTransform, 4);
                Image lockIcon = Img("Icon", lockBg.transform, sp.Lock, Color.white, false);
                Place(lockIcon.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(24, 24), new Vector2(0.5f, 0.5f));
                lockBg.gameObject.SetActive(!open);

                Text key = Txt("Key", slot, (i + 1).ToString(), 13, Color.white, TextAnchor.UpperLeft, FontStyle.Bold);
                Place(key.rectTransform, new Vector2(0, 1), new Vector2(5, -2), new Vector2(20, 18));

                slots.Add(new SkillSlotView(icon, cd, lockBg.gameObject));
            }

            // ---------- Nút đổi mục tiêu (phải thanh kỹ năng), giống phím Tab ----------
            Button switchButton = Btn("SwitchTargetButton", r, "Đổi\nmục tiêu", sp.Button);
            Place((RectTransform)switchButton.transform, new Vector2(0.5f, 0), new Vector2(barW * 0.5f + 8f, 10), new Vector2(84, slotSize + pad * 2), Vector2.zero);
            hud.BindSwitchTarget(player.GetComponent<PlayerFocus>(), switchButton);

            // ---------- Bảng Menu: dọc bên trái màn hình, khung gỗ, nội dung nền giấy ----------
            var bark = new Color32(79, 46, 33, 255);
            var leather = new Color32(134, 85, 53, 255);
            var leaf = new Color32(33, 102, 63, 255);
            var blue = new Color32(39, 75, 143, 255);
            RectTransform menu = Img("MenuPanel", r, sp.White, bark, false).rectTransform;
            Place(menu, new Vector2(0, .5f), Vector2.zero, new Vector2(456, 720), new Vector2(0, .5f));
            menu.GetComponent<Image>().raycastTarget = true;
            var avatar = portraitFrame.gameObject.AddComponent<Button>();
            avatar.targetGraphic = portraitFrame.GetComponent<Image>();
            avatar.targetGraphic.raycastTarget = true;
            avatar.navigation = new Navigation { mode = Navigation.Mode.None };

            void At(Transform item, float x, float y, float w, float h) =>
                Place((RectTransform)item, Vector2.up, new Vector2(x, -y), new Vector2(w, h));

            Text Label(Transform parent, string id, string label, float x, float y, float w, float h, int size,
                TextAnchor align = TextAnchor.MiddleLeft)
            {
                Text text = Txt(id, parent, label, size, Ink, align, FontStyle.Bold, false);
                At(text.transform, x, y, w, h);
                return text;
            }

            RectTransform Block(Transform parent, string id, Color color, float x, float y, float w, float h)
            {
                var block = Img(id, parent, sp.White, color, false).rectTransform;
                At(block, x, y, w, h);
                return block;
            }

            RectTransform ListArea(Transform parent, int height, out ScrollRect scroll)
            {
                var view = Block(parent, "Viewport", RowDark, 0, 0, 448, 490);
                view.GetComponent<Image>().raycastTarget = true;
                view.gameObject.AddComponent<RectMask2D>();
                var content = Node("Content", view);
                At(content, 0, 0, 440, height);
                scroll = view.gameObject.AddComponent<ScrollRect>();
                scroll.viewport = view;
                scroll.content = content;
                scroll.horizontal = false;
                scroll.movementType = ScrollRect.MovementType.Clamped;
                scroll.scrollSensitivity = 48;
                var track = Block(parent, "Track", new Color32(198, 161, 119, 255), 440, 0, 8, 490);
                track.GetComponent<Image>().raycastTarget = true;
                var thumb = Block(track, "Thumb", leather, 0, 0, 8, 0);
                Stretch(thumb, 0);
                var bar = track.gameObject.AddComponent<Scrollbar>();
                bar.navigation = new Navigation { mode = Navigation.Mode.None };
                bar.direction = Scrollbar.Direction.BottomToTop;
                bar.targetGraphic = thumb.GetComponent<Image>();
                bar.handleRect = thumb;
                scroll.verticalScrollbar = bar;
                return content;
            }

            var header = Block(menu, "Header", leather, 4, 4, 448, 116);
            var face = Node("Avatar", header);
            At(face, 0, 0, 110, 116);
            face.gameObject.AddComponent<RectMask2D>();
            At(Img("Portrait", face, sp.Portrait, Color.white, false).transform, -12, -4, 132, 198);
            var summary = Txt("Summary", header, "M1", 16, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold);
            At(summary.transform, 116, 0, 282, 116);
            summary.supportRichText = true;
            var close = Btn("Close", header, "X", sp.Button, 18);
            At(close.transform, 400, 4, 44, 44);

            var tabs = Block(menu, "Tabs", RowDark, 4, 120, 448, 60);
            string[] ids = { "NhiemVu", "HanhTrang", "KyNang", "BangHoi", "ChucNang" };
            string[] names = { "Nhiệm\nvụ", "Hành\ntrang", "Kỹ\nnăng", "Bang\nhội", "Chức\nnăng" };
            var tabButtons = new List<Button>();
            var pages = new List<GameObject>();
            for (int i = 0; i < ids.Length; i++)
            {
                var tab = Btn("Open_" + ids[i], tabs, "", sp.White);
                At(tab.transform, 2 + 89 * i, 3, 87, 54);
                tab.image.color = bark;
                var fill = Block(tab.transform, "Face", RowLight, 2, 2, 83, 49);
                Block(fill, "Light", new Color(1, 1, 1, .45f), 2, 1, 79, 4);
                Label(fill, "Label", names[i], 0, 0, 83, 49, 17, TextAnchor.MiddleCenter);
                tab.targetGraphic = fill.GetComponent<Image>();
                var colors = tab.colors;
                colors.fadeDuration = 0;
                colors.disabledColor = new Color32(122, 240, 158, 255);
                colors.pressedColor = new Color32(255, 188, 93, 255);
                tab.colors = colors;
                tabButtons.Add(tab);
                pages.Add(Block(menu, "Win_" + ids[i], RowDark, 4, 183, 448, 490).gameObject);
            }

            var footer = Block(menu, "Wallet", leather, 4, 676, 448, 40);
            At(Img("Coin", footer, sp.MenuIcons[6], Color.white, false).transform, 2, -2, 44, 44);
            Text bagGold = Txt("Gold", footer, "", 16, Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            At(bagGold.transform, 45, 0, 214, 40);
            At(Img("Gem", footer, sp.MenuIcons[7], Color.white, false).transform, 255, -2, 44, 44);
            At(Txt("Crystals", footer, "Tinh Thạch: —", 16, Gold, TextAnchor.MiddleLeft, FontStyle.Bold).transform,
                298, 0, 148, 40);

            var bag = ListArea(pages[1].transform, 2282, out var bagScroll);
            string[] gear = { "Áo", "Quần", "Găng", "Giày", "Ngọc Tinh Cầu", "Cải Trang" };
            for (int i = 0; i < gear.Length; i++)
            {
                var band = Block(bag, "Equipment_" + i, RowLight, 0, 62 * i, 440, 60);
                var cell = Block(band, "Slot", RowDark, 2, 2, 56, 56);
                Stretch(Img("Symbol", cell, sp.MenuIcons[i], Color.white, false).rectTransform, 1);
                Label(band, "Item", gear[i], 70, 0, 340, 31, 18).color = blue;
                Label(band, "State", "Chưa trang bị", 70, 29, 340, 26, 15).color = InkSoft;
            }
            Label(bag, "Capacity", "Túi đồ     0 / 30 ô", 12, 372, 240, 48, 18);
            Label(bag, "Limit", "Tối đa 80 ô", 260, 372, 166, 48, 15, TextAnchor.MiddleRight);
            for (int i = 0; i < 30; i++)
            {
                var slot = Block(bag, "BagSlot_" + i, RowLight, 0, 422 + i * 62, 440, 60);
                var cell = Block(slot, "Cell", new Color32(217, 193, 155, 255), 2, 2, 56, 56);
                Label(cell, "Index", (i + 1).ToString(), 0, 0, 56, 56, 15, TextAnchor.MiddleCenter).color = InkSoft;
            }

            var training = ListArea(pages[2].transform, 1060, out var skillScroll);
            var rows = new List<StatRowView>();
            for (int i = 0; i < StatLabels.Length; i++)
            {
                var row = Block(training, "Row_" + StatLabels[i].type, RowLight, 0, i * 74, 440, 72);
                Text value = Label(row, "Value", "", 10, 0, 367, 30, 17);
                value.color = blue;
                Text info = Label(row, "Info", "", 10, 27, 366, 42, 15);
                info.color = leaf;
                info.fontStyle = FontStyle.Normal;
                Button open = Btn("Open", row, "+", sp.Button, 25);
                At(open.transform, 380, 9, 54, 54);
                rows.Add(new StatRowView(StatLabels[i].type, StatLabels[i].label, value, info, open));
            }
            Label(training, "Heading", "Kỹ năng", 12, 370, 420, 46, 18);
            var icons = new List<Image>();
            var levels = new List<Text>();
            var skillNames = new List<Text>();
            var costs = new List<Text>();
            var details = new List<Button>();
            for (int i = 0; i < slots.Count; i++)
            {
                var button = Btn("Skill_" + (i + 1), training, "", sp.White);
                At(button.transform, 0, 416 + 80 * i, 440, 78);
                button.image.color = RowLight;
                var slot = Img("Frame", button.transform, sp.Slot, Color.white, true);
                At(slot.transform, 5, 6, 66, 66);
                var icon = Img("Icon", slot.transform, slots[i].IconSprite, Color.white, false);
                Stretch(icon.rectTransform, 6);
                icons.Add(icon);
                var nameText = Label(button.transform, "Name", "", 80, 2, 276, 45, 17);
                nameText.color = blue;
                skillNames.Add(nameText);
                var cost = Label(button.transform, "Cost", "", 80, 45, 350, 26, 15);
                cost.color = leaf;
                costs.Add(cost);
                levels.Add(Label(button.transform, "Level", "", 357, 0, 76, 44, 15, TextAnchor.MiddleRight));
                details.Add(button);
            }

            var detail = Block(pages[2].transform, "Detail", RowLight, 0, 0, 448, 490);
            detail.GetComponent<Image>().raycastTarget = true;
            Button dismiss = Btn("Return", detail, "Trở lại", sp.Button);
            At(dismiss.transform, 8, 8, 100, 44);
            var infoView = Block(detail, "InfoView", RowLight, 16, 66, 416, 411);
            infoView.GetComponent<Image>().raycastTarget = true;
            infoView.gameObject.AddComponent<RectMask2D>();
            Text skillText = Label(infoView, "Description", "", 0, 0, 412, 400, 17);
            skillText.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var infoScroll = infoView.gameObject.AddComponent<ScrollRect>();
            infoScroll.viewport = infoView;
            infoScroll.content = skillText.rectTransform;
            infoScroll.horizontal = false;
            infoScroll.scrollSensitivity = 40;
            infoScroll.movementType = ScrollRect.MovementType.Clamped;
            skillText.alignment = TextAnchor.UpperLeft;
            skillText.lineSpacing = 1.18f;
            detail.gameObject.SetActive(false);

            void Pending(Transform parent, string heading, params string[] labels)
            {
                Label(parent, "Heading", heading, 10, 0, 428, 56, 18, TextAnchor.MiddleCenter);
                for (int i = 0; i < labels.Length; i++)
                {
                    var band = Block(parent, "Entry_" + i, RowLight, 0, 56 + i * 68, 448, 66);
                    Label(band, "Label", labels[i], 16, 0, 246, 66, 18).color = blue;
                    Label(band, "State", "Chưa mở", 268, 0, 164, 66, 15, TextAnchor.MiddleRight).color = InkSoft;
                }
            }
            Pending(pages[0].transform, "Nhiệm vụ", "Chính tuyến", "Rèn luyện", "Hằng ngày");
            Pending(pages[3].transform, "Chưa tham gia bang hội", "Tìm bang hội", "Thành viên", "Tin nhắn");
            Pending(pages[4].transform, "Ma Pháp Huyễn Giới", "Cờ PK", "Treo máy", "Đổi khu", "Cài đặt");
            hud.BindMenu(avatar, bagGold, icons, levels, skillNames, costs, details, dismiss, bagScroll, skillScroll);

            // ---------- Bảng nhỏ cộng điểm (+1 / +10 / +100) ----------
            Image dim = Img("UpgradePopup", r, sp.White, new Color(0, 0, 0, 0.45f), false);
            Stretch(dim.rectTransform, 0);
            dim.raycastTarget = true;
            RectTransform box = Img("Box", dim.transform, sp.Wood, Color.white, true).rectTransform;
            Place(box, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460, 330), new Vector2(0.5f, 0.5f));
            Text pTitle = Txt("Title", box, "Cộng HP gốc", 21, Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            Place(pTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -16), new Vector2(360, 30), new Vector2(0.5f, 1));
            Text pInfo = Txt("Info", box, "", 15, Color.white, TextAnchor.MiddleCenter, FontStyle.Normal);
            Place(pInfo.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -52), new Vector2(420, 24), new Vector2(0.5f, 1));
            var pButtons = new Button[UpgradePopupView.Counts.Length];
            var pTexts = new Text[UpgradePopupView.Counts.Length];
            for (int i = 0; i < pButtons.Length; i++)
            {
                Button b = Btn($"Add{UpgradePopupView.Counts[i]}", box, "", sp.Button, 17);
                Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(0, -92 - i * 72), new Vector2(400, 60), new Vector2(0.5f, 1));
                pButtons[i] = b;
                pTexts[i] = b.GetComponentInChildren<Text>();
            }
            Button pClose = Btn("Close", box, "X", sp.Button);
            Place((RectTransform)pClose.transform, new Vector2(1, 1), new Vector2(-12, -12), new Vector2(40, 38), new Vector2(1, 1));
            var popup = new UpgradePopupView(dim.gameObject, pTitle, pInfo, pButtons, pTexts, pClose);

            // ---------- Bảng hồi sinh (tổng quan v3, mục 05) ----------
            RectTransform death = Img("DeathPanel", r, sp.Wood, Color.white, true).rectTransform;
            death.GetComponent<Image>().raycastTarget = true;
            Place(death, new Vector2(0.5f, 0.5f), new Vector2(0, 70), new Vector2(440, 230), new Vector2(0.5f, 0.5f));
            Text dTitle = Txt("Title", death, "Bạn đã kiệt sức", 24, Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            Place(dTitle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -18), new Vector2(400, 32), new Vector2(0.5f, 1));
            Text dInfo = Txt("Info", death, "Tinh Lực và Tinh Năng được giữ nguyên", 15, Color.white, TextAnchor.MiddleCenter, FontStyle.Normal);
            Place(dInfo.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -52), new Vector2(400, 24), new Vector2(0.5f, 1));
            Button goHome = Btn("GoHome", death, "Về nhà (miễn phí, HP và KI đầy)", sp.Button, 17);
            Place((RectTransform)goHome.transform, new Vector2(0.5f, 1), new Vector2(0, -88), new Vector2(380, 54), new Vector2(0.5f, 1));
            Button reviveHere = Btn("ReviveHere", death, "Hồi sinh tại chỗ (tốn Vàng, chưa mở)", sp.Button, 17);
            Place((RectTransform)reviveHere.transform, new Vector2(0.5f, 1), new Vector2(0, -152), new Vector2(380, 54), new Vector2(0.5f, 1));
            reviveHere.interactable = false;
            hud.BindDeath(player.GetComponent<PlayerRespawn>(), death.gameObject, goHome);
            death.gameObject.SetActive(false);

            // Giá trị ban đầu (để thấy ngay trong Editor; khi chơi HudController tự cập nhật)
            CharacterStats s = player.Stats;
            hpText.text = $"{NumberFormat.Full(s.Hp)}/{NumberFormat.Full(s.MaxHp)}";
            kiText.text = $"{NumberFormat.Full(s.Ki)}/{NumberFormat.Full(s.MaxKi)}";
            summary.text = HudController.HeaderText(s, 1);
            foreach (StatRowView row in rows) row.Refresh(s);
            popup.Refresh(s, StatType.Hp, StatLabels[0].label);

            hud.Bind(player, skill1, hpFill, hpText, kiFill, kiText, tinhLuc, slots, menu.gameObject, menuButton, close,
                tabButtons, pages, summary, rows, popup);
            hud.BindElement(element, elementIcon, elementText, skillText);

            foreach (var page in pages) page.SetActive(false);
            hud.ShowTab(1);
            menu.gameObject.SetActive(false);
            dim.gameObject.SetActive(false);
            return hud;
        }

        // ---------- Tiện ích dựng UI ----------

        private static void Bar(string label, Transform parent, Vector2 pos, Color fillColor, HudSprites sp, out Image fill, out Text text)
        {
            Image back = Img($"{label}Bar", parent, sp.White, BarBack, false);
            Place(back.rectTransform, new Vector2(0, 1), pos, new Vector2(240, 20));
            fill = Img("Fill", back.transform, sp.White, fillColor, false);
            Stretch(fill.rectTransform, 2);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 1f;
            Text tag = Txt("Label", back.transform, label, 12, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold);
            Stretch(tag.rectTransform, 0);
            tag.rectTransform.offsetMin = new Vector2(6, 0);
            text = Txt("Value", back.transform, "0/0", 13, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(text.rectTransform, 0);
        }

        private static RectTransform Node(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static Image Img(string name, Transform parent, Sprite sprite, Color color, bool sliced)
        {
            RectTransform rt = Node(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            img.raycastTarget = false;
            return img;
        }

        private static Text Txt(string name, Transform parent, string value, int size, Color color, TextAnchor align, FontStyle style,
            bool outline = true)
        {
            RectTransform rt = Node(name, parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = _font;
            t.text = value;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            if (outline)
            {
                var o = rt.gameObject.AddComponent<Outline>();
                o.effectColor = new Color(0, 0, 0, 0.85f);
                o.effectDistance = new Vector2(1, -1);
            }
            return t;
        }

        private static Button Btn(string name, Transform parent, string label, Sprite sprite, int fontSize = 15)
        {
            Image img = Img(name, parent, sprite, Color.white, true);
            img.raycastTarget = true;
            var b = img.gameObject.AddComponent<Button>();
            ColorBlock colors = b.colors;
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.8f);
            colors.highlightedColor = new Color(1f, 0.95f, 0.8f);
            b.colors = colors;
            b.navigation = new Navigation { mode = Navigation.Mode.None }; // bấm chuột xong, phím Enter/WASD không điều khiển nút nữa
            Text t = Txt("Text", img.transform, label, fontSize, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(t.rectTransform, 0);
            return b;
        }

        private static void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot ?? new Vector2(0, 1);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        private static void Stretch(RectTransform rt, float inset)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(inset, inset);
            rt.offsetMax = new Vector2(-inset, -inset);
        }
    }
}
