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

        // Palette ramps from shadow to highlight. All coordinates are in the 32 px tile.
        private static readonly int[,] Ramps =
        {
            {0x624028,0xb57830,0xffca52,0xfff5ab}, // Kim
            {0x12483b,0x249453,0x88e54c,0xeaff93}, // Mộc
            {0x183c80,0x197ed3,0x37dafa,0xcaffff}, // Thủy
            {0x762232,0xda3920,0xff8127,0xffe765}, // Hỏa
            {0x643030,0xad5030,0xec9550,0xffdb85}, // Thổ
            {0x47298a,0x7941de,0xb385ff,0xf3dcff},
            {0x14506b,0x219b9c,0x5af1c4,0xd5ffed},
            {0x50205a,0x932294,0xed4dac,0xffbbdc},
            {0x753249,0xc85945,0xff975e,0xffefbc},
            {0x312573,0x5e43d2,0x949aff,0xb1faff},
            {0x602253,0xbe3888,0xff83ad,0xffe0c4},
            {0x873f29,0xde812e,0xffc14a,0xfff7b2}
        };

        public static PixelCanvas Stamp(int index)
        {
            int family=index<25 ? index/5 : index<33 ? 5+(index-25)/2 : index-24;
            var c=new PixelCanvas(32,32);
            Color32 Ink(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            Color32 dark=Ink(0x120f20), white=Ink(0xfffbe7);
            Color32 back=Ink(Ramps[family,0]), low=Ink(Ramps[family,1]);
            Color32 mid=Ink(Ramps[family,2]), high=Ink(Ramps[family,3]);

            void Line(Color32 color,int x,int y,int endX,int endY,int width=1)
            {
                int n=Mathf.Max(1,Mathf.Max(Mathf.Abs(endX-x),Mathf.Abs(endY-y)));
                for(int k=0;k<=n;k++)
                    c.FillRect(x+Mathf.RoundToInt((endX-x)*k/(float)n)-width/2,
                        y+Mathf.RoundToInt((endY-y)*k/(float)n)-width/2,width,width,color);
            }
            void Poly(Color32 color,params int[] points)
            {
                int min=31,max=0;
                for(int i=1;i<points.Length;i+=2)
                {
                    min=Mathf.Min(min,points[i]);
                    max=Mathf.Max(max,points[i]);
                }
                for(int y=min;y<=max;y++)
                {
                    for(int x=0;x<32;x++)
                    {
                        bool inside=false;
                        for(int i=0,j=points.Length-2;i<points.Length;j=i,i+=2)
                        {
                            int a=points[i+1], b=points[j+1];
                            if((a>y)!=(b>y) && x<points[i]+(points[j]-points[i])*(y-a)/(float)(b-a))
                                inside=!inside;
                        }
                        if(inside)c.Set(x,y,color);
                    }
                }
            }
            void Oval(Color32 color,float x,float y,float w,float h) => c.FillEllipse(x,y,w,h,color);
            void Shine(int x,int y,int r)
            {
                Line(high,x-r,y,x+r,y);
                Line(high,x,y-r-1,x,y+r+1);
                c.FillRect(x-1,y-1,3,3,white);
            }
            void Shard(int x,int y,int dx,int dy,int w)
            {
                Poly(low,x-w,y,x+dx,y+dy,x+w,y,x,y-3);
                Poly(high,x-w,y,x+dx,y+dy,x,y);
                Line(mid,x,y-2,x+dx,y+dy);
            }
            void Orb(int x,int y,int r)
            {
                Oval(low,x,y,r+2,r+2);
                Oval(mid,x,y,r,r);
                Oval(high,x+1,y+1,r-2,r-2);
                Oval(white,x+2,y+2,r-4,r-4);
                Line(white,x-3,y+2,x-1,y+4);
            }
            void Leaf(int x,int y,int w)
            {
                Poly(low,x,y,x+2,y+w-3,x+w,y+w,x+w-2,y+2);
                Poly(mid,x,y,x+2,y+w-3,x+w,y+w);
                Line(high,x,y,x+w-2,y+w-2);
            }
            void Comet()
            {
                Poly(low,0,5,21,25,27,13,6,1,15,11);
                Poly(mid,3,3,17,21,24,17);
                Line(high,8,7,21,18,2);
                Line(mid,3,13,13,21);
                Line(mid,15,3,25,11);
            }

            // Cut corners and a coloured pool of reflected light.
            for(int y=0;y<32;y++)
            for(int x=0;x<32;x++)
            {
                float d=Mathf.Sqrt((x-17)*(x-17)+(y-14)*(y-14));
                c.Set(x,y,Color32.Lerp(dark,back,Mathf.Clamp01(1.18f-d/19f)));
            }
            Line(back,1,12,18,29);
            Line(back,16,1,30,15,2);
            if(index<25 && index%5==0)
            {
                // Wrapped fist with four knuckles, folded thumb and an elemental wake.
                Poly(low,1,2,5,20,8,14,13,27,27,19,12,2);
                Poly(mid,2,4,8,17,18,8);
                Poly(dark,4,3,10,14,10,22,17,26,26,22,27,15,21,9,12,1);
                Poly(low,5,4,12,15,19,10,11,2);
                Line(high,7,8,13,5,2);
                Line(mid,9,11,15,8,2);
                for(int j=0;j<4;j++)
                {
                    int x=11+j*4,y=17+(j==1?2:j==3?-2:0);
                    c.FillRect(x-1,y-1,5,7,dark);
                    c.FillRect(x,y,3,5,mid);
                    c.FillRect(x,y+3,3,2,high);
                    c.Set(x,y+4,white);
                }
                Poly(low,12,14,18,17,24,14,19,10,15,10);
                Line(dark,12,16,18,16,4);
                Line(high,12,16,18,16,2);
                Line(mid,11,15,14,12,2);
                Shine(25,25,2);
            }
            else if(index<25 && index%5==2)
            {
                // Running figure, with the wake trailing the bent knee.
                Poly(low,0,17,21,21,16,10,3,4,8,12);
                Line(mid,3,16,17,19,2);
                Line(high,6,12,16,14);
                Line(mid,0,7,12,10);
                Oval(high,23,22,4,4);
                Poly(mid,5,3,15,13,17,19,23,17,20,13,25,10,21,3,21,9,16,10);
                Line(high,13,13,18,18,3);
                Line(high,18,18,11,20,2);
                Line(white,13,20,8,19);
                Line(high,21,16,25,14,2);
                Line(high,25,14,29,17,2);
                Line(white,22,24,24,24);
                Line(high,6,4,15,11);
            }
            else switch(index)
            {
                case 1: case 6: case 11: case 16: case 21:
                    Comet();
                    if(index==1)
                    {
                        Poly(mid,6,5,19,22,30,28,25,16);
                        Poly(white,5,4,20,22,30,28);
                        Shine(23,22,3);
                    }
                    else if(index==6)
                    {
                        Leaf(12,10,16);
                        Leaf(6,17,8);
                        Leaf(17,4,8);
                        Shine(22,21,2);
                    }
                    else if(index==21)
                    {
                        Poly(low,12,14,14,23,24,27,29,20,25,12,18,10);
                        Poly(mid,12,14,14,23,24,27,22,19);
                        Poly(high,14,22,24,27,22,23);
                        Poly(back,18,11,22,18,28,20,25,12);
                        c.FillRect(10,21,3,3,high);
                    }
                    else
                    {
                        Orb(20,18,7);
                        if(index==11)
                        {
                            Oval(high,18,13,12,5);
                            Oval(back,17,15,12,5);
                            Oval(mid,20,18,6,5);
                            Shine(22,20,2);
                        }
                        else Poly(white,6,5,18,18,21,16);
                    }
                    break;
                case 3: case 13: case 23:
                    Oval(low,16,7,14,4);
                    Oval(back,16,8,12,3);
                    for(int j=-2;j<=2;j++)
                    {
                        int h=19-5*Mathf.Abs(j);
                        int x=16+j*5;
                        if(index==3) Shard(x,8,7,h,2);
                        else if(index==13) Shard(x,8,2*j,h,4);
                        else
                        {
                            c.FillRect(x-2,7,4,h-3,low);
                            c.FillRect(x-2,h+2,4,3,high);
                            Line(mid,x-2,8,x-2,h+2);
                        }
                    }
                    Shine(16,9,2);
                    break;
                case 8:
                    Oval(low,16,7,14,5);
                    Oval(back,16,8,12,3);
                    Leaf(16,9,12);
                    Leaf(9,10,7);
                    Line(high,16,8,16,20,2);
                    for(int j=0;j<5;j++)
                    {
                        float a=j*1.257f;
                        Oval(mid,16+6*Mathf.Sin(a),20+6*Mathf.Cos(a),3,3);
                    }
                    Oval(back,16,20,4,4);
                    Oval(Ink(0xffab32),16,20,3,3);
                    c.FillRect(15,20,2,2,white);
                    break;
                case 18: case 4: case 19:
                    Poly(low,6,16,11,12,16,29,20,17,27,23,25,9,18,4,9,6);
                    Poly(mid,7,10,13,15,16,24,21,12,25,17,21,6,13,4);
                    Poly(high,12,7,16,18,20,7,17,4);
                    if(index!=18)
                    {
                        Oval(dark,17,17,4,4);
                        Poly(dark,8,2,10,11,17,15,24,11,26,2);
                        Line(white,13,8,17,11,2);
                        Line(high,17,11,21,8,2);
                    }
                    else Shine(16,11,3);
                    break;
                case 9: case 14: case 24:
                    Poly(high,5,22,16,27,27,22,25,11,16,3,7,11);
                    Poly(low,7,21,16,25,25,21,23,12,16,6,9,12);
                    Poly(mid,7,21,16,25,16,6,9,12);
                    if(index==9)
                    {
                        Poly(back,10,11,10,18,16,21,23,22,21,14,17,10);
                        Leaf(12,12,9);
                    }
                    else if(index==14) Shard(16,12,0,11,5);
                    else
                    {
                        Poly(back,10,15,10,19,16,22,22,19,22,15,17,15,17,10,15,10,15,15);
                        Line(high,12,18,20,18,2);
                    }
                    Shine(22,23,2);
                    break;
                case 26:
                    Oval(mid,16,7,13,4);
                    Oval(back,16,8,11,3);
                    for(int j=-2;j<=2;j++)
                    {
                        int x=16+j*5,y=26-3*Mathf.Abs(j);
                        Line(low,x,7,x,y,3);
                        Line(high,x,7,x,y);
                        Line(mid,x,y,x+2,y-4);
                    }
                    Shine(16,21,2);
                    break;
                case 25:
                    Poly(mid,19,30,29,30,19,19,26,20,6,1,13,14,7,13);
                    Poly(white,21,28,25,28,16,17,21,18,9,5,16,16,11,15);
                    Shine(16,16,3);
                    break;
                case 27: case 28: case 33:
                    for(int j=2;j>=0;j--)
                    {
                        int r=12-j*(index==28?3:2), y=23-j*7;
                        Oval(j==1?high:mid,16,y,r,4);
                        Oval(back,15,y+1,r-1,2);
                        Line(white,12,y-3,17,y-3);
                    }
                    if(index==27)Line(white,5,4,27,25,2);
                    if(index==33)Orb(16,15,6);
                    break;
                case 34:
                    Oval(low,16,16,12,12);
                    Oval(back,16,16,10,10);
                    for(int j=0;j<6;j++)
                    {
                        float a=j*Mathf.PI/3;
                        Oval(mid,16+6*Mathf.Sin(a),16+6*Mathf.Cos(a),3,3);
                    }
                    Shine(16,16,4);
                    break;
                case 29:
                    Poly(mid,2,15,11,22,20,23,30,16,19,9,11,10);
                    Poly(high,4,15,14,20,23,19,28,16,18,12,10,12);
                    Oval(dark,16,16,6,7);
                    Shard(16,13,0,8,3);
                    Shine(20,21,2);
                    break;
                case 30:
                    for(int j=0;j<3;j++)
                    {
                        Oval(high,8+j*8,8+j*8,6,6);
                        Oval(back,8+j*8,8+j*8,4,4);
                        Line(mid,6+j*8,6+j*8,10+j*8,10+j*8,2);
                    }
                    break;
                case 31:
                    Oval(mid,16,11,8,6);
                    for(int j=0;j<4;j++)Oval(high,6+j*7,j==0||j==3?18:23,3,4);
                    Shine(16,12,2);
                    break;
                case 32:
                    for(int x=6;x<=26;x+=5)Line(mid,x,6,x,18,2);
                    Poly(high,3,16,16,26,29,16,16,20);
                    Line(high,4,6,28,6,2);
                    break;
                case 35:
                    for(int j=0;j<8;j++)
                    {
                        float a=j*Mathf.PI/4;
                        Line(mid,16,16,16+Mathf.RoundToInt(13*Mathf.Cos(a)),16+Mathf.RoundToInt(13*Mathf.Sin(a)),2);
                    }
                    Orb(16,16,7);
                    Shine(16,16,3);
                    break;
            }
            for(int x=0;x<32;x++)
            for(int y=0;y<32;y++)
                if(Mathf.Min(x,31-x)+Mathf.Min(y,31-y)<3)c.Set(x,y,default);
            return c;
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
