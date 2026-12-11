using System;

namespace MaPhap.Stats
{
    /// <summary>
    /// Chỉ số đang chạy của một nhân vật: HP, KI, Công Lực, Giáp và hồi KI.
    /// Lớp C# thuần (không MonoBehaviour) để test được và sau này server dùng lại.
    /// Dùng long vì chỉ số sẽ rất lớn khi đột phá.
    /// </summary>
    public class CharacterStats
    {
        public long MaxHp { get; private set; }
        public long MaxKi { get; private set; }
        public long CongLuc { get; private set; }
        public long Giap { get; private set; }
        public long Hp { get; private set; }
        public long Ki { get; private set; }
        public float KiRegenPerSecond { get; private set; }
        public float KiRegenDelay { get; private set; }
        public bool IsDead => Hp <= 0;

        /// <summary>(hiện tại, tối đa)</summary>
        public event Action<long, long> HpChanged;
        public event Action<long, long> KiChanged;
        public event Action Died;

        private double _kiRegenRemainder;
        private float _regenCooldown;

        public CharacterStats(in StatSettings s)
        {
            MaxHp = Math.Max(1, s.MaxHp);
            MaxKi = Math.Max(0, s.MaxKi);
            CongLuc = Math.Max(0, s.CongLuc);
            Giap = Math.Max(0, s.Giap);
            KiRegenPerSecond = Math.Max(0f, s.KiRegenPerSecond);
            KiRegenDelay = Math.Max(0f, s.KiRegenDelay);
            Hp = MaxHp;
            Ki = MaxKi;
        }

        /// <summary>
        /// [TẠM] Công thức giảm sát thương bằng Giáp: dmg * 100 / (100 + Giáp), tối thiểu 1.
        /// Chưa chốt trong thiết kế; sẽ chuyển lên server ở giai đoạn online.
        /// </summary>
        public static long ApplyArmor(long rawDamage, long giap)
        {
            if (rawDamage <= 0) return 0;
            long reduced = (long)Math.Round(rawDamage * 100.0 / (100.0 + Math.Max(0, giap)));
            return Math.Max(1, reduced);
        }

        /// <summary>Trừ KI nếu đủ. Trả false và không trừ nếu thiếu.</summary>
        public bool TrySpendKi(long amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDead || Ki < amount) return false;
            if (amount == 0) return true;
            Ki -= amount;
            _regenCooldown = KiRegenDelay;
            _kiRegenRemainder = 0;
            KiChanged?.Invoke(Ki, MaxKi);
            return true;
        }

        /// <summary>Nhận sát thương thô; Giáp được tính ở đây. Trả về sát thương thực nhận.</summary>
        public long TakeDamage(long rawDamage)
        {
            if (IsDead || rawDamage <= 0) return 0;
            long dmg = Math.Min(Hp, ApplyArmor(rawDamage, Giap));
            Hp -= dmg;
            HpChanged?.Invoke(Hp, MaxHp);
            if (Hp == 0) Died?.Invoke();
            return dmg;
        }

        public void Heal(long amount)
        {
            if (IsDead || amount <= 0 || Hp == MaxHp) return;
            Hp = Math.Min(MaxHp, Hp + amount);
            HpChanged?.Invoke(Hp, MaxHp);
        }

        public void RestoreKi(long amount)
        {
            if (IsDead || amount <= 0 || Ki == MaxKi) return;
            Ki = Math.Min(MaxKi, Ki + amount);
            KiChanged?.Invoke(Ki, MaxKi);
        }

        /// <summary>Hồi đầy HP và KI (dùng khi hồi sinh).</summary>
        public void RestoreAll()
        {
            Hp = MaxHp;
            Ki = MaxKi;
            _kiRegenRemainder = 0;
            _regenCooldown = 0;
            HpChanged?.Invoke(Hp, MaxHp);
            KiChanged?.Invoke(Ki, MaxKi);
        }

        /// <summary>Gọi mỗi frame để hồi KI theo thời gian.</summary>
        public void Tick(float deltaTime)
        {
            if (IsDead || deltaTime <= 0f) return;
            if (_regenCooldown > 0f)
            {
                _regenCooldown -= deltaTime;
                if (_regenCooldown > 0f) return;
                deltaTime = -_regenCooldown; // phần thời gian còn dư sau khi hết chờ
                _regenCooldown = 0f;
            }
            if (Ki >= MaxKi) { _kiRegenRemainder = 0; return; }

            _kiRegenRemainder += KiRegenPerSecond * deltaTime;
            long whole = (long)Math.Floor(_kiRegenRemainder + 1e-6); // bù sai số float khi cộng dồn
            if (whole <= 0) return;
            _kiRegenRemainder -= whole;
            RestoreKi(whole);
        }
    }
}
