using UnityEngine;

namespace MaPhap.Stats
{
    /// <summary>Gắn chỉ số vào GameObject (M1, quái). HP/KI không tự hồi (chỉ hồi bằng vật phẩm).</summary>
    public class CharacterStatsComponent : MonoBehaviour
    {
        [SerializeField] private CharacterStatsConfig _config;

        private CharacterStats _stats;

        public CharacterStats Stats
        {
            get
            {
                if (_stats == null)
                {
                    _stats = _config != null
                        ? new CharacterStats(_config.Settings, _config.UpgradeCosts, _config.CapsByTier)
                        : new CharacterStats(StatSettings.Default);
                }
                return _stats;
            }
        }

        private void Awake()
        {
            _ = Stats;
        }
    }
}
