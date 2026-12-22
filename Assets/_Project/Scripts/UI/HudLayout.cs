using MaPhap.Placeholder;
using UnityEngine;
using UnityEngine.UI;
using static MaPhap.UI.OriginUi;

namespace MaPhap.UI
{
    // Áp dụng một lần lên các điều khiển đã được HudBuilder gắn trong các scene.
    internal sealed class HudLayout
    {
        private readonly Transform _root, _menu;
        private readonly HudFrames _frames;
        private readonly HudIcons _icons;
        private readonly Image[] _tabs = new Image[5];
        private readonly Text[] _labels = new Text[5];
        private readonly CanvasGroup _target;
        private static readonly Color Brown = new Color32(46,46,57,255);
        private static readonly Color Cream = new Color32(255,241,206,255);
        private static readonly Color Honey = new Color32(255,217,104,255);

        public HudLayout(Transform root, HudIcons icons, HudFrames frames)
        {
            _root=root;
            _menu=root.Find("MenuPanel");
            _icons=icons;
            _frames=frames;
            root.GetComponent<CanvasScaler>().screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            Player();
            Target();
            _target=root.Find("TargetFrame").gameObject.AddComponent<CanvasGroup>();
            Toolbar();
            Menu();
        }

        private static void At(Transform t, float x, float y, float w, float h, float anchorX=0, float anchorY=1)
        {
            var r = (RectTransform)t;
            r.anchorMin=r.anchorMax=r.pivot=new Vector2(anchorX,anchorY);
            r.anchoredPosition=new Vector2(x,y);
            r.sizeDelta=new Vector2(w,h);
        }

        private static Text Fit(Transform t, int size, Color color, TextAnchor alignment=TextAnchor.MiddleLeft)
        {
            Text text=t.GetComponent<Text>();
            text.resizeTextForBestFit=true;
            text.resizeTextMinSize=11;
            text.resizeTextMaxSize=text.fontSize=size;
            text.alignment=alignment;
            text.color=color;
            text.verticalOverflow=VerticalWrapMode.Truncate;
            return text;
        }

        public static void ButtonFace(Transform t, Sprite face)
        {
            HudFrames.Paint(t.GetComponent<Image>(),face);
            var text=t.GetComponentInChildren<Text>(true);
            text.color=Brown;
            var outline=text.GetComponent<Outline>();
            if (outline) outline.enabled=false;
        }

        private Image Picture(Transform parent,HudIcon id,float x,float y,float size)
        {
            var image=Box(parent,"Icon_"+id,0,0,size,size,Color.white,_icons[id]);
            image.preserveAspect=true;
            At(image.transform,x,-y,size,size);
            return image;
        }

        private void Meter(Transform panel,string path,float x,float y,float w)
        {
            var bar=panel.Find(path);
            At(bar,x,-y,w,19);
            HudFrames.Paint(bar.GetComponent<Image>(),_frames.Bar);
            var fill=bar.Find("Fill").GetComponent<Image>();
            fill.rectTransform.offsetMin=Vector2.one*3;
            fill.rectTransform.offsetMax=Vector2.one*-3;
            fill.color=path=="HPBar" ? new Color32(232,55,53,255) : new Color32(42,148,244,255);
            var shine=Box(fill.transform,"Light",0,0,0,3,new Color(1,1,1,.27f)).rectTransform;
            shine.anchorMin=Vector2.up;
            shine.anchorMax=Vector2.one;
            shine.anchoredPosition=new Vector2(0,-1.5f);
            var value=bar.Find("Value");
            At(value,24,0,w-29,19);
            Fit(value,14,Color.white,TextAnchor.MiddleCenter);
        }

        private void Player()
        {
            var frame=_root.Find("PlayerFrame");
            At(frame,12,-12,316,88);
            HudFrames.Paint(frame.GetComponent<Image>(),_frames.Glass);
            var portrait=frame.Find("PortraitFrame");
            HudFrames.Paint(portrait.GetComponent<Image>(),_frames.Active);
            At(portrait,7,-7,74,74);
            At(portrait.Find("PortraitMask/Portrait"),0,5,84,126,.5f);
            At(frame.Find("Name"),91,-4,130,23);
            Fit(frame.Find("Name"),17,Honey);
            At(frame.Find("ElementIcon"),228,-6,18,18);
            At(frame.Find("ElementName"),248,-5,64,21);
            Meter(frame,"HPBar",91,27,217);
            Meter(frame,"KIBar",91,47,217);
            At(frame.Find("TinhLuc"),94,-66,214,21);
            Fit(frame.Find("TinhLuc"),14,Cream).fontStyle=FontStyle.Bold;
            At(_root.Find("Buffs"),14,-106,312,40);

            var map=_root.Find("MapName");
            At(map,-115,-12,255,46,1);
            HudFrames.Paint(map.GetComponent<Image>(),_frames.Glass);
            Picture(map,HudIcon.Map,8,6,34);
            At(map.Find("Text"),42,0,204,46);
            Fit(map.Find("Text"),16,Cream,TextAnchor.MiddleCenter).horizontalOverflow=HorizontalWrapMode.Wrap;
            var open=_root.Find("MenuButton");
            At(open,-12,-12,98,46,1);
            ButtonFace(open,_frames.Amber);
            open.Find("Text").GetComponent<Text>().fontSize=17;
            var gold=_root.Find("Gold");
            At(gold,-24,-61,245,22,1);
            Fit(gold,15,Honey,TextAnchor.MiddleRight);
        }

