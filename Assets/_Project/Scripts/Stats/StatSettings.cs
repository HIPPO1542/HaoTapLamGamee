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

    /// <summary>Chỉ số gốc ban đầu (Hào duyệt: HP 200, KI 100, Công Lực 10). HP/KI chỉ hồi bằng vật phẩm.</summary>
    [Serializable]
    public struct StatSettings
    {
        [Tooltip("HP gốc ban đầu")] public long BaseHp;
        [Tooltip("KI gốc ban đầu")] public long BaseKi;
        [Tooltip("Công Lực gốc ban đầu")] public long BaseCongLuc;
        [Tooltip("Giáp gốc ban đầu (trừ thẳng vào sát thương nhận)")] public long BaseGiap;
        [Tooltip("Chí Mạng gốc ban đầu (%)")] public long BaseChiMang;

        public static StatSettings Default => new StatSettings
        {
            BaseHp = 200,
            BaseKi = 100,
            BaseCongLuc = 10,
            BaseGiap = 0,
            BaseChiMang = 0,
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

    /// <summary>Giới hạn chỉ số gốc ở một mốc (khởi đầu, Đột phá lần 1, Đột phá lần 2).</summary>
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

        /// <summary>Giới hạn chỉ số gốc Hào chốt 2026-12-11 (docs/TRAN_CHI_SO.md): [0] khởi đầu, [1] Đột phá lần 1, [2] Đột phá lần 2.</summary>
        public static StatCaps[] DefaultTiers => new[]
        {
            new StatCaps { MaxHp = 60_000, MaxKi = 60_000, MaxCongLuc = 2_500, MaxGiap = 50, MaxChiMang = 2 },
            new StatCaps { MaxHp = 200_000, MaxKi = 200_000, MaxCongLuc = 9_000, MaxGiap = 150, MaxChiMang = 3 },
            new StatCaps { MaxHp = 500_000, MaxKi = 500_000, MaxCongLuc = 25_000, MaxGiap = 300, MaxChiMang = 4 },
        };
    }
}
