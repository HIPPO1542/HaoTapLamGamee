using System;
using UnityEngine;

namespace MaPhap.Elements
{
    public enum VariantType
    {
        Loi = 0,
        Phong = 1,
        AmAnh = 2,
        TrieuHoan = 3,
    }

    /// <summary>Ô 6 (Dị Biến tấn công), số cấp 1.</summary>
    [Serializable]
    public struct VariantAttack
    {
        public string Name;
        [Tooltip("% Công Lực đòn đầu (Lôi, Ám Ảnh)")] public float HitPercent;
        [Tooltip("% Công Lực mỗi nhịp (lốc, ăn mòn, linh thú)")] public float TickPercent;
        [Tooltip("Tầm (Lôi, Ám Ảnh) hoặc quãng lốc đi (Phong), pixel")] public float RangePixels;
        [Tooltip("Giây")] public float Duration;
        [Tooltip("Mỗi nhịp, giây")] public float Interval;
        [Tooltip("Lôi: số lần nảy")] public int Bounces;
        [Tooltip("Lôi: mỗi lần nảy giảm bao nhiêu %")] public int BounceFalloffPercent;
        [Tooltip("Lôi: tầm nảy, pixel")] public float BouncePixels;
        [Tooltip("Phong: bán kính hút và gây sát thương, pixel")] public float PullPixels;
        [Tooltip("Ám Ảnh: % giảm hồi phục")] public int HealReducePercent;
        public float RootSeconds, Cooldown, BreakSeconds;
        public int BreakPercent;
        public int ControlledBonusPercent;
        [Tooltip("Triệu Hoán: máu linh thú = % HP tối đa của chủ")] public int PetHpPercent;
        [Tooltip("Triệu Hoán: % sát thương chủ nhận được chia sang linh thú")] public int PetSharePercent;
    }

    /// <summary>Ô 7 (Dị Biến khống chế), số cấp 1. Thời gian khống chế không tăng theo cấp.</summary>
    [Serializable]
    public struct VariantControl
    {
        public string Name;
        [Tooltip("% Công Lực")] public float HitPercent;
        [Tooltip("Tầm ném lưới / trói, pixel (0 = quanh mình hoặc quanh linh thú)")] public float RangePixels;
        [Tooltip("Bán kính vùng, pixel (0 = một mục tiêu)")] public float RadiusPixels;
        [Tooltip("Thời gian hiệu lực, giây")] public float ControlDuration;
        public float Cooldown, MarkPercent, MarkSeconds, ShieldPower;
        public int MaxMarks, PiercePercent;
        public float PetLockScale;
        [Tooltip("Phong: đẩy lùi, pixel")] public float PushPixels;
        [Tooltip("Triệu Hoán: % giảm sát thương nhận. Phong: % tốc chạy của mình")] public int AfterPercent;
        [Tooltip("Thời gian của hiệu ứng kèm ở trên, giây")] public float AfterDuration;
    }

    /// <summary>Dữ liệu một hệ Dị Biến: chiêu ô 6 và ô 7. Asset trong Data/Variants.</summary>
    [CreateAssetMenu(menuName = "MaPhap/Variant Definition", fileName = "Variant")]
    public class VariantDefinition : ScriptableObject
    {
        [SerializeField] private VariantType _type;
        [SerializeField] private string _displayName;
        [SerializeField] private Color _color = Color.white;
        [Tooltip("% KI so với bảng chung (Lôi 120)")]
        [SerializeField] private int _kiCostPercent = 100;
        [SerializeField] private VariantAttack _attack;
        [SerializeField] private VariantControl _control;

        [Header("Hình (hình tạm, thay được)")]
        [SerializeField] private Sprite _attackIcon;
        [SerializeField] private Sprite _controlIcon;
        [Tooltip("Tia sét (Lôi), lốc xoáy (Phong), hắc khí (Ám Ảnh), linh thú (Triệu Hoán)")]
        [SerializeField] private Sprite _attackFx;
        [Tooltip("Vùng ô 7 được tô màu hệ; Ám Ảnh là dây xích")]
        [SerializeField] private Sprite _controlFx;

        [Tooltip("Chớp nổ khi ô 6, 7 trúng (trống thì không có)")]
        [SerializeField] private Sprite[] _hitFrames = new Sprite[0];
        [Tooltip("Dải lặp của lốc (Phong), linh thú (Triệu Hoán)")]
        [SerializeField] private Sprite[] _attackFrames = new Sprite[0];
        [Tooltip("Ô 6: tia sét ngang (Lôi), vuốt bóng tối (Ám Ảnh)")]
        [SerializeField] private Sprite[] _strikeFrames = new Sprite[0];
        [Tooltip("Ô 7: sét giáng (Lôi), đao gió (Phong), nanh linh hồn (Triệu Hoán)")]
        [SerializeField] private Sprite[] _controlFrames = new Sprite[0];

