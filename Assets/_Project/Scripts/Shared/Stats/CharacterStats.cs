using System;

namespace MaPhap.Stats
{
    /// <summary>
    /// Chỉ số đang chạy của một nhân vật (cơ chế kiểu MMORPG chibi cổ điển, tên gọi riêng của game):
    /// - Đánh quái nhận Tinh Lực (chỉ tăng, dùng cho đột phá) và Tinh Năng (tiêu để cộng chỉ số).
    /// - Cộng chỉ số gốc bằng Tinh Năng, giá tăng dần, có giới hạn theo mốc đột phá.
    /// - Giáp trừ thẳng sát thương nhận. HP/KI KHÔNG tự hồi, chỉ hồi bằng vật phẩm (Heal/RestoreKi/RestoreAll).
    /// Lớp C# thuần để test được và sau này server dùng lại. Dùng long vì số sẽ rất lớn.
    /// </summary>
    public class CharacterStats
    {
        private readonly UpgradeCostSettings _costs;
        private readonly StatCaps[] _capsByTier;


        // Chỉ số gốc: cộng bằng Tinh Năng, giá và giới hạn tính theo chỉ số gốc.
        public long BaseHp { get; private set; }
        public long BaseKi { get; private set; }
        public long BaseCongLuc { get; private set; }
        public long BaseGiap { get; private set; }
        public long BaseChiMang { get; private set; }

        private StatBonus _elementBonus, _buffBonus;

        /// <summary>Tổng chỉ số cộng thêm đang áp dụng (hệ nguyên tố + buff theo thời gian).</summary>
        public StatBonus Bonus { get; private set; }

        // Chỉ số thực = gốc + cộng thêm. Dùng trong chiến đấu và hiển thị.
        private int _gearHp, _gearKi, _gearAttack, _gearArmor, _gearCrit;
        private long _petHp,_petKi,_petAttack,_petArmor,_petCrit;
        public long UnfusedHp => IsDead ? -1 : Math.Max(1,(long)((decimal)Hp*(MaxHp-_petHp)/MaxHp));
        public long UnfusedKi => MaxKi==0 ? 0 : (long)((decimal)Ki*(MaxKi-_petKi)/MaxKi);
        public void SetCompanion(long hp=0,long ki=0,long attack=0,long armor=0,long crit=0)
        {
            long oldHp=MaxHp,oldKi=MaxKi;
            _petHp=hp;
            _petKi=ki;
            _petAttack=attack;
            _petArmor=armor;
            _petCrit=crit;
            if(!IsDead) Hp=Math.Max(1,(long)((decimal)Hp*MaxHp/oldHp));
            Ki=oldKi==0?0:(long)((decimal)Ki*MaxKi/oldKi);
            HpChanged?.Invoke(Hp,MaxHp);
            KiChanged?.Invoke(Ki,MaxKi);
        }

        public long MaxHp => _petHp + Math.Max(1, StatBonus.ApplyPercent(BaseHp + _gearHp, Bonus.HpPercent));
        public long MaxKi => _petKi + StatBonus.ApplyPercent(BaseKi + _gearKi, Bonus.KiPercent);
        public long CongLuc => _petAttack + StatBonus.ApplyPercent(BaseCongLuc + _gearAttack, Bonus.CongLucPercent);
        public long Giap => _petArmor + StatBonus.ApplyPercent(BaseGiap + _gearArmor, Bonus.GiapPercent);
        /// <summary>Chí Mạng làm tròn xuống, để hiển thị. Tính đòn dùng <see cref="CritChance"/>.</summary>
        public long ChiMang => (long)Math.Floor(CritChance);
        /// <summary>% chí mạng thực, có phần lẻ.</summary>
        public double CritChance => Math.Max(0, _petCrit + BaseChiMang + (double)Bonus.ChiMangFlat + _gearCrit);

        public void SetGear(int armor, int hp, int attack, int ki, int crit)
        {
            _gearArmor = armor;
            _gearHp = hp;
            _gearAttack = attack;
            _gearKi = ki;
            _gearCrit = crit;
            Hp = Math.Min(Hp, MaxHp);
            Ki = Math.Min(Ki, MaxKi);
            HpChanged?.Invoke(Hp, MaxHp);
            KiChanged?.Invoke(Ki, MaxKi);
        }

        public long Hp { get; private set; }
        public long Ki { get; private set; }
        public long TinhLuc { get; private set; }
        public long TinhNang { get; private set; }

        /// <summary>0 = khởi đầu, 1 = đã Đột phá lần 1 (1 tỷ TL), 2 = đã Đột phá lần 2 (10 tỷ TL).</summary>
        public int CapTier { get; private set; }

        public bool IsDead => Hp <= 0;

