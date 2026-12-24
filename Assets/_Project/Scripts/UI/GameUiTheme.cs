using UnityEngine;
using UnityEngine.UI;

namespace MaPhap.UI
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class GameUiTheme
    {
        public static readonly Color32 Ivory = new(255,246,229,255);
        public static readonly Color32 Sand = new(217,197,163,255);
        public static readonly Color32 Gold = new(245,197,86,255);
        public static readonly Color32 Jade = new(107,224,126,255);
        public static readonly Color32 Warning = new(242,92,84,255);
        public static readonly Color32 Paper = new(239,227,200,255);
        public static readonly Color32 Ink = new(36,23,18,255);
        public static readonly Color32 Underlay = new(28,17,12,255);
        public static readonly Color32 Wood = new(22,30,46,255);
        public static readonly Color32 MutedInk = new(107,68,40,255);
        public static readonly Color32 GreenInk = new(35,87,52,255);
        public static readonly Color32 AlternatePaper = new(229,212,178,255);
        public static readonly Color32 Health = new(217,56,58,255);
        public static readonly Color32 Energy = new(47,128,237,255);
        public static readonly string GoldTag = "<color=#" + ColorUtility.ToHtmlStringRGB(Gold) + ">";
        public static readonly string InkTag = "<color=#" + ColorUtility.ToHtmlStringRGB(Ink) + ">";
        public static readonly string GreenTag = "<color=#" + ColorUtility.ToHtmlStringRGB(GreenInk) + ">";
        public const int Rim = 0x1A100B, Trim = 0xC89B4B, Grain = 0x9E7840;
        public const int Tag = 15, Body = 18, Heading = 21, Title = 28;
        public const int Inset = 14, Touch = 44;
        public const float Motion = .14f;
        public static readonly Color32 Power = new(242,184,48,255), Potential = new(44,201,160,255);
        public static readonly Color32 Dim = new(8,12,23,112);
        public static Color32 Rarity(string rarity) => rarity switch
        {
            "legendary" => new Color32(245,158,11,255),
            "epic" => new Color32(168,85,247,255),
            "rare" => new Color32(59,130,246,255),
            _ => new Color32(139,155,180,255)
        };

        public static void Scale(CanvasScaler scaler)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280,720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }

        private static Sprite _rim;
        public static Sprite RarityRim => _rim ? _rim : _rim = Make("Phẩm chất",Rim,0xFFFFFF,0xFFFFFF,0xFFFFFF,255,7);
        private static Sprite _normal,_hover,_down,_active,_disabled,_frame,_sheet;
        public static Sprite Frame => _frame ? _frame : _frame = Slice("Huyền lam",0x1D273B,0x161E2E);
        public static Sprite Parchment => _sheet ? _sheet : _sheet = Slice("Giấy dó",0xEFE3C8,0xE5D4B2);
        public static Sprite Normal => _normal ? _normal : _normal = Slice("Đồng",0xF1DCAC,0xCBA36B);
        public static Sprite Active => _active ? _active : _active = Slice("Kim ấn",0xFFE7A0,0xDEA143);
        private static Sprite Slice(string name,int top,int bottom) => Make(name,Rim,Trim,top,bottom);
        public static void Bevel(Button b,Sprite face)
        {
            if (!b || !b.image) return;
            Placeholder.HudFrames.Paint(b.image,face);
            b.transition = Selectable.Transition.SpriteSwap;
            var states = new SpriteState
            {
                highlightedSprite = _hover ? _hover : _hover = Slice("Sáng",0xFFF3CA,0xEEC577),
                pressedSprite = _down ? _down : _down = Slice("Nhấn",0xBC9158,0xECD198),
                disabledSprite = _disabled ? _disabled : _disabled = Slice("Khóa",0xB8B19A,0x89897D)
            };
            states.selectedSprite = states.highlightedSprite;
            b.spriteState = states;
            b.image.raycastPadding = new Vector4(0,Mathf.Min(0,(b.image.rectTransform.sizeDelta.y-Touch)/2),0,
                Mathf.Min(0,(b.image.rectTransform.sizeDelta.y-Touch)/2));
        }
        public const int WorldSize = 48;
        private static Font _regular, _bold, _title;
        public static Font Regular => Load(ref _regular,"Baloo2-Medium");
        public static Font Bold => Load(ref _bold,"Baloo2-SemiBold");
        public static Font Display => Load(ref _title,"Philosopher-Bold");

        internal static Sprite Make(string name, int rim, int edge, int top, int bottom, byte alpha = 255, int radius=8)
        {
            const int size = 24;
            var texture = new Texture2D(size,size,TextureFormat.RGBA32,false)
                { name=name, filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp };
            Color32 Paint(int v) => new Color32((byte)(v>>16),(byte)(v>>8),(byte)v,alpha);
            for (int y=0;y<size;y++)
            for (int x=0;x<size;x++)
            {
                int dx=Mathf.Min(x,size-1-x), dy=Mathf.Min(y,size-1-y);
                int d=Mathf.Min(Mathf.Min(dx,dy),dx+dy-radius+2);
                Color c = Color.Lerp(Paint(bottom),Paint(top),Mathf.Clamp01((y-2f)/18f));
                if (d<0) c=Color.clear;
                else if (d<1) c=Paint(rim);
                else if (d==1 || d==2 && y>=size-5) c=Paint(edge);
                else if (y==3 || y==4) c=Color.Lerp(Paint(bottom),Paint(rim),0.32f);
                // Five points in a stepped lozenge inside the fixed corner of each slice.
                if (radius >= 7 && Mathf.Abs(dx-6)+Mathf.Abs(dy-6)<=1)
                    c = Paint(dx==6 && dy==6 ? 0xFFE3A1 : Grain);
                texture.SetPixel(x,y,c);
            }
            texture.Apply(false,true);
            var sprite = Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),32,0,
                SpriteMeshType.FullRect,new Vector4(10,10,10,10));
            sprite.hideFlags = texture.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }

        private static Font Load(ref Font font,string file)
        {
            if (!font) font = Resources.Load<Font>("assets/fonts/"+file);
            if (!font) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return font;
        }

        // Best Fit chỉ thu nhỏ khi chuỗi dịch hoặc số liệu dài hơn khung.
        public static void Style(Text text, int size, Color color, bool display = false)
        {
            int tier = size <= 15 ? Tag : size <= 18 ? Body : size <= 24 ? Heading : Title;
            text.font = display ? Display : tier == Tag ? Regular : Bold;
            text.fontStyle = FontStyle.Normal;
            text.fontSize = tier;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 11;
            text.resizeTextMaxSize = tier;
            text.lineSpacing = 1;
            Tint(text,color);
        }

        public static void Tint(Text text, Color color)
        {
            if (color == Color.white || color == (Color)Paper) color = Ivory;
            text.color = color;
            bool darkSurface = color == (Color)Ivory || color == (Color)Sand ||
                color == (Color)Power || color == (Color)Potential || color == (Color)Gold || color == (Color)Jade || color == (Color)Warning;
            var effect = text.GetComponent<Shadow>();
            if (!darkSurface)
            {
                if (effect) effect.enabled = false;
                return;
            }
            if (!effect) effect = text.gameObject.AddComponent<Shadow>();
            effect.enabled = true;
            effect.effectColor = Underlay;
            effect.effectDistance = Vector2.down + Vector2.right;
            effect.useGraphicAlpha = true;
        }
    }
}
