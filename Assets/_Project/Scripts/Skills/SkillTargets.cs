using System.Collections.Generic;
using MaPhap.Combat;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Skills
{
    /// <summary>Tìm mục tiêu cho kỹ năng: địch (quái, cọc tập) hoặc phe người chơi (mình, đồng đội, linh thú).</summary>
    [NoAutoStaticsCleanup]
    public static class SkillTargets
    {
        private static readonly List<Collider2D> Overlaps = new List<Collider2D>();

        public static bool IsFoe(Damageable d) => d != null && !d.Friendly && !d.Stats.IsDead;
        public static bool IsAlly(Damageable d) => d != null && d.Friendly && !d.Stats.IsDead;

        public static void InCircle(Vector2 center, float radius, bool allies, List<Damageable> result)
        {
            Overlaps.Clear();
            Physics2D.OverlapCircle(center, radius, ContactFilter2D.noFilter, Overlaps);
            Collect(allies, result);
        }

        public static void InBox(Vector2 center, Vector2 size, bool allies, List<Damageable> result)
        {
            Overlaps.Clear();
            Physics2D.OverlapBox(center, size, 0f, ContactFilter2D.noFilter, Overlaps);
            Collect(allies, result);
        }

        private static void Collect(bool allies, List<Damageable> result)
        {
            result.Clear();
            foreach (Collider2D col in Overlaps)
            {
                Damageable d = col.GetComponentInParent<Damageable>();
                if ((allies ? IsAlly(d) : IsFoe(d)) && !result.Contains(d)) result.Add(d);
            }
        }

        /// <summary>Địch gần <paramref name="from"/> nhất trong bán kính, bỏ qua những con trong <paramref name="except"/>.</summary>
        public static Damageable Nearest(Vector2 from, float radius, ICollection<Damageable> except = null)
        {
            Overlaps.Clear();
            Physics2D.OverlapCircle(from, radius, ContactFilter2D.noFilter, Overlaps);
            Damageable best = null;
            float bestDistance = float.MaxValue;
            foreach (Collider2D col in Overlaps)
            {
                Damageable d = col.GetComponentInParent<Damageable>();
                if (!IsFoe(d) || (except != null && except.Contains(d))) continue;
                float distance = Vector2.Distance(from, d.transform.position);
                if (distance >= bestDistance) continue;
                best = d;
                bestDistance = distance;
            }
            return best;
        }
    }
}
