using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Elements
{
    /// <summary>
    /// Dữ liệu một hệ: tên, màu, hình hiệu ứng, icon, số liệu Chiêu 1 (sát thương, hiệu ứng lên mục tiêu)
    /// và chỉ số buff cho nhân vật. Số liệu theo bảng Hào chốt (docs/CAN_BANG_HE.md).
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
        [SerializeField] private ElementCombat _combat;
        [Tooltip("Chỉ số cộng thêm cho nhân vật khi dùng hệ này")]
        [SerializeField] private StatBonus _bonus;
        [Tooltip("Đặc trưng Chiêu 1 của hệ")]
        [SerializeField] private Skill1Trait _skill1 = Skill1Trait.Neutral;
        [Tooltip("Chiêu ô 2 (tầm xa) của hệ")]
        [SerializeField] private Skill2Trait _skill2;
        [Tooltip("Hình đạn ô 2, quay sang phải; cũng là icon ô 2 (hình tạm, thay được)")]
        [SerializeField] private Sprite _skill2Sprite;
        [Tooltip("Chiêu ô 3 (cơ động) của hệ")]
        [SerializeField] private Skill3Trait _skill3;
        [SerializeField] private Sprite _skill3Icon;
        [Tooltip("Hình riêng của ô 3: tàn ảnh kiếm (Kim), dây leo (Mộc), vệt lửa (Hỏa)")]
        [SerializeField] private Sprite _skill3Fx;
        [Tooltip("Chiêu ô 4 (diện rộng) của hệ")]
        [SerializeField] private Skill4Trait _skill4;
        [SerializeField] private Sprite _skill4Icon;
        [Tooltip("Hình vùng ô 4: dải kim (Kim), vòng tròn trắng được tô màu hệ (các hệ khác)")]
        [SerializeField] private Sprite _skill4Fx;
        [Tooltip("Chiêu ô 5 (hỗ trợ) của hệ")]
        [SerializeField] private Skill5Trait _skill5;
        [SerializeField] private Sprite _skill5Icon;
        [Tooltip("Vầng sáng / kết giới ô 5, được tô màu hệ")]
        [SerializeField] private Sprite _skill5Fx;
        [Header("Hiệu ứng nhiều khung (trống thì dùng hình một khung ở trên)")]
        [SerializeField] private Sprite[] _hitFrames = new Sprite[0];
        [SerializeField] private Sprite[] _shotFrames = new Sprite[0];
        [Tooltip("Ô 4: chông (Thổ), cột lửa (Hỏa), nước bắn (Thủy), dây quấn (Mộc), kiếm (Kim)")]
        [SerializeField] private Sprite[] _areaFrames = new Sprite[0];
        [Tooltip("Ô 4: đất cháy (Hỏa), mây mưa (Thủy)")]
        [SerializeField] private Sprite[] _areaLoop = new Sprite[0];
        [Tooltip("Ô 5 Mộc: cây hồi máu")]
        [SerializeField] private Sprite[] _supportFrames = new Sprite[0];
        [Tooltip("Ô 4 Thủy: hạt mưa")]
        [SerializeField] private Sprite _drop;
        [Header("Hình cấp cao (từ cấp 5)")]
        [Tooltip("Đạn ô 2 cấp cao, hướng sang phải")]
        [SerializeField] private Sprite[] _awakenShot = new Sprite[0];
        [Tooltip("Linh thể của hệ, chân chạm đất: bùng lên, vươn, hai khung đứng, tan")]
        [SerializeField] private Sprite[] _spirit = new Sprite[0];
        [SerializeField, HideInInspector] private int _dataVersion;

        public ElementType Type => _type;
        [SerializeField, Range(0, 10)] private int _pkCounter = 2;
        [SerializeField, Range(0, 10)] private int _bossCounter = 4;
        [SerializeField, Range(0, 10)] private int _mobCounter = 1;
        public int CounterStrength(bool boss, bool player) => boss ? _bossCounter : player ? _pkCounter : Mathf.Min(_mobCounter, Mathf.Max(0, _bossCounter - 1));
        public string DisplayName => _displayName;
        public Color EnergyColor => _energyColor;
        public Sprite StrikeSprite => _strikeSprite;
        public Sprite Icon => _icon;
        /// <summary>Chớp nổ khi đòn của hệ trúng.</summary>
        public Sprite[] HitFrames => _hitFrames;
        /// <summary>Đạn ô 2 đang bay, hướng sang phải.</summary>
        public Sprite[] ShotFrames => _shotFrames;
        public ElementCombat Combat => _combat;
        public StatBonus Bonus => _bonus;
        public Skill1Trait Skill1 => _skill1;
        public Skill2Trait Skill2 => _skill2;
        public Sprite Skill2Sprite => _skill2Sprite;
        public Skill3Trait Skill3 => _skill3;
        public Sprite Skill3Icon => _skill3Icon;
        [SerializeField] private Sprite[] _dashFrames;
        public Sprite[] DashFrames => _dashFrames;
        public void SetupDashFrames(Sprite[] frames) => _dashFrames = frames;

        public Sprite Skill3Fx => _skill3Fx;
        public Skill4Trait Skill4 => _skill4;
        public Sprite Skill4Icon => _skill4Icon;
        public Sprite Skill4Fx => _skill4Fx;
        public Skill5Trait Skill5 => _skill5;
        public Sprite Skill5Icon => _skill5Icon;
        public Sprite Skill5Fx => _skill5Fx;
        public Sprite[] AreaFrames => _areaFrames;
        public Sprite[] AreaLoop => _areaLoop;
        public Sprite[] SupportFrames => _supportFrames;
        public Sprite Drop => _drop;
        public Sprite[] AwakenShot => _awakenShot;
        public Sprite[] Spirit => _spirit;
        /// <summary>Tool Editor gán hình cấp cao.</summary>
        public void SetupAwaken(Sprite[] shot, Sprite[] spirit)
        {
            _awakenShot = shot;
            _spirit = spirit;
        }
        public int DataVersion => _dataVersion;

        /// <summary>Tool Editor gán dải khung hình.</summary>
        public void SetupFrames(Sprite[] hit, Sprite[] shot, Sprite[] area, Sprite[] areaLoop, Sprite[] support, Sprite drop)
        {
            _areaFrames = area;
            _areaLoop = areaLoop;
            _supportFrames = support;
            _drop = drop;
            _hitFrames = hit;
            _shotFrames = shot;
        }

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
        public void SetupCombat(in ElementCombat combat, in StatBonus bonus, int dataVersion)
        {
            _combat = combat;
            _bonus = bonus;
            _dataVersion = dataVersion;
        }

        /// <summary>Tool Editor gán đặc trưng Chiêu 1.</summary>
        public void SetupSkill1(in Skill1Trait trait) => _skill1 = trait;

        /// <summary>Tool Editor gán chiêu ô 2. Hình đã gán sẵn thì giữ nguyên.</summary>
        public void SetupSkill2(in Skill2Trait trait, Sprite sprite)
        {
            _skill2 = trait;
            if (_skill2Sprite == null) _skill2Sprite = sprite;
        }

        /// <summary>Tool Editor gán chiêu ô 3. Hình đã gán sẵn thì giữ nguyên.</summary>
        public void SetupSkill3(in Skill3Trait trait, Sprite icon, Sprite fx)
        {
            _skill3 = trait;
            if (_skill3Icon == null) _skill3Icon = icon;
            if (_skill3Fx == null) _skill3Fx = fx;
        }

        /// <summary>Tool Editor gán chiêu ô 4. Hình đã gán sẵn thì giữ nguyên.</summary>
        public void SetupSkill4(in Skill4Trait trait, Sprite icon, Sprite fx)
        {
            _skill4 = trait;
            if (_skill4Icon == null) _skill4Icon = icon;
            if (_skill4Fx == null) _skill4Fx = fx;
        }

        /// <summary>Tool Editor gán chiêu ô 5. Hình đã gán sẵn thì giữ nguyên.</summary>
        public void SetupSkill5(in Skill5Trait trait, Sprite icon, Sprite fx)
        {
            _skill5 = trait;
            if (_skill5Icon == null) _skill5Icon = icon;
            if (_skill5Fx == null) _skill5Fx = fx;
        }
    }
}
