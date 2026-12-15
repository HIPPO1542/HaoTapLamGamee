using System;

namespace MaPhap.Combat
{
    /// <summary>Sát thương duy trì phải gây trong một khung hình.</summary>
    public readonly struct DotDamage
    {
        /// <summary>Sát thương vật lý (bị Giáp trừ) — chảy máu.</summary>
        public readonly long Physical;
        /// <summary>Sát thương bỏ qua Giáp — thiêu đốt.</summary>
        public readonly long True;

        public DotDamage(long physical, long trueDamage)
        {
            Physical = physical;
            True = trueDamage;
        }
    }

    /// <summary>
    /// Trạng thái hiệu ứng trên một mục tiêu (C# thuần để test, sau này server dùng lại).
    /// Chảy máu, Trúng độc, Đóng băng (rồi chậm), Thiêu đốt, Choáng (rồi mất bay).
    /// Cùng loại không cộng dồn: trúng lại thì làm mới thời gian.
    /// </summary>
    public class StatusEffectState
    {
        public const float TickInterval = 1f;
        /// <summary>Chống khóa chết: sau khi bị đóng băng/choáng, cùng hiệu ứng đó không dính lại trong 6 giây (tính từ lúc dính).</summary>
        public const float HardControlImmunity = 6f;

        private float _freezeImmuneUntil, _stunImmuneUntil;

        // Chảy máu
        private float _bleedUntil, _bleedNextTick;
        private int _bleedCritTakenPercent;
        private long _bleedTickDamage;
        // Trúng độc
        private float _poisonUntil;
        private int _poisonGiapPercent, _poisonHealPercent;
        // Đóng băng → chậm
        private float _frozenUntil, _slowUntil;
        private int _slowPercent;
        private float _slowBlockedUntil;
        // Thiêu đốt
        private float _burnUntil, _burnNextTick;
        private float _burnMaxHpPercent;
        private long _burnBossCap;
        // Choáng → mất bay
        private float _stunnedUntil, _noFlyUntil;

        public void ApplyBleed(float duration, int critTakenPercent, long tickDamage, float now)
        {
            if (duration <= 0f) return;
            if (!IsBleeding(now)) _bleedNextTick = now + TickInterval;
            _bleedUntil = now + duration;
            _bleedCritTakenPercent = Math.Max(0, critTakenPercent);
            _bleedTickDamage = Math.Max(0, tickDamage);
        }

        public void ApplyPoison(float duration, int giapReducePercent, int healReducePercent, float now)
        {
            if (duration <= 0f) return;
            _poisonUntil = now + duration;
            _poisonGiapPercent = Clamp(giapReducePercent);
            _poisonHealPercent = Clamp(healReducePercent);
        }

        /// <summary>Làm chậm nhẹ (Chiêu 1 hệ Thủy). Không cộng dồn: đang chậm mạnh hơn thì bỏ qua.</summary>
        public void ApplySlow(int percent, float duration, float now)
        {
            if (percent <= 0 || duration <= 0f) return;
            if (now < _slowUntil && _slowPercent >= percent) return;
            _slowPercent = Clamp(percent);
            _slowUntil = now + duration;
        }

        /// <summary>Xóa một hiệu ứng xấu, nặng nhất trước. False nếu không có gì để xóa.</summary>
        public bool CleanseOne(float now)
        {
            if (IsStunned(now)) _stunnedUntil = _noFlyUntil = now;
            else if (IsFrozen(now)) _frozenUntil = _slowUntil = now;
            else if (IsBurning(now)) ClearBurn();
            else if (IsBleeding(now)) _bleedUntil = _bleedNextTick = 0f;
            else if (IsPoisoned(now)) _poisonUntil = 0f;
            else if (IsSlowed(now)) ClearSlow();
            else return false;
            return true;
        }

        public void ClearSlow() => _slowUntil = 0f;

        public void ClearBurn() => _burnUntil = _burnNextTick = 0f;

        /// <summary>Miễn làm chậm một lúc (Thủy Lưu Bộ): đang chậm cũng không có tác dụng.</summary>
        public void BlockSlow(float duration, float now) => _slowBlockedUntil = Math.Max(_slowBlockedUntil, now + duration);

        /// <summary>Tê cứng <paramref name="duration"/> giây, sau đó chậm <paramref name="slowPercent"/>% trong <paramref name="slowDuration"/> giây.</summary>
        public bool ApplyFreeze(float duration, int slowPercent, float slowDuration, float now)
        {
            if (duration <= 0f || now < _freezeImmuneUntil) return false;
            _freezeImmuneUntil = now + HardControlImmunity;
            _frozenUntil = now + duration;
            _slowUntil = _frozenUntil + Math.Max(0f, slowDuration);
            _slowPercent = Clamp(slowPercent);
            return true;
        }

