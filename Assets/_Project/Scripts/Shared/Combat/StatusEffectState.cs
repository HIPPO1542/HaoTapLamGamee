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

        private float _freezeImmuneUntil, _stunImmuneUntil, _paralyzeImmuneUntil, _rootImmuneUntil;
        // Vừa bị khống chế kiểu khác trong 6 giây thì lần này chỉ còn nửa thời gian.
        private float _chainUntil, _immuneUntil;
        private int _chainCount;
        private float _lockUntil;
        // Read-only effect timers for clients. No expiry or tick is changed by a query.
        public float Remaining(int effect, float now) => Math.Max(0f, (effect switch
        {
            0 => _bleedUntil, 1 => _poisonUntil, 2 => _frozenUntil, 3 => _burnUntil,
            4 => _stunnedUntil, 5 => _paralyzedUntil, 6 => _rootedUntil, 7 => _witherUntil,
            8 => _confusedUntil, 9 => _giapBreakUntil, 10 => _lockUntil,
            11 => IsSlowed(now) ? _slowUntil : 0f, 12 => _attackSlowUntil, 13 => _noFlyUntil,
            _ => 0f
        }) - now);

        public bool SkillsLocked(float now) => now < _lockUntil;
        public bool LockSkills(float duration, float now)
        {
            if (!TryControl(ref _lockImmuneUntil, ref duration, now)) return false;
            _lockUntil = now + duration;
            return true;
        }
        private float _lockImmuneUntil;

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
        private long _burnTickDamage;
        // Choáng → mất bay
        private float _stunnedUntil, _noFlyUntil;
        // Dị Biến: tê liệt → chậm tốc đánh, trói chân, ăn mòn (giảm hồi phục)
        private float _paralyzedUntil, _attackSlowUntil, _rootedUntil, _witherUntil;
        private int _attackSlowPercent, _witherHealPercent;
        // Lĩnh Vực Tâm Linh: hoảng loạn (đi ngược hướng), phá Giáp
        private float _confusedUntil, _giapBreakUntil;
        private int _giapBreakPercent;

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
            if (SkillsLocked(now)) _lockUntil = now;
            else if (IsStunned(now)) _stunnedUntil = _noFlyUntil = now;
            else if (IsFrozen(now)) _frozenUntil = _slowUntil = now;
            else if (IsParalyzed(now)) _paralyzedUntil = _attackSlowUntil = now;
            else if (IsRooted(now)) _rootedUntil = now;
            else if (IsConfused(now)) _confusedUntil = now;
            else if (IsBurning(now)) ClearBurn();
            else if (IsBleeding(now)) _bleedUntil = _bleedNextTick = 0f;
            else if (IsPoisoned(now)) _poisonUntil = 0f;
            else if (IsWithered(now)) _witherUntil = now;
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
            if (!TryControl(ref _freezeImmuneUntil, ref duration, now)) return false;
            _frozenUntil = now + duration;
            _slowUntil = _frozenUntil + Math.Max(0f, slowDuration);
            _slowPercent = Clamp(slowPercent);
            return true;
        }

        public void ApplyBurn(float duration, long tickDamage, float now)
        {
            if (duration <= 0f) return;
            if (!IsBurning(now)) _burnNextTick = now + TickInterval;
            _burnUntil = now + duration;
            _burnTickDamage = Math.Max(0, tickDamage);
        }

        /// <summary>Choáng <paramref name="duration"/> giây, sau đó không bay được trong <paramref name="noFlyDuration"/> giây.</summary>
        public bool ApplyStun(float duration, float noFlyDuration, float now)
        {
            if (!TryControl(ref _stunImmuneUntil, ref duration, now)) return false;
            _stunnedUntil = now + duration;
            _noFlyUntil = _stunnedUntil + Math.Max(0f, noFlyDuration);
            return true;
        }

        /// <summary>Tê liệt: không làm gì được, sau đó chậm tốc đánh một lúc.</summary>
        public bool ApplyParalyze(float duration, int attackSlowPercent, float attackSlowDuration, float now)
        {
            if (!TryControl(ref _paralyzeImmuneUntil, ref duration, now)) return false;
            _paralyzedUntil = now + duration;
            _attackSlowPercent = Clamp(attackSlowPercent);
            _attackSlowUntil = _paralyzedUntil + Math.Max(0f, attackSlowDuration);
            return true;
        }

        /// <summary>Trói chân: không đi lại, vẫn đánh và dùng chiêu được.</summary>
        public bool ApplyRoot(float duration, float now)
        {
            if (!TryControl(ref _rootImmuneUntil, ref duration, now)) return false;
            _rootedUntil = now + duration;
            return true;
        }

        /// <summary>Ăn mòn: giảm hồi phục. Sát thương theo giây do chiêu gây.</summary>
        public void ApplyWither(int healReducePercent, float duration, float now)
        {
            _witherHealPercent = Clamp(healReducePercent);
            _witherUntil = now + duration;
        }

        /// <summary>Hoảng loạn: đi ngược hướng muốn đi.</summary>
        public void ApplyConfuse(float duration, float now) => _confusedUntil = Math.Max(_confusedUntil, now + duration);

        public void ApplyGiapBreak(int percent, float duration, float now)
        {
            _giapBreakPercent = Clamp(percent);
            _giapBreakUntil = now + duration;
        }

        public bool IsConfused(float now) => now < _confusedUntil;
        /// <summary>1 bình thường, -1 khi hoảng loạn.</summary>
        public float MoveDirection(float now) => IsConfused(now) ? -1f : 1f;

        private bool TryControl(ref float immuneUntil, ref float duration, float now)
        {
            if (duration <= 0f || now < immuneUntil || now < _immuneUntil) return false;
            if (now >= _chainUntil) _chainCount = 0;
            if (_chainCount > 0) duration *= _chainCount == 1 ? 0.5f : 0.25f;
            if (++_chainCount == 3)
            {
                _immuneUntil = now + duration + HardControlImmunity / 2f;
                _chainCount = 0;
            }
            immuneUntil = _chainUntil = now + HardControlImmunity;
            return true;
        }

        public bool IsParalyzed(float now) => now < _paralyzedUntil;
        public bool IsRooted(float now) => now < _rootedUntil;
        public bool IsWithered(float now) => now < _witherUntil;
        public bool IsBleeding(float now) => now < _bleedUntil;
        public bool IsPoisoned(float now) => now < _poisonUntil;
        public bool IsFrozen(float now) => now < _frozenUntil;
        public bool IsSlowed(float now) => !IsFrozen(now) && now < _slowUntil && now >= _slowBlockedUntil;
        public bool IsBurning(float now) => now < _burnUntil;
        public bool IsStunned(float now) => now < _stunnedUntil;

        /// <summary>Đi lại, đánh, dùng kỹ năng được không (không bị đóng băng, choáng hay tê liệt).</summary>
        public bool CanAct(float now) => !IsFrozen(now) && !IsStunned(now) && !IsParalyzed(now);
        /// <summary>Đi lại, nhảy, lướt được không (còn bị trói chân thì không).</summary>
        public bool CanMove(float now) => CanAct(now) && !IsRooted(now);
        public bool CanFly(float now) => CanAct(now) && now >= _noFlyUntil;

        public float MoveSpeedMultiplier(float now) => !CanMove(now) ? 0f : IsSlowed(now) ? 1f - _slowPercent / 100f : 1f;
        public float AttackSpeedMultiplier(float now) =>
            Math.Min(IsSlowed(now) ? 1f - _slowPercent / 100f : 1f, now < _attackSlowUntil ? 1f - _attackSlowPercent / 100f : 1f);
        public float CritTakenMultiplier(float now) => IsBleeding(now) ? 1f + _bleedCritTakenPercent / 100f : 1f;
        public int GiapReducePercent(float now)
        {
            int poison = IsPoisoned(now) ? _poisonGiapPercent : 0, broken = now < _giapBreakUntil ? _giapBreakPercent : 0;
            return 100 - (100 - poison) * (100 - broken) / 100;
        }
        public int HealReducePercent(float now) =>
            Math.Max(IsPoisoned(now) ? _poisonHealPercent : 0, IsWithered(now) ? _witherHealPercent : 0);

        /// <summary>Gọi mỗi khung hình: trả về sát thương chảy máu / thiêu đốt tới nhịp.</summary>
        public DotDamage Tick(float now)
        {
            long physical = 0, trueDmg = 0;
            while (_bleedNextTick > 0f && now >= _bleedNextTick && _bleedNextTick <= _bleedUntil + 1e-4f)
            {
                physical += _bleedTickDamage;
                _bleedNextTick += TickInterval;
            }
            while (_burnNextTick > 0f && now >= _burnNextTick && _burnNextTick <= _burnUntil + 1e-4f)
            {
                trueDmg += _burnTickDamage;
                _burnNextTick += TickInterval;
            }
            return new DotDamage(physical, trueDmg);
        }


        /// <summary>Tên các hiệu ứng đang dính, cho giao diện. Rỗng nếu không có.</summary>
        public string Describe(float now)
        {
            string s = "";
            void Add(bool on, string name) { if (on) s += s.Length > 0 ? ", " + name : name; }
            Add(SkillsLocked(now), "Khóa chiêu");
            Add(IsStunned(now), "Choáng");
            Add(IsFrozen(now), "Đóng băng");
            Add(IsParalyzed(now), "Tê liệt");
            Add(IsRooted(now), "Bị trói");
            Add(IsConfused(now), "Hoảng loạn");
            Add(IsSlowed(now), "Bị chậm");
            Add(now < _giapBreakUntil, "Giảm Giáp");
            Add(IsBleeding(now), "Chảy máu");
            Add(IsPoisoned(now), "Trúng độc");
            Add(IsBurning(now), "Thiêu đốt");
            Add(IsWithered(now), "Ăn mòn");
            return s;
        }

        public void Clear()
        {
            _bleedUntil = _poisonUntil = _frozenUntil = _slowUntil = _burnUntil = _stunnedUntil = _noFlyUntil = 0f;
            _freezeImmuneUntil = _stunImmuneUntil = _slowBlockedUntil = 0f;
            _paralyzeImmuneUntil = _rootImmuneUntil = _chainUntil = _immuneUntil = _lockUntil = _lockImmuneUntil = 0f;
            _chainCount = 0;
            _paralyzedUntil = _attackSlowUntil = _rootedUntil = _witherUntil = _confusedUntil = _giapBreakUntil = 0f;
            _bleedNextTick = _burnNextTick = 0f;
        }

        private static int Clamp(int p) => Math.Max(0, Math.Min(100, p));
    }
}
