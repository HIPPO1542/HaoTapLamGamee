using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Skills
{
    /// <summary>Lĩnh Vực đang mở trên sân. Một khu vực chỉ có một: cái mở sau xóa cái cũ nếu hai vùng chạm nhau.</summary>
    [RequireComponent(typeof(SkillZone))]
    [NoAutoStaticsCleanup]
    public class DomainField : MonoBehaviour
    {
        private static readonly List<DomainField> Active = new List<DomainField>();

        private SkillZone _zone;
        private DomainTrait _trait;
        private bool _friendly;
        private CombatBuffs _ownerBuffs;

        public static DomainField Open(SkillZone zone, in DomainTrait trait, bool friendly, CombatBuffs ownerBuffs)
        {
            foreach (DomainField old in Active.ToArray())
                if (Vector2.Distance(old._zone.Center, zone.Center) < old._zone.Radius + zone.Radius) old.Close();
            var field = zone.gameObject.AddComponent<DomainField>();
            field._zone = zone;
            field._trait = trait;
            field._friendly = friendly;
            field._ownerBuffs = ownerBuffs;
            Active.Add(field);
            return field;
        }

        private void Close()
        {
            Active.Remove(this); // Destroy chỉ chạy cuối khung hình
            if (_ownerBuffs != null) _ownerBuffs.Remove(_trait.Name);
            _ownerBuffs = null;
            Destroy(gameObject);
        }

        private void OnDestroy() => Active.Remove(this);

        /// <summary>Chỗ này có Lĩnh Vực Không Gian của phe kia không cho lướt?</summary>
        public static bool BlocksDash(Vector2 at, bool friendly) =>
            Active.Exists(f => f._friendly != friendly && f._trait.BlocksDash && f._zone.Contains(at));

        /// <summary>% giảm sát thương của viên đạn phe <paramref name="friendly"/> đang bay qua chỗ này.</summary>
        public static int ProjectileReducePercent(Vector2 at, bool friendly)
        {
            int best = 0;
            foreach (DomainField f in Active)
                if (f._friendly != friendly && f._zone.Contains(at)) best = Mathf.Max(best, f._trait.ProjectileReducePercent);
            return best;
        }
    }
}
