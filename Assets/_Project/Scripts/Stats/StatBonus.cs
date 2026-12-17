using System;
using UnityEngine;

namespace MaPhap.Stats
{
    /// <summary>
    /// Chỉ số cộng thêm (theo hệ nguyên tố; sau này trang bị dùng chung).
    /// HP/KI/Công Lực/Giáp cộng theo % chỉ số gốc; Chí Mạng cộng thẳng điểm %.
    /// </summary>
    [Serializable]
    public struct StatBonus
    {
        [Tooltip("% HP gốc")] public int HpPercent;
        [Tooltip("% KI gốc")] public int KiPercent;
        [Tooltip("% Công Lực gốc")] public int CongLucPercent;
        [Tooltip("% Giáp gốc")] public int GiapPercent;
        [Tooltip("Điểm Chí Mạng cộng thẳng (3 = +3%)")] public float ChiMangFlat;
        [Tooltip("% sát thương gây ra (mọi kỹ năng)")] public float DamagePercent;

        public static readonly StatBonus None = default;

        public StatBonus(int hpPercent, int kiPercent, int congLucPercent, int giapPercent, float chiMangFlat, float damagePercent = 0)
        {
            DamagePercent = damagePercent;
            HpPercent = hpPercent;
            KiPercent = kiPercent;
            CongLucPercent = congLucPercent;
            GiapPercent = giapPercent;
            ChiMangFlat = chiMangFlat;
        }

        public static StatBonus operator +(in StatBonus a, in StatBonus b) => new StatBonus(a.HpPercent + b.HpPercent, a.KiPercent + b.KiPercent,
            a.CongLucPercent + b.CongLucPercent, a.GiapPercent + b.GiapPercent, a.ChiMangFlat + b.ChiMangFlat, a.DamagePercent + b.DamagePercent);

        /// <summary>base × (100 + %) / 100, làm tròn.</summary>
        public static long ApplyPercent(long baseValue, int percent)
        {
            if (percent == 0) return baseValue;
            long v = (baseValue * (100 + percent) + 50) / 100;
            return Math.Max(0, v);
        }

        /// <summary>Mô tả ngắn để hiện trên giao diện, ví dụ "+10% KI, +3% Chí Mạng".</summary>
        public string Describe()
        {
            var parts = new System.Collections.Generic.List<string>();
            if (DamagePercent != 0) parts.Add($"{Sign(DamagePercent)}% sát thương");
            if (HpPercent != 0) parts.Add($"{Sign(HpPercent)}% HP");
            if (KiPercent != 0) parts.Add($"{Sign(KiPercent)}% KI");
            if (CongLucPercent != 0) parts.Add($"{Sign(CongLucPercent)}% Công Lực");
            if (GiapPercent != 0) parts.Add($"{Sign(GiapPercent)}% Giáp");
            if (ChiMangFlat != 0) parts.Add($"{Sign(ChiMangFlat)}% Chí Mạng");
            return parts.Count == 0 ? "Không" : string.Join(", ", parts);
        }

        private static string Sign(float v) => v.ToString("+0.##;-0.##;0");
    }
}
