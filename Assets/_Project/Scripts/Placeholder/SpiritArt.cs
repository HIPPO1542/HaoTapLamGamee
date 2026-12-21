using UnityEngine;

namespace MaPhap.Placeholder
{
    // Linh đăng biết bay. Dùng chung một atlas cho bốn nhịp cánh và một lần chớp mắt.
    internal sealed class SpiritArt
    {
        private const int Size = 36;
        private readonly Texture2D _sheet;
        private readonly Sprite[] _poses = new Sprite[5];
        public Sprite this[int index] => _poses[index];

        public SpiritArt(Color element)
        {
            _sheet = new Texture2D(Size*5,Size,TextureFormat.RGBA32,false)
                { filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp, name="Đốm Ngọc" };
            var pixels = new Color32[_sheet.width*Size];
            for (int i=0;i<5;i++) Draw(pixels,i,element);
            _sheet.SetPixels32(pixels);
            _sheet.Apply(false,true);
            for (int i=0;i<5;i++)
                _poses[i]=Sprite.Create(_sheet,new Rect(i*Size,0,Size,Size),Vector2.one/2,32,0,SpriteMeshType.FullRect);
        }

        private static void Draw(Color32[] pixels,int pose,Color element)
        {
            Color32 teal=new Color32(48,197,178,255),ink=new Color32(22,38,61,255);
            Color32 gold=new Color32(249,169,53,255),light=new Color32(255,239,150,255);
            Color32 ice=new Color32(173,255,240,255);
            Color32 jewel=Color.Lerp(element,Color.white,0.14f);
            void Pair(int x,int y,Color32 c)
            {
                int start=(Size-1-y)*Size*5+Size*pose;
                pixels[start+17-x]=pixels[start+18+x]=c;
            }
            void Line(int y,int width,Color32 c)
            {
                for(int x=0;x<width;x++) Pair(x,y,x==width-1?ink:c);
            }
            int lift=pose switch {0=>-6,1=>-3,2=>1,3=>4,_=>-3};
            for(int x=6;x<=17;x++)
            {
                int y=16+(x-6)*lift/11;
                int width=(17-x)/3+1;
                for (int d=-width;d<=width;d++)
                    Pair(x,y+d,Mathf.Abs(d)==width ? ink : d>0 ? teal : ice);
                if (x<15) Pair(x,y+width+1,teal);
            }
            Line(32,1,ink); Line(31,2,teal); Line(30,3,ice); Line(29,2,teal); Line(28,1,ink);
            Line(27,3,ink); Line(26,5,gold); Line(25,7,light);
            for(int y=10;y<=24;y++)
            {
                int w=Mathf.RoundToInt(Mathf.Sqrt(81-(y-17)*(y-17)))+1;
                Line(y,w,y>20?teal:ice);
                if (y>=14 && y<=22) Line(y,Mathf.Min(8,10-Mathf.Abs(18-y)),ink);
            }
            for(int x=2;x<=4;x++)
            for(int y=16;y<=19;y++)
                if (pose!=4 || y==18) Pair(x,y,y==19?teal:ice);
            Pair(5,20,gold); Pair(6,20,gold); Pair(0,21,light);
            for(int y=1;y<=9;y++)
            {
                int w=5-Mathf.Abs(y-5);
                Line(y,w,gold);
                if (w>2) Pair(0,y,jewel);
                if (w>3) Pair(1,y,jewel);
            }
            Pair(0,4,Color.white);
            Line(8,6,light); Line(9,8,gold); Line(10,10,light); Line(11,10,gold); Line(12,8,ink);
            Pair(0,10,jewel); Pair(1,10,jewel); Pair(0,11,jewel);
            for(int i=0;i<3;i++){Pair(6+i,7-i,ink); Pair(6+i,8-i,light); Pair(6+i,9-i,gold);}
        }

        public void Release()
        {
            foreach(var sprite in _poses) Object.Destroy(sprite);
            Object.Destroy(_sheet);
        }
    }
}