        /// <summary>Mỗi giây mất <paramref name="maxHpPercent"/>% máu tối đa; với Boss mỗi giây không quá <paramref name="bossCap"/> (0 = không giới hạn).</summary>
        public void ApplyBurn(float duration, float maxHpPercent, long bossCap, float now)
        {
            if (duration <= 0f) return;
            if (!IsBurning(now)) _burnNextTick = now + TickInterval;
            _burnUntil = now + duration;
            _burnMaxHpPercent = Math.Max(0f, maxHpPercent);
            _burnBossCap = Math.Max(0, bossCap);
        }

        /// <summary>Choáng <paramref name="duration"/> giây, sau đó không bay được trong <paramref name="noFlyDuration"/> giây.</summary>
        public bool ApplyStun(float duration, float noFlyDuration, float now)
        {
            if (duration <= 0f || now < _stunImmuneUntil) return false;
            _stunImmuneUntil = now + HardControlImmunity;
            _stunnedUntil = now + duration;
            _noFlyUntil = _stunnedUntil + Math.Max(0f, noFlyDuration);
            return true;
        }

        public bool IsBleeding(float now) => now < _bleedUntil;
        public bool IsPoisoned(float now) => now < _poisonUntil;
        public bool IsFrozen(float now) => now < _frozenUntil;
        public bool IsSlowed(float now) => !IsFrozen(now) && now < _slowUntil && now >= _slowBlockedUntil;
        public bool IsBurning(float now) => now < _burnUntil;
        public bool IsStunned(float now) => now < _stunnedUntil;

        /// <summary>Đi lại, đánh, dùng kỹ năng được không (không bị đóng băng hay choáng).</summary>
        public bool CanAct(float now) => !IsFrozen(now) && !IsStunned(now);
        public bool CanFly(float now) => CanAct(now) && now >= _noFlyUntil;

        public float MoveSpeedMultiplier(float now) => !CanAct(now) ? 0f : IsSlowed(now) ? 1f - _slowPercent / 100f : 1f;
        public float AttackSpeedMultiplier(float now) => IsSlowed(now) ? 1f - _slowPercent / 100f : 1f;
        public float CritTakenMultiplier(float now) => IsBleeding(now) ? 1f + _bleedCritTakenPercent / 100f : 1f;
        public int GiapReducePercent(float now) => IsPoisoned(now) ? _poisonGiapPercent : 0;
        public int HealReducePercent(float now) => IsPoisoned(now) ? _poisonHealPercent : 0;

        /// <summary>Gọi mỗi khung hình: trả về sát thương chảy máu / thiêu đốt tới nhịp.</summary>
        public DotDamage Tick(float now, long targetMaxHp, bool targetIsBoss)
        {
            long physical = 0, trueDmg = 0;
            while (_bleedNextTick > 0f && now >= _bleedNextTick && _bleedNextTick <= _bleedUntil + 1e-4f)
            {
                physical += _bleedTickDamage;
                _bleedNextTick += TickInterval;
            }
            while (_burnNextTick > 0f && now >= _burnNextTick && _burnNextTick <= _burnUntil + 1e-4f)
            {
                trueDmg += BurnTickDamage(targetMaxHp, _burnMaxHpPercent, targetIsBoss, _burnBossCap);
                _burnNextTick += TickInterval;
            }
            return new DotDamage(physical, trueDmg);
        }

        public static long BurnTickDamage(long maxHp, float percent, bool isBoss, long bossCap)
        {
            if (maxHp <= 0 || percent <= 0f) return 0;
            long dmg = Math.Max(1, (long)Math.Round(maxHp * percent / 100.0));
            if (isBoss && bossCap > 0) dmg = Math.Min(dmg, bossCap);
            return dmg;
        }

        /// <summary>Tên các hiệu ứng đang dính, cho giao diện. Rỗng nếu không có.</summary>
        public string Describe(float now)
        {
            string s = "";
            void Add(bool on, string name) { if (on) s += s.Length > 0 ? ", " + name : name; }
            Add(IsStunned(now), "Choáng");
            Add(IsFrozen(now), "Đóng băng");
            Add(IsSlowed(now), "Bị chậm");
            Add(IsBleeding(now), "Chảy máu");
            Add(IsPoisoned(now), "Trúng độc");
            Add(IsBurning(now), "Thiêu đốt");
            return s;
        }

        public void Clear()
        {
            _bleedUntil = _poisonUntil = _frozenUntil = _slowUntil = _burnUntil = _stunnedUntil = _noFlyUntil = 0f;
            _freezeImmuneUntil = _stunImmuneUntil = _slowBlockedUntil = 0f;
            _bleedNextTick = _burnNextTick = 0f;
        }

        private static int Clamp(int p) => Math.Max(0, Math.Min(100, p));
    }
}