        private void Target()
        {
            var target=_root.Find("TargetFrame");
            At(target,0,-12,268,88,.5f);
            HudFrames.Paint(target.GetComponent<Image>(),_frames.Glass);
            var portrait=target.Find("PortraitFrame");
            At(portrait,7,-11,64,64);
            HudFrames.Paint(portrait.GetComponent<Image>(),_frames.Socket);
            At(target.Find("Name"),76,-4,185,21);
            Fit(target.Find("Name"),16,Honey);
            Meter(target,"HPBar",76,26,185);
            At(target.Find("Info"),77,-46,185,18);
            At(target.Find("Status"),77,-64,185,18);
            Fit(target.Find("Info"),13,Cream);
            Fit(target.Find("Status"),13,new Color32(170,243,205,255));
        }

        private void Toolbar()
        {
            var bar=_root.Find("SkillBar");
            HudFrames.Paint(bar.GetComponent<Image>(),_frames.Wood);
            At(bar,-38,8,486,66,.5f,0);
            for (int i=0;i<8;i++)
            {
                var slot=bar.Find("Slot_"+(i+1));
                At(slot,7+i*59,6,56,54,0,0);
                HudFrames.Paint(slot.GetComponent<Image>(),i==0?_frames.Active:_frames.Socket);
                var icon=(RectTransform)slot.Find("Icon");
                icon.offsetMin=Vector2.one*5;
                icon.offsetMax=Vector2.one*-5;
                At(slot.Find("Key"),4,-1,16,16);
                var overlay=slot.Find("Lock").GetComponent<Image>();
                overlay.color=new Color32(21,14,18,105);
            }
            var swap=_root.Find("SwitchTargetButton");
            At(swap,247,9,72,64,.5f,0);
            ButtonFace(swap,_frames.Jade);
            swap.Find("Text").GetComponent<Text>().fontSize=14;
        }

