using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Enemies
{
    /// <summary>Tên và thanh máu trên đầu quái. Thanh máu chỉ hiện khi đã mất máu.</summary>
    public class EnemyNameplate : MonoBehaviour
    {
        [SerializeField] private TextMesh _name;
        [SerializeField] private SpriteRenderer _back;
        [SerializeField] private SpriteRenderer _fill;
        [SerializeField] private float _width = 1.2f;

        private static readonly Color NormalColor = UI.GameUiTheme.Ivory;
        private static readonly Color SuperColor = UI.GameUiTheme.Gold;

        public string NameText => _name != null ? _name.text : "";
        public float FillRatio { get; private set; } = 1f;

        /// <summary>Tool Editor gán tham chiếu.</summary>
        public void Setup(TextMesh name, SpriteRenderer back, SpriteRenderer fill, float width)
        {
            _name = name;
            _back = back;
            _fill = fill;
            _width = width;
        }

        public void SetName(string text, bool isSuper)
        {
            if (_name == null) return;
            World.WorldLabel.Apply(_name,NormalColor);
            _name.text = isSuper ? "Siêu Quái " + text : text;
            _name.color = isSuper ? SuperColor : NormalColor;
        }

        public void Refresh(CharacterStats s) => SetFill(s.MaxHp > 0 ? (float)s.Hp / s.MaxHp : 0f);

        public void SetFill(float ratio)
        {
            FillRatio = Mathf.Clamp01(ratio);
            bool show = FillRatio < 1f;
            if (_back != null) _back.enabled = show;
            if (_fill == null || _fill.sprite == null) return;
            _fill.enabled = show;
            // Co theo chiều ngang, giữ mép trái cố định.
            Vector3 scale = _fill.transform.localScale;
            scale.x = _width * FillRatio / _fill.sprite.bounds.size.x;
            _fill.transform.localScale = scale;
            Vector3 p = _fill.transform.localPosition;
            p.x = -_width * 0.5f * (1f - FillRatio);
            _fill.transform.localPosition = p;
        }
    }
}
