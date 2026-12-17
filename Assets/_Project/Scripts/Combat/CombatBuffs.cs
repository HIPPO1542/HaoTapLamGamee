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
        /// <summary>Tên chiêu gốc. Các buff cùng nhóm (của mình, của đồng đội) chỉ giữ giá trị mạnh hơn từng chỉ số. Trống = cộng bình thường.</summary>
        public string Group;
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
        /// <summary>% KI tối đa hồi lại khi chính khiên này đỡ đòn, cách nhau ít nhất 1 giây.</summary>
        public float KiPercentPerBlock;
        /// <summary>Còn được hồi KI mấy lần.</summary>
        public int KiBlocksLeft;
        internal float NextKiAt;

        /// <summary>% sát thương chia sang linh thú (đi cùng DamageTakenPercent âm bằng số này).</summary>
        public int SharePercent;
        public Damageable ShareWith;

        public float Until { get; internal set; }
    }

    /// <summary>
    /// Các buff đang có trên nhân vật. Cùng tên thì làm mới, không cộng dồn; khiên mới thay khiên cũ.
    /// Buff có nhóm mà yếu hơn buff cũ thì chạy cạnh nhau, chỉ số nào mạnh hơn thì tính chỉ số đó.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    [NoAutoStaticsCleanup]
    public class CombatBuffs : MonoBehaviour
    {
        /// <summary>Trần sát thương dội lại, cộng mọi nguồn (docs/BUFF_O_5.md).</summary>
        public const int MaxReflectPercent = 20;
        private const float KiBlockInterval = 1f;

        private static bool _reflecting; // đòn dội lại không dội tiếp

        private readonly List<CombatBuff> _active = new List<CombatBuff>();
        private Damageable _damageable;
        private CombatBuff _shieldFrom;

        public IReadOnlyList<CombatBuff> Active => _active;

        private void Awake() => _damageable = GetComponent<Damageable>();

        public bool Has(string buffName) => _active.Exists(b => b.Name == buffName);

        public void Apply(CombatBuff buff)
        {
            _active.RemoveAll(b => b.Name == buff.Name && (string.IsNullOrEmpty(buff.Group) || !StrongerThan(b, buff)));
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
            for (int i = 0; i < _active.Count; i++)
                if (Counts(i, b => pick(b))) total += pick(_active[i]);
            return total;
        }

        /// <summary>Trong một nhóm chỉ tính buff có giá trị lớn nhất (bằng nhau thì lấy buff đầu).</summary>
        private bool Counts(int index, System.Func<CombatBuff, float> pick)
        {
            CombatBuff me = _active[index];
            if (string.IsNullOrEmpty(me.Group)) return true;
            float mine = Mathf.Abs(pick(me));
            for (int i = 0; i < _active.Count; i++)
            {
                if (i == index || _active[i].Group != me.Group) continue;
                float other = Mathf.Abs(pick(_active[i]));
                if (other > mine || (other == mine && i < index)) return false;
            }
            return true;
        }

        /// <summary>Buff cũ còn chỉ số nào mạnh hơn buff mới không.</summary>
        private static bool StrongerThan(CombatBuff old, CombatBuff now) =>
            Mathf.Abs(old.DamageTakenPercent) > Mathf.Abs(now.DamageTakenPercent) || old.AttackSpeedPercent > now.AttackSpeedPercent
            || old.MoveSpeedPercent > now.MoveSpeedPercent || old.ReflectPercent > now.ReflectPercent || old.CritMultiplier > now.CritMultiplier
            || old.Bonus.DamagePercent > now.Bonus.DamagePercent || old.Bonus.ChiMangFlat > now.Bonus.ChiMangFlat
            || Mathf.Abs(old.Bonus.GiapPercent) > Mathf.Abs(now.Bonus.GiapPercent);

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
            for (int i = 0; i < _active.Count; i++)
            {
                CombatBuff b = _active[i];
                StatBonus add = b.Bonus;
                if (!Counts(i, x => x.Bonus.GiapPercent)) add.GiapPercent = 0;
                if (!Counts(i, x => x.Bonus.ChiMangFlat)) add.ChiMangFlat = 0f;
                if (!Counts(i, x => x.Bonus.DamagePercent)) add.DamagePercent = 0f;
                bonus += add;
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
            if (_reflecting || ReferenceEquals(attacker, me)) return; // tự gây hoặc bị dội lại thì không hồi KI, không dội tiếp
            CombatBuff shield = _shieldFrom;
            if (absorbed > 0 && shield != null && shield.KiPercentPerBlock > 0f && shield.KiBlocksLeft > 0 && Time.time >= shield.NextKiAt)
            {
                shield.KiBlocksLeft--;
                shield.NextKiAt = Time.time + KiBlockInterval;
                me.RestoreKi(System.Math.Max(1, (long)System.Math.Round(me.MaxKi * (double)shield.KiPercentPerBlock / 100.0)));
            }
            int reflect = Mathf.Min(MaxReflectPercent, Sum(b => b.ReflectPercent));
            if (reflect <= 0 || attacker == null) return;
            Damageable source = Damageable.Find(attacker);
            if (source == null || source.Stats.IsDead) return;
            if (source.TryGetComponent(out StatusEffects status) && status.IsBoss) return; // Boss miễn sát thương phản
            _reflecting = true;
            try { source.ReceiveHit(System.Math.Max(1, DamageCalculator.RoundUp((absorbed + hpLost) * reflect / 100.0)), false, 100, me); }
            finally { _reflecting = false; }
        }
    }
}
