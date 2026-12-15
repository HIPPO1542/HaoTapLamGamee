using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>
    /// HÌNH TẠM vẽ bằng code cho bản chơi thử. Không phải asset thật.
    /// Tool Editor ghi ra PNG trong Art/Placeholder; thay asset thật = ghi đè PNG cùng tên (hoặc gán sprite khác).
    /// Pixels Per Unit = 32.
    /// </summary>
    public static class PlaceholderArt
    {
        public const int PixelsPerUnit = 32;

        private static Color32 C(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263 + seed * 144665);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
            }
        }

        /// <summary>L1: trời xanh có mây, lặp liền theo chiều ngang. 256x384.</summary>
        public static PixelCanvas Sky()
        {
            var c = new PixelCanvas(256, 384);
            c.VerticalGradient(C("#CDEFFF"), C("#3E9BEA"));
            Color32 cloud = C("#FFFFFF");
            Color32 cloudShade = C("#E3F2FB");
            DrawCloud(c, 60, 300, cloudShade, cloud);
            DrawCloud(c, 190, 250, cloudShade, cloud);
            DrawCloud(c, 130, 345, cloudShade, cloud);
            return c;
        }

        private static void DrawCloud(PixelCanvas c, int x, int y, Color32 shade, Color32 light)
        {
            c.FillEllipse(x, y - 2, 30, 9, shade, true);
            c.FillEllipse(x - 12, y + 2, 14, 10, light, true);
            c.FillEllipse(x + 4, y + 6, 16, 13, light, true);
            c.FillEllipse(x + 18, y + 1, 12, 9, light, true);
        }

        /// <summary>L1: mặt trời. 48x48.</summary>
        public static PixelCanvas Sun()
        {
            var c = new PixelCanvas(48, 48);
            c.FillEllipse(24, 24, 23, 23, new Color32(255, 240, 170, 90));
            c.FillEllipse(24, 24, 16, 16, C("#FFE680"));
            c.FillEllipse(22, 26, 11, 11, C("#FFF6C8"));
            return c;
        }

        /// <summary>L2: dãy núi xa và lâu đài, lặp liền ngang. 256x160.</summary>
        public static PixelCanvas Mountains()
        {
            var c = new PixelCanvas(256, 160);
            Color32 far = C("#8FA6D8");
            Color32 near = C("#6F86C2");
            Color32 snow = C("#EEF4FF");
            for (int x = 0; x < c.Width; x++)
            {
                float t = x / (float)c.Width * Mathf.PI * 2f;
                int hFar = Mathf.RoundToInt(105 + 30 * Mathf.Sin(t * 2 + 1f) + 12 * Mathf.Sin(t * 5));
                int hNear = Mathf.RoundToInt(70 + 25 * Mathf.Sin(t * 3 + 2f) + 8 * Mathf.Sin(t * 7));
                for (int y = 0; y < hFar; y++) c.Set(x, y, far);
                for (int y = hFar - 6; y < hFar; y++) if (hFar > 125) c.Set(x, y, snow);
                for (int y = 0; y < hNear; y++) c.Set(x, y, near);
            }

            // Lâu đài xa (bóng)
            Color32 castle = C("#5A6BA6");
            int bx = 150;
            c.FillRect(bx, 80, 30, 22, castle);
            c.FillRect(bx - 4, 80, 8, 34, castle);
            c.FillRect(bx + 26, 80, 8, 34, castle);
            c.FillRect(bx + 11, 100, 8, 16, castle);
            for (int i = 0; i < 5; i++) c.Set(bx + 15, 116 + i, castle);
            for (int k = 0; k < 4; k++) c.FillRect(bx - 4 + k * 2 * 2, 114, 2, 2, castle);
            for (int k = 0; k < 4; k++) c.FillRect(bx + 26 + k * 2, 114, 1, 2, castle);
            return c;
        }

        /// <summary>L3: đồi và rừng gần, lặp liền ngang. 256x128.</summary>
        public static PixelCanvas Hills()
        {
            var c = new PixelCanvas(256, 128);
            Color32 hill = C("#4FAE4A");
            Color32 hillDark = C("#3C8C3F");
            Color32 tree = C("#2F7A3A");
            Color32 treeLight = C("#46A04C");
            Color32 trunk = C("#6B4A2B");
            for (int x = 0; x < c.Width; x++)
            {
                float t = x / (float)c.Width * Mathf.PI * 2f;
                int h = Mathf.RoundToInt(55 + 14 * Mathf.Sin(t * 2) + 6 * Mathf.Sin(t * 5 + 1f));
                for (int y = 0; y < h; y++) c.Set(x, y, y < h - 10 ? hillDark : hill);
            }

            for (int i = 0; i < 9; i++)
            {
                int x = 14 + i * 28;
                float t = x / (float)c.Width * Mathf.PI * 2f;
                int baseY = Mathf.RoundToInt(55 + 14 * Mathf.Sin(t * 2) + 6 * Mathf.Sin(t * 5 + 1f)) - 4;
                int size = 9 + (int)(Hash(i, 0, 7) * 6);
                c.FillRect(x - 1, baseY, 3, 8, trunk);
                c.FillEllipse(x, baseY + 8 + size * 0.6f, size * 0.8f, size, tree, true);
                c.FillEllipse(x - 2, baseY + 10 + size * 0.7f, size * 0.45f, size * 0.55f, treeLight, true);
            }
            return c;
        }

        /// <summary>L6: mặt đất (cỏ trên, đất dưới), lặp liền ngang. 32x96 (3 unit cao).</summary>
        public static PixelCanvas Ground() => Earth(32, 96, 3);

        /// <summary>L6: bục đất nổi. 32x32.</summary>
        public static PixelCanvas Platform() => Earth(32, 32, 5);

        private static PixelCanvas Earth(int w, int h, int seed)
        {
            var c = new PixelCanvas(w, h);
            Color32 dirt = C("#A0663A");
            Color32 dirtDark = C("#7E4E2B");
            Color32 stone = C("#B89A7A");
            Color32 grass = C("#5CC447");
            Color32 grassDark = C("#3E9A35");
            Color32 grassLight = C("#8BE06A");
            c.FillRect(0, 0, w, h, dirt);
            for (int y = 0; y < h - 8; y++)
            for (int x = 0; x < w; x++)
            {
                float r = Hash(x, y, seed);
                if (r > 0.93f) c.Set(x, y, dirtDark);
                else if (r > 0.91f) c.Set(x, y, stone);
            }

            int top = h - 1;
            for (int x = 0; x < w; x++)
            {
                int depth = 6 + (int)(Hash(x, 0, seed + 1) * 3);
                for (int y = top - depth; y <= top; y++) c.Set(x, y, grass);
                c.Set(x, top - depth - 1, grassDark);
                if (Hash(x, 1, seed) > 0.6f) c.Set(x, top, grassLight);
                if (Hash(x, 2, seed) > 0.7f) c.Set(x, top - 2, grassDark);
            }
            return c;
        }

        /// <summary>Nhân vật M1 (hình tạm): nam chibi, tóc đen dựng, quần đen, đai đỏ. 32x48, đứng giữa, quay phải.</summary>
        public static PixelCanvas CharacterM1()
        {
            PixelCanvas c = CharacterM1Raw();
            c.Outline(C("#0B0B12"));
            return c;
        }

        private static PixelCanvas CharacterM1Raw()
        {
            var c = new PixelCanvas(32, 48);
            Color32 skin = C("#FFD2A8");
            Color32 skinShade = C("#E9AD84");
            Color32 hair = C("#15151C");
            Color32 hairHi = C("#3A3A4A");
            Color32 pants = C("#1C1C24");
            Color32 pantsHi = C("#34343F");
            Color32 belt = C("#D8282A");
            Color32 shirt = C("#F2F2F2");
            Color32 shirtShade = C("#C9CFD8");
            Color32 shoe = C("#5A3A22");
            Color32 eye = C("#101018");
            Color32 white = C("#FFFFFF");
            Color32 mouth = C("#A8403A");

            // Giày
            c.FillRect(10, 0, 5, 2, shoe);
            c.FillRect(17, 0, 6, 2, shoe);
            // Quần đen
            c.FillRect(10, 2, 5, 13, pants);
            c.FillRect(17, 2, 5, 13, pants);
            c.FillRect(10, 11, 12, 5, pants);
            c.FillRect(11, 3, 1, 10, pantsHi);
            c.FillRect(18, 3, 1, 10, pantsHi);
            // Đai đỏ
            c.FillRect(9, 16, 14, 2, belt);
            c.FillRect(20, 14, 2, 2, belt);
            // Áo
            c.FillRect(9, 18, 14, 9, shirt);
            c.FillRect(9, 18, 3, 9, shirtShade);
            // Tay
            c.FillRect(6, 19, 3, 7, shirt);
            c.FillRect(23, 19, 3, 7, shirt);
            c.FillRect(6, 17, 3, 2, skin);
            c.FillRect(23, 17, 3, 2, skin);
            // Cổ
            c.FillRect(14, 27, 4, 2, skinShade);
            // Đầu chibi
            c.FillEllipse(16, 35, 8.5f, 7.5f, skin);
            c.FillRect(9, 29, 14, 1, skinShade);
            // Mắt
            c.FillRect(18, 33, 2, 4, eye);
            c.FillRect(12, 33, 2, 4, eye);
            c.Set(19, 36, white);
            c.Set(13, 36, white);
            // Miệng
            c.FillRect(16, 30, 2, 1, mouth);
            // Tóc đen dựng
            c.FillEllipse(16, 41, 9.5f, 5f, hair);
            c.FillRect(7, 37, 3, 6, hair);
            c.FillRect(22, 37, 3, 6, hair);
            Spike(c, 9, 43, 4, 4, hair);
            Spike(c, 14, 45, 3, 3, hair);
            Spike(c, 19, 45, 3, 2, hair);
            Spike(c, 23, 43, 3, 4, hair);
            for (int x = 11; x <= 21; x += 3) c.FillRect(x, 38, 2, 3, hair);
            c.FillRect(13, 43, 4, 1, hairHi);
            return c;
        }

        /// <summary>M1 đấm (hình tạm): tay phải duỗi thẳng ra trước, nắm tay trần. 32x48.</summary>
        public static PixelCanvas CharacterM1Punch()
        {
            PixelCanvas c = CharacterM1Body(withRightArm: false);
            Color32 shirt = C("#F2F2F2");
            Color32 skin = C("#FFD2A8");
            c.FillRect(22, 21, 6, 4, shirt);   // cánh tay duỗi
            c.FillRect(28, 20, 4, 6, skin);    // nắm đấm
            c.FillRect(28, 22, 1, 2, C("#E9AD84"));
            c.Outline(C("#0B0B12"));
            return c;
        }

        /// <summary>M1 đá (hình tạm): chân phải đá ngang ra trước. 32x48.</summary>
        public static PixelCanvas CharacterM1Kick()
        {
            PixelCanvas c = CharacterM1Body(withRightArm: true, withRightLeg: false);
            Color32 pants = C("#1C1C24");
            Color32 shoe = C("#5A3A22");
            c.FillRect(17, 10, 10, 5, pants);  // đùi + ống quyển nằm ngang
            c.FillRect(27, 9, 4, 6, shoe);     // bàn chân
            c.Outline(C("#0B0B12"));
            return c;
        }

        /// <summary>Quầng năng lượng bọc nắm đấm/chân (trắng xám để tô màu theo nguyên tố). 32x32. Không phải vệt chém.</summary>
        public static PixelCanvas StrikeEnergy()
        {
            var c = new PixelCanvas(32, 32);
            c.FillEllipse(16, 16, 15, 15, new Color32(255, 255, 255, 70));
            c.FillEllipse(16, 16, 11, 11, new Color32(255, 255, 255, 140));
            c.FillEllipse(16, 16, 7, 7, new Color32(255, 255, 255, 220));
            c.FillEllipse(16, 16, 4, 4, new Color32(255, 255, 255, 255));
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI / 4f;
                for (int r = 9; r < 15; r++)
                    c.Set(16 + Mathf.RoundToInt(Mathf.Cos(a) * r), 16 + Mathf.RoundToInt(Mathf.Sin(a) * r), new Color32(255, 255, 255, 200));
            }
            return c;
        }

        /// <summary>Cọc tập bằng gỗ (vật thử tạm). 24x48.</summary>
        public static PixelCanvas TrainingDummy()
        {
            var c = new PixelCanvas(24, 48);
            Color32 wood = C("#A86E3C");
            Color32 woodDark = C("#7A4C26");
            Color32 rope = C("#E8D18A");
            Color32 straw = C("#E9C25A");
            c.FillRect(9, 0, 6, 34, wood);
            c.FillRect(9, 0, 2, 34, woodDark);
            c.FillRect(3, 24, 18, 4, wood);           // tay ngang
            c.FillRect(3, 24, 18, 1, woodDark);
            c.FillRect(8, 12, 8, 2, rope);
            c.FillRect(8, 20, 8, 2, rope);
            c.FillEllipse(12, 39, 8, 8, straw);      // đầu rơm
            c.FillRect(9, 39, 2, 2, woodDark);
            c.FillRect(14, 39, 2, 2, woodDark);
            c.Outline(C("#2A1A0E"));
            return c;
        }

        // ---------- Giao diện (hình tạm, 9-slice viền 8px) ----------

        public const int UiBorder = 8;

        /// <summary>Ô trắng 4x4 để tô màu (thanh HP/KI, lớp phủ hồi chiêu).</summary>
        // Biểu tượng ô trống của M1. Mỗi hàng ứng với một hàng pixel.
        public static PixelCanvas MenuIcon(int index)
        {
            string[] masks =
            {
                "0011001100/0111221110/1111221111/1112112111/0012112100/0011111100/0022222200/0011111100",
                "0111111110/0222222220/0111111110/0111111110/0111001110/0111001110/0111001110/0222002220",
                "0001010100/0101010101/0101111111/0111111111/0011111111/0001111110/0002222220/0001111110",
                "0000111110/0000222220/0000111110/0000111110/0001111110/0111111110/1111111110/2222222220",
                "0001111000/0012211100/0112111110/0111111110/0111111210/0011112100/0001111000/0012222100",
                "0001111000/0011221100/0112112110/0111001110/0111111110/0011221100/0112112110/1121111211",
                "0001111000/0012222100/0122111210/0121121110/0111121110/0112111110/0011111100/0001111000",
                "0001221000/0012222100/0122111110/1221111111/0111111110/0011111100/0001111000/0000110000"
            };
            var canvas = new PixelCanvas(16, 16);
            string[] rows = masks[index].Split('/');
            Color32 baseColor = C(index == 6 ? "#FFB923" : index == 7 ? "#3FE6CA" : "#AF7952");
            Color32 edge = C(index < 6 ? "#674635" : "#442839");
            for (int pass = 0; pass < 2; pass++)
            for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
            {
                char pixel = rows[y][x];
                if (pixel == '0') continue;
                if (pass == 0) canvas.FillRect(x + 2, 10 - y, 3, 3, edge);
                else canvas.Set(x + 3, 11 - y, pixel == '2' ? C("#FFF2B6") : baseColor);
            }
            return canvas;
        }

        public static PixelCanvas UiWhite()
        {
            var c = new PixelCanvas(4, 4);
            c.FillRect(0, 0, 4, 4, new Color32(255, 255, 255, 255));
            return c;
        }

        /// <summary>Khung bảng: nền xanh đậm trong mờ, viền vàng đồng. 24x24.</summary>
        public static PixelCanvas UiPanel() => Frame(C("#1C2747"), 225, C("#E3B85A"), C("#8A6420"));

        /// <summary>Nút bấm: cam sáng viền nâu. 24x24.</summary>
        public static PixelCanvas UiButton()
        {
            PixelCanvas c = Frame(C("#F29A2E"), 255, C("#FFE2A0"), C("#7A3E0C"));
            for (int y = 3; y < 12; y++)
            for (int x = 3; x < 21; x++)
                c.Set(x, y, C("#D6741C"));
            return c;
        }

        /// <summary>Ô kỹ năng / khung chân dung: nền tối, viền sáng. 24x24.</summary>
        public static PixelCanvas UiSlot() => Frame(C("#10182E"), 235, C("#BFD3FF"), C("#3A4C7A"));

        /// <summary>Khung bảng Menu: gỗ nâu đậm, viền vàng. 24x24.</summary>
        public static PixelCanvas UiWood()
        {
            PixelCanvas c = Frame(C("#5B3A1F"), 255, C("#F0C66A"), C("#2E1A0A"));
            for (int y = 4; y < 20; y += 5) c.FillRect(2, y, 20, 1, C("#4E3119")); // vân gỗ
            return c;
        }

        /// <summary>Nền giấy kem trong bảng Menu, viền nâu nhạt. 24x24.</summary>
        public static PixelCanvas UiPaper() => Frame(C("#F6E7C1"), 255, C("#FFF8E2"), C("#9C7442"));

        private static PixelCanvas Frame(Color32 fill, byte alpha, Color32 light, Color32 dark)
        {
            var c = new PixelCanvas(24, 24);
            fill.a = alpha;
            c.FillRect(2, 2, 20, 20, fill);
            c.FillRect(2, 0, 20, 2, dark);       // viền dưới
            c.FillRect(2, 22, 20, 2, light);     // viền trên
            c.FillRect(0, 2, 2, 20, dark);
            c.FillRect(22, 2, 2, 20, light);
            c.Set(1, 1, dark); c.Set(22, 1, dark); c.Set(1, 22, light); c.Set(22, 22, light);
            c.FillRect(2, 21, 20, 1, new Color32(255, 255, 255, 60));
            return c;
        }

        /// <summary>Icon Chiêu 1: nắm đấm trần có quầng năng lượng. 32x32.</summary>
        public static PixelCanvas IconFist()
        {
            var c = new PixelCanvas(32, 32);
            c.FillEllipse(16, 16, 15, 15, new Color32(255, 214, 120, 110));
            c.FillEllipse(16, 16, 11, 11, new Color32(255, 236, 170, 150));
            Color32 skin = C("#FFD2A8");
            Color32 shade = C("#E9AD84");
            c.FillRect(9, 10, 14, 12, skin);       // nắm tay
            c.FillRect(9, 10, 14, 2, shade);
            for (int k = 0; k < 4; k++) c.FillRect(10 + k * 3, 19, 2, 3, shade); // khớp ngón
            c.FillRect(6, 13, 4, 6, skin);         // ngón cái
            c.FillRect(12, 4, 8, 6, C("#F2F2F2")); // cổ tay áo
            c.Outline(C("#3A1E0E"));
            return c;
        }

        /// <summary>Ổ khóa cho ô kỹ năng chưa mở. 16x16.</summary>
        public static PixelCanvas IconLock()
        {
            var c = new PixelCanvas(16, 16);
            Color32 metal = C("#C9CED8");
            Color32 dark = C("#5A6070");
            c.FillRect(4, 8, 2, 5, metal);
            c.FillRect(10, 8, 2, 5, metal);
            c.FillRect(4, 12, 8, 2, metal);
            c.FillRect(2, 1, 12, 8, C("#E8B640"));
            c.FillRect(7, 3, 2, 3, dark);
            c.Outline(C("#20222A"));
            return c;
        }

        private static PixelCanvas CharacterM1Body(bool withRightArm, bool withRightLeg = true)
        {
            PixelCanvas c = CharacterM1Raw();
            var clear = new Color32(0, 0, 0, 0);
            if (!withRightArm) c.FillRect(23, 17, 3, 9, clear);
            if (!withRightLeg)
            {
                c.FillRect(17, 0, 6, 11, clear);
            }
            return c;
        }

        private static void Spike(PixelCanvas c, int x, int y, int height, int halfWidth, Color32 col)
        {
            for (int k = 0; k < height; k++)
            {
                int w = Mathf.Max(1, halfWidth - k);
                c.FillRect(x - w / 2, y + k, w, 1, col);
            }
        }
    }
}