        private void Menu()
        {
            _menu.GetComponent<Image>().color=new Color32(15,30,47,255);
            var header=_menu.Find("Header");
            HudFrames.Paint(header.GetComponent<Image>(),_frames.Wood);
            var portrait=header.Find("Avatar");
            At(portrait,9,-9,98,98);
            var frame=portrait.gameObject.AddComponent<Image>();
            frame.raycastTarget=false;
            HudFrames.Paint(frame,_frames.Active);
            At(portrait.Find("Portrait"),5,-5,88,132);
            var mask=portrait.GetComponent<RectMask2D>();
            mask.padding=new Vector4(5,5,5,5);
            At(header.Find("Summary"),119,-4,281,108);
            Fit(header.Find("Summary"),17,Cream);
            At(header.Find("Close"),402,-6,40,40);
            ButtonFace(header.Find("Close"),_frames.Amber);
            header.Find("Close/Text").GetComponent<Text>().text="×";
            var tabs=_menu.Find("Tabs");
            tabs.GetComponent<Image>().color=Night;
            for (int i=0;i<5;i++)
            {
                var tab=tabs.GetChild(i);
                var face=tab.Find("Face");
                At(tab,2+89*i,-1,88,58);
                At(face,0,0,88,58);
                face.Find("Light").gameObject.SetActive(false);
                _tabs[i]=face.GetComponent<Image>();
                var label=face.Find("Label");
                At(label,1,-32,86,21);
                _labels[i]=Fit(label,15,Brown,TextAnchor.MiddleCenter);
                _labels[i].text=_labels[i].text.Replace('\n',' ');
                Picture(face,(HudIcon)i,28,3,32);
                Box(face,"Current",0,-27,62,3,new Color32(255,231,147,255));
                var button=tab.GetComponent<Button>();
                var colors=button.colors;
                colors.disabledColor=Color.white;
                colors.pressedColor=new Color32(245,211,142,255);
                button.colors=colors;
            }
            var wallet=_menu.Find("Wallet");
            HudFrames.Paint(wallet.GetComponent<Image>(),_frames.Wood);
            wallet.Find("Coin").GetComponent<Image>().sprite=_icons[HudIcon.Gold];
            wallet.Find("Gem").GetComponent<Image>().sprite=_icons[HudIcon.Gem];
            At(wallet.Find("Coin"),10,-4,32,32);
            At(wallet.Find("Gem"),226,-5,30,30);
            At(wallet.Find("Gold"),48,0,175,40);
            Fit(wallet.Find("Gold"),16,Honey);
            At(wallet.Find("Crystals"),262,0,180,40);
            Fit(wallet.Find("Crystals"),16,new Color32(156,238,255,255));
            foreach(string id in new[]{"Win_HanhTrang","Win_KyNang"})
            {
                var page=_menu.Find(id);
                page.GetComponent<Image>().color=Cream;
                page.Find("Viewport").GetComponent<Image>().color=new Color32(209,179,132,255);
                page.Find("Track/Thumb").GetComponent<Image>().color=new Color32(46,118,121,255);
                int index=0;
                foreach(Transform line in page.Find("Viewport/Content"))
                {
                    if (line.TryGetComponent<Image>(out var bg))
                        bg.color=index++%2==0 ? Cream : new Color32(247,226,185,255);
                }
            }
            Inventory(_menu.Find("Win_HanhTrang"));
            Training(_menu.Find("Win_KyNang"));
            Rows(_menu.Find("Win_NhiemVu"),"Nhiệm vụ",HudIcon.Quest,HudIcon.Fist,HudIcon.Book);
            Rows(_menu.Find("Win_BangHoi"),"Chưa tham gia bang hội",HudIcon.Lens,HudIcon.Members,HudIcon.Mail);
            Rows(_menu.Find("Win_ChucNang"),"Chức năng",HudIcon.Flag,HudIcon.Rest,HudIcon.Gate,HudIcon.Options);
            var option = _menu.Find("Win_ChucNang/Entry_3");
            var quality = Object.Instantiate(option, option.parent, false);
            quality.name = "CombatDetail";
            for (int i = 0; i < 5; i++)
            {
                var row = i == 4 ? quality : option.parent.Find("Entry_" + i);
                At(row,5,-56-i*57,438,55);
                At(row.Find("Label"),72,0,240,55);
                At(row.Find("State"),315,0,106,55);
                foreach (Transform child in row)
                    if (child.GetComponent<Image>()) At(child,14,-7,41,41);
            }
            quality.Find("Label").GetComponent<Text>().text = "Hiệu ứng chiến đấu";
            var mode = quality.Find("State").GetComponent<Text>();
            mode.text = Core.CombatDetail.Label;
            mode.color = Brown;
            var cycle = quality.gameObject.AddComponent<Button>();
            cycle.targetGraphic = quality.GetComponent<Image>();
            cycle.targetGraphic.raycastTarget = true;
            cycle.onClick.AddListener(() =>
            {
                Core.CombatDetail.Next();
                mode.text = Core.CombatDetail.Label;
            });
            var title = option.Find("Label").GetComponent<Text>();
            title.text = "Sát thương người khác";
            title.resizeTextForBestFit = true;
            title.resizeTextMinSize = 13;
            title.resizeTextMaxSize = 18;
            At(title.transform,72,0,260,55);
            var state = option.Find("State").GetComponent<Text>();
            At(state.transform,338,0,83,55);
            void RefreshOption()
            {
                state.text = DamageNumbers.ShowOthers ? "Bật" : "Tắt";
                state.color = DamageNumbers.ShowOthers ? new Color32(10,101,81,255) : Brown;
            }
            RefreshOption();
            var optionButton = option.gameObject.AddComponent<Button>();
            optionButton.targetGraphic = option.GetComponent<Image>();
            optionButton.targetGraphic.raycastTarget = true;
            optionButton.onClick.AddListener(() =>
            {
                DamageNumbers.ShowOthers = !DamageNumbers.ShowOthers;
                RefreshOption();
            });

            foreach (var path in new[]{"UpgradePopup","DeathPanel"})
            {
                var panel=path=="UpgradePopup" ? _root.Find("UpgradePopup/Box") : _root.Find(path);
                HudFrames.Paint(panel.GetComponent<Image>(),_frames.Wood);
                foreach(var button in panel.GetComponentsInChildren<Button>(true))
                    ButtonFace(button.transform,_frames.Amber);
            }
        }

