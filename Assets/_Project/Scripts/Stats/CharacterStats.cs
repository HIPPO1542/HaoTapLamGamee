using System;

namespace MaPhap.Stats
{
    /// <summary>
    /// Chỉ số đang chạy của một nhân vật (cơ chế kiểu MMORPG chibi cổ điển, tên gọi riêng của game):
    /// - Đánh quái nhận Tinh Lực (chỉ tăng, dùng cho đột phá) và Tinh Năng (tiêu để cộng chỉ số).
    /// - Cộng chỉ số gốc bằng Tinh Năng, giá tăng dần, có giới hạn theo mốc đột phá.
    /// - Giáp trừ thẳng sát thương nhận. HP/KI tự hồi sau một lúc không giao chiến.
    /// Lớp C# thuần để test được và sau này server dùng lại. Dùng long vì số sẽ rất lớn.
    /// </summary>
    public class CharacterStats
    {
        private readonly UpgradeCostSettings _costs;
        private readonly StatCaps[] _capsByTier;
        private readonly float _regenDelay;
        private readonly float _hpRegenPercent;
        private readonly float _kiRegenPercent;

        private double _hpRegenRemainder;
        private double _kiRegenRemainder;
        private float _sinceCombat;

        // Chỉ số gốc (sau này trang bị cộng thêm ở lớp khác)
        public long MaxHp { get; private set; }
        public long MaxKi { get; private set; }
        public long CongLuc { get; private set; }
        public long Giap { get; private set; }
        public long ChiMang { get; private set; }

        public long Hp { get; private set; }
        public long Ki { get; private set; }
        public long TinhLuc { get; private set; }
        public long TinhNang { get; private set; }

        /// <summary>0 = khởi đầu, 1 = đã đột phá 2, 2 = đã đột phá 3.</summary>
        public int CapTier { get; private set; }

        public float RegenDelay => _regenDelay;
        public bool IsDead => Hp <= 0;

        /// <summary>(hiện tại, tối đa)</summary>
        public event Action<long, long> HpChanged;
        public event Action<long, long> KiChanged;
        /// <summary>(Tinh Lực, Tinh Năng)</summary>
        public event Action<long, long> TinhChanged;
        public event Action<StatType> StatUpgraded;
        public event Action Died;

        public CharacterStats(in StatSettings s) : this(s, UpgradeCostSettings.Default, StatCaps.DefaultTiers) { }

        public CharacterStats(in StatSettings s, in UpgradeCostSettings costs, StatCaps[] capsByTier)
        {
            MaxHp = Math.Max(1, s.BaseHp);
            MaxKi = Math.Max(0, s.BaseKi);
            CongLuc = Math.Max(0, s.BaseCongLuc);
            Giap = Math.Max(0, s.BaseGiap);
            ChiMang = Math.Max(0, s.BaseChiMang);
            _regenDelay = Math.Max(0f, s.RegenDelay);
            _hpRegenPercent = Math.Max(0f, s.HpRegenPercentPerSecond);
            _kiRegenPercent = Math.Max(0f, s.KiRegenPercentPerSecond);
            _costs = costs;
            _capsByTier = capsByTier != null && capsByTier.Length > 0 ? capsByTier : StatCaps.DefaultTiers;
            Hp = MaxHp;
            Ki = MaxKi;
        }

        public long GetBase(StatType type) => type switch
        {
            StatType.Hp => MaxHp,
            StatType.Ki => MaxKi,
            StatType.CongLuc => CongLuc,
            StatType.Giap => Giap,
            _ => ChiMang,
        };

        public StatCaps CurrentCaps => _capsByTier[Math.Min(CapTier, _capsByTier.Length - 1)];

        // ---------- Tinh Lực / Tinh Năng ----------

        /// <summary>Nhận Tinh Lực và Tinh Năng (bằng nhau), ví dụ theo sát thương gây lên quái.</summary>
        public void GainTinh(long amount)
        {
            if (amount <= 0) return;
            TinhLuc = SatAdd(TinhLuc, amount);
            TinhNang = SatAdd(TinhNang, amount);
            TinhChanged?.Invoke(TinhLuc, TinhNang);
        }

        /// <summary>Mở giới hạn chỉ số lên mốc mới (gọi khi đột phá).</summary>
        public void SetCapTier(int tier) => CapTier = Math.Max(0, Math.Min(tier, _capsByTier.Length - 1));

        // ---------- Cộng chỉ số ----------

