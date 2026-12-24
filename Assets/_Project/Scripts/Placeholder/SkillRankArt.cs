using UnityEngine;

namespace MaPhap.Placeholder
{
    // Nét phụ đơn sắc, tô bằng màu hệ khi phát. Một dải 6 hình dùng chung cho mỗi ô và bậc.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class SkillRankArt
    {
        private const int Side = 64, Count = 6;
        private static readonly Sprite[][] Atlas = new Sprite[8 * 3][];

        internal static Sprite[] Frames(int slot, int tier)
        {
            int key = (slot-1)*3 + tier-1;
            var frames = Atlas[key];
            if (frames != null && frames[0]) return frames;

            var texture = new Texture2D(Side*Count, Side, TextureFormat.RGBA32, false)
            {
                name = $"Bậc chiêu {slot}.{tier}",
                filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            var pixels = new Color32[Side*Side];
            for (int i = 0; i < Count; i++)
            {
                System.Array.Clear(pixels, 0, pixels.Length);
                Draw(pixels, slot, tier, i);
                texture.SetPixels32(i*Side, 0, Side, Side, pixels);
            }
            texture.Apply(false, true);
            frames = new Sprite[Count];
            for (int i = 0; i < Count; i++)
            {
                frames[i] = Sprite.Create(texture, new Rect(i*Side, 0, Side, Side), Vector2.one*.5f, 32, 0, SpriteMeshType.FullRect);
                frames[i].name = $"Rank_{slot}_{tier}_{i}";
            }
            return Atlas[key] = frames;
        }

        private static void Draw(Color32[] pixels, int slot, int tier, int frame)
        {
            int opacity = slot == 2 ? 235 : frame switch { 0 => 192, 4 => 158, 5 => 72, _ => 255 };
            void Pixel(int x, int y, int value)
            {
                x += 32;
                y += 32;
                if ((uint)x >= Side || (uint)y >= Side) return;
                ref Color32 p = ref pixels[y*Side+x];
                if (p.r < value) p = new Color32((byte)value,(byte)value,(byte)value,(byte)opacity);
            }
            void Line(int x, int y, int endX, int endY, int value = 255)
            {
                int n = Mathf.Max(1, Mathf.Max(Mathf.Abs(endX-x), Mathf.Abs(endY-y)));
                for (int i = 0; i <= n; i++)
                {
                    int a = x + (endX-x)*i/n, b = y + (endY-y)*i/n;
                    Pixel(a,b-1,80);
                    Pixel(a,b,value);
                }
            }
            void Gem(int x, int y, int r)
            {
                for (int j = -r; j <= r; j++)
                {
                    int w = (r-Mathf.Abs(j))*2/3;
                    Line(x-w,y+j,x+w,y+j,j >= 0 ? 255 : 160);
                }
            }
            void Arc(int x, int y, int rx, int ry, int start, int end)
            {
                for (int a = start; a <= end; a += 2)
                {
                    float angle = a * Mathf.Deg2Rad;
                    int u = x + Mathf.RoundToInt(rx*Mathf.Cos(angle));
                    int v = y + Mathf.RoundToInt(ry*Mathf.Sin(angle));
                    Pixel(u-1,v,112);
                    Pixel(u,v,255);
                }
            }

            int t = frame;
            for (int side = -1; side <= 1; side += 2)
            {
                int s = side;
                switch (slot)
                {
                    case 1: // Sóng nén tròn quanh nắm đấm hoặc bàn chân.
                        int r = 14 + t*2;
                        Arc(0,0,r,r,-60 + 90*(s+1),60 + 90*(s+1));
                        if (tier >= 2) Arc(0,0,r+4,r+4,63+90*(s+1),117+90*(s+1));
                        if (tier == 3)
                        {
                            Gem(s*(r+3),0,4);
                            Gem(0,s*(r+3),3);
                            Arc(0,0,r-4,r-4,15+90*(s+1),78+90*(s+1));
                        }
                        break;
                    case 2: // Cánh đuôi đạn gập nhẹ trong lúc bay.
                        int lift = Mathf.Abs(t-3);
                        for (int k = 0; k < tier; k++)
                        {
                            int y = s*(8+k*5+lift);
                            int x = -29+k*6;
                            Line(3-k*3,s*(5+k*3),x,y);
                            Line(-5-k*2,s*(5+k*3),x+4,y,182);
                            Line(x,y,x+10,y-s*4,138);
                        }
                        if (tier == 3) Gem(-10,s*(22+lift),3);
                        break;
                    case 3: // Vệt khí đẩy về trước.
                        for (int k = 0; k < tier; k++)
                        {
                            int x = 3+t*4-k*13;
                            int h = 10+3*tier-k*3;
                            Line(x-9,s*h,x,0);
                            Line(x-10,s*h,x-3,0,175);
                            Line(x-9,s*h,Mathf.Max(-30,x-18),s*h,151);
                        }
                        break;
                    case 4: // Tinh thể chụm xuống điểm đánh, không đánh dấu thêm vùng.
                        for (int k = 0; k < tier; k++)
                        {
                            int x = s*(6+k*8);
                            int y = 20-t*5+k*4;
                            Gem(x,y,4);
                            Line(x,y+4,x,y+11,176);
                            Line(x,y-3,x-s*2,y-9);
                        }
                        break;
                    case 5: // Giáp vai mở dần từ hai bên.
                        for (int k = 0; k < tier; k++)
                        {
                            int x = s*(15+k*4+t);
                            int y = t*3-7+k*4;
                            Line(s*11,y-6,x,y+5);
                            Line(x,y+5,x+s*2,y+11);
                            Line(x+s*2,y+11,s*11,y,182);
                            Line(s*11,y-3,x,y+6,160);
                        }
                        if (tier == 3) Gem(s*13,t*3+12,4);
                        break;
                    case 6: // Tia gãy hướng vào điểm chạm.
                        for (int k = 0; k < tier; k++)
                        {
                            int y = (k*2-tier+1)*8;
                            int x = s*(30-t);
                            Line(x,y,x-s*9,y+s*4);
                            Line(x-s*9,y+s*4,x-s*6,y-s*2,195);
                            Line(x-s*6,y-s*2,s*9,y/2);
                        }
                        break;
                    case 7: // Khóa hai bên khép vào mục tiêu.
                        int a = 25-Mathf.Min(t,3)*2;
                        Line(s*a,15,s*a,-15);
                        Line(s*(a+1),15,s*(a+1),-15,195);
                        Line(s*a,15,s*(a-7),21);
                        Line(s*a,-15,s*(a-7),-21);
                        if (tier >= 2)
                        {
                            Gem(s*a,0,6);
                            Line(s*(a+4),10,s*(a+4),-10,190);
                        }
                        if (tier == 3)
                        {
                            Arc(0,0,22,22,40+90*(s+1),140+90*(s+1));
                            Gem(0,s*22,5);
                        }
                        break;
                    case 8: // Vương miện dựng lên trên tâm lĩnh vực.
                        int h0 = t*2-9;
                        Line(0,h0,s*19,h0+3);
                        Line(s*19,h0+3,s*24,h0+16);
                        Line(s*24,h0+16,s*10,h0+6);
                        Line(s*10,h0+6,0,h0+21);
                        if (tier >= 2)
                        {
                            Gem(s*24,h0+16,4);
                            Line(s*18,h0,s*8,h0-5);
                            Line(s*8,h0-5,0,h0-5);
                        }
                        if (tier == 3)
                        {
                            Gem(0,h0+13,6);
                            Line(s*10,h0+12,s*15,h0+23);
                            Line(s*15,h0+23,s*18,h0+15);
                            Gem(s*15,h0+24,3);
                        }
                        break;
                }
            }
        }
    }
}
