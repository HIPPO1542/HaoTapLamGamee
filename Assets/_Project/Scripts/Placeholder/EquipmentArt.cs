using System.Collections.Generic;
using MaPhap.Core;
using UnityEngine;

namespace MaPhap.Placeholder
{
    // Dùng đúng khung hình animator đang phát, giữ nguyên tóc, mặt và động tác.
    internal sealed class EquipmentArt
    {
        private readonly Dictionary<Sprite, Sprite> _frames = new();
        private readonly int[] _tiers = new int[6];
        private int _element, _base, _shade, _light;
        internal bool Active { get; private set; }

        internal void Sync(OriginProfile profile)
        {
            var bag = profile.Inventory;
            int element = (int)profile.Element;
            bool changed = false;
            Active = false;
            for (int i = 0; i < _tiers.Length; i++)
            {
                var item = bag.SampleAt(i);
                int tier = item?.tier ?? (i < 5 && bag.Worn[i] ? 1 : 0);
                if (!string.IsNullOrEmpty(item?.element))
                    element = item.element switch { "kim"=>0, "moc"=>1, "thuy"=>2, "hoa"=>3, _=>4 };
                changed |= tier != _tiers[i];
                _tiers[i] = tier;
                Active |= tier > 0;
            }
            if (!changed && element == _element) return;
            Clear();
            _element = element;
            (_shade,_base,_light) = element switch
            {
                0 => (0x472750,0xd78a32,0xffefac),
                1 => (0x124045,0x199d70,0xb9ff78),
                2 => (0x233681,0x248ed2,0x8efffe),
                3 => (0x441636,0xcc293a,0xffb44b),
                _ => (0x533038,0xb76332,0xffce7a)
            };
        }

        internal void Clear()
        {
            foreach (var sprite in _frames.Values)
            {
                if (!sprite) continue;
                Object.Destroy(sprite.texture);
                Object.Destroy(sprite);
            }
            _frames.Clear();
        }

        private const int Width = 160, Height = 144;

        internal Sprite Frame(Sprite source, float scale)
        {
            if (!source || source.packed || !source.texture.isReadable ||
                source.rect.width != Width || source.rect.height != Height) return null;
            if (_frames.TryGetValue(source, out var cached)) return cached;
            var c = new PixelCanvas(Width, Height);
            var tex = source.texture;
            int left = (int)source.rect.x, bottom = (int)source.rect.y;
            if (tex.format == TextureFormat.RGBA32)
            {
                var pixels = tex.GetPixelData<Color32>(0);
                for (int y = 0; y < Height; y++)
                    Unity.Collections.NativeArray<Color32>.Copy(pixels, (bottom + y) * tex.width + left,
                        c.Pixels, y * Width, Width);
            }
            else
            {
                var pixels = tex.GetPixels(left, bottom, Width, Height);
                for (int i = 0; i < pixels.Length; i++) c.Pixels[i] = pixels[i];
            }
            Tailor(c);
            var texture = c.ToTexture();
            texture.Apply(false, true);
            var sprite = Sprite.Create(texture, new Rect(0,0,Width,Height),
                new Vector2(source.pivot.x / Width, source.pivot.y / Height), source.pixelsPerUnit / scale,
                0, SpriteMeshType.FullRect);
            sprite.name = "TrangBi_" + source.name;
            return _frames[source] = sprite;
        }

