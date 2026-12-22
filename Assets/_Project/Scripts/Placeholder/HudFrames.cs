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
        public Sprite SkillRim { get; }
        public Sprite Active { get; }

        private readonly Sprite[] _skills = new Sprite[36];
        private Texture2D _sheet;
        public Sprite Skill(int index) => _skills[index];

        private void DrawSkills()
        {
            _sheet=new Texture2D(192,192,TextureFormat.RGBA32,false)
                { name="Ấn chiêu", filterMode=FilterMode.Point, wrapMode=TextureWrapMode.Clamp };
            for(int i=0;i<_skills.Length;i++)
            {
                int x=i%6*32, y=i/6*32;
                _sheet.SetPixels32(x,y,32,32,PlaceholderSkillIcons.Stamp(i).Pixels);
                _skills[i]=Sprite.Create(_sheet,new Rect(x,y,32,32),Vector2.one*0.5f,32,0,SpriteMeshType.FullRect);
            }
            _sheet.Apply(false,true);
        }

        public HudFrames()
        {
            DrawSkills();
            Glass = Make("Khói",0x10192c,0xdcb36c,0x28455a,0x12233c,238);
            Wood = Make("Lam ngọc",0x0e1828,0xbfa37b,0x293f4c,0x172638);
            Amber = Make("Mật",0x492c25,0xffedaa,0xffda72,0xf59e42);
            Jade = Make("Ngọc",0x123b46,0xc1ffea,0x82ecd0,0x42b9aa);
            Paper = Make("Giấy",0x885933,0xfff6d4,0xfff1ce,0xecc891);
            Well = Make("Lót",0xb78d60,0xffe9b1,0xead0a5,0xfff0ca);
            Bar = Make("Rãnh",0x0d1626,0x496177,0x182239,0x152338,255,3);
            SkillRim = Make("Đồng",0x160f1a,0xd29a57,0xffdd8b,0x77422e,255,7);
            Socket = Make("Ô",0x0b1d30,0x9bada9,0x2d4759,0x162437);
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
            foreach(var skill in _skills) Object.Destroy(skill);
            Object.Destroy(_sheet);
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
