using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>HÌNH TẠM đạn ô 2 của 5 hệ, quay sang phải, cũng dùng làm icon ô 2. Thay = ghi đè PNG cùng tên.</summary>
    public static class PlaceholderSkillArt
    {
        private static Color32 C(string hex, byte a = 255)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            Color32 r = c;
            r.a = a;
            return r;
        }

        public static PixelCanvas Projectile(ElementType t) => t switch
        {
            ElementType.Kim => Beam(),
            ElementType.Moc => Thorn(),
            ElementType.Thuy => WaterBolt(),
            ElementType.Hoa => Fireball(),
            _ => Rock(),
        };

        // Kim: luồng kim khí dài, sáng ở đầu (năng lượng từ ngón tay, không phải vũ khí).
        private static PixelCanvas Beam()
        {
            var c = new PixelCanvas(32, 12);
            for (int x = 0; x < 26; x++)
            {
                byte a = (byte)(40 + x * 8);
                c.FillRect(x, 4, 1, 4, C("#F2D36B", a));
                c.FillRect(x, 5, 1, 2, C("#FFFBEA", a));
            }
            c.FillEllipse(26, 6, 5, 4.5f, C("#FFE89A"));
            c.FillEllipse(27, 6, 3, 2.5f, C("#FFFFFF"));
            return c;
        }

        // Mộc: gai độc nhọn.
        private static PixelCanvas Thorn()
        {
            var c = new PixelCanvas(20, 10);
            for (int x = 2; x < 18; x++)
            {
                int half = x < 5 ? x - 1 : Mathf.CeilToInt((18 - x) / 4f);
                c.FillRect(x, 5 - half, 1, half * 2, C("#3FA52A"));
                c.Set(x, 5 + half - 1, C("#A6EE6A"));
            }
            c.Outline(C("#1C3F12"));
            return c;
        }

        // Thủy: mũi nước xoáy.
        private static PixelCanvas WaterBolt()
        {
            var c = new PixelCanvas(28, 16);
            for (int x = 0; x < 20; x++)
            {
                int y = 8 + Mathf.RoundToInt(Mathf.Sin(x * 0.7f) * 4f * (1f - x / 24f));
                c.FillRect(x, y - 1, 2, 2, C("#7FD0FF", (byte)(90 + x * 8)));
                int y2 = 8 - Mathf.RoundToInt(Mathf.Sin(x * 0.7f) * 4f * (1f - x / 24f));
                c.FillRect(x, y2 - 1, 2, 2, C("#3FA6F2", (byte)(90 + x * 8)));
            }
            c.FillEllipse(20, 8, 6, 5, C("#3FA6F2"));
            c.FillEllipse(21, 8, 4, 3, C("#B8E8FF"));
            c.FillRect(22, 8, 2, 2, C("#FFFFFF"));
            return c;
        }

        // Hỏa: cầu lửa nén, đuôi lửa phía sau.
        private static PixelCanvas Fireball()
        {
            var c = new PixelCanvas(30, 20);
            c.FillEllipse(9, 10, 8, 4, C("#D7261E", 150));
            c.FillEllipse(13, 13, 7, 3, C("#FF7A1F", 190));
            c.FillEllipse(13, 7, 7, 3, C("#FF7A1F", 190));
            c.FillEllipse(20, 10, 8.5f, 8.5f, C("#D7261E"));
            c.FillEllipse(20, 10, 6.5f, 6.5f, C("#FF7A1F"));
            c.FillEllipse(21, 10, 4.5f, 4.5f, C("#FFD34A"));
            c.FillEllipse(21, 11, 2, 2, C("#FFF8D0"));
            return c;
        }

        // Thổ: tảng đá.
        private static PixelCanvas Rock()
        {
            var c = new PixelCanvas(24, 22);
            c.FillEllipse(12, 11, 9.5f, 8.5f, C("#8A5A2A"));
            c.FillRect(4, 6, 14, 10, C("#8A5A2A"));
            c.FillEllipse(11, 13, 6.5f, 5, C("#B07A3A"));
            c.FillEllipse(9, 15, 3, 2, C("#D6A566"));
            c.FillRect(14, 6, 4, 2, C("#6B4423"));
            c.FillRect(7, 7, 3, 1, C("#6B4423"));
            c.Outline(C("#3A2410"));
            return c;
        }
    }
}