        [Tooltip("Linh thể cấp cao (từ cấp 5), chân chạm đất")]
        [SerializeField] private Sprite[] _spirit = new Sprite[0];

        public Sprite[] Spirit => _spirit;
        /// <summary>Tool Editor gán linh thể.</summary>
        public void SetupSpirit(Sprite[] spirit) => _spirit = spirit;
        public Sprite[] HitFrames => _hitFrames;
        public Sprite[] AttackFrames => _attackFrames;
        public Sprite[] StrikeFrames => _strikeFrames;
        public Sprite[] ControlFrames => _controlFrames;
        /// <summary>Tool Editor gán dải khung hình.</summary>
        public void SetupFrames(Sprite[] hit, Sprite[] attack, Sprite[] strike, Sprite[] control)
        {
            _hitFrames = hit;
            _attackFrames = attack;
            _strikeFrames = strike;
            _controlFrames = control;
        }

        [Tooltip("Mỗi hệ gốc có 3 hệ số theo thứ tự Không Gian, Tâm Linh, Quang")]
        [SerializeField] private float[] _factors;

        public float Factor(ElementType element, DomainType domain)
        {
            int i = (int)element * 3 + (int)domain;
            return _factors != null && i >= 0 && i < _factors.Length && _factors[i] > 0f ? _factors[i] : 1f;
        }

        public VariantType Type => _type;
        public string DisplayName => _displayName;
        public Color Color => _color;
        public int KiCostPercent => _kiCostPercent;
        public VariantAttack Attack => _attack;
        public VariantControl Control => _control;
        public Sprite AttackIcon => _attackIcon;
        public Sprite ControlIcon => _controlIcon;
        public Sprite AttackFx => _attackFx;
        public Sprite ControlFx => _controlFx;

        /// <summary>Tool Editor gán dữ liệu khi tạo asset.</summary>
        public void Setup(VariantType type, string displayName, Color color, int kiCostPercent, in VariantAttack attack, in VariantControl control)
        {
            _type = type;
            _factors = VariantPresets.Factors(type);
            _displayName = displayName;
            _color = color;
            _kiCostPercent = kiCostPercent;
            _attack = attack;
            _control = control;
        }

        public void SetupArt(Sprite attackIcon, Sprite controlIcon, Sprite attackFx, Sprite controlFx)
        {
            _attackIcon = attackIcon;
            _controlIcon = controlIcon;
            _attackFx = attackFx;
            _controlFx = controlFx;
        }

        public string DescribeAttack() => _type switch
        {
            VariantType.Loi => $"tích 2 Điện Ấn, sét {_attack.HitPercent:0}% Công Lực, tầm {_attack.RangePixels:0} px, nảy {_attack.Bounces} lần, mỗi lần giảm {_attack.BounceFalloffPercent}%",
            VariantType.Phong => $"lốc đi {_attack.RangePixels:0} px trong {_attack.Duration:0.#} giây, {Mathf.RoundToInt(_attack.Duration / _attack.Interval)} nhịp × {_attack.TickPercent:0}% Công Lực, cuốn quái trong {_attack.PullPixels:0} px ngay khi tung chiêu",
            VariantType.AmAnh => $"{_attack.HitPercent:0}% Công Lực, trói {_attack.RootSeconds:0.##} giây, giảm hồi phục {_attack.HealReducePercent}% trong {_attack.Duration} giây",
            _ => $"linh thú {_attack.Duration:0.#} giây, mỗi {_attack.Interval:0.#} giây đánh {_attack.TickPercent:0}% Công Lực, máu {_attack.PetHpPercent}% của chủ, chịu thay {_attack.PetSharePercent}% sát thương, tăng {_attack.ControlledBonusPercent}% lực đánh khi chủ bị khống chế; hồi chiêu tính từ lúc linh thú biến mất",
        };

        public string DescribeControl() => _type switch
        {
            VariantType.Loi => $"{_control.HitPercent}% Công Lực + {_control.MarkPercent}% mỗi Điện Ấn (tối đa {_control.MaxMarks}), xuyên phòng thủ và phá khiên",
            VariantType.Phong => $"gió {_control.RadiusPixels:0} px quanh mục tiêu đã khóa hoặc quanh mình, {_control.HitPercent:0}% Công Lực, đẩy {_control.PushPixels:0} px, bản thân +{_control.AfterPercent}% tốc chạy {_control.AfterDuration:0.#} giây",
            VariantType.AmAnh => $"{_control.HitPercent}% Công Lực, ngắt chiêu, khóa kỹ năng {_control.ControlDuration:0.##} giây và phá tối đa {_control.MaxMarks} Điện Ấn",
            _ => $"Giảm {_control.AfterPercent}% sát thương nhận trong {_control.ControlDuration} giây, linh thú khiêu khích trong {_control.AfterDuration} giây",
        };
    }
}
