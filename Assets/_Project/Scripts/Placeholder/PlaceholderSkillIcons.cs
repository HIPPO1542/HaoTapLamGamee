using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>HÌNH TẠM: icon ô 3–8 và hình hiệu ứng của các ô đó, vẽ bằng code. Thay = ghi đè PNG cùng tên.</summary>
    public static class PlaceholderSkillIcons
    {
        public static Color32 C(string hex, byte a = 255)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            Color32 r = c;
            r.a = a;
            return r;
        }

        // '#' màu chính, '+' màu sáng, '.' trống. Dòng đầu là hàng trên cùng.
        private static readonly string[] Dash =
        {
            "..............", ".......##.....", ".......+##....", "...#####+##...", "........#+##..", "..########+##.", ".##########+##",
            ".##########+##", "..########+##.", "........#+##..", "...#####+##...", ".......+##....", ".......##.....", "..............",
        };
        private static readonly string[] Burst =
        {
            "......##......", "..#...##...#..", "..##..##..##..", "...##.++.##...", "....#++++#....", "......++......", "####++..++####",
            "####++..++####", "......++......", "....#++++#....", "...##.++.##...", "..##..##..##..", "..#...##...#..", "......##......",
        };
        private static readonly string[] Shield =
        {
            "......##......", "..##########..", ".####++++####.", ".###++++++###.", ".###++##++###.", ".###++##++###.", ".###++##++###.",
            ".###++++++###.", "..###++++###..", "..####++####..", "...########...", "....######....", ".....####.....", "......##......",
        };
        private static readonly string[] Bolt =
        {
            "........####..", ".......###+...", "......###+....", ".....###+.....", "....###+......", "...########...", "..++++###+....",
            ".....###+.....", "....###+......", "...###+.......", "...##+........", "..##+.........", "..#+..........", "..............",
        };
        private static readonly string[] Net =
        {
            "#..#..##..#..#", ".##.##..##.##.", ".#+.#+..+#.+#.", "#..#..##..#..#", ".##.##..##.##.", "..#..#++#..#..", "##.##.++.##.##",
            "##.##.++.##.##", "..#..#++#..#..", ".##.##..##.##.", "#..#..##..#..#", ".#+.#+..+#.+#.", ".##.##..##.##.", "#..#..##..#..#",
        };
        private static readonly string[] Tornado =
        {
            ".############.", "##++++++++####", ".############.", "..............", "..##########..", "..+++++#####..", "...########...",
            "..............", "....######....", "....+++###....", ".....####.....", "......##......", ".....##.......", "......#.......",
        };
        private static readonly string[] Wind =
        {
            "..............", "......####....", ".....##..##...", ".........##...", "###########...", ".++++++++.....", "############..",
            "...........##.", "#########..##.", ".++++++.####..", "#######.......", "......##......", "...#..##......", "....###.......",
        };
        private static readonly string[] Dark =
        {
            "......#.......", ".....##.......", "....###...#...", "...####..##...", "..#####.###...", "..#########...", ".###########..",
            ".##++###++##..", ".##++###++##..", ".###########..", "..####+####...", "..###+++###...", "...#######....", ".....###......",
        };
        private static readonly string[] Chain =
        {
            ".####.........", "##..##........", "#++..#........", "##..####......", ".####..##.....", "...##..+#.....", "....####.##...",
            "......####.##.", "......#+..#.##", "......##..####", ".......####..#", ".........#++.#", ".........##.##", "..........###.",
        };
        private static readonly string[] Beast =
        {
            ".##........##.", ".###......###.", ".####....####.", ".############.", "##############", "###++####++###", "###+#####+####",
            "##############", ".#####++#####.", "..####++####..", "..##########..", "...#.####.#...", "....######....", ".....####.....",
        };
        private static readonly string[] Cage =
        {
            "......##......", "....######....", "..####++####..", ".#####++#####.", "##############", ".#..#..#..#.#.", ".#+.#+.#+.#+#.",
            ".#+.#+.#+.#+#.", ".#+.#+.#+.#+#.", ".#+.#+.#+.#+#.", ".#..#..#..#.#.", "##############", "##++++++++++##", "##############",
        };
        private static readonly string[] Spiral =
        {
            "....######....", "..###++++###..", ".##++....++##.", ".#+..####..+#.", "##..##++##..##", "#+.##....##.+#", "#+.#+.##..#.+#",
            "#+.#+.###.#.+#", "##.##...+##.##", ".#..##.+##.##.", ".##..####.+#..", "..##.....+##..", "...###++###...", ".....####.....",
        };
        private static readonly string[] Eye =
        {
            "..............", "#....#..#....#", ".#...#..#...#.", "..#.######.#..", "...##++++##...", ".###++##++###.", "##++.####.++##",
            "##++.####.++##", ".###++##++###.", "...##++++##...", "..#.######.#..", ".#...#..#...#.", "#....#..#....#", "..............",
        };
        private static readonly string[] Sun =
        {
            "......##......", ".#....##....#.", "..#........#..", "....######....", "...##++++##...", "...#++++++#...", "##.#++++++#.##",
            "##.#++++++#.##", "...#++++++#...", "...##++++##...", "....######....", "..#........#..", ".#....##....#.", "......##......",
        };

        private static PixelCanvas Glyph(string[] rows, Color32 main)
        {
            Color32 light = Color32.Lerp(main, new Color32(255, 255, 255, 255), 0.6f);
            var c = new PixelCanvas(32, 32);
            for (int r = 0; r < rows.Length; r++)
            for (int x = 0; x < rows[r].Length; x++)
            {
                char ch = rows[r][x];
                if (ch == '.') continue;
                c.FillRect(2 + x * 2, 28 - r * 2, 2, 2, ch == '+' ? light : main);
            }
            c.Outline(C("#1A1420"));
            return c;
        }

        /// <summary>Icon ô 3, 4, 5 theo hệ: mũi tên lướt, nổ lan, khiên.</summary>
        public static PixelCanvas ElementIcon(int slot, ElementType t) =>
            Glyph(slot == 3 ? Dash : slot == 4 ? Burst : Shield, PlaceholderElementArt.EnergyColor(t));

        /// <summary>Icon Dị Biến: 0 Lôi, 1 Phong, 2 Ám Ảnh, 3 Triệu Hoán.</summary>
        public static PixelCanvas VariantIcon(int slot, int variant, Color32 color) => Glyph(variant switch
        {
            0 => slot == 6 ? Bolt : Net,
            1 => slot == 6 ? Tornado : Wind,
            2 => slot == 6 ? Dark : Chain,
            _ => slot == 6 ? Beast : Cage,
        }, color);

        /// <summary>Icon Lĩnh Vực: 0 Không Gian, 1 Tâm Linh, 2 Quang.</summary>
        public static PixelCanvas DomainIcon(int domain, Color32 color) =>
            Glyph(domain == 0 ? Spiral : domain == 1 ? Eye : Sun, color);

        /// <summary>Vòng tròn trắng mờ để tô màu theo chiêu.</summary>
        public static PixelCanvas ZoneCircle()
        {
            var c = new PixelCanvas(96, 96);
            c.FillEllipse(48, 48, 48, 48, C("#FFFFFF", 235));
            c.FillEllipse(48, 48, 45.5f, 45.5f, C("#FFFFFF", 90));
            c.FillEllipse(48, 48, 34, 34, C("#FFFFFF", 60));
            return c;
        }

        /// <summary>Kim ô 4: đám kim bay, 64 × 48.</summary>
        public static PixelCanvas NeedleStorm()
        {
            var c = new PixelCanvas(64, 48);
            for (int i = 0; i < 14; i++)
            {
                int x = (i * 23 + 5) % 50, y = 3 + i * 3 + i % 2;
                c.FillRect(x, y, 12, 1, C("#F2D36B", 235));
                c.FillRect(x + 8, y, 5, 1, C("#FFFBEA"));
                c.FillRect(x - 4 < 0 ? 0 : x - 4, y, 4, 1, C("#F2D36B", 110));
            }
            return c;
        }

        /// <summary>Kim ô 3: tàn ảnh lưỡi kiếm vàng nhạt, nằm ngang.</summary>
        public static PixelCanvas SwordGhost()
        {
            var c = new PixelCanvas(96, 14);
            for (int x = 0; x < 78; x++) c.FillRect(x, 6, 1, 2, C("#FFE89A", (byte)(30 + x * 2)));
            for (int x = 20; x < 94; x++)
            {
                int half = x > 84 ? Mathf.Max(1, (94 - x) / 3) : 3;
                c.FillRect(x, 7 - half, 1, half * 2, C("#F2D36B", 220));
                c.FillRect(x, 7, 1, Mathf.Max(1, half - 1), C("#FFFBEA", 235));
            }
            c.FillRect(17, 2, 3, 10, C("#B98A2E", 220));
            c.FillRect(8, 6, 9, 3, C("#8A5A2A", 220));
            return c;
        }

        /// <summary>Mộc ô 3: dây leo nằm ngang.</summary>
        public static PixelCanvas VineRope()
        {
            var c = new PixelCanvas(64, 12);
            for (int x = 0; x < 64; x++)
            {
                int y = 5 + Mathf.RoundToInt(Mathf.Sin(x * 0.35f) * 1.6f);
                c.FillRect(x, y, 1, 3, C("#3FA52A"));
                c.Set(x, y + 2, C("#A6EE6A"));
                if (x % 12 == 5) c.FillEllipse(x, y + 4, 2.5f, 1.8f, C("#6FCB45"));
                if (x % 12 == 11) c.FillEllipse(x, y - 1, 2.5f, 1.8f, C("#6FCB45"));
            }
            return c;
        }

        /// <summary>Hỏa: dải lửa lát ngang được.</summary>
        public static PixelCanvas FlameStrip()
        {
            var c = new PixelCanvas(32, 20);
            for (int x = 0; x < 32; x++)
            {
                int h = 8 + Mathf.RoundToInt(Mathf.Abs(Mathf.Sin(x * Mathf.PI / 8f)) * 9f);
                c.FillRect(x, 0, 1, h, C("#D7261E", 200));
                c.FillRect(x, 0, 1, h * 2 / 3, C("#FF7A1F", 220));
                c.FillRect(x, 0, 1, h / 3, C("#FFD34A", 235));
            }
            return c;
        }
    }
}
