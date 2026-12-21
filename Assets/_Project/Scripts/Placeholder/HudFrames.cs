using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MaPhap.Placeholder
{
    // Một bộ lát chín mảnh cho mỗi HUD. Mép bậc thang luôn dày như nhau khi đổi kích thước.
    public sealed class HudFrames
    {
        private readonly List<Sprite> _owned = new List<Sprite>();
        public Sprite Glass { get; }
        public Sprite Wood { get; }
        public Sprite Amber { get; }
        public Sprite Jade { get; }
        public Sprite Paper { get; }
        public Sprite Well { get; }
        public Sprite Bar { get; }
        public Sprite Socket { get; }
        public Sprite Active { get; }

        public HudFrames()
        {
            Glass = Make("Khói",0x10192c,0xdcb36c,0x28455a,0x12233c,238);
            Wood = Make("Lam ngọc",0x0e1828,0xe4bd76,0x25495a,0x12273f);
            Amber = Make("Mật",0x492c25,0xffedaa,0xffda72,0xf59e42);
            Jade = Make("Ngọc",0x123b46,0xc1ffea,0x82ecd0,0x42b9aa);
            Paper = Make("Giấy",0x885933,0xfff6d4,0xfff1ce,0xecc891);
            Well = Make("Lót",0xb78d60,0xffe9b1,0xead0a5,0xfff0ca);
            Bar = Make("Rãnh",0x0d1626,0x496177,0x182239,0x152338,255,3);
            Socket = Make("Ô",0x0b1d30,0x94d0ce,0x356379,0x162841);
            Active = Make("Viền vàng",0x282032,0xffdb76,0x367e88,0x183356);
        }

        private Sprite Make(string name, int rim, int edge, int top, int bottom, byte alpha = 255, int radius=8)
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
                else if (d<2) c=Paint(rim);
                else if (d==2 || d==3 && y>=size-5) c=Paint(edge);
                else if (y==3 || y==4) c=Color.Lerp(Paint(bottom),Paint(rim),0.32f);
                texture.SetPixel(x,y,c);
            }
            texture.Apply(false,true);
            var sprite = Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),32,0,
                SpriteMeshType.FullRect,new Vector4(10,10,10,10));
            _owned.Add(sprite);
            return sprite;
        }

        public static void Paint(Image image, Sprite sprite)
        {
            image.sprite=sprite;
            image.type=Image.Type.Sliced;
            image.pixelsPerUnitMultiplier=3.125f;
            image.color=Color.white;
        }

        public void Release()
        {
            foreach (var sprite in _owned)
            {
                if (!sprite) continue;
                Object.Destroy(sprite.texture);
                Object.Destroy(sprite);
            }
            _owned.Clear();
        }
    }
}
