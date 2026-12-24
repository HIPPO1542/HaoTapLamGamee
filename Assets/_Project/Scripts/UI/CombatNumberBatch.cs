using System.Collections.Generic;
using UnityEngine;

namespace MaPhap.UI
{
    // Một mesh cho toàn bộ số trong trận. Đặt bóng trước chữ để không che số khác.
    internal sealed class CombatNumberBatch : MonoBehaviour
    {
        private static readonly Unity.Profiling.ProfilerMarker MeasureNumbers = new Unity.Profiling.ProfilerMarker("MaPhap.Numbers");
        private const string Alphabet = "0123456789.+-!";
        private const int FontSize = GameUiTheme.WorldSize;
        private struct Number
        {
            internal Vector3 At;
            internal string Text;
            internal Color Color;
            internal float Size, Birth, Width;
        }

        private readonly List<Number> _live = new(96);
        private readonly CharacterInfo[] _glyphs = new CharacterInfo[128];
        private readonly List<Vector3> _points = new(4096);
        private readonly List<Vector2> _uv = new(4096);
        private readonly List<Color32> _colors = new(4096);
        private readonly List<int> _indices = new(6144);
        private Mesh _mesh;
        private Font _font;
        private bool _dirty = true;

        private void Awake()
        {
            _font = MaPhap.World.WorldLabel.Face;
            _mesh = new Mesh { name = "Số chiến đấu" };
            _mesh.MarkDynamic();
            gameObject.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var display = gameObject.AddComponent<MeshRenderer>();
            display.sharedMaterial = _font.material;
            display.sortingOrder = 41;
            Font.textureRebuilt += Refresh;
        }

        private void OnDestroy()
        {
            Font.textureRebuilt -= Refresh;
            Destroy(_mesh);
        }

        private void Refresh(Font font)
        {
            if (font == _font) _dirty = true;
        }

        private bool Prepare()
        {
            if (!_dirty) return true;
            _font.RequestCharactersInTexture(Alphabet, FontSize, FontStyle.Normal);
            foreach (char c in Alphabet)
                if (!_font.GetCharacterInfo(c, out _glyphs[c], FontSize, FontStyle.Normal)) return false;
            _dirty = false;
            return true;
        }

        internal bool TryShow(Vector3 position, string text, Color color, float size)
        {
            if (string.IsNullOrEmpty(text) || !Prepare()) return false;
            float width = 0;
            foreach (char c in text)
            {
                if (c >= _glyphs.Length || _glyphs[c].advance == 0) return false;
                width += _glyphs[c].advance;
            }
            _live.Add(new Number { At = position, Text = text, Color = color,
                Size = size * 0.1f, Birth = Time.time, Width = width });
            enabled = true;
            return true;
        }

        private void LateUpdate()
        {
            using var measurement = MeasureNumbers.Auto();
            float now = Time.time;
            int expired = 0;
            while (expired < _live.Count && now - _live[expired].Birth >= 0.9f) expired++;
            if (expired > 0) _live.RemoveRange(0, expired);
            _mesh.Clear();
            if (_live.Count == 0) { enabled = false; return; }
            if (!Prepare()) return;
            _points.Clear();
            _uv.Clear();
            _colors.Clear();
            _indices.Clear();
            for (int layer = 0; layer < 2; layer++)
                foreach (var n in _live)
                    Draw(n, now - n.Birth, layer == 0);
            _mesh.SetVertices(_points);
            _mesh.SetUVs(0, _uv);
            _mesh.SetColors(_colors);
            _mesh.SetTriangles(_indices, 0);
        }

        private void Draw(in Number n, float age, bool shadow)
        {
            float t = age / 0.9f;
            float scale = 1f + (n.Size > .01f ? .65f : .2f) * Mathf.Max(0f, 1f - age / 0.14f);
            float unit = n.Size * scale;
            float x = n.At.x - n.Width * unit * 0.5f;
            float y = n.At.y + 1.1f * t * (2f - t) - _glyphs['0'].maxY * unit * 0.5f;
            if (shadow) { x += 0.04f * scale; y -= 0.04f * scale; }
            Color tint = shadow ? GameUiTheme.Underlay : n.Color;
            tint.a *= Mathf.Min(1f, 2f * (1f - t));
            Color32 color = tint;
            foreach (char c in n.Text)
            {
                ref var glyph = ref _glyphs[c];
                int first = _points.Count;
                float left = x + glyph.minX * unit, right = x + glyph.maxX * unit;
                float bottom = y + glyph.minY * unit, top = y + glyph.maxY * unit;
                _points.Add(new Vector3(left, bottom));
                _points.Add(new Vector3(left, top));
                _points.Add(new Vector3(right, top));
                _points.Add(new Vector3(right, bottom));
                _uv.Add(glyph.uvBottomLeft);
                _uv.Add(glyph.uvTopLeft);
                _uv.Add(glyph.uvTopRight);
                _uv.Add(glyph.uvBottomRight);
                for (int j = 0; j < 4; j++) _colors.Add(color);
                _indices.Add(first); _indices.Add(first + 1); _indices.Add(first + 2);
                _indices.Add(first); _indices.Add(first + 2); _indices.Add(first + 3);
                x += glyph.advance * unit;
            }
        }
    }
}
