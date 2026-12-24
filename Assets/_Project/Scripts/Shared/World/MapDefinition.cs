using System;

namespace MaPhap.World
{
    [Serializable]
    public sealed class MapDefinition
    {
        public string key, leaderName;
        public bool isHiddenMap;
        public long minPower, maxPower;
        public float safeRadius, aggroRange, leash;

        public bool Allows(long power) => !isHiddenMap || power >= minPower && power <= maxPower;

        public void Validate()
        {
            if (string.IsNullOrEmpty(key) || minPower < 0 || maxPower < minPower ||
                safeRadius <= 0 || aggroRange <= 0 || leash < aggroRange)
                throw new InvalidOperationException("Cấu hình map ẩn không hợp lệ " + key);
        }
    }
}
