using UnityEngine;
using V = UnityEngine.Vector2Int;

namespace MaPhap.Placeholder
{
    // Một atlas nhỏ cho dáng đang dùng. 12 ô hiệu ứng và 4 ô chân rồng.
    internal sealed class CompanionArt
    {
        private const int W = 96, H = 80, Frames = 12;
        private readonly Sprite[] _tiles = new Sprite[16];
        private Texture2D _atlas;
        private SpriteRenderer _aura, _legs;
        private int _kind = -1, _stage;
        private float _phase;

        private static SpriteRenderer Layer(SpriteRenderer pet, string name, int order)
        {
            var layer = new GameObject(name).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(pet.transform, false);
            layer.sortingLayerID = pet.sortingLayerID;
            layer.sortingOrder = pet.sortingOrder + order;
            return layer;
        }

        internal void Bind(SpriteRenderer pet, int kind, int stage)
        {
            if (_kind == kind && _stage == stage && _aura) return;
            if (!_aura) _aura = Layer(pet, "PetAura", 2);
            if (!_legs && kind == 0) _legs = Layer(pet, "DragonLegs", -1);
            if (_legs) _legs.enabled = kind == 0;
            Clear();
            _kind = kind;
            _stage = stage;
            _phase = 0;
            if (kind < 0 || kind > 3) { _aura.enabled = false; return; }
            var sheet = new PixelCanvas(W * 4, H * (kind == 0 ? 4 : 3));
            int count = kind == 0 ? 16 : Frames;
            for (int i = 0; i < count; i++)
            {
                var tile = new PixelCanvas(W, H);
                if (i >= Frames) Dragon(tile, stage, i - Frames);
                else switch (kind)
                {
                    case 0: Wind(tile, i, stage); break;
                    case 1: Lightning(tile, i, stage); break;
                    case 2: Water(tile, i, stage); break;
                    case 3: Fire(tile, i, stage); break;
                }
                for (int y = 0; y < H; y++)
                    System.Array.Copy(tile.Pixels, y * W, sheet.Pixels,
                        (i / 4 * H + y) * sheet.Width + i % 4 * W, W);
            }
            _atlas = sheet.ToTexture();
            _atlas.Apply(false, true);
            for (int i = 0; i < count; i++)
            {
                var rect = new Rect(i % 4 * W, i / 4 * H, W, H);
                _tiles[i] = Sprite.Create(_atlas, rect, Vector2.one * .5f, 32, 0, SpriteMeshType.FullRect);
                _tiles[i].name = i < Frames ? $"Aura_{kind}_{stage}_{i}" : $"Legs_{stage}_{i - Frames}";
            }
            Step(pet, 0, false);
        }

        internal void Step(SpriteRenderer pet, int pose, bool striking)
        {
            if (!_atlas) return;
            _phase = Mathf.Repeat(_phase + Time.deltaTime * (striking ? 22 : 12), Frames);
            _aura.enabled = pet.enabled;
            _aura.flipX = pet.flipX;
            _aura.sprite = _tiles[(int)_phase];
            _aura.color = new Color(1, 1, 1, pet.color.a * (striking ? 1f : .68f + .065f * _stage));
            if (_kind != 0) return;
            _legs.enabled = pet.enabled;
            _legs.sprite = _tiles[Frames + pose];
            _legs.flipX = pet.flipX;
            _legs.color = pet.color;
        }

        private void Clear()
        {
            for (int i = 0; i < _tiles.Length; i++)
            {
                if (_tiles[i]) Object.Destroy(_tiles[i]);
                _tiles[i] = null;
            }
            if (_atlas) Object.Destroy(_atlas);
            _atlas = null;
        }

        internal void Dispose()
        {
            Clear();
            if (_aura) Object.Destroy(_aura.gameObject);
            if (_legs) Object.Destroy(_legs.gameObject);
        }

