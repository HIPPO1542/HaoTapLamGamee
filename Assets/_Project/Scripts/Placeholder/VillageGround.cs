using MaPhap.Elements;
using MaPhap.World;
using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>Vẽ một lần ở 32 px/unit theo chính đường gấp khúc của collider.</summary>
    public sealed class VillageGround : MonoBehaviour
    {
        private const int Unit = 32, Height = 11*Unit, Base = 5*Unit;
        private int Width { get; set; }
        private Texture2D _texture;
        private Sprite _sprite;
        private Color32[] _pixels;
        private VillageLayout _map;
        private int _left, _right;
        private Color32 _dark, _shade, _stone, _sun, _rim, _seam, _ink;

        public void Draw(VillageLayout map)
        {
            _map = map;
            Width = X(map.Path[map.Path.Length-1].x);
            _left = X(map.Span.x);
            _right = X(map.Span.y);
            _pixels = new Color32[Width*Height];
            switch (map.Type)
            {
                case ElementType.Kim: Palette(0x252239,0x393852,0x68647a,0xa59baa,0xf6d890,0xab693f); break;
                case ElementType.Moc: Palette(0x222238,0x492c37,0x854c39,0xb77642,0xc8ed62,0x497f32); break;
                case ElementType.Thuy: Palette(0x302134,0x67353b,0x995038,0xe0934a,0xffdf8c,0x914e34); break;
                case ElementType.Hoa: Palette(0x261828,0x512335,0x893334,0xd15b37,0xffbc61,0xb5432b); break;
                default: Palette(0x302734,0x583c40,0x926044,0xda9653,0xffdd89,0xad6c3c); break;
            }
            if (map.Type != ElementType.Thuy) Rock();
            if (map.Type == ElementType.Tho) Arch();
            else Deck();
            if (map.Type == ElementType.Thuy || map.Type == ElementType.Moc) Ripples();
            if (map.Type==ElementType.Hoa)
            {
                // A separate lava bed, safely below the lowest plank of the bridge.
                int line=Base+Unit/2;
                for(int x=_left;x<_right;x++)
                for(int y=0;y<=line;y++)
                {
                    int depth=line-y;
                    int fleck=Noise(x/9,y/3);
                    Dot(x,y,depth==0 ? C(0xffdc78) : depth<4 ? C(0xf89039) :
                        depth<16 && fleck>143 ? C(0xd4552e) : depth<26 ? C(0x982f29) : C(0x531f2a));
                }
            }
            _texture = new Texture2D(Width,Height,TextureFormat.RGBA32,false)
                { filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp };
            _texture.SetPixels32(_pixels);
            _texture.Apply(false,true);
            _pixels = null;
            _sprite = Sprite.Create(_texture,new Rect(0,0,Width,Height),Vector2.zero,Unit,0,SpriteMeshType.FullRect);
            var sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = _sprite;
            sr.sortingOrder = 0;
            transform.position = new Vector3(-12,-5,0);
        }

        private static Color32 C(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        private void Palette(int dark,int shade,int rock,int sun,int rim,int seam)
        {
            _dark=C(dark); _shade=C(shade); _stone=C(rock); _sun=C(sun);
            _rim=C(rim); _seam=C(seam); _ink=C(0x211924);
        }

        private static int X(float world) => Mathf.RoundToInt((world+12)*Unit);
        private int Top(int x) => Base + Mathf.RoundToInt(_map.Height((x+0.5f)/Unit-12)*Unit);
        private static int Noise(int x,int y)
        {
            unchecked
            {
                int h=x*374761393+y*668265263;
                h=(h^(h>>13))*1274126177;
                return (h^(h>>16))&255;
            }
        }
        private void Dot(int x,int y,Color32 c)
        {
            if (x>=0 && x<Width && y>=0 && y<Height) _pixels[y*Width+x]=c;
        }
        private void Line(int x,int y,int xx,int yy,int thickness,Color32 c)
        {
            int n=Mathf.Max(1,Mathf.Max(Mathf.Abs(xx-x),Mathf.Abs(yy-y)));
            for (int i=0;i<=n;i++)
            {
                int a=x+(xx-x)*i/n,b=y+(yy-y)*i/n;
                for (int j=0;j<thickness;j++)
                    for (int k=0;k<thickness;k++) Dot(a+j,b+k,c);
            }
        }

        private void Rock()
        {
            bool garden = _map.Type == ElementType.Moc;
            bool ash = _map.Type == ElementType.Hoa;
            bool white = _map.Type == ElementType.Kim;
            int block = garden ? 26 : ash ? 33 : white ? 44 : 52;
            int rowHeight = garden ? 19 : white ? 17 : 24;
            for (int x=0;x<Width;x++)
            {
                int top=Top(x);
                int jag=Noise(x/6,81)%4;
                for(int y=0;y<=top;y++)
                {
                    int depth=top-y;
                    if (x>=_left && x<_right && _map.Type!=ElementType.Tho) continue;
                    int rough=(garden||ash) ? Noise(x/7,y/7)%4 : 0;
                    int u=x+rough, v=y+rough;
                    if (garden || ash)
                    {
                        // Tách các vỉa đá theo thớ, tránh lát gạch đều ở gốc cây và vách núi lửa.
                        int bend=x/6%16;
                        v+=Mathf.Abs(bend-8)+(Noise(x/24,y/22)%6);
                        u+=Mathf.Abs(y/4%16-8);
                    }
                    int row=v/rowHeight;
                    u+=Noise(row,11)%block;
                    int seed=Noise(u/block,row);
                    int a=u%block,b=v%rowHeight;
                    int edge=Mathf.Min(a,block-1-a);
                    int bevel=edge+Mathf.Min(b,rowHeight-1-b);
                    Color32 col=Color32.Lerp(_shade,_stone,(seed%80+20)/100f);
                    if (a==0 || b<2 || bevel<3) col=_dark;
                    else if (a==1 || b==rowHeight-1 || bevel==3 && b>rowHeight/2) col=_sun;
                    else if (a>block-4 || b<4 || bevel<6) col=_shade;
                    else if (Noise(x/4,y/2)>234) col=Color32.Lerp(col,_shade,0.5f);
                    if (depth>17) col=Color32.Lerp(col,_dark,Mathf.Min(0.87f,(depth-17)/120f));
                    if (ash && (a==0 || b==0) && seed>198 && depth<72)
                        col=depth<45 ? C(0xf98735) : C(0x9e372a);
                    if (depth<20+jag) col=_dark;
                    if (depth<16) col=x%27<2 || depth==15 ? _ink : depth<10 ? _sun : _stone;
                    if (depth<7) col=_seam;
                    if (depth<=2) col=_rim;
                    if (!garden && x%26==0 && depth<=5) col=_shade;
                    if (white)
                    {
                        if (depth==13 || depth==17) col=C(0xb58147);
                        if (depth==14) col=_rim;
                        if (depth>22 && depth<37 && x%88<14)
                        {
                            int inset=Mathf.Abs(x%88-7)+Mathf.Abs(depth-29);
                            if (inset==7) col=_dark;
                            if (inset==5 || inset<=1) col=C(0xbd8a50);
                        }
                    }
                    if (garden && depth<10+jag+Noise(x/13,64)%8)
                    {
                        col=depth<2 ? _rim : depth<6+jag ? C(0x7ebe38) : depth<10+jag ? _seam : C(0x244435);
                        if (Noise(x/3,y/3)>192) col=Color32.Lerp(col,_rim,0.35f);
                    }
                    Dot(x,y,col);
                }
                if (x>=_left && x<_right) continue;
                if(garden && Noise(x,13)>223)
                {
                    Line(x,top,x-2,top+Noise(x,22)%6,1,_rim);
                    if (x%3==0)
                    {
                        int len=12+Noise(x,17)%45;
                        Line(x,top-6,x-4,top-len,2,_seam);
                        for (int h=14;h<len;h+=7)
                            Line(x-h*4/len,top-h,x-h*4/len+(h%2==0?4:-4),top-h-3,2,C(0x699736));
                    }
                }
            }
        }

        private void Arch()
        {
            int half=(_right-_left)/2;
            int mid=(_left+_right)/2;
            int center=Top(mid)-half-40;
            for(int x=_left;x<_right;x++)
            {
                int r=x-mid;
                int arch=center+(int)Mathf.Sqrt(half*half-r*r);
                for(int y=0;y<arch;y++) Dot(x,y,default);
                for(int y=arch;y<Top(x)-19;y++)
                {
                    float radius=Mathf.Sqrt(r*r+(y-center)*(y-center));
                    if (radius>half+18) break;
                    int joint=(int)(Mathf.Atan2(y-center,r)*108)%18;
                    Dot(x,y,radius<half+3 || joint<2 ? _dark : radius>half+15 ? _sun : _stone);
                }
            }
        }

        private void Deck()
        {
            bool pier=_map.Type==ElementType.Thuy;
            bool forest=_map.Type==ElementType.Moc;
            var wood=C(0x713633);
            var bark=C(0x432537);
            var warm=C(0xbc6838);
            var honey=C(0xffbf65);
            int step=pier?68:48;
            for(int x=_left;x<_right;x+=step)
            {
                int y=Top(x);
                if (pier || forest)
                {
                    Line(x-5,y-11,x-5,0,10,bark);
                    Line(x-3,y-11,x-3,0,5,wood);
                    Line(x-3,y-11,x-3,0,2,warm);
                    Line(x,y-40,x+30,Top(x+30)-10,5,bark);
                    Line(x,y-39,x+30,Top(x+30)-9,2,warm);
                    Line(x-26,Top(x-26)-10,x,y-36,4,bark);
                }
                if (pier)
                {
                    Line(x-6,y-22,x+3,y-22,4,warm);
                    Line(x-6,y-21,x+3,y-21,2,honey);
                }
                Line(x-3,y-4,x-3,y+24,7,bark);
                Line(x-2,y-3,x-2,y+23,3,warm);
                Line(x-4,y+19,x+1,y+19,4,honey);
                int to=Mathf.Min(x+step,_right);
                for(int k=x;k<to;k++)
                {
                    float f=(float)(k-x)/step;
                    int line=Top(k)+17-Mathf.RoundToInt(32*f*(1-f));
                    Dot(k,line,bark); Dot(k,line+1,forest?_seam:honey); Dot(k,line+2,bark);
                }
            }
            for(int x=_left;x<_right;x++)
            {
                int y=Top(x);
                for(int d=0;d<=14;d++)
                {
                    Color32 c=d==0 || d==6 || d==14 || x%20==0 && d<7 ? _ink :
                        d<=2 ? honey : d==3 || d==9 ? warm : d<5 || d==10 ? wood : bark;
                    if (forest && d<3) c=_rim;
                    if (x%20==4 && d==4) c=honey;
                    Dot(x,y-d,c);
                }
            }
        }

        internal const float WaterLevel = -22f/Unit;

        private void Ripples()
        {
            int surface=Base+Mathf.RoundToInt(WaterLevel*Unit);
            for(int x=_left;x<_right;x++)
            {
                int h=surface+(int)(Mathf.Sin(x*0.09f)*1.4f+Mathf.Sin(x*0.3f));
                for(int y=0;y<=h;y++)
                {
                    int d=h-y;
                    var c=Color32.Lerp(C(0x29afae),C(0x113d62),Mathf.Min(1,d/55f));
                    if (_pixels[y*Width+x].a>0) c=Color32.Lerp(c,_dark,0.56f);
                    if (d<5) c=Color32.Lerp(c,C(0x76e3db),0.6f);
                    if (d==0 || Noise((x+Noise(y,27))/13,y)>244) c=Color32.Lerp(c,C(0xb6f8d9),d==0?0.95f:0.45f);
                    Dot(x,y,c);
                }
            }
        }

        private void OnDestroy()
        {
            if (_sprite!=null) Destroy(_sprite);
            if (_texture!=null) Destroy(_texture);
        }
    }
}
