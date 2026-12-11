using System;
using UnityEngine;

namespace MaPhap.Stats
{
    public enum StatType
    {
        Hp,
        Ki,
        CongLuc,
        Giap,
        ChiMang,
    }

    /// <summary>Chỉ số gốc ban đầu và tốc độ hồi. Số liệu tạm cho bản chơi thử.</summary>
    [Serializable]
    public struct StatSettings
    {
        [Tooltip("HP gốc ban đầu")] public long BaseHp;
        [Tooltip("KI gốc ban đầu")] public long BaseKi;
        [Tooltip("Công Lực gốc ban đầu")] public long BaseCongLuc;
        [Tooltip("Giáp gốc ban đầu (trừ thẳng vào sát thương nhận)")] public long BaseGiap;
        [Tooltip("Chí Mạng gốc ban đầu (%)")] public long BaseChiMang;
        [Tooltip("Số giây không đánh/không trúng đòn thì bắt đầu hồi HP, KI")] public float RegenDelay;
        [Tooltip("% HP tối đa hồi mỗi giây khi được hồi")] public float HpRegenPercentPerSecond;
        [Tooltip("% KI tối đa hồi mỗi giây khi được hồi")] public float KiRegenPercentPerSecond;

        public static StatSettings Default => new StatSettings
        {
            BaseHp = 200,
            BaseKi = 100,
            BaseCongLuc = 10,
            BaseGiap = 0,
            BaseChiMang = 0,
            RegenDelay = 3f,
            HpRegenPercentPerSecond = 1f,
            KiRegenPercentPerSecond = 2f,
        };
    }

    /// <summary>Giá Tinh Năng cho mỗi lần cộng chỉ số. Chỉ số gốc càng cao càng đắt.</summary>
    [Serializable]
    public struct UpgradeCostSettings
    {
        [Tooltip("HP/KI: mỗi lần +20, giá = chỉ số gốc hiện tại + giá trị này")] public long HpKiCostOffset;
        [Tooltip("Công Lực: mỗi lần +1, giá = Công Lực gốc × hệ số này")] public long CongLucCostMultiplier;
        [Tooltip("Giáp: mỗi lần +1, giá = giá cơ bản + Giáp gốc × giá mỗi điểm")] public long GiapCostBase;
        public long GiapCostPerPoint;
        [Tooltip("Chí Mạng: mỗi lần +1%, giá = giá cơ bản × (hệ số tăng ^ Chí Mạng gốc)")] public long ChiMangCostBase;
        public long ChiMangCostGrowth;

        public static UpgradeCostSettings Default => new UpgradeCostSettings
        {
            HpKiCostOffset = 1000,
            CongLucCostMultiplier = 100,
            GiapCostBase = 500_000,
            GiapCostPerPoint = 100_000,
            ChiMangCostBase = 50_000_000,
            ChiMangCostGrowth = 5,
        };
    }

    /// <summary>Giới hạn chỉ số gốc ở một mốc (khởi đầu, đột phá 2, đột phá 3).</summary>
    [Serializable]
    public struct StatCaps
    {
        public long MaxHp;
        public long MaxKi;
        public long MaxCongLuc;
        public long MaxGiap;
        public long MaxChiMang;

        public long Get(StatType type) => type switch
        {
            StatType.Hp => MaxHp,
            StatType.Ki => MaxKi,
            StatType.CongLuc => MaxCongLuc,
            StatType.Giap => MaxGiap,
            _ => MaxChiMang,
        };

        /// <summary>[TẠM] Giới hạn từng mốc: [0] khởi đầu, [1] đột phá 2, [2] đột phá 3.</summary>
        public static StatCaps[] DefaultTiers => new[]
        {
            new StatCaps { MaxHp = 20_000, MaxKi = 20_000, MaxCongLuc = 1_000, MaxGiap = 100, MaxChiMang = 5 },
            new StatCaps { MaxHp = 200_000, MaxKi = 200_000, MaxCongLuc = 10_000, MaxGiap = 500, MaxChiMang = 8 },
            new StatCaps { MaxHp = 1_000_000, MaxKi = 1_000_000, MaxCongLuc = 50_000, MaxGiap = 1_500, MaxChiMang = 10 },
        };
    }
}
