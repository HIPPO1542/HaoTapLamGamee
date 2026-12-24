#if UNITY_EDITOR
using UnityEngine;

namespace MaPhap.Placeholder
{
    // Phối cảnh tạm. Cùng hạt giống cho mọi lần ghé, không sử dụng Random của chiến đấu.
    public sealed class AtlasArt
    {
        public PixelCanvas[] Layers { get; }=new PixelCanvas[3];
        private readonly int _zone;
        private readonly System.Random _rng;
        private readonly Color32 _light,_high,_far,_near,_accent;
        private const int W=864,H=288;

        public AtlasArt(int zone)
        {
            _zone=zone;
            _rng=new System.Random(197*zone);
            var palette=zone switch
            {
                7 or 11 => (0xffdea2,0x4e9dbd,0x6ba9a8,0x316876,0xffcf74),
                8 or 10 => (0xc1ede5,0x386fa4,0x5895a6,0x285767,0x98f5fc),
                9 or 18 => (0xe3e9b3,0x598e8b,0x82ad89,0x396956,0xcdffaf),
                12 or 32 => (0x4b929f,0x18233d,0x29506a,0x142e4d,0x70f8ff),
                13 or 15 => (0xffdfac,0x7489ae,0xae9080,0x625977,0xffb759),
                14 or 16 => (0xe3c1ae,0x776c92,0x948599,0x493e62,0xeab392),
                17 or 31 => (0xffba77,0x883e58,0xb46354,0x5f3545,0xffda88),
                19 or 23 => (0x96ddac,0x1e3f52,0x397676,0x163d50,0xadef94),
                20 or 22 => (0xc0d494,0x41445b,0x6c8b78,0x304450,0xc5ea78),
                21 or 28 => (0xf2825c,0x451e49,0x9c4959,0x472944,0xffb45c),
                24 or 27 => (0xf4b392,0x635a97,0xa86886,0x44395f,0xffcf82),
                25 or 33 => (0x97c6e8,0x423973,0x636ca0,0x343660,0xffbac1),
                26 or 30 => (0x745985,0x171a36,0x473b66,0x242342,0xdd89ff),
                34 => (0xffefad,0xdf846a,0xd3986d,0x805576,0xfff698),
                _ => (0x90cfe9,0x323e77,0x5578ad,0x303563,0xb1f4ff)
            };
            _light=Ink(palette.Item1); _high=Ink(palette.Item2); _far=Ink(palette.Item3);
            _near=Ink(palette.Item4); _accent=Ink(palette.Item5);
            var sky=new PixelCanvas(W,H);
            sky.VerticalGradient(_light,_high);
            int sun=350+zone*47%170;
            sky.FillEllipse(sun,187,29,29,Color.Lerp(_high,_light,.78f));
            sky.FillEllipse(sun,187,23,23,_light);
            for(int n=0;n<74;n++)
                sky.FillRect(_rng.Next(W),_rng.Next(112,248),_rng.Next(8,84),_rng.Next(1,4),Color.Lerp(_high,_light,.58f));
            Layers[0]=sky;
            for(int n=1;n<=2;n++)
            {
                var layer=new PixelCanvas(W,H);
                Paint(layer,n==1?_far:_near,n);
                Layers[n]=layer;
            }
        }

        private static Color32 Ink(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        private void Paint(PixelCanvas p,Color32 stone,int layer)
        {
            int z=_zone;
            Color32 lit=Color.Lerp(stone,_light,.23f);
            Color32 dark=Color.Lerp(stone,_near,.5f);
            int baseY=layer==1?98:60;
            bool cave=z is 12 or 26 or 30 or 32;
            for(int x=0;x<W;x++)
            {
                int ridge=(int)(22*Mathf.Sin(x*.024f+z)+13*Mathf.Cos(x*.061f+layer)+5*Mathf.Sin(x*.173f));
                int top=baseY+ridge;
                p.FillRect(x,0,1,top,stone);
                p.FillRect(x,top,1,3,lit);
                if(cave) p.FillRect(x,244-ridge,1,100,stone);
            }
            for(int x=-12;x<W;x+=_rng.Next(25,57))
            {
                int y=baseY+_rng.Next(21,layer==1?99:69);
                int width=_rng.Next(16,35);
                if(z is 7 or 8 or 10 or 11 or 12 or 14 or 16 or 29 or 32)
                {
                    // Bậc vách và những dải nước dưới viền đá.
                    p.FillRect(x,0,width,y,stone);
                    p.FillRect(x,y-4,width,4,lit);
                    for(int k=0;k<5;k++) p.FillRect(x+_rng.Next(width),y-36,2,_rng.Next(10,35),dark);
                    if(z is 7 or 8 or 10 or 11 or 12 && (layer==1 || x%3==0))
                    {
                        int w=z==11?width:width/3;
                        p.FillRect(x+3,0,w,y-4,Color.Lerp(stone,_light,.49f));
                        for(int k=0;k<16;k++) p.FillRect(x+3+_rng.Next(w),_rng.Next(y-12),1,9,lit);
                        p.FillEllipse(x+5,baseY-8,w+6,6,lit);
                    }
                }
                else if(z is 9 or 18 or 19 or 20 or 23 or 31)
                {
                    int w=z==9?4:z==23?24:10;
                    p.FillRect(x,0,w,y,stone);
                    p.FillRect(x,0,2,y,lit);
                    for(int k=20;k<y;k+=18)
                    {
                        if(z==9) p.FillRect(x-1,k,w+2,2,lit);
                        else p.FillRect(x+2,k,2,10,dark);
                    }
                    for(int k=0;k<9;k++)
                    {
                        int a=x+_rng.Next(-22,22), b=y+_rng.Next(-12,11);
                        p.FillEllipse(a,b,17,9,lit);
                        p.FillEllipse(a,b-3,18,9,stone);
                    }
                    if(z==18) p.FillRect(x-22,y-23,55,3,lit);
                }
                else
                {
                    bool tower=z is 13 or 15 or 17 or 21 or 22 or 28 or 33;
                    p.FillRect(x,0,width,y,stone);
                    p.FillRect(x,y-4,width,4,lit);
                    p.FillRect(x,0,4,y,lit);
                    if(tower)
                    {
                        for(int a=0;a<width;a+=8) p.FillRect(x+a,y,5,6,stone);
                        p.FillRect(x-3,y-7,width+6,3,stone);
                    }
                    else p.FillRect(x+5,y,2,_rng.Next(6,22),stone);
                    for(int b=baseY-12;b<y-12;b+=12)
                        for(int a=6;a<width-2;a+=7)
                            p.FillRect(x+a,b,3,6,_rng.Next(8)==1?_accent:dark);
                }
            }
            if(z==26)
                for(int x=0;x<W;x+=78)
                {
                    p.FillRect(x,0,9,260,stone);
                    p.FillRect(x,189,78,8,stone);
                    p.FillRect(x+20,184,34,3,_accent);
                }
        }
    }
}
#endif
