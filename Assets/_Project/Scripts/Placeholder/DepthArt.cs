using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Placeholder
{
    // Một atlas nhỏ cho các dải cảnh lặp và bóng chân, chỉ vẽ khi nạp map.
    internal sealed class DepthArt
    {
        private const int Width = 768, Hills = 152, Bank = 48;
        private readonly Texture2D _atlas;
        internal readonly Sprite Horizon, Foreground, Shadow;
        private Color32[] _pixels;
        private readonly System.Random _random;

        internal DepthArt(ElementType element, string scene, bool backdrop)
        {
            bool cave = scene == "Map_HangSoi";
            int offset = backdrop ? Hills : 0;
            _random = new System.Random(71 + (int)element * 43 + scene.Length);
            _pixels = new Color32[Width * (offset + Bank + 12)];
            if (backdrop) Ridge(element, scene);
            Fringe(offset, element, cave);

            for (int y = 0; y < 12; y++)
            for (int x = 0; x < 48; x++)
            {
                float u = (x - 23.5f) / 24, v = (y - 5.5f) / 6;
                float a = Mathf.Clamp01(1f - u * u - v * v);
                Dot(x, offset + Bank + y, new Color32(17, 11, 31, (byte)(170 * a * a)));
            }
            _atlas = new Texture2D(Width, offset + Bank + 12, TextureFormat.RGBA32, false)
            {
                name = "Cảnh xa và ven đường", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            _atlas.SetPixels32(_pixels);
            _atlas.Apply(false, true);
            if (backdrop) Horizon = Strip(0, Hills);
            Foreground = Strip(offset, Bank);
            _pixels = null;
            Shadow = Slice(offset + Bank, 48, 12);
        }

        // Dùng hình học bám theo mép dải để GPU không tô cả phần trời trong suốt.
        private Sprite Strip(int bottom, int height)
        {
            const int step = 16, count = Width / step;
            var sprite = Slice(bottom, Width, height);
            var points = new Vector2[(count + 1) * 2];
            var triangles = new ushort[count * 6];
            int previous = 0;
            for (int i = 0; i <= count; i++)
            {
                int x = i * step;
                int h = 1;
                for (int j = 0; j < step; j++)
                    for (int y = height - 1; y >= h; y--)
                        if (_pixels[(y + bottom) * Width + (x + j) % Width].a > 0)
                        {
                            h = Mathf.Min(height, y + 2);
                            break;
                        }
                points[2*i] = new Vector2(x, 0);
                points[2*i + 1] = new Vector2(x, Mathf.Max(h, previous));
                previous = h;
                if (i == count) break;
                int t = 6 * i;
                triangles[t] = (ushort)(2*i);
                triangles[t+1] = (ushort)(2*i+1);
                triangles[t+2] = triangles[t+3] = (ushort)(2*i+2);
                triangles[t+4] = (ushort)(2*i+1);
                triangles[t+5] = (ushort)(2*i+3);
            }
            sprite.OverrideGeometry(points, triangles);
            return sprite;
        }

        private Sprite Slice(int y, int width, int height) => Sprite.Create(_atlas,
            new Rect(0, y, width, height), Vector2.one * .5f, 32, 0, SpriteMeshType.FullRect);

        internal void Dispose()
        {
            if (Horizon) Object.Destroy(Horizon);
            Object.Destroy(Foreground);
            Object.Destroy(Shadow);
            Object.Destroy(_atlas);
        }

        private void Dot(int x, int y, Color32 color) => _pixels[y * Width + (x + Width) % Width] = color;

        private void Ridge(ElementType type, string scene)
        {
            // Núi và tán rừng chìm trong sương. Cả hai mép nối theo cùng pha.
            Color32 color = type switch
            {
                ElementType.Hoa => new Color32(121, 49, 74, 144),
                ElementType.Moc => new Color32(17, 90, 88, 158),
                ElementType.Thuy => new Color32(32, 127, 153, 140),
                ElementType.Kim => new Color32(69, 99, 154, 148),
                _ => new Color32(71, 92, 97, 148)
            };
            if (scene == "Map_TanTich") color = new Color32(52, 73, 107, 172);
            for (int x = 0; x < Width; x++)
            {
                float t = x * (2 * Mathf.PI / Width);
                int y = (int)(67 + 16 * Mathf.Sin(3*t) + 12 * Mathf.Cos(5*t + .4f)
                    + 5 * Mathf.Cos(12*t) + 2 * Mathf.Sin(34*t)) + _random.Next(3);
                for (int j = 0; j <= y; j++) Dot(x, j, color);
                if (x % 7 != 0) continue;
                int h = _random.Next(8, 34);
                if (scene == "Map_TanTich" && x % 98 == 0)
                {
                    for (int i = 0; i < h + 10; i++)
                    {
                        int w = i < 8 || i == h || i == h + 2 ? 6 : 4;
                        if (i > h + 3) w = Mathf.Max(1, h + 9 - i);
                        for (int k = -w; k <= w; k++) Dot(x + k, y + i, color);
                    }
                }
                else if (type == ElementType.Moc || type == ElementType.Thuy)
                {
                    int r = h / 3;
                    for (int i = -r; i <= r; i++)
                    {
                        int w = (int)Mathf.Sqrt(r*r - i*i) + _random.Next(3);
                        for (int k = -w; k <= w; k++) Dot(x + k, y + i, color);
                    }
                }
                else
                {
                    for (int i = 0; i < h; i++)
                    {
                        int w = (h - i) * (7 - (i % 6) / 2) / 27;
                        for (int k = -w; k <= w; k++) Dot(x + k, y + i, color);
                    }
                }
            }

            if (scene == "Map_TanTich")
            {
                // Cổng vòm đổ, chân khuất trong tán cây phía trước.
                for (int x = -32; x <= 32; x++)
                {
                    int top = 92 + (int)Mathf.Sqrt(32*32 - x*x);
                    int opening = Mathf.Abs(x) <= 20 ? 92 + (int)Mathf.Sqrt(400 - x*x) : 36;
                    if (x > 11) top -= (x - 11) / 4;
                    for (int y = opening; y <= top; y++) Dot(238 + x, y, color);
                }
            }

            for (int y = 0; y < Hills; y++)
            {
                float fade = Mathf.SmoothStep(0, 1, y / 40f) * (1f - .26f * Mathf.SmoothStep(0, 1, (y - 56) / 48f));
                for (int x = 0; x < Width; x++)
                {
                    int index = y * Width + x;
                    _pixels[index].a = (byte)(_pixels[index].a * fade);
                }
            }
        }

        private void Fringe(int offset, ElementType type, bool cave)
        {
            Color32 shade = cave ? new Color32(19, 17, 39, 244) : type switch
            {
                ElementType.Hoa => new Color32(63, 24, 42, 232),
                ElementType.Thuy => new Color32(11, 56, 71, 228),
                ElementType.Kim => new Color32(32, 39, 69, 232),
                ElementType.Tho => new Color32(49, 40, 43, 230),
                _ => new Color32(12, 48, 44, 232)
            };
            Color32 rim = Color.Lerp(shade, type == ElementType.Hoa ? new Color(1, .38f, .12f) :
                cave ? new Color(.43f,.55f,.97f) : new Color(.53f,.83f,.51f), .32f);
            for (int x = 4; x < Width; x += _random.Next(38, 112))
            {
                int height = _random.Next(20, 46);
                for (int k = 0; k < 19; k++)
                {
                    int center = x + _random.Next(-32, 33);
                    int h = _random.Next(7, height);
                    int lean = _random.Next(-h, h + 1);
                    if (cave) lean /= 5;
                    else if (k % 3 == 0) lean += lean < 0 ? -14 : 14;
                    int width = cave ? _random.Next(4, 13) : _random.Next(2, 6);
                    for (int j = 0; j < h; j++)
                    {
                        float p = (float)j / h;
                        int axis = center + (int)(lean * p * (.5f + p * .5f));
                        int w = (int)(width * (1 - p) * (cave ? 1 : .55f + p * 2));
                        if (!cave && k % 3 == 0 && j % 4 == 0 && j > 4)
                        {
                            for (int n = 0; n < w + 4; n++)
                            {
                                Dot(axis + n, offset + j + n / 2, shade);
                                Dot(axis - n, offset + j + n / 2, shade);
                            }
                        }
                        for (int i = -w; i <= w; i++)
                            Dot(axis + i, offset + j, i == -w && j > h / 3 ? rim : shade);
                    }
                }
            }
        }
    }
}
