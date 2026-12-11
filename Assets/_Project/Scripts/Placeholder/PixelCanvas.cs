using UnityEngine;

namespace MaPhap.Placeholder
{
    /// <summary>Bảng pixel đơn giản để vẽ hình tạm bằng code. Gốc (0,0) ở góc dưới trái.</summary>
    public class PixelCanvas
    {
        public readonly int Width;
        public readonly int Height;
        public readonly Color32[] Pixels;

        public PixelCanvas(int width, int height)
        {
            Width = width;
            Height = height;
            Pixels = new Color32[width * height]; // mặc định trong suốt
        }

        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public Color32 Get(int x, int y) => Pixels[y * Width + x];

        public void Set(int x, int y, Color32 c)
        {
            if (InBounds(x, y)) Pixels[y * Width + x] = c;
        }

        /// <summary>Đặt pixel, x quấn vòng theo chiều ngang để ảnh lặp liền mạch.</summary>
        public void SetWrapX(int x, int y, Color32 c)
        {
            x = ((x % Width) + Width) % Width;
            Set(x, y, c);
        }

        public void FillRect(int x, int y, int w, int h, Color32 c)
        {
            for (int j = y; j < y + h; j++)
                for (int i = x; i < x + w; i++)
                    Set(i, j, c);
        }

        public void FillEllipse(float cx, float cy, float rx, float ry, Color32 c, bool wrapX = false)
        {
            for (int j = Mathf.FloorToInt(cy - ry); j <= Mathf.CeilToInt(cy + ry); j++)
            for (int i = Mathf.FloorToInt(cx - rx); i <= Mathf.CeilToInt(cx + rx); i++)
            {
                float dx = (i + 0.5f - cx) / rx;
                float dy = (j + 0.5f - cy) / ry;
                if (dx * dx + dy * dy > 1f) continue;
                if (wrapX) SetWrapX(i, j, c);
                else Set(i, j, c);
            }
        }

        public void VerticalGradient(Color32 bottom, Color32 top)
        {
            for (int y = 0; y < Height; y++)
            {
                Color32 c = Color32.Lerp(bottom, top, Height <= 1 ? 0f : (float)y / (Height - 1));
                for (int x = 0; x < Width; x++) Pixels[y * Width + x] = c;
            }
        }

        /// <summary>Viền 1px màu <paramref name="outline"/> quanh mọi vùng không trong suốt.</summary>
        public void Outline(Color32 outline)
        {
            var copy = (Color32[])Pixels.Clone();
            for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                if (copy[y * Width + x].a != 0) continue;
                bool edge = false;
                for (int k = 0; k < 4 && !edge; k++)
                {
                    int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0);
                    int ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0);
                    if (InBounds(nx, ny) && copy[ny * Width + nx].a != 0) edge = true;
                }
                if (edge) Pixels[y * Width + x] = outline;
            }
        }

        public Texture2D ToTexture()
        {
            var tex = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            tex.SetPixels32(Pixels);
            tex.Apply();
            return tex;
        }

        public byte[] EncodeToPNG()
        {
            Texture2D tex = ToTexture();
            byte[] png = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);
            return png;
        }
    }
}