        private static Color32 Ink(int rgb, byte alpha = 255) =>
            new((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, alpha);

        private static void Dot(PixelCanvas c, int x, int y, Color32 color) => c.Set(W / 2 + x, H / 2 + y, color);

        private static void Line(PixelCanvas c, V a, V b, Color32 ink, int radius = 0)
        {
            int n = Mathf.Max(1, Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y)));
            for (int j = 0; j <= n; j++)
            {
                V p = a + (b - a) * j / n;
                if (radius == 0) Dot(c, p.x, p.y, ink);
                else c.FillEllipse(W / 2 + p.x + .5f, H / 2 + p.y + .5f, radius + .3f, radius + .3f, ink);
            }
        }

        // Điểm bám theo đường bụng từng khung, tính bằng pixel so với pivot.
        private static readonly V[] Belly =
        {
            new(-10,-9), new(-6,-10), new(-7,-11), new(-9,-10),
            new(-14,-12), new(-9,-11), new(-9,-12), new(-11,-11),
            new(-16,-14), new(-10,-13), new(-11,-15), new(-12,-13),
            new(-19,-16), new(-13,-16), new(-15,-18), new(-15,-16)
        };

        private static void Dragon(PixelCanvas c, int stage, int pose)
        {
            // Lấy dải xanh trực tiếp từ vảy của đúng khung hình và bậc đang vẽ.
            var body = BeastArt.Frames(0,stage)[pose];
            Rect rect = body.rect;
            var scales = new System.Collections.Generic.List<Color32>();
            foreach (Color32 pixel in body.texture.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height))
                if (pixel.a > 220 && pixel.g > pixel.r + 20 && pixel.g + 8 >= pixel.b) scales.Add(pixel);
            scales.Sort((a,b) => a.g.CompareTo(b.g));
            Color32 Tone(int percentile) => scales.Count == 0 ? Ink(0x348b84) :
                scales[(scales.Count - 1) * percentile / 100];
            V belly = Belly[stage * 4 + pose];
            int swing = pose == 1 ? 1 : pose == 3 ? -1 : 0;
            // Hai chân trước co về ngực, hai chân sau duỗi dọc theo đuôi.
            Limb(-3, belly.x + 1, false, true);
            Limb(16, belly.y + 1, true, true);
            Limb(-10, belly.x, false, false);
            Limb(8, belly.y, true, false);

