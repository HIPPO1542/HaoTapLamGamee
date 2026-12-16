using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>HÌNH TẠM của quái và đống Vàng, vẽ bằng code, quay mặt sang phải. Thay = ghi đè PNG cùng tên.</summary>
    public static class PlaceholderEnemyArt
    {
        private static Color32 C(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        /// <summary>Sói Xám Mắt Đỏ. 52x36.</summary>
        public static PixelCanvas Wolf()
        {
            var c = new PixelCanvas(52, 36);
            Color32 fur = C("#8A93A3"), dark = C("#5C6575"), light = C("#C9D0DA"), eye = C("#FF2E2E");
            // Đuôi
            c.FillEllipse(6, 22, 6, 3, dark);
            c.FillEllipse(4, 24, 3, 2, light);
            // Chân phía xa rồi phía gần
            c.FillRect(13, 1, 3, 12, dark);
            c.FillRect(31, 1, 3, 12, dark);
            c.FillRect(17, 1, 4, 13, fur);
            c.FillRect(35, 1, 4, 13, fur);
            c.FillRect(17, 1, 5, 2, light);
            c.FillRect(35, 1, 5, 2, light);
            // Thân, bụng, bờm
            c.FillEllipse(24, 17, 15, 7, fur);
            c.FillEllipse(24, 13, 11, 3, light);
            c.FillEllipse(34, 21, 7, 8, dark);
            // Đầu, mõm, tai
            c.FillEllipse(40, 25, 7, 6, fur);
            c.FillRect(44, 20, 7, 5, light);
            c.FillRect(49, 23, 2, 2, C("#20242C"));
            c.FillRect(45, 19, 5, 1, C("#7A2020"));
            for (int i = 0; i < 5; i++)
            {
                c.FillRect(35 + i / 2, 29 + i, 4 - i / 2, 1, dark);
                c.FillRect(40 + i / 2, 29 + i, 4 - i / 2, 1, fur);
            }
            c.FillRect(42, 26, 3, 2, eye);
            c.Set(43, 27, C("#FFD0D0"));
            c.Outline(C("#1C2028"));
            return c;
        }

        /// <summary>Bọ Cạp Đất: giáp nâu cát, hai càng to, đuôi cong. 52x34.</summary>
        public static PixelCanvas Scorpion()
        {
            var c = new PixelCanvas(52, 34);
            Color32 shell = C("#B98145"), dark = C("#7C5230"), light = C("#E5BC7C"), sting = C("#FFB52E");
            for (int i = 0; i < 4; i++) c.FillRect(14 + i * 6, 1, 2, 8, dark);
            c.FillEllipse(8, 13, 5, 4, dark);
            c.FillEllipse(5, 19, 4, 4, shell);
            c.FillEllipse(7, 25, 4, 4, shell);
            c.FillEllipse(13, 29, 4, 3, shell);
            c.FillRect(17, 26, 4, 3, sting);
            c.FillEllipse(22, 11, 13, 6, shell);
            c.FillEllipse(22, 14, 9, 2, light);
            c.FillEllipse(35, 11, 6, 5, shell);
            c.FillEllipse(44, 8, 6, 5, shell);
            c.FillEllipse(44, 17, 5, 4, dark);
            c.FillRect(47, 8, 5, 1, dark);
            c.FillRect(36, 13, 2, 2, C("#FFE14D"));
            c.Outline(C("#2A1A10"));
            return c;
        }

        /// <summary>Rương Vàng đóng/mở. 36x28.</summary>
        public static PixelCanvas Chest(bool open)
        {
            var c = new PixelCanvas(36, 28);
            Color32 wood = C("#8A5228"), dark = C("#5B3317"), gold = C("#F5C542");
            c.FillRect(3, 2, 30, 12, wood);
            c.FillRect(3, 2, 30, 2, dark);
            c.FillRect(3, open ? 18 : 14, 30, 7, open ? dark : wood);
            if (open) c.FillRect(5, 13, 26, 4, gold);
            foreach (int x in new[] { 3, 16, 30 }) c.FillRect(x, 2, 3, open ? 12 : 19, gold);
            c.Outline(C("#2A1A10"));
            return c;
        }

        /// <summary>Gấu Rừng Độc Giáp: gấu nâu có mảng giáp gai xanh độc trên lưng. 64x48.</summary>
        public static PixelCanvas Bear()
        {
            var c = new PixelCanvas(64, 48);
            Color32 fur = C("#7A5233"), dark = C("#553620"), light = C("#B98B5E");
            Color32 plate = C("#5E9C3A"), plateDark = C("#3C6E2A"), spike = C("#C6F06A");
            c.FillRect(12, 1, 7, 14, dark);
            c.FillRect(36, 1, 7, 14, dark);
            c.FillRect(18, 1, 8, 15, fur);
            c.FillRect(42, 1, 8, 15, fur);
            c.FillRect(18, 1, 9, 2, light);
            c.FillRect(42, 1, 9, 2, light);
            c.FillEllipse(27, 21, 21, 12, fur);
            c.FillEllipse(27, 14, 15, 5, light);
            // Giáp gai trên lưng
            c.FillEllipse(24, 28, 17, 8, plateDark);
            c.FillEllipse(24, 29, 15, 6, plate);
            for (int k = 0; k < 4; k++)
            for (int i = 0; i < 6; i++)
                c.FillRect(11 + k * 8 + i / 2, 33 + i + (k == 1 || k == 2 ? 2 : 0), 5 - i / 2 * 2 > 0 ? 5 - i / 2 * 2 : 1, 1, spike);
            // Đầu
            c.FillEllipse(50, 26, 10, 9, fur);
            c.FillEllipse(45, 35, 3, 3, dark);
            c.FillEllipse(54, 35, 3, 3, dark);
            c.FillEllipse(57, 22, 6, 4, light);
            c.FillRect(60, 23, 3, 2, C("#1E140C"));
            c.FillRect(53, 27, 2, 3, C("#1E140C"));
            c.FillRect(56, 18, 5, 1, C("#4A1E14"));
            c.Outline(C("#20140A"));
            return c;
        }

        /// <summary>Tam giác nhỏ chỉ xuống đầu mục tiêu đang chọn. 14x11.</summary>
        public static PixelCanvas FocusMarker()
        {
            var c = new PixelCanvas(14, 11);
            for (int y = 1; y < 10; y++)
            {
                int half = (y + 2) / 2;
                c.FillRect(7 - half, y, half * 2, 1, y > 7 ? C("#FFF2A8") : C("#FFC62E"));
            }
            c.Outline(C("#5A2A08"));
            return c;
        }

        /// <summary>Bia mộ khi nhân vật chết. 32x36.</summary>
        public static PixelCanvas Tombstone()
        {
            var c = new PixelCanvas(32, 36);
            Color32 stone = C("#9AA3B2"), shade = C("#6E7788"), shine = C("#C6CDD8"), grass = C("#4FAE4A");
            c.FillEllipse(16, 23, 10, 10, stone);
            c.FillRect(6, 3, 20, 20, stone);
            c.FillRect(22, 3, 4, 21, shade);
            c.FillRect(7, 6, 1, 17, shine);
            // Ngôi sao bốn cánh thay cho chữ
            c.FillRect(14, 15, 2, 12, shade);
            c.FillRect(9, 20, 12, 2, shade);
            c.FillRect(13, 19, 4, 4, shade);
            c.FillRect(2, 1, 28, 4, shade);
            c.FillRect(3, 3, 3, 4, grass);
            c.FillRect(26, 3, 3, 3, grass);
            c.Outline(C("#20242C"));
            return c;
        }

        /// <summary>Đống Vàng nhỏ. 20x14.</summary>
        public static PixelCanvas GoldPile()
        {
            var c = new PixelCanvas(20, 14);
            Color32 gold = C("#F7C531"), shade = C("#C98A16"), shine = C("#FFF2A8");
            void Coin(int x, int y)
            {
                c.FillEllipse(x, y, 4.5f, 3f, shade);
                c.FillEllipse(x, y + 1, 4.5f, 2.5f, gold);
                c.FillRect(x - 2, y + 1, 2, 1, shine);
            }
            Coin(6, 4);
            Coin(14, 4);
            Coin(10, 8);
            c.Outline(C("#5A3A08"));
            return c;
        }
    }
}
