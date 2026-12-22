using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Placeholder
{
    // Một atlas cho cả đàn, vẽ một lần khi vào tuyến.
    internal sealed class RaptorArt
    {
        private const int Width = 48, Height = 44;
        private readonly Texture2D _atlas;
        private readonly Color32[] _ink = new Color32[Width * Height];
        internal Sprite[] Frames { get; } = new Sprite[15];

        private static Color32 Paint(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

        internal RaptorArt(ElementType type)
        {
            var colors = type switch
            {
                ElementType.Kim => (0x54406a, 0xbc7736, 0xffc451, 0xfff3b0),
                ElementType.Moc => (0x184555, 0x22866a, 0x9ad440, 0xe9ff92),
                ElementType.Thuy => (0x273667, 0x286ab9, 0x45d9f0, 0xd4ffff),
                ElementType.Hoa => (0x77254a, 0xc93228, 0xff7926, 0xffdf58),
                _ => (0x483345, 0x865441, 0xd18a52, 0xffdd8e)
            };
            _atlas = new Texture2D(Width * Frames.Length, Height, TextureFormat.RGBA32, false)
            {
                name = "Cánh " + type, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            // Lượt đập xòe hết sải, lượt kéo lên thu cánh về sau. Ba hình cuối là đòn bổ.
            int[] lifts = { 19, 17, 11, 3, -8, -15, -18, -15, -10, -3, 7, 15, 12, -5, -12 };
            for (int i = 0; i < Frames.Length; i++)
            {
                System.Array.Clear(_ink, 0, _ink.Length);
                Draw(type, colors, lifts[i], i > 6 && i < 12, i >= 12);
                _atlas.SetPixels32(i * Width, 0, Width, Height, _ink);
            }
            _atlas.Apply(false, true);
            for (int i = 0; i < Frames.Length; i++)
            {
                Frames[i] = Sprite.Create(_atlas, new Rect(i * Width, 0, Width, Height), Vector2.one * .5f, 32, 0, SpriteMeshType.FullRect);
                Frames[i].name = $"Chim_{type}_{i}";
            }
        }

        private void Oval(int cx, int cy, int w, int h, int color)
        {
            for (int y = -h; y <= h; y++)
            for (int x = -w; x <= w; x++)
                if (x*x*h*h + y*y*w*w <= w*w*h*h && (uint)(x+cx) < Width && (uint)(y+cy) < Height)
                    _ink[(cy+y)*Width + cx+x] = Paint(color);
        }

        private void Plume(int x, int y, int dx, int dy, int width, int color)
        {
            int length = Mathf.Max(1, Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)));
            for (int i = 0; i <= length; i++)
            {
                int radius = width * (length-i) / length;
                Oval(x + dx*i/length, y + dy*i/length, radius, radius, color);
            }
        }

        private void Draw(ElementType type, (int shade, int baseColor, int bright, int tip) c, int lift, bool fold, bool strike)
        {
            const int line = 0x19152b, claw = 0xffa21d;
            // Cánh xa, đuôi và móng vuốt.
            for (int i = 0; i < 4; i++)
                Plume(27, 21, 4 + i*3 - (fold ? 5 : 0), lift * (9-i) / 10 + 1, 4, i % 2 == 0 ? c.shade : c.baseColor);
            for (int i = 0; i < 3; i++)
            {
                int dy = i*4 - 8 - lift/5;
                Plume(20, 19, -16 + i, dy, 4, c.shade);
                Plume(20, 20, -16 + i, dy, 3, i == 1 ? c.bright : c.baseColor);
            }
            Plume(23, 15, strike ? 12 : 4, -5, 2, claw);
            Plume(28, 15, strike ? 12 : 5, -4, 2, claw);
            Oval(25, 19, 11, 7, c.shade);
            Oval(26, 20, 10, 6, c.baseColor);
            Oval(29, 18, 7, 5, c.bright);
            Oval(31, 18, 5, 4, 0xffe7b5);
            int y = strike ? 19 : 24;
            Oval(33, y, 7, 7, c.shade);
            Oval(34, y+1, 6, 6, c.bright);
            Oval(35, y-2, 5, 3, 0xfff1ca);
            Plume(32, y+4, -9, type == ElementType.Hoa ? 9 : 4, 4, c.baseColor);
            Plume(34, y+5, -8, 5, 3, c.tip);
            if (type == ElementType.Moc || type == ElementType.Tho)
                Plume(37, y+4, 3, 6, 3, c.baseColor);
            Plume(39, y-1, type == ElementType.Thuy ? 7 : 5, -1, 3, claw);
            Plume(38, y-1, 5, -1, 1, 0xffec76);
            Oval(36, y+1, 3, 3, line);
            Oval(36, y, 1, 1, 0xff691e);
            Oval(37, y+2, 1, 1, 0xffffff);
            Plume(31, y+4, 7, -2, 2, c.tip);
            // Các lông dài xòe riêng, gập dần theo nhịp vỗ.
            int sign = lift >= 0 ? 1 : -1;
            int spread = Mathf.Abs(lift);
            int elbowX = fold ? 16 : 18;
            int elbowY = 21 + lift/2 + (fold ? 4 : 1);
            Plume(24, 20, elbowX-24, elbowY-20, 7, c.shade);
            for (int j = 5; j >= 0; j--)
            {
                int tipX = 3 + j*2 + (5-j)*spread/9 - (fold ? 1 : 0);
                int tipY = 21 + lift - sign*j*(fold ? 1 : 2);
                int rootX = elbowX + j;
                int rootY = elbowY - sign*j;
                int dx = tipX - rootX;
                int dy = tipY - rootY;
                Plume(rootX, rootY, dx, dy, 4, c.shade);
                Plume(rootX, rootY, dx, dy, 3, j % 2 == 0 ? c.bright : c.baseColor);
                Plume(rootX + dx/2, rootY + dy/2, dx - dx/2, dy - dy/2, 1, c.tip);
            }
            Plume(23, 21, elbowX-23, elbowY-21, 5, c.baseColor);
            Plume(22, 22, elbowX-23, elbowY-21, 3, c.bright);
            Oval(23, 20, 6, 4, c.baseColor);
            Oval(24, 21, 4, 2, c.bright);
            for (int i = 0; i < _ink.Length; i++)
            {
                if (_ink[i].a > 0) continue;
                bool Solid(int k) => k >= 0 && k < _ink.Length && _ink[k].a == 255;
                if (Solid(i-1) || Solid(i+1) || Solid(i-Width) || Solid(i+Width))
                    _ink[i] = new Color32(24, 18, 39, 254);
            }
        }

        internal void Dispose()
        {
            foreach (var frame in Frames) Object.Destroy(frame);
            Object.Destroy(_atlas);
        }
    }
}
