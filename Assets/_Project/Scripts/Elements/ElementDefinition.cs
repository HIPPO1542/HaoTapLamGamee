using UnityEngine;

namespace MaPhap.Elements
{
    /// <summary>
    /// Dữ liệu một hệ: tên, màu, hình hiệu ứng, icon.
    /// Cố ý KHÔNG có chỉ số chiến đấu: mọi hệ dùng chung sát thương/KI/hồi chiêu của kỹ năng nên luôn cân bằng.
    /// Hiệu ứng phụ riêng từng hệ (nếu Hào duyệt) sẽ thêm sau.
    /// </summary>
    [CreateAssetMenu(menuName = "MaPhap/Nguyên tố", fileName = "Element_")]
    public class ElementDefinition : ScriptableObject
    {
        [SerializeField] private ElementType _type;
        [SerializeField] private string _displayName = "Kim";
        [Tooltip("Màu năng lượng bọc nắm đấm/chân")]
        [SerializeField] private Color _energyColor = Color.white;
        [Tooltip("Hình hiệu ứng khi đấm/đá trúng (hình tạm, thay được)")]
        [SerializeField] private Sprite _strikeSprite;
        [Tooltip("Icon nhỏ hiện trên HUD")]
        [SerializeField] private Sprite _icon;

        public ElementType Type => _type;
        public string DisplayName => _displayName;
        public Color EnergyColor => _energyColor;
        public Sprite StrikeSprite => _strikeSprite;
        public Sprite Icon => _icon;

        /// <summary>Tool Editor gán dữ liệu khi tạo asset.</summary>
        public void Setup(ElementType type, string displayName, Color energyColor, Sprite strikeSprite, Sprite icon)
        {
            _type = type;
            _displayName = displayName;
            _energyColor = energyColor;
            _strikeSprite = strikeSprite;
            _icon = icon;
        }
    }
}
