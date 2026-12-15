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
        [Header("Không Gian")]
        [Tooltip("Địch trong vùng không lướt được")] public bool BlocksDash;
        [Tooltip("% giảm sát thương đạn của địch bay qua vùng")] public int ProjectileReducePercent;
        [Tooltip("% tốc độ hồi chiêu của chủ")] public int CooldownSpeedPercent;
        [Header("Tâm Linh")]
        [Tooltip("Đảo hướng di chuyển trong mấy giây đầu")] public float ReverseDuration;
        [Tooltip("% giảm Giáp của địch")] public int GiapReducePercent;
        [Tooltip("% KI tối đa địch mất mỗi giây")] public float KiDrainPercent;
        [Tooltip("Boss chịu bao nhiêu % hiệu ứng")] public int BossEffectPercent;
        [Header("Quang")]
        [Tooltip("% HP tối đa hồi cho phe mình mỗi giây")] public float HealPercent;
        [Tooltip("Mỗi mấy giây xóa 1 hiệu ứng xấu cho phe mình")] public int CleanseEvery;
        [Tooltip("% Công Lực mỗi giây, bỏ qua Giáp")] public float TrueDamagePercent;
    }

    /// <summary>Dữ liệu một Lĩnh Vực. Asset trong Data/Domains.</summary>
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
        public Sprite White => _white;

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
            return head + _type switch
            {
                DomainType.KhongGian => $"địch không lướt được, đạn của địch yếu đi {_trait.ProjectileReducePercent}%, mình hồi chiêu nhanh hơn {_trait.CooldownSpeedPercent}%",
                DomainType.TamLinh => $"địch đi ngược hướng {_trait.ReverseDuration:0.#} giây đầu, giảm {_trait.GiapReducePercent}% Giáp, mất {_trait.KiDrainPercent:0.#}% KI mỗi giây (Boss chịu {_trait.BossEffectPercent}%)",
                _ => $"phe mình hồi {_trait.HealPercent:0.#}% HP mỗi giây, mỗi {_trait.CleanseEvery} giây xóa 1 hiệu ứng xấu; quái và hệ Ám Ảnh chịu {_trait.TrueDamagePercent:0}% Công Lực mỗi giây, bỏ qua Giáp",
            };
        }
    }
}
