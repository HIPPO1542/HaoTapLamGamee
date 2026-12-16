using MaPhap.Elements;
using UnityEngine;
using static UnityEngine.Mathf;

namespace MaPhap.Placeholder
{
    /// <summary>Hình tạm vẽ theo pixel. Chỉ dùng để xuất các khung PNG trong Editor.</summary>
    public static class WeatherArt
    {
        private static Color32 Ink(int rgb, float opacity = 1) =>
            new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, (byte)(255 * Clamp01(opacity)));

        private static void Star(PixelCanvas p, int x, int y, int size, int hue)
        {
            p.FillRect(x - size, y, size * 2 + 1, 1, Ink(hue));
            p.FillRect(x, y - size, 1, size * 2 + 1, Ink(hue));
            p.Set(x, y, Ink(0xffffff));
        }

        public static PixelCanvas Drop()
        {
            var p = new PixelCanvas(3, 19);
            for (int i = 0; i < 19; i++)
            {
                p.Set(1, i, Ink(0xe0ffff, 1 - i / 19f));
                if (i < 7) p.Set(0, i, Ink(0x51caff, 0.7f - i / 10f));
            }
            return p;
        }

        public static PixelCanvas Splash(int frame)
        {
            var p = new PixelCanvas(28, 14);
            for (int side = -1; side <= 1; side += 2)
            {
                int x = 13 + side * (2 + frame * 2);
                int y = 2 + frame * (4 - frame) * 2;
                p.FillRect(x, y, 2, 2, Ink(0xcdfbff, 1 - frame * 0.18f));
                p.Set(x + side * 2, y / 2, Ink(0xffffff));
                p.FillRect(x - 2, 0, 5, 1, Ink(0x93deff, 1 - frame * 0.18f));
                if (frame < 2) p.FillRect(10, 1, 7, 2, Ink(0xecffff));
            }
            return p;
        }

        private static int Hue(DomainType type) => type == DomainType.KhongGian ? 0x6bf6ff :
            type == DomainType.TamLinh ? 0xff99e5 : 0xffeb89;

        public static PixelCanvas Edge(DomainType type)
        {
            var p = new PixelCanvas(44, 96);
            int hue = Hue(type);
            for (int y = 0; y < 80; y++)
            {
                int w = 1 + (80 - y) / 13;
                p.FillRect(22 - w, y, 2 * w + 1, 1, Ink(hue, 0.32f * (1 - y / 80f)));
                p.Set(22, y, Ink(hue, 1 - y / 80f));
            }
            for (int side = -1; side <= 1; side += 2)
            for (int y = -12; y <= 12; y++)
            {
                int x = 22 + side * (12 - Abs(y)) / 2;
                p.FillRect(x, 58 + y, 2, 1, Ink(hue));
                if (Abs(y) < 8) p.Set(x + side * 5, 58 + y, Ink(0xffffff));
            }
            Star(p, 22, 58, 3, 0xffffff);
            Star(p, 22, 6, 6, hue);
            return p;
        }

