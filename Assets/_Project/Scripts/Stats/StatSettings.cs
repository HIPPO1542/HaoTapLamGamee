using System;
using UnityEngine;

namespace MaPhap.Stats
{
    /// <summary>Chỉ số gốc của nhân vật/quái. Số liệu tạm cho bản chơi thử.</summary>
    [Serializable]
    public struct StatSettings
    {
        [Tooltip("HP tối đa")] public long MaxHp;
        [Tooltip("KI tối đa")] public long MaxKi;
        [Tooltip("Công Lực: sức tấn công gốc")] public long CongLuc;
        [Tooltip("Giáp: giảm sát thương nhận vào")] public long Giap;
        [Tooltip("KI hồi mỗi giây")] public float KiRegenPerSecond;
        [Tooltip("Số giây chờ sau khi tiêu KI rồi mới hồi")] public float KiRegenDelay;

        public static StatSettings Default => new StatSettings
        {
            MaxHp = 100,
            MaxKi = 50,
            CongLuc = 10,
            Giap = 2,
            KiRegenPerSecond = 5f,
            KiRegenDelay = 0.5f,
        };
    }
}
