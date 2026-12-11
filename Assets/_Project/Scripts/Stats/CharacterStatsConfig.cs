using UnityEngine;

namespace MaPhap.Stats
{
    /// <summary>Dữ liệu chỉ số, giá cộng điểm và giới hạn theo mốc; chỉnh trong Inspector (asset trong Data/).</summary>
    [CreateAssetMenu(menuName = "MaPhap/Character Stats Config", fileName = "CharacterStatsConfig")]
    public class CharacterStatsConfig : ScriptableObject
    {
        [SerializeField] private StatSettings _settings = StatSettings.Default;
        [SerializeField] private UpgradeCostSettings _upgradeCosts = UpgradeCostSettings.Default;
        [Tooltip("[0] khởi đầu, [1] Đột phá lần 1, [2] Đột phá lần 2")]
        [SerializeField] private StatCaps[] _capsByTier = StatCaps.DefaultTiers;

        public StatSettings Settings => _settings;
        public UpgradeCostSettings UpgradeCosts => _upgradeCosts;
        public StatCaps[] CapsByTier => _capsByTier;
    }
}
