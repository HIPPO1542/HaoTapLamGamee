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
            Glass = Make("Khói",0x251b19,0xaf7a44,0x49342c,0x2a2021,228);
            Wood = Make("Gỗ",0x3a2019,0xbe773f,0x97532b,0x70391f);
            Amber = Make("Mật",0x482519,0xffdb77,0xffbc44,0xe78b29);
            Jade = Make("Ngọc",0x254032,0xc5f68d,0x94dc66,0x56b555);
            Paper = Make("Giấy",0x744129,0xffeebf,0xffe6a1,0xe2b474);
            Well = Make("Lót",0xb58856,0xf5d897,0xe3bf84,0xffe9b3);
            Bar = Make("Rãnh",0x241715,0x5b3527,0x301c1a,0x301c1a,255,3);
            Socket = Make("Ô",0x281d20,0xab885c,0x4e3e39,0x2f252a);
            Active = Make("Viền vàng",0x452113,0xffe484,0xe59d37,0xa95324);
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
