using System;
using MaPhap.Stats;
using UnityEngine;
using Random = System.Random;

namespace MaPhap.Enemies
{
    public enum EnemyState
    {
        Patrol,
        Chase,
        Return,
        Dead,
    }

    /// <summary>Luật quái (C# thuần để test, sau này server dùng lại).</summary>
    public static class EnemyRules
    {
        /// <summary>Tốc độ ngang ở bước kế tiếp: lấy đà, hãm lại, quay đầu thì gắt gấp đôi.</summary>
        public static float NextSpeed(float now, float want, float accel, float brake, float dt)
        {
            float rate = Mathf.Abs(want) < Mathf.Abs(now) || want * now < 0f ? brake : accel;
            if (want * now < 0f) rate *= 2f;
            return Mathf.MoveTowards(now, want, rate * dt);
        }

        /// <summary>Tốc độ để dừng êm đúng chỗ, không vượt qua rồi giật lùi.</summary>
        public static float ArriveSpeed(float distance, float speed, float brake, float dt) =>
            Mathf.Min(speed, Mathf.Sqrt(2f * brake * Mathf.Max(0f, distance)), Mathf.Max(0f, distance) / dt);

        /// <summary>
        /// Trạng thái kế tiếp. Quái thường bị động: chỉ khi bị đánh mới vào Chase (EnemyController đặt),
        /// mục tiêu chết hoặc đi xa thì bỏ đuổi, về chỗ cũ.
        /// </summary>
        public static EnemyState Next(EnemyState current, bool targetAlive, float targetFromHome, float selfFromHome, float leash)
        {
            switch (current)
            {
                case EnemyState.Chase:
                    return targetAlive && targetFromHome <= leash ? EnemyState.Chase : EnemyState.Return;
                case EnemyState.Return:
                    return selfFromHome <= 0.15f ? EnemyState.Patrol : EnemyState.Return;
                default:
                    return current;
            }
        }

        /// <summary>Số nguyên ngẫu nhiên trong [min, max], gồm cả hai đầu.</summary>
        public static long Range(long min, long max, Random rng) =>
            max <= min ? min : min + (long)(rng.NextDouble() * (max - min + 1));

        public static bool Chance(float percent, Random rng) => percent > 0f && rng.NextDouble() * 100.0 < percent;

        /// <summary>Chỉ số một con quái mới. Siêu Quái: HP nhân thêm, các chỉ số khác giữ nguyên.</summary>
        public static StatSettings RollStats(EnemyDefinition d, bool isSuper, Random rng) => new StatSettings
        {
            BaseHp = Range(d.HpMin, d.HpMax, rng) * (isSuper ? Math.Max(1, d.SuperHpMultiplier) : 1),
            BaseKi = 0,
            BaseCongLuc = Range(d.CongLucMin, d.CongLucMax, rng),
            BaseGiap = d.Giap,
            BaseChiMang = 0,
        };

        /// <summary>Vàng rơi của một con, 0 nếu không rơi.</summary>
        public static long RollGold(EnemyDefinition d, Random rng) =>
            Chance(d.GoldChance, rng) ? Range(d.GoldMin, d.GoldMax, rng) : 0;
    }
}