        /// <summary>% giảm hồi phục máu và KI (Trúng độc). Áp vào Heal và RestoreKi.</summary>
        public int HealReductionPercent { get; set; }

        /// <summary>% sát thương nhận vào từ buff (-20 = giảm 20%), tính sau Giáp và khắc hệ.</summary>
        public int DamageTakenPercent { get; set; }

        /// <summary>Hệ số chí mạng tối thiểu từ buff (0 = không có).</summary>
        public float CritMultiplierFloor { get; set; }

        /// <summary>Khiên: hấp thụ sát thương còn lại sau Giáp trước khi trừ HP.</summary>
        public long Shield { get; private set; }

        public void SetShield(long amount)
        {
            Shield = Math.Max(0, amount);
            HpChanged?.Invoke(Hp, MaxHp);
        }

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
            _costs = costs;
            _capsByTier = capsByTier != null && capsByTier.Length > 0 ? capsByTier : StatCaps.DefaultTiers;
            ResetBase(s);
        }

        /// <summary>Khôi phục nhân vật từ bản lưu. HP âm biểu thị lần đầu vào game hoặc hồi sinh.</summary>
        public void RestoreProgress(in StatSettings settings, long tl, long tn, long hp, long ki)
        {
            ResetBase(settings);
            TinhLuc = Math.Max(0, tl);
            TinhNang = Math.Max(0, tn);
            if (hp >= 0)
            {
                Hp = Math.Max(1, Math.Min(hp, MaxHp));
                Ki = Math.Max(0, Math.Min(ki, MaxKi));
            }
            HpChanged?.Invoke(Hp, MaxHp);
            KiChanged?.Invoke(Ki, MaxKi);
            TinhChanged?.Invoke(TinhLuc, TinhNang);
        }

        /// <summary>Đặt lại chỉ số gốc và hồi đầy HP/KI (quái xuất hiện lại với chỉ số mới).</summary>
        public void ResetBase(in StatSettings s)
        {
            BaseHp = Math.Max(1, s.BaseHp);
            BaseKi = Math.Max(0, s.BaseKi);
            BaseCongLuc = Math.Max(0, s.BaseCongLuc);
            BaseGiap = Math.Max(0, s.BaseGiap);
            BaseChiMang = Math.Max(0, s.BaseChiMang);
            RestoreAll();
        }

        public long GetBase(StatType type) => type switch
        {
            StatType.Hp => BaseHp,
            StatType.Ki => BaseKi,
            StatType.CongLuc => BaseCongLuc,
            StatType.Giap => BaseGiap,
            _ => BaseChiMang,
        };

        /// <summary>Chỉ số thực (gốc + cộng thêm).</summary>
        public long GetTotal(StatType type) => type switch
        {
            StatType.Hp => MaxHp,
            StatType.Ki => MaxKi,
            StatType.CongLuc => CongLuc,
            StatType.Giap => Giap,
            _ => ChiMang,
        };

        /// <summary>
        /// Đổi chỉ số cộng thêm. HP/KI tối đa tăng thì HP/KI hiện tại tăng theo phần chênh;
        /// giảm thì HP/KI hiện tại bị kẹp lại (không chết vì đổi buff).
        /// </summary>
        public void SetBonus(in StatBonus bonus)
        {
            _elementBonus = bonus;
            ApplyBonus();
        }

        /// <summary>Đổi phần cộng thêm của các buff theo thời gian, cộng chồng lên buff hệ.</summary>
        public void SetBuff(in StatBonus buff)
        {
            _buffBonus = buff;
            ApplyBonus();
        }

        private void ApplyBonus()
        {
            long oldMaxHp = MaxHp, oldMaxKi = MaxKi;
            Bonus = _elementBonus + _buffBonus;
            if (!IsDead)
            {
                Hp = Math.Max(1, Math.Min(MaxHp, Hp + Math.Max(0, MaxHp - oldMaxHp)));
                Ki = Math.Max(0, Math.Min(MaxKi, Ki + Math.Max(0, MaxKi - oldMaxKi)));
            }
            HpChanged?.Invoke(Hp, MaxHp);
            KiChanged?.Invoke(Ki, MaxKi);
        }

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
        public void SetCapTier(int tier)
        {
            CapTier = Math.Max(0, Math.Min(tier, _capsByTier.Length - 1));
            TinhChanged?.Invoke(TinhLuc, TinhNang); // giao diện vẽ lại trần mới
        }

