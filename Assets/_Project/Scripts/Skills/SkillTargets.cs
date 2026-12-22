using System.Collections.Generic;
using MaPhap.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Skills
{
    /// <summary>Tìm mục tiêu cho kỹ năng: địch (quái, cọc tập) hoặc phe người chơi (mình, đồng đội, linh thú).</summary>
    [NoAutoStaticsCleanup]
    public static class SkillTargets
    {
        private static readonly Unity.Profiling.ProfilerMarker MeasureTargets = new Unity.Profiling.ProfilerMarker("MaPhap.Targets");
        private static readonly List<Collider2D> Overlaps = new List<Collider2D>();

        // Unity coi đối tượng đã hủy là null. Không cho phép chiêu đang bay đổi sang mục tiêu khác.
        public static bool Allows(Damageable locked, Damageable candidate) =>
            ReferenceEquals(locked, null) || (locked != null && candidate == locked);

        public static void Restrict(List<Damageable> targets, Damageable locked)
        {
            if (ReferenceEquals(locked, null)) return;
            for (int i = targets.Count - 1; i >= 0; i--)
                if (!Allows(locked, targets[i])) targets.RemoveAt(i);
        }

        public static bool IsFoe(Damageable d) => d != null && !d.Friendly && !d.Stats.IsDead;
        public static bool IsAlly(Damageable d) => d != null && d.Friendly && !d.Stats.IsDead;

        public static void InCircle(Vector2 center, float radius, bool allies, List<Damageable> result, Component source = null)
        {
            Scene scene = source ? source.gameObject.scene : SceneManager.GetActiveScene();
            Overlaps.Clear();
            scene.GetPhysicsScene2D().OverlapCircle(center, radius, ContactFilter2D.noFilter, Overlaps);
            Collect(allies, result, scene);
        }

        public static void InBox(Vector2 center, Vector2 size, bool allies, List<Damageable> result, Component source = null)
        {
            Scene scene = source ? source.gameObject.scene : SceneManager.GetActiveScene();
            Overlaps.Clear();
            scene.GetPhysicsScene2D().OverlapBox(center, size, 0f, ContactFilter2D.noFilter, Overlaps);
            Collect(allies, result, scene);
        }

        private static void Collect(bool allies, List<Damageable> result, Scene scene)
        {
            using var measurement = MeasureTargets.Auto();
            result.Clear();
            foreach (Collider2D col in Overlaps)
            {
                if (col.gameObject.scene != scene) continue;
                if (!col.TryGetComponent(out Damageable d) && col.transform.parent)
                    d = col.transform.parent.GetComponentInParent<Damageable>();
                if ((allies ? IsAlly(d) : IsFoe(d)) && !result.Contains(d)) result.Add(d);
            }
        }

        /// <summary>Địch gần <paramref name="from"/> nhất trong bán kính, bỏ qua những con trong <paramref name="except"/>.</summary>
        public static Damageable Nearest(Vector2 from, float radius, ICollection<Damageable> except = null, Component source = null)
        {
            Scene scene = source ? source.gameObject.scene : SceneManager.GetActiveScene();
            Overlaps.Clear();
            scene.GetPhysicsScene2D().OverlapCircle(from, radius, ContactFilter2D.noFilter, Overlaps);
            Damageable best = null;
            float bestDistance = float.MaxValue;
            foreach (Collider2D col in Overlaps)
            {
                if (col.gameObject.scene != scene) continue;
                if (!col.TryGetComponent(out Damageable d) && col.transform.parent)
                    d = col.transform.parent.GetComponentInParent<Damageable>();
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
