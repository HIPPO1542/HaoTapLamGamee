using System;
using UnityEngine;

namespace MaPhap.Elements
{
    public enum DomainType
    {
        KhongGian = 0,
        TamLinh = 1,
        Quang = 2,
    }

    /// <summary>Ô 8 (Lĩnh Vực), số cấp 1. Trường nào để 0 thì không có tác dụng.</summary>
    [Serializable]
    public struct DomainTrait
    {
        public string Name;
        [Tooltip("Pixel")] public float RadiusPixels;
        [Tooltip("Giây")] public float Duration;
        [Tooltip("Vận chiêu, giây. Bị khống chế lúc đang vận thì hỏng chiêu")] public float CastTime;
        public int DamageCutPercent;
        public int SlowPercent;
        public float StunSeconds;
        public int DrainCurrentPercent;
        public int BossEffectPercent;
    }

    [CreateAssetMenu(menuName = "MaPhap/Domain Definition", fileName = "Domain")]
    public class DomainDefinition : ScriptableObject
    {
        [SerializeField] private DomainType _type;
        [SerializeField] private string _displayName;
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private DomainTrait _trait;

        [Header("Hình (hình tạm, thay được)")]
        [SerializeField] private Sprite _icon;
        [Tooltip("Hình vùng, được tô màu Lĩnh Vực")]
        [SerializeField] private Sprite _fx;
        [Tooltip("Vật chủ khổng lồ sau lưng, hai khung cuối lặp")]
        [SerializeField] private Sprite[] _coreFrames = new Sprite[0];
        [Tooltip("Năng lượng trồi dọc mặt đất, báo phạm vi")]
        [SerializeField] private Sprite[] _edgeFrames = new Sprite[0];
        [Tooltip("Linh thể từ cấp 5: 2 khung trồi lên, 2 khung đứng, 1 khung tan")]
        [SerializeField] private Sprite[] _spirit = new Sprite[0];
        [Tooltip("Ô trắng để phủ tối và lóe sáng")]
        [SerializeField] private Sprite _white;

        public DomainType Type => _type;
        public string DisplayName => _displayName;
        public Color Color => _color;
        public DomainTrait Trait => _trait;
        public Sprite Icon => _icon;
        public Sprite Fx => _fx;
        public Sprite[] CoreFrames => _coreFrames;
        public Sprite[] EdgeFrames => _edgeFrames;
        public Sprite[] Spirit => _spirit;
        public Sprite White => _white;

        /// <summary>Tool Editor gán linh thể cấp cao.</summary>
        public void SetupSpirit(Sprite[] spirit) => _spirit = spirit;

        /// <summary>Tool Editor gán hình.</summary>
        public void SetupStage(Sprite[] core, Sprite[] edge, Sprite white)
        {
            _coreFrames = core;
            _edgeFrames = edge;
            _white = white;
        }

        /// <summary>Tool Editor gán dữ liệu khi tạo asset.</summary>
        public void Setup(DomainType type, string displayName, Color color, in DomainTrait trait, Sprite icon, Sprite fx)
        {
            _type = type;
            _displayName = displayName;
            _color = color;
            _trait = trait;
            _icon = icon;
            _fx = fx;
        }

        public string Describe()
        {
            string head = $"vận {_trait.CastTime:0.#} giây, vùng {_trait.RadiusPixels:0} px trong {_trait.Duration:0.#} giây: ";
            string effect = _type switch
            {
                DomainType.KhongGian => $"địch giảm {_trait.DamageCutPercent}% sát thương gây ra và {_trait.SlowPercent}% tốc chạy trong vùng",
                DomainType.TamLinh => $"choáng {_trait.StunSeconds:0.#} giây khi vào lần đầu",
                _ => $"mất {_trait.DrainCurrentPercent}% HP và KI hiện có khi vào lần đầu, còn ít nhất 1 HP",
            };
            return head + effect + $". Boss chịu {_trait.BossEffectPercent}% hiệu lực.";
        }
    }
}