        private static Color32 Ink(int rgb) => new((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        private static Color32 Ramp(int shadow, int middle, int light, float value) =>
            value < .65f ? Color32.Lerp(Ink(shadow), Ink(middle), value / .65f)
                         : Color32.Lerp(Ink(middle), Ink(light), (value - .65f) / .35f);

        // Vải xanh nằm giữa hai đường nẹp cổ. Giới hạn vùng xét để không nhuộm hiệu ứng kỹ năng.
        private static bool Fabric(Color32 p) => p.a > 230 && p.b > 62 && p.b < 218 &&
            p.b > p.g * 1.35f && p.g > p.r * 1.35f && p.b < p.g * 2.35f;

        private void Tailor(PixelCanvas c)
        {
            int sx = 0, sy = 0, count = 0;
            for (int y = 38; y < 75; y++)
            for (int x = 62; x < 102; x++)
            {
                if (!Fabric(c.Get(x,y))) continue;
                sx += x;
                sy += y;
                count++;
            }
            int cx = count > 16 ? sx / count : 80;
            int cy = count > 16 ? sy / count : 57;
            int coat = Mathf.Max(_tiers[0], _tiers[5]);
            int trim = coat >= 4 ? 0xffce66 : 0xd19655;
            for (int y = 5; y < cy + 15; y++)
            for (int x = 24; x < Width - 20; x++)
            {
                var p = c.Get(x,y);
                if (p.a < 230) continue;
                int dx = Mathf.Abs(x - cx), dy = cy - y;
                int l = (p.r + p.g * 2 + p.b) / 4;
                Color32 paint;
                if (coat > 0 && dx < 20 && dy < 19 && Fabric(p))
                {
                    float v = (p.b - 40) / 192f;
                    bool panel = coat >= 4 && (dy > 6 || dx > 10);
                    paint = panel ? Ramp(0x110e23,0x282442,0x77749b,v) :
                        Ramp(_shade, _base, _light, v + (x < cx ? .06f : -.04f));
                    if (coat >= 3 && (dy == 6 || (dx == 10 && dy < 7)))
                        paint = Ramp(0x593045, trim, 0xfff5c7, v);
                }
                else if (coat >= 3 && dx < 22 && dy > 0 && dy < 23 &&
                         p.r > 85 && p.r > p.g * 1.9f && p.b < p.g * 1.5f)
                    paint = Ramp(0x64273b, trim, 0xfff6cd, (p.r - 60) / 155f);
                else if (l >= 19 && Mathf.Abs(p.r - p.g) < 14 && Mathf.Abs(p.g - p.b) < 18)
                {
                    // Giữ bóng đổ dọc nếp quần, găng và mũi giày của từng dáng.
                    if (dy > 9 && dx < 37 && l < 104)
                    {
                        bool boot = dy >= 25;
                        int tier = _tiers[boot ? 3 : 1];
                        if (tier == 0) continue;
                        float lum = (l - 15) / 78f;
                        bool piping = boot ? dy == 25 || dy == 26 : dx == 16 && tier >= 3;
                        if (piping) paint = Ramp(0x6f3642,0xf4b447,0xffedb8,lum);
                        else if (boot && tier >= 3 && dy < 32) paint = Ramp(0x161124,_shade,_base,lum);
                        else paint = Ramp(0x100f21, boot ? 0x40304a : 0x34304c,0x777591,lum);
                    }
                    else if (_tiers[2] > 0 && dx >= 14 && dx < 38 && dy > -5 && dy < 10)
                        paint = l > 116 ? Ramp(0x673348,0xe19c46,0xfff0ad,l / 245f)
                            : Ramp(0x14152c,_shade,_base,(l - 12) / 80f);
                    else continue;
                }
                else continue;
                paint.a = p.a;
                c.Set(x,y,paint);
            }
            if (_tiers[5] > 0) Mantle(c,cx - 8,cy + 8);
            if (coat >= 4 && count > 60) Pauldron(c,cx - 12,cy + 7);
            if (_tiers[4] > 0) Orb(c,cx - 30,cy + 24,_tiers[4]);
        }

        private static readonly string[] Shoulder =
        {
            "      ######    ",
            "    ##+*+++=##  ",
            "  ##++=====..## ",
            " #+=..oooo...=# ",
            "#+..ox**xo..=+# ",
            "#=.ooxxxo..=+#  ",
            " #=..oo..==+#   ",
            "  #++==+++##    ",
            "  #..++##=#     ",
            "   #++==##      ",
            "    ####        "
        };

        private void Pauldron(PixelCanvas c, int x, int y)
        {
            // Chỉ gắn giáp vai khi cánh tay lộ ra ngoài áo.
            var arm = c.Get(x,y);
            if (arm.a < 230 || arm.r < 120 || arm.r <= arm.b || arm.g < 65) return;
            for (int j = 0; j < Shoulder.Length; j++)
            for (int i = 0; i < Shoulder[j].Length; i++)
            {
                int rgb = Shoulder[j][i] switch
                {
                    '#' => 0x1b1127, '=' => 0xae6131, '+' => 0xffc251, '*' => 0xfff5c0,
                    '.' => 0x35284a, 'o' => _base, 'x' => _light, _ => -1
                };
                if (rgb >= 0) c.Set(x - 8 + i, y + 5 - j, Ink(rgb));
            }
        }

        // Hai tà lụa lót kim tuyến nằm sau nhân vật.
        private void Mantle(PixelCanvas c,int x,int y)
        {
            for (int fold = 0; fold < 2; fold++)
            for (int i = 0; i < 34 - 7 * fold; i++)
            {
                float t = i / (34f - 7 * fold);
                int top = y - Mathf.RoundToInt(6 * Mathf.Sin(4.6f*t) + t * (fold == 0 ? 22 : 35));
                int width = 2 + Mathf.RoundToInt(14 * Mathf.Sin(Mathf.PI*t));
                for (int j = 0; j <= width; j++)
                {
                    int u = x-i, v = top-j;
                    if (!c.InBounds(u,v) || c.Get(u,v).a > 20) continue;
                    bool hem = j == 1 || j == width - 1;
                    var color = j == 0 || j == width ? Ink(0x24142b) :
                        hem ? Ramp(0x86412f,0xffbe57,0xfff2b9, .6f + .35f*Mathf.Cos(i*.25f)) :
                        Ramp(0x250e31,_shade,_base,.54f + .4f*Mathf.Sin(i*.18f + j*.29f));
                    c.Set(u,v,color);
                }
            }
        }

        private void Orb(PixelCanvas c,int cx,int cy,int tier)
        {
            int radius = tier >= 5 ? 6 : 4;
            for (int y = -9; y <= 9; y++)
            for (int x = -10; x <= 10; x++)
            {
                int u = cx + x, v = cy + y;
                if (!c.InBounds(u,v) || c.Get(u,v).a > 20) continue;
                float r = Mathf.Sqrt(x*x+y*y);
                bool ring = tier >= 5 && Mathf.Abs(x*x + (y-x*.4f)*(y-x*.4f)*6 - 66) < 17;
                if (ring && (r > radius || y < x*.4f)) c.Set(u,v,Ink(y < 0 ? 0xffca5a : 0xfff2af));
                else if (r <= radius)
                {
                    float shine = Mathf.Clamp01(1 - new Vector2(x+2,y-2).magnitude / (radius*1.3f));
                    c.Set(u,v,r >= radius - .8f ? Ink(0x20183b) :
                        Ramp(0x361477,0x29b9f1,0xeaffff,shine));
                }
            }
        }
    }
}
