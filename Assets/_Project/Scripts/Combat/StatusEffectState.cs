using System;

namespace MaPhap.Combat
{
    /// <summary>
    /// Trạng thái hiệu ứng trên một mục tiêu (C# thuần để test, sau này server dùng lại):
    /// Đốt (sát thương theo thời gian), Làm chậm (giảm tốc chạy), Làm yếu (giảm sát thương gây ra).
    /// Không cộng dồn: hiệu ứng mới cùng loại thay hiệu ứng cũ nếu mạnh hơn hoặc làm mới thời gian.
    /// </summary>
    public class StatusEffectState
    {
        public const float BurnTickInterval = 1f;

        private long _burnRemaining;
        private int _burnTicksLeft;
        private float _nextBurnTick;

        private int _slowPercent;
        private float _slowUntil;
        private int _weakenPercent;
        private float _weakenUntil;

        public bool Burning => _burnTicksLeft > 0;
        public long BurnRemaining => _burnRemaining;

        /// <summary>Đốt: tổng <paramref name="totalDamage"/> chia đều mỗi 1 giây trong <paramref name="duration"/> giây. Thay lần đốt cũ.</summary>
        public void ApplyBurn(long totalDamage, float duration, float now)
        {
            if (totalDamage <= 0 || duration <= 0f) return;
            _burnRemaining = totalDamage;
            _burnTicksLeft = Math.Max(1, (int)Math.Round(duration / BurnTickInterval));
            _nextBurnTick = now + BurnTickInterval;
        }

        public void ApplySlow(int percent, float duration, float now)
        {
            if (percent <= 0 || duration <= 0f) return;
            if (!IsSlowed(now) || percent >= _slowPercent) _slowPercent = Math.Min(90, percent);
            _slowUntil = Math.Max(_slowUntil, now + duration);
        }

        public void ApplyWeaken(int percent, float duration, float now)
        {
            if (percent <= 0 || duration <= 0f) return;
            if (!IsWeakened(now) || percent >= _weakenPercent) _weakenPercent = Math.Min(90, percent);
            _weakenUntil = Math.Max(_weakenUntil, now + duration);
        }

        public bool IsSlowed(float now) => now < _slowUntil;
        public bool IsWeakened(float now) => now < _weakenUntil;

        /// <summary>Hệ số tốc chạy (1 = bình thường, 0,7 = chậm 30%). Quái và nhân vật đọc khi di chuyển.</summary>
        public float MoveSpeedMultiplier(float now) => IsSlowed(now) ? 1f - _slowPercent / 100f : 1f;

        /// <summary>Hệ số sát thương gây ra (1 = bình thường, 0,85 = yếu 15%).</summary>
        public float OutgoingDamageMultiplier(float now) => IsWeakened(now) ? 1f - _weakenPercent / 100f : 1f;

        /// <summary>Gọi mỗi khung hình; trả về sát thương đốt phải gây ở thời điểm này (0 nếu chưa tới nhịp).</summary>
        public long TickBurn(float now)
        {
            long dealt = 0;
            while (_burnTicksLeft > 0 && now >= _nextBurnTick)
            {
                long tick = _burnRemaining / _burnTicksLeft;
                if (_burnTicksLeft == 1) tick = _burnRemaining;
                _burnRemaining -= tick;
                _burnTicksLeft--;
                _nextBurnTick += BurnTickInterval;
                dealt += tick;
            }
            return dealt;
        }

        public void Clear()
        {
            _burnRemaining = 0;
            _burnTicksLeft = 0;
            _slowUntil = 0f;
            _weakenUntil = 0f;
        }
    }
}