        private void Inventory(Transform page)
        {
            var view=page.Find("Viewport");
            var scroll=view.GetComponent<ScrollRect>();
            var bag=scroll.content;
            At(view,0,-44,440,446);
            At(page.Find("Track"),440,-44,8,446);
            const float rowHeight=66, inventoryTop=6*rowHeight;
            // Nhảy tới phần cần xem, vẫn có thể kéo liền từ trang bị tới ô thứ 30.
            Image Jump(float x,string id,string label,float y)
            {
                var b=Action(page,id,label,x,223,214,38,Cream,()=>
                {
                    scroll.StopMovement();
                    bag.anchoredPosition=new Vector2(0,y);
                });
                ButtonFace(b.transform,_frames.Paper);
                b.GetComponentInChildren<Text>().fontSize=16;
                return b.image;
            }
            var worn=Jump(-112,"Gear","Đang mặc",0);
            var items=Jump(109,"Items","Túi đồ",inventoryTop);
            void Highlight()
            {
                bool inBag=bag.anchoredPosition.y>=inventoryTop-1;
                worn.sprite=inBag ? _frames.Paper : _frames.Amber;
                items.sprite=inBag ? _frames.Amber : _frames.Paper;
            }
            scroll.onValueChanged.AddListener(_=>Highlight());
            Highlight();
            for (int i=0;i<6;i++)
            {
                var row=bag.Find("Equipment_"+i);
                At(row,0,-rowHeight*i,440,rowHeight-2);
                var slot=row.Find("Slot");
                At(slot,4,-4,56,56);
                HudFrames.Paint(slot.GetComponent<Image>(),_frames.Well);
                var image=slot.Find("Symbol").GetComponent<Image>();
                image.sprite=_icons[HudIcon.Coat+i];
                image.preserveAspect=true;
                image.rectTransform.offsetMin=Vector2.one*6;
                image.rectTransform.offsetMax=Vector2.one*-6;
                var label=row.Find("Item");
                Fit(label,18,new Color32(34,79,126,255));
                At(label,68,-2,362,27);
                At(row.Find("State"),68,-29,362,28);
                Fit(row.Find("State"),15,new Color32(118,80,49,255));
            }
            At(bag.Find("Capacity"),12,-inventoryTop,240,50);
            At(bag.Find("Limit"),260,-inventoryTop,166,50);
            int count=0;
            foreach(Transform row in bag)
            {
                if (!row.name.StartsWith("BagSlot_")) continue;
                At(row,0,-inventoryTop-50-count*62,440,60);
                HudFrames.Paint(row.Find("Cell").GetComponent<Image>(),_frames.Well);
                count++;
            }
            bag.sizeDelta=new Vector2(440,inventoryTop+50+count*62);
        }

        private void Training(Transform page)
        {
            var content=page.Find("Viewport/Content");
            foreach(Transform row in content)
            {
                if (row.name.StartsWith("Row_"))
                {
                    ButtonFace(row.Find("Open"),_frames.Jade);
                    var info=row.Find("Info");
                    Fit(info,15,new Color32(28,100,55,255));
                    Fit(row.Find("Value"),17,new Color32(34,79,126,255));
                }
                if (row.name.StartsWith("Skill_"))
                {
                    HudFrames.Paint(row.Find("Frame").GetComponent<Image>(),_frames.Well);
                    Fit(row.Find("Name"),17,new Color32(34,79,126,255));
                    Fit(row.Find("Cost"),15,new Color32(29,92,56,255));
                }
            }
            ButtonFace(page.Find("Detail/Return"),_frames.Amber);
        }

        private void Rows(Transform page,string title,params HudIcon[] icons)
        {
            page.GetComponent<Image>().color=Cream;
            Fit(page.Find("Heading"),19,new Color32(19,82,91,255),TextAnchor.MiddleCenter);
            page.Find("Heading").GetComponent<Text>().text=title;
            for(int i=0;i<icons.Length;i++)
            {
                var row=page.Find("Entry_"+i);
                At(row,5,-56-i*72,438,69);
                HudFrames.Paint(row.GetComponent<Image>(),_frames.Paper);
                Picture(row,icons[i],12,11,47);
                At(row.Find("Label"),72,-1,202,66);
                At(row.Find("State"),275,-1,146,66);
                row.Find("Label").GetComponent<Text>().color=Brown;
            }
        }

        public void Select(int tab)
        {
            for (int i=0;i<_tabs.Length;i++)
            {
                HudFrames.Paint(_tabs[i],i==tab?_frames.Jade:_frames.Paper);
                _labels[i].color=i==tab ? new Color32(9,51,57,255) : Brown;
                _tabs[i].transform.Find("Current").gameObject.SetActive(i==tab);
            }
        }

        public void ShowWorld(bool show)
        {
            _target.alpha=show?1:0;
            _root.Find("SkillBar").gameObject.SetActive(show);
            _root.Find("MenuButton/Text").GetComponent<Text>().text=show?"Menu":"Đóng";
        }
    }
}