        /// <summary>Giá Tinh Năng để cộng <paramref name="count"/> lần.</summary>
        public long GetUpgradeCost(StatType type, int count = 1) =>
            StatUpgradeRules.CostMany(type, GetBase(type), count, _costs);

        /// <summary>Có cộng được không: còn dưới giới hạn mốc và đủ Tinh Năng.</summary>
        public bool CanUpgrade(StatType type, int count = 1)
        {
            if (count <= 0) return false;
            long after = GetBase(type) + StatUpgradeRules.Step(type) * count;
            if (after > CurrentCaps.Get(type)) return false;
            return TinhNang >= GetUpgradeCost(type, count);
        }

        /// <summary>Cộng chỉ số gốc <paramref name="count"/> lần (x1, x10, x100). Không đủ thì không cộng gì.</summary>
        public bool TryUpgrade(StatType type, int count = 1)
        {
            if (!CanUpgrade(type, count)) return false;
            TinhNang -= GetUpgradeCost(type, count);
            long add = StatUpgradeRules.Step(type) * count;
            switch (type)
            {
                case StatType.Hp:
                    MaxHp += add;
                    if (!IsDead) Hp += add;
                    HpChanged?.Invoke(Hp, MaxHp);
                    break;
                case StatType.Ki:
                    MaxKi += add;
                    if (!IsDead) Ki += add;
                    KiChanged?.Invoke(Ki, MaxKi);
                    break;
                case StatType.CongLuc: CongLuc += add; break;
                case StatType.Giap: Giap += add; break;
                case StatType.ChiMang: ChiMang += add; break;
            }
            TinhChanged?.Invoke(TinhLuc, TinhNang);
            StatUpgraded?.Invoke(type);
            return true;
        }

        // ---------- Chiến đấu ----------

        /// <summary>Đánh dấu vừa giao chiến: tạm dừng hồi HP/KI.</summary>
        public void MarkCombat() => _sinceCombat = 0f;

        /// <summary>Trừ KI nếu đủ. Trả false và không trừ nếu thiếu.</summary>
        public bool TrySpendKi(long amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDead || Ki < amount) return false;
            MarkCombat();
            if (amount == 0) return true;
            Ki -= amount;
            KiChanged?.Invoke(Ki, MaxKi);
            return true;
        }

        /// <summary>Nhận sát thương thô (đã tính chí mạng). Giáp trừ thẳng, tối thiểu 1. Trả về sát thương thực nhận.</summary>
        public long TakeDamage(long rawDamage)
        {
            if (IsDead || rawDamage <= 0) return 0;
            MarkCombat();
            long dmg = Math.Min(Hp, DamageCalculator.ApplyGiap(rawDamage, Giap));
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

        /// <summary>Hồi đầy HP và KI (hồi sinh, vật phẩm hồi đầy).</summary>
        public void RestoreAll()
        {
            Hp = MaxHp;
            Ki = MaxKi;
            _hpRegenRemainder = 0;
            _kiRegenRemainder = 0;
            HpChanged?.Invoke(Hp, MaxHp);
            KiChanged?.Invoke(Ki, MaxKi);
        }

        /// <summary>Gọi mỗi frame: hồi HP/KI khi đã đủ lâu không giao chiến.</summary>
        public void Tick(float deltaTime)
        {
            if (IsDead || deltaTime <= 0f) return;
            float before = _sinceCombat;
            _sinceCombat += deltaTime;
            if (_sinceCombat < _regenDelay) return;
            float regenTime = before >= _regenDelay ? deltaTime : _sinceCombat - _regenDelay;

            long hpGain = Accumulate(ref _hpRegenRemainder, MaxHp * _hpRegenPercent / 100.0 * regenTime, Hp >= MaxHp);
            long kiGain = Accumulate(ref _kiRegenRemainder, MaxKi * _kiRegenPercent / 100.0 * regenTime, Ki >= MaxKi);
            if (hpGain > 0) Heal(hpGain);
            if (kiGain > 0) RestoreKi(kiGain);
        }

        private static long Accumulate(ref double remainder, double amount, bool full)
        {
            if (full) { remainder = 0; return 0; }
            remainder += amount;
            long whole = (long)Math.Floor(remainder + 1e-6); // bù sai số float khi cộng dồn
            if (whole > 0) remainder -= whole;
            return whole;
        }

        private static long SatAdd(long a, long b) => a > long.MaxValue - b ? long.MaxValue : a + b;
    }
}
