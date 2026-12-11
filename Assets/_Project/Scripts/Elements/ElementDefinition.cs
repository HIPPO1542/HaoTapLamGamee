using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Elements
{
    /// <summary>
    /// Dữ liệu một hệ: tên, màu, hình hiệu ứng, icon, số liệu Chiêu 1 (sát thương, hiệu ứng lên mục tiêu)
    /// và chỉ số buff cho nhân vật. Các hệ khác nhau nhưng cân bằng theo ElementBalance.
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

        [Header("Chiến đấu")]
        [SerializeField] private ElementCombat _combat = new ElementCombat(100, ElementEffectKind.None, 0, 0f);
        [Tooltip("Chỉ số cộng thêm cho nhân vật khi dùng hệ này")]
        [SerializeField] private StatBonus _bonus;

        public ElementType Type => _type;
        public string DisplayName => _displayName;
        public Color EnergyColor => _energyColor;
        public Sprite StrikeSprite => _strikeSprite;
        public Sprite Icon => _icon;
        public ElementCombat Combat => _combat;
        public StatBonus Bonus => _bonus;
        public float BalanceScore => ElementBalance.Score(_combat, _bonus);

        /// <summary>Tool Editor gán dữ liệu khi tạo asset.</summary>
        public void Setup(ElementType type, string displayName, Color energyColor, Sprite strikeSprite, Sprite icon)
        {
            _type = type;
            _displayName = displayName;
            _energyColor = energyColor;
            _strikeSprite = strikeSprite;
            _icon = icon;
        }

        /// <summary>Tool Editor gán số liệu chiến đấu.</summary>
        public void SetupCombat(in ElementCombat combat, in StatBonus bonus)
        {
            _combat = combat;
            _bonus = bonus;
        }
    }
}
