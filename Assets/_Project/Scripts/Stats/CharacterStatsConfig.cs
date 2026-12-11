using UnityEngine;

namespace MaPhap.Stats
{
    /// <summary>Dữ liệu chỉ số, chỉnh trong Inspector (asset trong Data/).</summary>
    [CreateAssetMenu(menuName = "MaPhap/Character Stats Config", fileName = "CharacterStatsConfig")]
    public class CharacterStatsConfig : ScriptableObject
    {
        [SerializeField] private StatSettings _settings = StatSettings.Default;

        public StatSettings Settings => _settings;
    }
}
