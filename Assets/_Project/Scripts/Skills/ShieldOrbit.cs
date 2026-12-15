using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Các mảnh khiên bay quanh người, khiên mòn tới đâu thì rụng bớt tới đó (hình tạm).</summary>
    public class ShieldOrbit : MonoBehaviour
    {
        private const int Pieces = 6;
        private const float RadiusX = 0.85f, RadiusY = 0.28f, Speed = 2.6f, PieceSize = 0.42f;

        private readonly SpriteRenderer[] _pieces = new SpriteRenderer[Pieces];
        private CharacterStats _stats;
        private long _max;

        /// <summary>Số mảnh đang hiện.</summary>
        public int Visible { get; private set; }

        public void Show(CharacterStats stats, Sprite sprite)
        {
            _stats = stats;
            _max = stats.Shield;
            for (int i = 0; i < Pieces; i++)
            {
                if (_pieces[i] == null)
                {
                    var go = new GameObject("Piece");
                    go.transform.SetParent(transform, false);
                    _pieces[i] = go.AddComponent<SpriteRenderer>();
                }
                _pieces[i].sprite = sprite;
                _pieces[i].transform.localScale = Vector3.one * (PieceSize / Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y));
            }
            Update();
        }

        private void Update()
        {
            if (_stats == null) return;
            Visible = _max <= 0 ? 0 : Mathf.CeilToInt(Pieces * Mathf.Clamp01((float)_stats.Shield / _max));
            for (int i = 0; i < Pieces; i++)
            {
                SpriteRenderer p = _pieces[i];
                p.enabled = i < Visible;
                if (!p.enabled) continue;
                float a = Time.time * Speed + i * Mathf.PI * 2f / Pieces;
                p.transform.localPosition = new Vector3(Mathf.Cos(a) * RadiusX, Mathf.Sin(a) * RadiusY, 0f);
                p.sortingOrder = Mathf.Sin(a) < 0f ? 13 : 8; // nửa vòng trước che người, nửa sau bị người che
            }
        }
    }
}
