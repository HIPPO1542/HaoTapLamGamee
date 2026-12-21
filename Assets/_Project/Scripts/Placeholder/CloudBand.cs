using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>Dải mây pixel liền mạch theo chiều ngang. Kênh đỏ là độ sáng, alpha là mật độ.</summary>
    internal static class CloudBand
    {
        private const int Width = 384, Height = 52;
        private static readonly Color32[] Pixels = Draw();

        internal static Texture2D Create()
        {
            var texture = new Texture2D(Width,Height,TextureFormat.RGBA32,false,true)
            {
                name = "Mây tầng cao", filterMode = FilterMode.Point,
                wrapModeU = TextureWrapMode.Repeat, wrapModeV = TextureWrapMode.Clamp
            };
            texture.SetPixels32(Pixels);
            texture.Apply(false,true);
            return texture;
        }

        private static Color32[] Draw()
        {
            var pixels = new Color32[Width*Height];
            // Từng cụm có chân ngang, đỉnh sáng và vài sợi mỏng tách bên dưới.
            void Puff(int cx,int baseline,int radius,int height)
            {
                for (int x=-radius; x<=radius; x++)
                {
                    int px = (cx+x+Width)%Width;
                    float d = (float)x/radius;
                    float n = Mathf.PerlinNoise(px*0.086f,baseline*0.55f);
                    float peak = Mathf.Sqrt(1-d*d)*(0.64f+0.41f*n);
                    float rim = Mathf.PerlinNoise(px*0.34f,baseline*0.7f)-0.5f;
                    int top = baseline+Mathf.RoundToInt(peak*height+rim*Mathf.Min(5,height));
                    int bottom = baseline-Mathf.RoundToInt(peak*height*0.19f+rim*2);
                    for (int y=bottom; y<=top; y++)
                    {
                        int index = y*Width+px;
                        float detail = Mathf.PerlinNoise(px*0.115f,y*0.24f);
                        int lit = y==top ? 255 : y+detail*height*0.55f > top-2 ? 220 : y>=baseline ? 140 : 72;
                        byte density = (byte)Mathf.Clamp(60+(top-y)*12+(y-bottom)*22,0,235);
                        if (pixels[index].a < density || top-y < 2 && pixels[index].a < 170)
                            pixels[index] = new Color32((byte)lit,0,0,density);
                    }
                }
            }
            Puff(44,21,42,4); Puff(38,22,17,10); Puff(55,21,14,7);
            Puff(94,26,12,2); Puff(131,14,24,3); Puff(152,15,16,5);
            Puff(238,22,64,5); Puff(219,22,29,10); Puff(242,24,24,18);
            Puff(261,23,17,10); Puff(289,23,21,4); Puff(224,15,24,1);
            Puff(335,31,23,2); Puff(358,32,14,3); Puff(380,16,12,1);
            Puff(19,23,8,5); Puff(44,26,6,8); Puff(68,23,7,4);
            Puff(83,18,9,1); Puff(113,13,8,1); Puff(161,16,5,3);
            Puff(186,24,6,2); Puff(204,26,9,5); Puff(230,32,9,5);
            Puff(251,31,7,6); Puff(271,25,11,5); Puff(286,19,14,1);
            return pixels;
        }
    }
}
