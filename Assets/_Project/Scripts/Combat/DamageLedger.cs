using System.Collections.Generic;
using MaPhap.Stats;

namespace MaPhap.Combat
{
    /// <summary>Ghi ai đánh mất bao nhiêu HP của quái, để biết người có quyền nhặt đồ (Top 1 sát thương).</summary>
    public class DamageLedger
    {
        private readonly Dictionary<CharacterStats, long> _damage = new Dictionary<CharacterStats, long>();

        /// <summary>Người gây nhiều nhất. Bằng nhau thì giữ người đạt mức đó trước.</summary>
        public CharacterStats Top { get; private set; }

        public void Add(CharacterStats who, long amount)
        {
            if (who == null || amount <= 0) return;
            long total = Of(who) + amount;
            _damage[who] = total;
            if (Top == null || total > Of(Top)) Top = who;
        }

        public long Of(CharacterStats who) => who != null && _damage.TryGetValue(who, out long v) ? v : 0;

        public void Clear()
        {
            _damage.Clear();
            Top = null;
        }
    }
}
