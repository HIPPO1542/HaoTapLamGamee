using System.Collections.Generic;
using MaPhap.Stats;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Combat
{
    /// <summary>Một trạng thái có lợi theo thời gian. Trường nào để 0 thì không có tác dụng.</summary>
    public class CombatBuff
    {
        public string Name;
        public float Duration;
        public StatBonus Bonus;
        /// <summary>% sát thương nhận vào (-20 = giảm 20%).</summary>
        public int DamageTakenPercent;
        /// <summary>Hệ số chí mạng tối thiểu (2,5 = chí mạng ×2,5).</summary>
        public float CritMultiplier;
        /// <summary>% tốc đánh ô 1–2.</summary>
        public int AttackSpeedPercent;
        public int MoveSpeedPercent;
        /// <summary>% tốc độ hồi chiêu mọi ô.</summary>
        public int CooldownSpeedPercent;
        /// <summary>Khiên hấp thụ, hết buff thì mất.</summary>
        public long Shield;
        /// <summary>% sát thương nhận (tính cả phần khiên đỡ) dội lại người đánh.</summary>
        public int ReflectPercent;
        /// <summary>% KI tối đa hồi lại mỗi lần khiên đỡ đòn.</summary>
        public int KiPercentPerBlock;

        /// <summary>% sát thương chia sang linh thú (đi cùng DamageTakenPercent âm bằng số này).</summary>
        public int SharePercent;
        public Damageable ShareWith;

        public float Until { get; internal set; }
    }

    /// <summary>Các buff đang có trên nhân vật. Cùng tên thì làm mới, không cộng dồn; khiên mới thay khiên cũ.</summary>
    [RequireComponent(typeof(Damageable))]
    [NoAutoStaticsCleanup]
    public class CombatBuffs : MonoBehaviour
    {
        private static bool _reflecting; // đòn dội lại không dội tiếp

        private readonly List<CombatBuff> _active = new List<CombatBuff>();
        private Damageable _damageable;
        private CombatBuff _shieldFrom;

        public IReadOnlyList<CombatBuff> Active => _active;

        private void Awake() => _damageable = GetComponent<Damageable>();

        public bool Has(string buffName) => _active.Exists(b => b.Name == buffName);

        public void Apply(CombatBuff buff)
        {
            _active.RemoveAll(b => b.Name == buff.Name);
            buff.Until = Time.time + buff.Duration;
            _active.Add(buff);
            if (buff.Shield > 0)
            {
                _shieldFrom = buff;
                _damageable.Stats.SetShield(buff.Shield);
            }
            Recalculate();
        }

        public void Remove(string buffName)
        {
            if (_active.RemoveAll(b => b.Name == buffName) > 0) Recalculate();
        }

        public void ClearAll()
        {
            if (_active.Count == 0) return;
            _active.Clear();
            Recalculate();
        }

        public float AttackSpeedMultiplier => 1f + Sum(b => b.AttackSpeedPercent) / 100f;
        public float MoveSpeedMultiplier => 1f + Sum(b => b.MoveSpeedPercent) / 100f;
        public float CooldownSpeedMultiplier => 1f + Sum(b => b.CooldownSpeedPercent) / 100f;

        /// <summary>Tên, số giây còn lại và khiên, cho giao diện.</summary>
        public string Describe()
        {
            string s = "";
            foreach (CombatBuff b in _active)
            {
                if (s.Length > 0) s += "   ";
                s += $"{b.Name} {Mathf.CeilToInt(Mathf.Max(0f, b.Until - Time.time))}s";
                if (b == _shieldFrom && _damageable.Stats.Shield > 0) s += $" (khiên {_damageable.Stats.Shield})";
            }
            return s;
        }

        private int Sum(System.Func<CombatBuff, int> pick)
        {
            int total = 0;
            foreach (CombatBuff b in _active) total += pick(b);
            return total;
        }

        private void Update()
        {
            if (_active.Count == 0) return;
            if (_damageable.Stats.IsDead) ClearAll();
            else if (_active.RemoveAll(b => Time.time >= b.Until) > 0) Recalculate();
        }

        private void Recalculate()
        {
            var bonus = new StatBonus();
            float crit = 0f;
            foreach (CombatBuff b in _active)
            {
                bonus += b.Bonus;
                crit = Mathf.Max(crit, b.CritMultiplier);
            }
            CharacterStats stats = _damageable.Stats;
            stats.CritMultiplierFloor = crit;
            stats.SetBuff(bonus);
            stats.DamageTakenPercent = Sum(b => b.DamageTakenPercent);
            if (_shieldFrom != null && !_active.Contains(_shieldFrom))
            {
                _shieldFrom = null;
                stats.SetShield(0);
            }
        }

        /// <summary>Damageable gọi sau mỗi đòn: hồi KI khi khiên đỡ, dội sát thương.</summary>
        public void OnHit(long absorbed, long hpLost, CharacterStats attacker)
        {
            if (absorbed + hpLost <= 0) return;
            CharacterStats me = _damageable.Stats;
            foreach (CombatBuff b in _active)
                if (b.ShareWith != null && b.SharePercent > 0)
                    b.ShareWith.ReceiveHit(System.Math.Max(1, (absorbed + hpLost) * b.SharePercent / (100 - b.SharePercent)), false, 100);
            int ki = Sum(b => b.KiPercentPerBlock);
            if (absorbed > 0 && ki > 0) me.RestoreKi(System.Math.Max(1, me.MaxKi * ki / 100));
            int reflect = Sum(b => b.ReflectPercent);
            if (reflect <= 0 || _reflecting || attacker == null || ReferenceEquals(attacker, me)) return;
            Damageable source = Damageable.Find(attacker);
            if (source == null || source.Stats.IsDead) return;
            _reflecting = true;
            try { source.ReceiveHit(System.Math.Max(1, DamageCalculator.RoundUp((absorbed + hpLost) * reflect / 100.0)), false, 100, me); }
            finally { _reflecting = false; }
        }
    }
}