            void Limb(int x, int y, bool front, bool far)
            {
                float bend = front ? 1 : -1;
                Vector2 root = new(W/2+x,H/2+y+5);
                Vector2 elbow = root + new Vector2(-bend*1.8f,-6);
                Vector2 wrist = elbow + new Vector2(bend*(far ? 3 : 4.5f),-2-stage*.44f+swing*bend);
                var shade = Color32.Lerp(Tone(14),Ink(0x125871),.55f);
                var jade = Color32.Lerp(Tone(60),Ink(0x17bba2),far ? .26f : .65f);
                var shine = Color32.Lerp(Tone(90),Ink(0x8af7de),.6f);
                if (far) { shine = jade; jade = Color32.Lerp(shade,jade,.55f); }
                float width = (far ? 1.55f : 2f)+.12f*stage;
                PetLimb.Paint(c,root,elbow,width+.6f,width,shade,jade,shine);
                PetLimb.Paint(c,elbow,wrist,width,width-.5f,shade,jade,shine);
                for (int i=-1;i<=1;i++)
                {
                    var tip = wrist+new Vector2(i*1.25f+bend,-1.6f-Mathf.Abs(i)*.35f);
                    PetLimb.Paint(c,wrist,tip,1.15f,.72f,shade,jade,shine);
                    c.Set(Mathf.RoundToInt(tip.x),Mathf.RoundToInt(tip.y),i==0 ? Ink(0xffdf82) : shine);
                }
            }
        }

        private static void Wind(PixelCanvas c, int frame, int stage)
        {
            for (int i = 0; i < 3; i++)
            {
                int t = (frame + i * 4) % Frames;
                int x = 5 - 3 * t - (i == 2 ? 11 : 0);
                int y = i == 0 ? 13 + stage * 2 : i == 1 ? -16 - stage * 4 : 1;
                int length = Mathf.Min(t + 1, Frames - t) * (3 + stage / 2);
                int sign = i == 1 ? 1 : -1;
                for (int j = 0; j < length; j++)
                {
                    int py = y + sign * (j - 6) * (j - 6) / 28;
                    Dot(c, x + j, py - sign, Ink(0x16d7bd, 105));
                    Dot(c, x + j, py, Ink(j < length / 2 ? 0xe3ffef : 0x62f8d8, 215));
                }
                if (length > 7)
                {
                    Line(c, new V(x, y + sign), new V(x - 2, y + sign * 3), Ink(0xb7ffdf));
                    Line(c, new V(x - 2, y + sign * 4), new V(x, y + sign * 5), Ink(0x4fecc2));
                    Dot(c, x + 1, y + sign * 4, Ink(0xa8ffda));
                }
                Dot(c, x - 5, y + 3, Ink(0xabffce));
            }
        }

        private static void Lightning(PixelCanvas c, int frame, int stage)
        {
            int pulse = frame%6;
            int side = frame<6 ? -1 : 1;
            int x = side*(13+stage*2+pulse/2);
            int y = -9-stage*2+pulse/2;
            Spark(x,y,side);
            if (pulse<4) Spark(-15-stage*2+pulse,5+stage,-1);
            void Spark(int u,int v,int direction)
            {
                V a=new(u,v), b=new(u+direction*3,v+4), c1=new(u+direction,v+3);
                V tip=new(u+direction*(5-pulse%2),v+7);
                Line(c,a,b,Ink(0x70ecff));
                Line(c,b,c1,Ink(0xfaffff));
                Line(c,c1,tip,Ink(0xbcaaff));
                Dot(c,tip.x,tip.y,Ink(0xeaffff));
                Dot(c,u-direction*2,v+2,Ink(0x84baff));
            }
        }

        private static void Water(PixelCanvas c, int frame, int stage)
        {
            int floor = -12 - 3 * stage;
            for (int i = 0; i < 2 + stage; i++)
            {
                int t = (frame + i * 5) % Frames;
                int x = (i % 2 == 0 ? 1 : -1) * (18 + stage * 2 + (i * 3 + t / 3) % 7);
                int y = floor + 2 + t * 2 + i;
                int r = t > 9 ? 1 : 2;
                c.FillEllipse(W / 2 + x + .5f,H / 2 + y + .5f,r + .4f,r + .4f,Ink(0x158fe8,210));
                Dot(c,x,y,Ink(0x67eaff));
                Dot(c,x - 1,y + 1,Ink(0xeeffff));
            }
            for (int x = -22 - stage * 2; x <= 22 + stage * 2; x++)
            {
                int wave = floor + 1 + Mathf.RoundToInt(1.6f * Mathf.Sin(x * .3f + frame * Mathf.PI / 6));
                Dot(c,x,wave,Ink(0x158ce9,180));
                if ((x + 32 + frame * 2) % 8 < 5) Dot(c,x,wave + 1,Ink(0x95fbff));
            }
        }

        private static void Fire(PixelCanvas c, int frame, int stage)
        {
            for (int i = 0; i < 3 + stage; i++)
            {
                int t = (frame + i * 5) % Frames;
                int x = -13 - stage * 2 - (i * 7 % 14) - t;
                int y = -6 - stage * 2 + (i * 5 % 11) + t;
                int height = 2 + Mathf.Min(t, Frames - t);
                for (int j = 0; j < height; j++)
                {
                    int px = x - j / 2 + Mathf.RoundToInt(Mathf.Sin((j + t) * .8f));
                    Dot(c,px - 1,y + j,Ink(0xff3623,190));
                    Dot(c,px + 1,y + j,Ink(0xff5720,210));
                    Dot(c,px,y + j,Ink(j < height / 2 ? 0xffef82 : 0xff9414));
                }
                Dot(c,x - 4,y + height + 3,Ink(0xffc041));
            }
        }
    }
}
