using UnityEngine;

namespace MaPhap.Placeholder
{
    // Một bóng mềm dùng chung cho nhân vật và NPC trên bản đồ.
    internal sealed class DepthArt
    {
        private readonly Texture2D _texture;
        internal Sprite Shadow { get; }

        internal DepthArt()
        {
            const int width = 48, height = 12;
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float u = (x - 23.5f) / 24, v = (y - 5.5f) / 6;
                float alpha = Mathf.Clamp01(1f - u*u - v*v);
                pixels[y * width + x] = new Color32(17, 11, 31, (byte)(170 * alpha * alpha));
            }
            _texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "Bóng chân", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
            };
            _texture.SetPixels32(pixels);
            _texture.Apply(false, true);
            Shadow = Sprite.Create(_texture, new Rect(0, 0, width, height), Vector2.one * .5f,
                32, 0, SpriteMeshType.FullRect);
        }

        internal void Dispose()
        {
            Object.Destroy(Shadow);
            Object.Destroy(_texture);
        }
    }
}
