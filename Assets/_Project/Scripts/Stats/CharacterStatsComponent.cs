using UnityEngine;

namespace MaPhap.Stats
{
    /// <summary>Gắn chỉ số vào GameObject (M1, quái). Hồi KI mỗi frame.</summary>
    public class CharacterStatsComponent : MonoBehaviour
    {
        [SerializeField] private CharacterStatsConfig _config;

        private CharacterStats _stats;

        public CharacterStats Stats
        {
            get
            {
                if (_stats == null)
                    _stats = new CharacterStats(_config != null ? _config.Settings : StatSettings.Default);
                return _stats;
            }
        }

        private void Awake()
        {
            _ = Stats;
        }

        private void Update()
        {
            Stats.Tick(Time.deltaTime);
        }
    }
}