        /// <summary>Tên cảnh giới theo mốc đột phá (tài liệu thế giới 15/12).</summary>
        public string StageName => CapTier <= 0 ? "Tinh Trần (Khởi đầu)" : CapTier == 1 ? "Tinh Vân (Đột phá lần 1)" : "Tinh Hà (Đột phá lần 2)";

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
                    long oldMaxHp = MaxHp;
                    BaseHp += add;
                    if (!IsDead) Hp += MaxHp - oldMaxHp;
                    HpChanged?.Invoke(Hp, MaxHp);
                    break;
                case StatType.Ki:
                    long oldMaxKi = MaxKi;
                    BaseKi += add;
                    if (!IsDead) Ki += MaxKi - oldMaxKi;
                    KiChanged?.Invoke(Ki, MaxKi);
                    break;
                case StatType.CongLuc: BaseCongLuc += add; break;
                case StatType.Giap: BaseGiap += add; break;
                case StatType.ChiMang: BaseChiMang += add; break;
            }
            TinhChanged?.Invoke(TinhLuc, TinhNang);
            StatUpgraded?.Invoke(type);
            return true;
        }

        // ---------- Chiến đấu ----------


        /// <summary>Trừ KI nếu đủ. Trả false và không trừ nếu thiếu.</summary>
        public bool TrySpendKi(long amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            if (IsDead || Ki < amount) return false;
            if (amount == 0) return true;
            Ki -= amount;
            KiChanged?.Invoke(Ki, MaxKi);
            return true;
        }

        /// <summary>Nhận sát thương thô (đã tính chí mạng). Giáp trừ thẳng, tối thiểu 1. Trả về HP thực mất (0 nếu khiên đỡ hết).</summary>
        /// <param name="giapIgnorePercent">% Giáp bị bỏ qua (hệ Kim xuyên giáp). 100 = bỏ qua hết Giáp.</param>
        /// <param name="counterPercent">% khắc hệ, nhân SAU khi trừ Giáp.</param>
        public long TakeDamage(long rawDamage, int giapIgnorePercent = 0, int counterPercent = 0, int piercePercent = 0, float shieldPower = 1f)
        {
            if (IsDead || rawDamage <= 0) return 0;
            long giap = DamageCalculator.PiercedGiap(Giap, giapIgnorePercent);
            long left = DamageCalculator.ApplyCounter(DamageCalculator.ApplyGiap(rawDamage, giap), counterPercent);
            int defense = DamageTakenPercent;
            if (defense < 0) defense = defense * (100 - Math.Clamp(piercePercent, 0, 100)) / 100;
            left = DamageCalculator.ApplyCounter(left, defense);
            double power = Math.Max(1d, shieldPower);
            long absorbed = Math.Min((long)Math.Ceiling(Shield / power), left);
            Shield -= Math.Min(Shield, (long)Math.Round(absorbed * power));
            long dmg = Math.Min(Hp, left - absorbed);
            Hp -= dmg;
            HpChanged?.Invoke(Hp, MaxHp);
            if (Hp == 0) Died?.Invoke();
            return dmg;
        }

        /// <summary>Bị hút KI (Lĩnh Vực Tâm Linh): mất được bao nhiêu thì mất, không báo thiếu.</summary>
        public void DrainKi(long amount)
        {
            if (IsDead || amount <= 0 || Ki == 0) return;
            Ki = Math.Max(0, Ki - amount);
            KiChanged?.Invoke(Ki, MaxKi);
        }

        /// <summary>Tự trả HP cho chiêu: không qua Giáp và khiên, không tự giết mình.</summary>
        public void PayHp(long amount)
        {
            if (IsDead || amount <= 0) return;
            Hp = Math.Max(1, Hp - amount);
            HpChanged?.Invoke(Hp, MaxHp);
        }

        public void Heal(long amount)
        {
            if (IsDead || amount <= 0 || Hp == MaxHp) return;
            if (HealReductionPercent > 0)
                amount = Math.Max(1, amount * (100 - Math.Min(100, HealReductionPercent)) / 100);
            Hp = Math.Min(MaxHp, Hp + amount);
            HpChanged?.Invoke(Hp, MaxHp);
        }

        public void RestoreKi(long amount)
        {
            if (IsDead || amount <= 0 || Ki == MaxKi) return;
            if (HealReductionPercent > 0)
                amount = Math.Max(1, amount * (100 - Math.Min(100, HealReductionPercent)) / 100);
            Ki = Math.Min(MaxKi, Ki + amount);
            KiChanged?.Invoke(Ki, MaxKi);
        }

        /// <summary>Hồi đầy HP và KI (hồi sinh, vật phẩm hồi đầy).</summary>
        public void RestoreAll()
        {
            Hp = MaxHp;
            Ki = MaxKi;

            HpChanged?.Invoke(Hp, MaxHp);
            KiChanged?.Invoke(Ki, MaxKi);
        }

        private static long SatAdd(long a, long b) => a > long.MaxValue - b ? long.MaxValue : a + b;
    }
}