        public static PixelCanvas Realm(DomainType type, int frame)
        {
            bool space = type == DomainType.KhongGian, dream = type == DomainType.TamLinh;
            int w = space ? 384 : dream ? 448 : 256;
            var p = new PixelCanvas(w, 188);
            int hue = Hue(type);
            Color32 night = Ink(space ? 0x100f38 : dream ? 0x2b103f : 0x8b3640);
            Color32 sky = Ink(space ? 0x4b67c9 : dream ? 0xe05898 : 0xffaf45);
            float phase = frame * PI * 0.5f;
            for (int x = 0; x < w; x++)
            {
                int u = x - w / 2;
                float side = Abs(u * 2f / w);
                float top = 183 - side * side * 69 + 6 * Sin(x * 0.11f) + 8 * Sin(x * 0.047f);
                for (int y = 0; y < top; y++)
                {
                    float vy = y - 108;
                    float r = Sqrt(u * u + vy * vy);
                    float fade = Clamp01((top - y) / 37f) * Clamp01((1 - side) * 12);
                    float t = Clamp01(1 - y / 147f + 0.09f * Sin((x + y * 2) * 0.045f));
                    Color32 col = Color32.Lerp(night, sky, Floor(t * 15) / 15);
                    if (space)
                    {
                        float seam = Abs(u - vy * 0.4f - 6 * Sin(y * 0.11f) - 2 * Sin(y * 0.46f + phase));
                        float width = 15 * Clamp01(1 - Abs(vy + 7) / 77) + 1.7f * Cos(y * 0.2f);
                        float rim = seam - width;
                        if (rim < 0) col = Ink(0x080920);
                        else if (rim < 2) col = Ink(0xf4ffff);
                        else if (rim < 5) col = Ink(0x48c9ff);
                        else if (rim < 24) col = Color32.Lerp(col, Ink(0x447bff), 1 - rim / 24);
                        if (Abs(vy + u * 0.26f + 12 * Sin(u * 0.036f + phase * 0.12f)) < 1.5f && Abs(u) > 21)
                            col = Ink(0x88dfff);
                    }
                    else
                    {
                        float halo = Clamp01(1 - Abs(r - 32) / 41);
                        col = Color32.Lerp(col, Ink(hue), halo * halo * 0.84f);
                        if (dream)
                        {
                            if (r < 37) col = Ink((u - 12) * (u - 12) + (vy - 9) * (vy - 9) < 33 * 33 ? 0x662760 : 0xffefea);
                            if (Abs(r - 44) < 0.8f && Cos(Atan2(vy, u) * 12 + phase) > 0.1f) col = Ink(hue);
                        }
                        else
                        {
                            float a = Atan2(vy, u);
                            if (r < 32) col = Ink(0xfffdd4);
                            else if (r < 36 || Abs(r - 41) < 1) col = Ink(0xffdc60);
                            else if (r < 96 && Cos(a * 24 + phase) > 0.91f)
                                col = Color32.Lerp(col, Ink(0xfff9a6), (96 - r) / 76);
                        }
                    }
                    col.a = (byte)(255 * fade);
                    p.Set(x, y, col);
                }
                // Các lớp núi và tháp tạo chiều sâu thấp hơn đầu người.
                for (int layer = 0; layer < 2; layer++)
                {
                    int h = (int)(6 + side * 26 + 25 * PerlinNoise(x / 29f, 4 + layer) - 12 * layer);
                    int color = space ? 0x19234f : dream ? 0x421d48 : 0x99513c;
                    if (layer == 0) color = space ? 0x4052a3 : dream ? 0x943869 : 0xe78648;
                    for (int y = 0; y < h; y++) p.Set(x, y, Ink(color, (1 - side) * 10));
                }
            }
            var random = new System.Random(713);
            for (int i = 0; i < 80; i++)
            {
                int x = random.Next(12, w - 12), y = random.Next(12, 140);
                if (p.Get(x,y).a < 170) continue;
                int size = (i + frame) % 9 == 0 ? 2 : 0;
                Star(p, x, y, size, hue);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                int cx = w / 2 + s * w / 3;
                if (dream)
                {
                    for (int floor = 0; floor < 3; floor++)
                    {
                        int y = 33 + floor * 15, span = 28 - floor * 5;
                        p.FillRect(cx - 10, y - 13, 21, 18, Ink(0x281839));
                        for (int j = -1; j <= 1; j++) p.FillRect(cx + j * 6 - 1, y - 7, 3, 5, Ink(0xffab82));
                        for (int j = -span; j <= span; j++)
                        {
                            int h = (int)(9 * Exp(-Abs(j) * 0.15f) + 5 * Pow(Abs(j) / (float)span, 5));
                            p.FillRect(cx + j, y, 1, h + 3, Ink(0x271535));
                            p.Set(cx + j, y + h + 3, Ink(hue));
                        }
                    }
                    p.FillRect(cx, 73, 1, 13, Ink(0x241632));
                }
                else if (!space)
                {
                    // Lông cánh xếp lớp, thuôn ở đầu. Chừa khoảng trống ngay sau nhân vật.
                    for (int j = 0; j < 7; j++)
                    {
                        int span = 98 - 8 * j;
                        for (int k = 0; k < span; k++)
                        {
                            float t = (float)k / span;
                            int x = w / 2 + s * (24 + k);
                            int y = 23 - j * 2 + (int)((78 - j * 10) * Pow(t, 1.9f) + Sin(phase) * 2 * t);
                            int h = (int)((7 - j * 0.45f) * Sin(t * PI));
                            p.FillRect(x, y - h, 1, 2 * h + 1, Ink(0xffb33f));
                            p.FillRect(x, y, 1, h + 1, Ink(0xffe995));
                            p.Set(x, y + h, Ink(0xfffee1));
                        }
                    }
                }
                else for (int j = 0; j < 7; j++)
                {
                    int x = w / 2 + s * (41 + j * (w / 2 - 49) / 7);
                    int y = 35 + random.Next(52) + (int)(3 * Sin(phase + j));
                    int height = random.Next(8, 28);
                    for (int k = 0; k < height; k++)
                    {
                        int b = (int)(6 * Min(1, (height - k) / 14f) * Min(1, k / 12f));
                        int dx = x + s * k / 4;
                        p.FillRect(dx - b, y + k, b + 1, 1, Ink(0x232e68));
                        p.FillRect(dx, y + k, b, 1, Ink(0x675bda));
                        p.Set(dx - b, y + k, Ink(hue));
                    }
                }
            }
            return p;
        }
    }
}
