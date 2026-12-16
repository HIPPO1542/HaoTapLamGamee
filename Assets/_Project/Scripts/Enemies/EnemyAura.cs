using UnityEngine;

namespace MaPhap.Enemies
{
    /// <summary>Hào quang của Tinh Anh và Boss: viền sáng ôm theo dáng quái, nhấp nhô nhẹ.</summary>
    [DefaultExecutionOrder(50)] // sau EnemyAnimator
    public class EnemyAura : MonoBehaviour
    {
        private static readonly Vector2[] Around = { Vector2.left, Vector2.right, Vector2.up, new Vector2(-0.7f, 0.7f), new Vector2(0.7f, 0.7f) };

        [SerializeField] private SpriteRenderer _visual;
        [SerializeField] private Material _solid;
        [SerializeField] private Color _color = new Color(1f, 0.75f, 0.25f);

        private readonly SpriteRenderer[] _copies = new SpriteRenderer[5];

        /// <summary>Tool Editor gán.</summary>
        public void Setup(SpriteRenderer visual, Material solid, Color color)
        {
            _visual = visual;
            _solid = solid;
            _color = color;
        }

        private void Awake()
        {
            for (int i = 0; i < _copies.Length; i++)
            {
                var go = new GameObject("Aura");
                go.transform.SetParent(_visual.transform, false);
                _copies[i] = go.AddComponent<SpriteRenderer>();
                _copies[i].sharedMaterial = _solid;
                _copies[i].sortingOrder = _visual.sortingOrder - 1;
            }
        }

        private void LateUpdate()
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 4f);
            float width = (1f + pulse) / 32f;
            for (int i = 0; i < _copies.Length; i++)
            {
                SpriteRenderer c = _copies[i];
                c.enabled = _visual.enabled;
                c.sprite = _visual.sprite;
                c.flipX = _visual.flipX;
                c.color = new Color(_color.r, _color.g, _color.b, 0.35f + 0.3f * pulse);
                c.transform.localPosition = Around[i] * width;
            }
        }
    }
}
