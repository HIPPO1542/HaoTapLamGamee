using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>
    /// HÌNH TẠM hiệu ứng đấm/đá và icon cho 5 hệ. Không phải asset thật.
    /// Hiệu ứng là quầng năng lượng bung ra quanh nắm đấm/chân, KHÔNG phải vệt chém.
    /// </summary>
    public static class PlaceholderElementArt
    {
        public const int FxSize = 40;

        private static Color32 C(string hex, byte a = 255)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            Color32 r = c;
            r.a = a;
            return r;
        }

        /// <summary>Màu năng lượng chính của từng hệ (dùng cho HUD, icon, hình chung).</summary>
        public static Color EnergyColor(ElementType t) => t switch
        {
            ElementType.Kim => C("#F2D36B"),
            ElementType.Moc => C("#5CCB3C"),
            ElementType.Thuy => C("#3FA6F2"),
            ElementType.Hoa => C("#FF6A1F"),
            _ => C("#C08A48"),
        };

        // Một dải điểm ảnh cho mỗi nhịp lướt. Đầu dải luôn ở bên phải.
        public static PixelCanvas Dash(ElementType type, int frame)
        {
            var p = new PixelCanvas(96, 32);
            var light = C("#FFFCBD");
            Color32 tone = EnergyColor(type);
            int phase = frame * 6;
            switch (type)
            {
                case ElementType.Moc:
                    for (int x = 2; x < 94; x++)
                    {
                        int y = 15 + Mathf.RoundToInt(4 * Mathf.Sin((x + phase) * 0.18f));
                        p.FillRect(x, y - 2, 1, 5, C("#247444"));
                        p.FillRect(x, y, 1, 2, tone);
                        p.Set(x, y + 2, light);
                        if ((x + phase) % 15 != 5) continue;
                        int sign = y > 15 ? 1 : -1;
                        for (int j = 0; j < 9; j++)
                        {
                            int width = Mathf.Min(j, 8 - j) / 2;
                            p.FillRect(x + j - width, y + sign * (2 + j), 2 * width + 1, 1, tone);
                            p.Set(x + j, y + sign * (2 + j), light);
                        }
                    }
                    p.Outline(C("#134A39"));
                    break;
                case ElementType.Thuy:
                    // Vòm sóng rỗng, viền bọt trắng và các giọt nước tách khỏi sóng.
                    for (int x = 2; x < 94; x++)
                    {
                        float u = x / 94f;
                        int y = 7 + Mathf.RoundToInt(2 * Mathf.Sin((x + phase) * 0.2f) + 14 * Mathf.Pow(u, 5));
                        int depth = 1 + (int)(u * 5);
                        p.FillRect(x, y - depth, 1, depth + 1, C("#1563CE"));
                        p.FillRect(x, y - depth / 2, 1, depth / 2 + 2, C("#26DEFA"));
                        if (x > 42 || x % 11 < 6) p.FillRect(x, y + 2, 1, 2, C("#E4FFFF"));
                    }
                    for (int j = 0; j < 7; j++)
                    {
                        int x = 10 + (j * 23 + phase) % 74;
                        int y = 13 + (j * 7 + phase) % 15;
                        p.FillEllipse(x, y, 3, 2, tone);
                        p.FillRect(x, y, 2, 1, Color.white);
                    }
                    p.Outline(C("#12387D"));
                    break;
                case ElementType.Hoa:
                    for (int i = 0; i < 9; i++)
                    {
                        int x = 10 + i * 9;
                        int h = 5 + (i * 7 + phase) % 16;
                        for (int j = 0; j < h; j++)
                            p.FillRect(x - j / 2, 6 + j, 1 + 10 * (h - j) / h, 1, j < h / 3 ? light : tone);
                    }
                    p.Outline(C("#A32D23"));
                    break;
                case ElementType.Tho:
                    for (int i = 0; i < 8; i++)
                    {
                        int x = 3 + i * 11, y = 5 + (i * 7 + phase) % 13, w = 4 + i % 4;
                        p.FillRect(x, y, w + 1, w, C("#845035"));
                        p.FillRect(x + 1, y + 2, w, w - 2, tone);
                        p.FillRect(x + 2, y + w, w - 1, 1, light);
                        p.FillRect(x + 4, 4, 10, 2, tone);
                    }
                    p.Outline(C("#4C3031"));
                    break;
                case ElementType.Kim:
                    for (int i = 0; i < 3; i++)
                    {
                        int x = 4 + (phase + i * 11) % 24, y = 8 + i * 8;
                        p.FillRect(x, y, 90 - x, 2, tone);
                        p.FillRect(x + 18, y + 1, 70 - x, 1, light);
                        p.FillRect(84 - i * 9 + frame, y - 3, 2, 8, light);
                    }
                    p.Outline(C("#B36A1C"));
                    break;
            }
            return p;
        }

        public static string DisplayName(ElementType t) => t switch
        {
            ElementType.Kim => "Kim",
            ElementType.Moc => "Mộc",
            ElementType.Thuy => "Thủy",
            ElementType.Hoa => "Hỏa",
            _ => "Thổ",
        };

        public static PixelCanvas Strike(ElementType t) => t switch
        {
            ElementType.Kim => StrikeKim(),
            ElementType.Moc => StrikeMoc(),
            ElementType.Thuy => StrikeThuy(),
            ElementType.Hoa => StrikeHoa(),
            _ => StrikeTho(),
        };

        public static PixelCanvas Icon(ElementType t) => t switch
        {
            ElementType.Kim => IconKim(),
            ElementType.Moc => IconMoc(),
            ElementType.Thuy => IconThuy(),
            ElementType.Hoa => IconHoa(),
            _ => IconTho(),
        };

        private static void Glow(PixelCanvas c, Color32 outer, Color32 mid, Color32 core)
        {
            c.FillEllipse(20, 20, 13, 13, outer);
            c.FillEllipse(20, 20, 9, 9, mid);
            c.FillEllipse(20, 20, 5, 5, core);
        }

        private static void Ray(PixelCanvas c, float angle, int r0, int r1, Color32 col, int width)
        {
            for (int r = r0; r <= r1; r++)
            {
                int w = Mathf.Max(0, Mathf.RoundToInt(width * (1f - (r - r0) / (float)(r1 - r0 + 1))));
                float x = 20 + Mathf.Cos(angle) * r, y = 20 + Mathf.Sin(angle) * r;
                for (int k = -w; k <= w; k++)
                {
                    int px = Mathf.RoundToInt(x - Mathf.Sin(angle) * k), py = Mathf.RoundToInt(y + Mathf.Cos(angle) * k);
                    if (c.InBounds(px, py)) c.Set(px, py, col);
                }
            }
        }

        // Kim: tia sáng sắc nhọn hình sao, ánh vàng bạc.
        private static PixelCanvas StrikeKim()
        {
            var c = new PixelCanvas(FxSize, FxSize);
            Glow(c, C("#F2D36B", 70), C("#FFE89A", 150), C("#FFFBEA", 240));
            for (int k = 0; k < 8; k++)
            {
                bool longRay = k % 2 == 0;
                Ray(c, k * Mathf.PI / 4f + Mathf.PI / 8f, 4, longRay ? 19 : 13, longRay ? C("#FFF6C8", 235) : C("#D9DEE8", 220), longRay ? 2 : 1);
            }
            c.FillEllipse(20, 20, 3, 3, C("#FFFFFF"));
            c.Set(6, 30, C("#FFFFFF")); c.Set(33, 8, C("#FFFFFF")); c.Set(31, 33, C("#FFF6C8"));
            return c;
        }

        // Mộc: lá xanh xoáy quanh quầng sáng lục.
        private static PixelCanvas StrikeMoc()
        {
            var c = new PixelCanvas(FxSize, FxSize);
            Glow(c, C("#5CCB3C", 70), C("#9BE36A", 140), C("#E8FFB0", 230));
            for (int k = 0; k < 5; k++)
            {
                float a = k * Mathf.PI * 2f / 5f;
                float lx = 20 + Mathf.Cos(a) * 13, ly = 20 + Mathf.Sin(a) * 13;
                c.FillEllipse(lx, ly, 4, 2.5f, C("#3FA52A"));
                c.FillEllipse(lx, ly, 2.5f, 1.2f, C("#8EE05C"));
                c.Set(Mathf.RoundToInt(lx + Mathf.Cos(a + 1.6f) * 4), Mathf.RoundToInt(ly + Mathf.Sin(a + 1.6f) * 4), C("#2E7D32"));
            }
            c.FillEllipse(20, 20, 2, 2, C("#FFFFFF"));
            return c;
        }

        // Thủy: vòng nước bắn tóe và giọt nước văng ra.
        private static PixelCanvas StrikeThuy()
        {
            var c = new PixelCanvas(FxSize, FxSize);
            c.FillEllipse(20, 20, 15, 15, C("#3FA6F2", 200));
            c.FillEllipse(20, 20, 12, 12, C("#000000", 0));
            for (int y = 0; y < FxSize; y++)
            for (int x = 0; x < FxSize; x++)
            {
                float d = Mathf.Sqrt((x - 20) * (x - 20) + (y - 20) * (y - 20));
                if (d < 12f) c.Set(x, y, new Color32(0, 0, 0, 0));
            }
            Glow(c, C("#7FD0FF", 80), C("#B8E8FF", 150), C("#F0FBFF", 235));
            for (int k = 0; k < 7; k++)
            {
                float a = k * Mathf.PI * 2f / 7f + 0.3f;
                c.FillEllipse(20 + Mathf.Cos(a) * 18, 20 + Mathf.Sin(a) * 18, 1.6f, 1.6f, C("#1E64C8"));
                c.FillEllipse(20 + Mathf.Cos(a) * 18, 20 + Mathf.Sin(a) * 18, 0.8f, 0.8f, C("#CFEFFF"));
            }
            return c;
        }

        // Hỏa: lưỡi lửa bùng lên, lõi vàng, viền đỏ cam.
        private static PixelCanvas StrikeHoa()
        {
            var c = new PixelCanvas(FxSize, FxSize);
            for (int k = 0; k < 9; k++)
            {
                float a = Mathf.PI / 2f + (k - 4) * 0.42f;
                int len = 12 + (k % 3 == 1 ? 7 : k % 2 == 0 ? 4 : 2);
                Ray(c, a, 2, len, C("#D7261E", 230), 3);
            }
            for (int k = 0; k < 7; k++) Ray(c, Mathf.PI / 2f + (k - 3) * 0.5f, 2, 11, C("#FF7A1F", 240), 2);
            Ray(c, -Mathf.PI / 2f, 2, 9, C("#D7261E", 200), 3);
            c.FillEllipse(20, 18, 8, 7, C("#FF9A2E"));
            c.FillEllipse(20, 19, 5, 5, C("#FFD34A"));
            c.FillEllipse(20, 19, 2.5f, 2.5f, C("#FFF8D0"));
            return c;
        }

        // Thổ: bụi đất bung ra, đá vụn văng tứ phía.
        private static PixelCanvas StrikeTho()
        {
            var c = new PixelCanvas(FxSize, FxSize);
            c.FillEllipse(20, 18, 14, 11, C("#B07A3A", 110));
            c.FillEllipse(14, 16, 7, 6, C("#C9965A", 160));
            c.FillEllipse(26, 17, 7, 6, C("#C9965A", 160));
            c.FillEllipse(20, 20, 7, 7, C("#E7C38A", 220));
            c.FillEllipse(20, 20, 3.5f, 3.5f, C("#FFF0D0"));
            int[,] rocks = { { 4, 26, 4 }, { 33, 28, 3 }, { 8, 8, 3 }, { 31, 6, 4 }, { 20, 34, 3 }, { 36, 17, 2 }, { 2, 15, 2 } };
            for (int i = 0; i < rocks.GetLength(0); i++)
            {
                int x = rocks[i, 0], y = rocks[i, 1], s = rocks[i, 2];
                c.FillRect(x, y, s, s, C("#6B4423"));
                c.FillRect(x, y + s - 1, s, 1, C("#9C6A3A"));
            }
            return c;
        }

        private static PixelCanvas IconKim()
        {
            var c = new PixelCanvas(16, 16);
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
                if (Mathf.Abs(x - 7.5f) + Mathf.Abs(y - 7.5f) <= 6.5f) c.Set(x, y, C("#F2D36B"));
            c.FillRect(6, 9, 2, 3, C("#FFF8D8"));
            c.Outline(C("#5A4210"));
            return c;
        }

        private static PixelCanvas IconMoc()
        {
            var c = new PixelCanvas(16, 16);
            c.FillEllipse(8, 8, 4.5f, 6.5f, C("#4DB52E"));
            for (int y = 3; y < 14; y++) c.Set(8, y, C("#2E7D32"));
            c.FillRect(8, 1, 1, 2, C("#6B4423"));
            c.Outline(C("#1C3F12"));
            return c;
        }

        private static PixelCanvas IconThuy()
        {
            var c = new PixelCanvas(16, 16);
            c.FillEllipse(8, 6, 5, 5, C("#3FA6F2"));
            for (int y = 10; y < 15; y++)
            {
                int w = 15 - y;
                c.FillRect(8 - w / 2, y, Mathf.Max(1, w), 1, C("#3FA6F2"));
            }
            c.FillRect(5, 5, 2, 2, C("#D8F2FF"));
            c.Outline(C("#123A70"));
            return c;
        }

        private static PixelCanvas IconHoa()
        {
            var c = new PixelCanvas(16, 16);
            c.FillEllipse(8, 5, 5, 4.5f, C("#FF6A1F"));
            for (int y = 8; y < 15; y++)
            {
                int w = (15 - y) + 1;
                c.FillRect(8 - w / 2, y, w, 1, C("#FF6A1F"));
            }
            c.FillEllipse(8, 5, 2.5f, 2.5f, C("#FFD34A"));
            c.Outline(C("#6A1408"));
            return c;
        }

        private static PixelCanvas IconTho()
        {
            var c = new PixelCanvas(16, 16);
            c.FillRect(3, 3, 10, 8, C("#B07A3A"));
            c.FillRect(2, 5, 12, 5, C("#B07A3A"));
            c.FillRect(4, 8, 4, 2, C("#D6A566"));
            c.FillRect(9, 4, 3, 2, C("#8A5A2A"));
            c.Outline(C("#3A2410"));
            return c;
        }
    }
}
