using System.Collections.Generic;
using UnityEngine;
using MaPhap.UI;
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
            Glass = GameUiTheme.Frame;
            Wood = GameUiTheme.Frame;
            Amber = GameUiTheme.Active;
            Jade = Make("Ngọc",GameUiTheme.Rim,GameUiTheme.Trim,0xbcd79a,0x82b780);
            Paper = GameUiTheme.Parchment;
            Well = GameUiTheme.Normal;
            Bar = Make("Rãnh",GameUiTheme.Rim,GameUiTheme.Grain,0x1D273B,0x101521,255,3);
            SkillRim = Make("Đồng",GameUiTheme.Rim,GameUiTheme.Trim,0xffdd8b,0x77422e,255,7);
            Socket = Make("Ô",GameUiTheme.Rim,GameUiTheme.Grain,0x344865,0x161E2E);
            Active = Make("Viền vàng",GameUiTheme.Rim,GameUiTheme.Trim,0x9E7840,0x1D273B);
        }

        private Sprite Make(string name,int rim,int edge,int top,int bottom,byte alpha=255,int radius=8)
        {
            var sprite=GameUiTheme.Make(name,rim,edge,top,bottom,alpha,radius);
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
