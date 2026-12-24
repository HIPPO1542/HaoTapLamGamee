using System.Collections.Generic;
using MaPhap.Stats;

namespace MaPhap.Combat
{
    /// <summary>Quái thường ưu tiên sát thương. Boss xét từng đoạn HP và đòn kết liễu.</summary>
    public class DamageLedger
    {
        private readonly Dictionary<CharacterStats, long> _damage = new Dictionary<CharacterStats, long>();

        /// <summary>Người gây nhiều nhất. Bằng nhau thì giữ người đạt mức đó trước.</summary>
        public CharacterStats Top { get; private set; }

        private HashSet<CharacterStats> _segment;
        public int Milestone { get; private set; }
        public CharacterStats LastHit { get; private set; }
        public event System.Action<CharacterStats, int> Earned;
        public void ResumeMilestone(int completed) => Milestone = System.Math.Clamp(completed,0,10);

        public void AddBossHit(CharacterStats who, long amount, long hp, long maxHp)
        {
            if (who == null || amount <= 0 || maxHp <= 0 || hp < 0) return;
            _damage[who] = Of(who) + amount;
            if (hp == 0) LastHit = who;
            _segment ??= new HashSet<CharacterStats>();
            _segment.Add(who);
            while (Milestone < 10 && hp * 10m <= maxHp * (9m - Milestone))
            {
                Milestone++;
                foreach (var member in _segment) Earned?.Invoke(member, Milestone);
                _segment.Clear();
                // Đòn vượt mốc còn sát thương trong đoạn sau.
                if (hp * 10m < maxHp * (10m - Milestone)) _segment.Add(who);
            }
        }

        public void Add(CharacterStats who, long amount, bool lethal = false)
        {
            if (who == null || amount <= 0) return;
            if (lethal) LastHit = who;
            long total = Of(who) + amount;
            _damage[who] = total;
            if (Top == null || total > Of(Top)) Top = who;
        }

        public long Of(CharacterStats who) => who != null && _damage.TryGetValue(who, out long v) ? v : 0;

        public void Clear()
        {
            _damage.Clear();
            Top = LastHit = null;
            Milestone = 0;
            _segment?.Clear();
        }
    }
}
