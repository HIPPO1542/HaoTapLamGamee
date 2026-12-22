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

        private static readonly string[] Fist =
        {
            "..............",".....##.##....","..##.++.++.##.",".#++.##.##.++.",".#++.##.##.##.",
            ".#########.##.",".##.++++++###.","..#.#######.#.","..##########..","...########...",
            "....++++++....","....######....","....++++++....",".............."
        };
        private static readonly string[][] Shots =
        {
            new[]{"       +","     #++","    #++#","   #++#","  #++#"," #+#"," ##","#"},
            new[]{"      ++","   ++++#","  +++#+#"," +#+##+#"," +##++#"," ##++#"," #","#"},
            new[]{"     +","    ++","   ++##","  ++###"," ++#####"," +####+#"," ##+++##","  #####"},
            new[]{"    +","   ++","   +#+ #"," # +##+#"," ++####+"," +##+##+"," ##+++##","  #####"},
            new[]{"   +++","  ++++#"," +++++##"," +####+#"," +###++#"," ###+###","  #####","   ###"}
        };

        // A single sheet shared by the hotbar and the skill book.
        public static PixelCanvas Stamp(int index)
        {
            string[] palette={"#F1CF79","#96CA72","#73CCDE","#EF8352","#DEA776",
                "#BBA5E8","#85D4BF","#D38BCA","#E9B483","#AB97DF","#E39ABB","#FFDB85"};
            int family=index<25 ? index/5 : index<33 ? 5+(index-25)/2 : index-24;
            var ink=C(palette[family]);
            if(index>=33) return DomainIcon(index-33,ink);
            if(index>=25) return VariantIcon(6+(index-25)%2,family-5,ink);
            int slot=index%5;
            var tile=Glyph(slot switch {0=>Fist,2=>Dash,3=>Burst,4=>Shield,_=>System.Array.Empty<string>()},ink);
            var shape=Shots[family];
            int size=slot==1 ? 3 : 1;
            int left=slot==1 ? 5 : 22;
            int top=slot==1 ? 25 : 9;
            var cream=C("#FFF2C8");
            for(int y=0;y<shape.Length;y++)
            for(int x=0;x<shape[y].Length;x++)
                if(shape[y][x]!=' ') tile.FillRect(left+x*size,top-y*size,size,size,shape[y][x]=='+' ? cream : ink);
            tile.Outline(C("#211E2B"));
            return tile;
        }

        private static PixelCanvas Glyph(string[] rows, Color32 main)
        {
            Color32 light = Color32.Lerp(main,C("#FFF5D5"),0.78f);
            Color32 shade = Color32.Lerp(main,C("#432C3B"),0.46f);
            var c = new PixelCanvas(32, 32);
            for (int r = 0; r < rows.Length; r++)
            for (int x = 0; x < rows[r].Length; x++)
            {
                char ch = rows[r][x];
                if (ch == '.') continue;
                c.FillRect(2 + x * 2, 28 - r * 2, 2, 2, ch == '+' ? light : r>=9 || x<3 ? shade : main);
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

        /// <summary>Lôi: tia sét nằm ngang, kéo dài giữa hai điểm.</summary>
        public static PixelCanvas BoltLine()
        {
            var c = new PixelCanvas(64, 16);
            int[] peaks = { 8, 13, 4, 11, 3, 12, 5, 10, 8 };
            for (int x = 0; x < 64; x++)
            {
                int i = x / 8;
                int y = Mathf.RoundToInt(Mathf.Lerp(peaks[i], peaks[i + 1], (x % 8) / 8f));
                c.FillRect(x, y - 2, 1, 5, C("#7A5CFF", 190));
                c.FillRect(x, y - 1, 1, 3, C("#CFC2FF"));
                c.Set(x, y, C("#FFFFFF"));
            }
            return c;
        }

        /// <summary>Phong: lốc xoáy.</summary>
        public static PixelCanvas TornadoCone()
        {
            var c = new PixelCanvas(64, 64);
            for (int y = 2; y < 62; y++)
            {
                float half = 5f + y * 0.4f, cx = 32f + Mathf.Sin(y * 0.22f) * 4f;
                bool band = y % 7 < 2;
                for (int x = Mathf.RoundToInt(cx - half); x <= cx + half; x++)
                    c.Set(x, y, band ? C("#F2FFFA", 230) : C("#9FE3CF", 130));
            }
            return c;
        }

        /// <summary>Ám Ảnh ô 6: luồng hắc khí nằm ngang.</summary>
        public static PixelCanvas DarkRay()
        {
            var c = new PixelCanvas(64, 16);
            for (int x = 0; x < 64; x++)
            {
                float mid = 8f + Mathf.Sin(x * 0.3f) * 2f;
                c.FillRect(x, Mathf.RoundToInt(mid) - 4, 1, 8, C("#2A1238", 170));
                c.FillRect(x, Mathf.RoundToInt(mid) - 2, 1, 4, C("#6B2E8F", 230));
                if (x % 6 == 0) c.FillRect(x, Mathf.RoundToInt(mid), 2, 1, C("#D28CFF"));
            }
            return c;
        }

        /// <summary>Ám Ảnh ô 7: dây xích bóng tối nằm ngang.</summary>
        public static PixelCanvas ChainLine()
        {
            var c = new PixelCanvas(64, 10);
            for (int x = 0; x < 64; x += 8)
            {
                c.FillEllipse(x + 4, 5, 4.5f, 3.5f, C("#4B2A66"));
                c.FillEllipse(x + 4, 5, 2.2f, 1.4f, new Color32(0, 0, 0, 0));
                c.FillRect(x, 4, 2, 2, C("#A57CC9"));
            }
            return c;
        }

        /// <summary>Linh thú tạm: cục bông có tai và mắt (thiết kế riêng, chờ hình thật).</summary>
        public static PixelCanvas SpiritBeast(Color32 color)
        {
            var c = new PixelCanvas(32, 32);
            Color32 light = Color32.Lerp(color, new Color32(255, 255, 255, 255), 0.55f);
            c.FillEllipse(9, 24, 3.5f, 5, color);
            c.FillEllipse(22, 24, 3.5f, 5, color);
            c.FillEllipse(15.5f, 14, 11, 10, color);
            c.FillEllipse(16.5f, 11, 6.5f, 5.5f, light);
            c.FillRect(17, 16, 2, 4, C("#1A1420"));
            c.FillRect(23, 16, 2, 4, C("#1A1420"));
            c.Set(18, 19, C("#FFFFFF"));
            c.Set(24, 19, C("#FFFFFF"));
            c.FillEllipse(4, 8, 4, 3, light);
            c.Outline(C("#1A1420"));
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
