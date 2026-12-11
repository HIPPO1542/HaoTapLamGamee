using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Dữ liệu một kỹ năng (phím 1–8). Số liệu chỉnh trong Inspector, asset trong Data/.</summary>
    [CreateAssetMenu(menuName = "MaPhap/Skill Definition", fileName = "Skill")]
    public class SkillDefinition : ScriptableObject
    {
        [SerializeField] private string _displayName = "Đấm/Đá";
        [Tooltip("Phím 1–8")]
        [SerializeField, Range(1, 8)] private int _slot = 1;
        [SerializeField] private long _kiCost = 1;
        [Tooltip("Giây")]
        [SerializeField] private float _cooldown = 0.7f;
        [Tooltip("Tầm đánh tính bằng pixel (32px = 1 unit), tính từ tâm nhân vật ra phía trước")]
        [SerializeField] private float _rangePixels = 48f;
        [Tooltip("Chiều cao vùng đánh (unit)")]
        [SerializeField] private float _hitHeight = 1.2f;
        [Tooltip("% Công Lực")]
        [SerializeField] private float _damagePercent = 100f;

        public string DisplayName => _displayName;
        public int Slot => _slot;
        public long KiCost => _kiCost;
        public float Cooldown => _cooldown;
        public float RangePixels => _rangePixels;
        public float RangeUnits => _rangePixels / 32f;
        public float HitHeight => _hitHeight;
        public float DamagePercent => _damagePercent;
    }
}
