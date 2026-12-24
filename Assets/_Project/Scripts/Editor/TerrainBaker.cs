using System;
using System.Collections.Generic;
using System.IO;
using MaPhap.World;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Editor
{
    /// <summary>
    /// Địa hình của map: dốc, vách, hố, hầm, trần hang. Mỗi khối là một đa giác; hình được tô từ PNG đất của map
    /// rồi ghi ra Art/Placeholder/Cum1/Dat_{map}.png. Đổi PNG đất rồi dựng lại map là hình địa hình đổi theo.
    /// </summary>
    public static partial class BiaRungSceneBuilder
    {
        private const float TerrainBottom = -4f, TerrainMargin = 2f;
        private const float StepHeight = 0.35f;

        /// <summary>Khối đất có mặt trên Top và mặt dưới Bottom (trái sang phải). Bottom trống = liền tới đáy map.</summary>
        private sealed class Solid
        {
            public readonly Vector2[] Top, Bottom;

            public Solid(Vector2[] top, Vector2[] bottom = null)
            {
                Top = top;
                Bottom = bottom ?? new[] { new Vector2(top[0].x, TerrainBottom), new Vector2(top[top.Length - 1].x, TerrainBottom) };
            }

            public bool Covers(float x) => x >= Top[0].x && x <= Top[Top.Length - 1].x;
            public bool Contains(float x, float y) => Covers(x) && y < At(Top, x, true) && y >= At(Bottom, x, false);

            /// <summary>Độ cao của đường gấp khúc tại x. Chỗ vách đứng lấy đầu cao hoặc đầu thấp.</summary>
            public static float At(Vector2[] line, float x, bool high)
            {
                float best = float.NaN;
                for (int i = 0; i + 1 < line.Length; i++)
                {
                    Vector2 a = line[i], b = line[i + 1];
                    if (x < a.x || x > b.x) continue;
                    if (b.x - a.x < 1e-4f) continue;
                    float y = Mathf.Lerp(a.y, b.y, (x - a.x) / (b.x - a.x));
                    if (float.IsNaN(best) || (high ? y > best : y < best)) best = y;
                }
                return best;
            }
        }

        private static Vector2[] Line(params float[] xy)
        {
            var points = new Vector2[xy.Length / 2];
            for (int i = 0; i < points.Length; i++) points[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]);
            return points;
        }

        private static bool InSolid(float x, float y)
        {
            foreach (Solid s in _map.Solids) if (s.Contains(x, y)) return true;
            return false;
        }

        /// <summary>Mặt đất cao nhất tại x mà không cao hơn <paramref name="from"/>. Map phẳng thì luôn là 0.</summary>
        private static float GroundAt(float x, float from = float.NaN)
        {
            if (_map.Solids == null) return 0f;
            float best = SurfaceBelow(x, float.IsNaN(from) ? _map.SurfaceFrom : from);
            if (float.IsNegativeInfinity(best)) throw new InvalidOperationException($"{_map.Scene}: không có đất tại x = {x}");
            return best;
        }

        private static float SurfaceBelow(float x, float from)
        {
            float best = float.NegativeInfinity;
            foreach (Solid s in _map.Solids)
            {
                if (!s.Covers(x)) continue;
                float y = Solid.At(s.Top, x, true);
                if (y <= from && y > best && !InSolid(x, y + 0.05f)) best = y;
            }
            return best;
        }

        /// <summary>Đoạn đất liền quanh x mà quái đi được: dừng trước vách và mép vực.</summary>
        private static Vector2 WalkableAround(float x, float y)
        {
            float Reach(float dir)
            {
                float at = x, height = y;
                while (at + dir * 0.1f > MapMinX && at + dir * 0.1f < MapMaxX)
                {
                    float next = at + dir * 0.1f, ground = SurfaceBelow(next, height + StepHeight);
                    if (ground < height - StepHeight || InSolid(next, ground + StepHeight + 0.1f) || InSolid(next, ground + 1f)) break;
                    at = next;
                    height = ground;
                }
                return at;
            }
            return new Vector2(Reach(-1f), Reach(1f));
        }

        private static void BuildTerrain(Transform map)
        {
            var root = new GameObject("L6_Ground").transform;
            root.SetParent(map);
            var ground = new GameObject("Ground");
            ground.transform.SetParent(root);
            foreach (Solid s in _map.Solids)
            {
                var points = new List<Vector2>(s.Top);
                for (int i = s.Bottom.Length - 1; i >= 0; i--) points.Add(s.Bottom[i]);
                ground.AddComponent<PolygonCollider2D>().SetPath(0, points);
            }
            BakeTerrain(root);
        }

        private static bool IsSurface(float x, float y)
        {
            foreach (Solid s in _map.Solids)
                if (s.Covers(x) && Mathf.Abs(Solid.At(s.Top, x, true) - y) < 0.25f) return true;
            return false;
        }

        private static float Wobble(float t, int seed)
        {
            float Hash(int i) => Mathf.Repeat(Mathf.Sin(i * 127.1f + seed * 311.7f) * 43758.55f, 1f) * 2f - 1f;
            int k = Mathf.FloorToInt(t);
            return Mathf.Lerp(Hash(k), Hash(k + 1), Mathf.SmoothStep(0f, 1f, t - k));
        }

        private static void BakeTerrain(Transform root)
        {
            const int ppu = PlaceholderPixels;
            string tilePath = $"{Cum1ArtDir}/{_map.Ground}.png";
            if (!File.Exists(tilePath)) tilePath = $"{ArtDir}/{_map.Ground}.png";
            var tile = new Texture2D(2, 2);
            tile.LoadImage(File.ReadAllBytes(tilePath));
            int tw = tile.width, th = tile.height;
            Color32[] soil = tile.GetPixels32();
            UnityEngine.Object.DestroyImmediate(tile);
            Color32 Soil(int x, int row) => soil[(th - 1 - row) * tw + (x % tw + tw) % tw];
            Color32 Dim(Color32 c, float k) => new Color32((byte)(c.r * k), (byte)(c.g * k), (byte)(c.b * k), c.a);

            float top = 0f;
            foreach (Solid s in _map.Solids) foreach (Vector2 p in s.Top) top = Mathf.Max(top, p.y);
            float left = MapMinX - TerrainMargin;
            int w = Mathf.RoundToInt((MapMaxX - MapMinX + TerrainMargin * 2f) * ppu), h = Mathf.RoundToInt((top + 1f - TerrainBottom) * ppu);
            float X(int x) => left + (x + 0.5f) / ppu;
            float Y(int y) => TerrainBottom + (y + 0.5f) / ppu;

            var solid = new bool[w, h];
            for (int y = 0; y < h; y++)
            {
                float jitter = Mathf.Round(Wobble(y / 7f, 3) * 2.4f) / ppu; // vách không thẳng đuột
                for (int x = 0; x < w; x++)
                    solid[x, y] = InSolid(X(x) + jitter, Y(y)) && (y < 4 || InSolid(X(x) + jitter, Y(y) - Mathf.Round((Wobble(x / 5f, 9) + 1f) * 2f) / ppu));
            }

            // Khoảng cách tới khoảng trống gần nhất: càng sâu trong lòng đất càng tối, đều qua mọi bậc
            var far = new float[w, h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    far[x, y] = !solid[x, y] ? 0f : Mathf.Min(Mathf.Min(x > 0 ? far[x - 1, y] + 1f : 999f, y > 0 ? far[x, y - 1] + 1f : 999f),
                        Mathf.Min(x > 0 && y > 0 ? far[x - 1, y - 1] + 1.41f : 999f, x + 1 < w && y > 0 ? far[x + 1, y - 1] + 1.41f : 999f));
            for (int y = h - 1; y >= 0; y--)
                for (int x = w - 1; x >= 0; x--)
                    far[x, y] = Mathf.Min(far[x, y], Mathf.Min(Mathf.Min(x + 1 < w ? far[x + 1, y] + 1f : 999f, y + 1 < h ? far[x, y + 1] + 1f : 999f),
                        Mathf.Min(x + 1 < w && y + 1 < h ? far[x + 1, y + 1] + 1.41f : 999f, x > 0 && y + 1 < h ? far[x - 1, y + 1] + 1.41f : 999f)));

            const int deepLow = 34, deepSpan = 46;
            var pixels = new Color32[w * h];
            float[] rim = { 0.22f, 0.34f, 0.55f, 0.72f, 0.86f, 0.94f };
            for (int x = 0; x < w; x++)
            {
                int depth = -1;
                for (int y = h - 1; y >= 0; y--)
                {
                    if (!solid[x, y]) { depth = -1; continue; }
                    if (depth < 0 && !IsSurface(X(x), Y(y))) depth = 19; // gờ vách, nhũ đá: không mọc cỏ
                    if (++depth == 0 && y < h - 1) // cỏ nhô lên trên mặt đất
                        for (int r = 1; r <= _map.GroundRow && y + r < h && !solid[x, y + r]; r++)
                        {
                            Color32 blade = Soil(x, _map.GroundRow - r);
                            if (blade.a > 127) pixels[(y + r) * w + x] = blade;
                        }
                    int row = _map.GroundRow + depth, fold = y % (deepSpan * 2);
                    bool deep = depth > 46 + Wobble(x / 11f, 4) * 10f;
                    if (deep) row = deepLow + (fold < deepSpan ? fold : deepSpan * 2 - 1 - fold); // theo tọa độ map nên không lệch ở chỗ lên bậc
                    Color32 c = Dim(Soil(deep ? x + 23 : x, Mathf.Min(row, th - 1)), Mathf.Lerp(1f, 0.28f, Mathf.Clamp01((far[x, y] - 24f) / 80f)));
                    if (depth > 8)
                        for (int k = 1; k <= rim.Length; k++)
                            if (x >= k && !solid[x - k, y] || x + k < w && !solid[x + k, y] || y >= k && !solid[x, y - k])
                            {
                                c = Dim(c, rim[k - 1]);
                                break;
                            }
                    c.a = 255;
                    pixels[y * w + x] = c;
                }
            }
            SpriteRenderer ground = SaveBake("Dat", pixels, w, h, root, 0, left);
            ground.color = _map.GroundTint;

            // Vách sau của hầm, hang
            if (_map.Back.Length > 0)
            {
                var wall = new Color32[w * h];
                int low = Mathf.Min(40, th / 3), span = th - 1 - low;
                for (int x = 0; x < w; x++)
                    for (int y = 0; y < h; y++)
                    {
                        bool inside = false;
                        float ragged = Wobble(y / 9f, 12) * 0.22f + Wobble(y / 3f, 13) * 0.06f;
                        foreach (Solid s in _map.Back) inside |= s.Contains(X(x) + ragged, Y(y));
                        if (!inside) continue;
                        int k = y % (span * 2), row = low + (k < span ? k : span * 2 - 1 - k);
                        Color32 c = Soil(x + 57, row - row % 2); // thô hơn đất phía trước một chút
                        float light = 0.3f + 0.08f * Wobble(x / 60f, 5) + 0.06f * Wobble(y / 45f, 6);
                        wall[y * w + x] = new Color32((byte)(c.r * light + 10), (byte)(c.g * light + 9), (byte)(c.b * light + 16), 255);
                    }
                SaveBake("VachSau", wall, w, h, root, -40, left).color = _map.GroundTint;
            }

            if (_map.Water.Length == 0) return;
            var water = new Color32[w * h];
            foreach (Rect pool in _map.Water)
                for (int x = 0; x < w; x++)
                    for (int y = 0; y < h; y++)
                    {
                        if (solid[x, y] || X(x) < pool.xMin || X(x) > pool.xMax || Y(y) < pool.yMin) continue;
                        int down = Mathf.FloorToInt((pool.yMax - Y(y)) * ppu) + (Mathf.Sin(x * 0.28f) > 0.35f ? 1 : 0);
                        if (down < 0) continue;
                        water[y * w + x] = down == 0 ? new Color32(226, 250, 255, 235) : down < 3 ? new Color32(120, 214, 246, 205)
                            : (x / 9 + down / 5) % 7 == 0 && down % 5 == 0 ? new Color32(140, 220, 250, 170) : new Color32(38, 132, 208, (byte)Mathf.Min(190, 120 + down));
                    }
            SaveBake("Nuoc", water, w, h, root, 12, left).color = Color.Lerp(Color.white, _map.GroundTint, 0.5f);
        }

        private const int PlaceholderPixels = 32;

        private static SpriteRenderer SaveBake(string kind, Color32[] pixels, int w, int h, Transform parent, int order, float left)
        {
            string path = $"{Cum1ArtDir}/{kind}_{_map.Scene.Substring(4)}.png";
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            byte[] png = texture.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(texture);
            File.WriteAllBytes(path, png);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer.maxTextureSize < w)
            {
                importer.maxTextureSize = Mathf.NextPowerOfTwo(w);
                importer.SaveAndReimport();
            }
            Sprite sprite = ImportPixelSprite(path, new Vector2(0.5f, 0.5f));
            if (sprite.texture.width != w) throw new InvalidOperationException($"{path}: hình bị thu nhỏ khi nhập");
            SpriteRenderer sr = CreateSprite(kind, sprite, parent, order);
            sr.transform.position = new Vector3(left + w * 0.5f / PlaceholderPixels, TerrainBottom + h * 0.5f / PlaceholderPixels, 0f);
            return sr;
        }

        /// <summary>Cầu ván bắc ngang hố nước, đi được một chiều như bục.</summary>
        private static Ledge Bridge(Transform parent, float minX, float maxX, float y)
        {
            string path = $"{Cum1ArtDir}/Cau_Go.png";
            if (!File.Exists(path))
            {
                const int w = 32, h = 14;
                var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
                for (int px = 0; px < w; px++)
                    for (int py = 0; py < h; py++)
                    {
                        int row = h - 1 - py, plank = px / 8;
                        Color32 c = new Color32(0, 0, 0, 0);
                        if (row < 8)
                        {
                            bool gap = px % 8 == 7;
                            c = gap || row == 7 ? new Color32(52, 29, 20, 255)
                                : row == 0 ? new Color32(226, 168, 98, 255)
                                : plank % 2 == 0 ? new Color32(168, 104, 56, 255) : new Color32(148, 88, 48, 255);
                            if (!gap && row > 4 && row < 7) c = new Color32(110, 64, 38, 255);
                        }
                        else if (row < 12) c = row == 11 ? new Color32(40, 22, 18, 255) : new Color32(92, 54, 34, 255); // xà đỡ
                        texture.SetPixel(px, py, c);
                    }
                File.WriteAllBytes(path, texture.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            }
            Sprite sprite = MapSprite("Cau_Go", true);
            SpriteRenderer sr = CreateSprite("Cau", sprite, parent, 1);
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            sr.size = new Vector2(maxX - minX, sprite.bounds.size.y);
            sr.transform.position = new Vector3((minX + maxX) * 0.5f, y - sprite.bounds.extents.y, 0f);
            var deck = new Ledge(minX, maxX, y);
            LedgeCollider("Cau_Mat", parent, deck);
            return deck;
        }
    }
}
