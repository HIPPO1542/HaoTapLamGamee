using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Các mảnh khiên dựng thành hai vách trước và sau người, khiên mòn tới đâu thì rụng bớt tới đó (hình tạm).</summary>
    public class ShieldOrbit : MonoBehaviour
    {
        private const int Pieces = 6;
        private const float SideX = 0.61f, StepY = 0.35f, PieceSize = 0.32f;

        private readonly SpriteRenderer[] _pieces = new SpriteRenderer[Pieces];
        private CharacterStats _stats;
        private long _max;
        private float _size = 1f;

        /// <summary>Số mảnh đang hiện.</summary>
        public int Visible { get; private set; }

        public void Show(CharacterStats stats, Sprite sprite, int level)
        {
            _size = SkillLook.Size(level);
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
                _pieces[i].transform.localScale = Vector3.one * (PieceSize * _size / Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y));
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
                // Mảnh chẵn ở trước mặt, mảnh lẻ ở sau lưng, mỗi vách ba mảnh chồng lên nhau.
                int row = i / 2;
                float lean = row == 1 ? 0.14f : 0f, bob = Mathf.Sin(Time.time * 9f + row) * 0.03f;
                p.transform.localPosition = new Vector3((i % 2 == 0 ? 1f : -1f) * (SideX * Mathf.Lerp(1f, _size, 0.4f) + lean), (row - 1) * StepY * _size + bob, 0f);
                p.sortingOrder = 9;
            }
        }
    }
}
