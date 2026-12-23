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
        private MaPhap.Stats.CharacterStats _caster;
        private DomainStage _stage;
        private Sprite[] _frames;
        private Color _color;

        public static DomainField Open(SkillZone zone, in DomainTrait trait, bool friendly, DomainStage stage,
            Sprite[] frames = null, Color color = default, MaPhap.Stats.CharacterStats caster = null)
        {
            for (int i = Active.Count - 1; i >= 0; i--)
            {
                var old = Active[i];
                if (old.gameObject.scene != zone.gameObject.scene) continue;
                if (Vector2.Distance(old._zone.Center, zone.Center) < old._zone.Radius + zone.Radius)
                {
                    old.enabled = false;
                    old._zone.Expire();
                }
            }
            if (!zone.TryGetComponent(out DomainField field)) field = zone.gameObject.AddComponent<DomainField>();
            field.enabled = true;
            field._zone = zone;
            zone.Floor = stage != null ? stage.Floor : new DomainContour(zone.Center, zone.Radius);
            field._trait = trait;
            field._friendly = friendly;
            field._caster = caster;
            field._stage = stage;
            field._frames = frames;
            field._color = color;
            Active.Add(field);
            field.CheckEntries();
            return field;
        }

        private void OnDisable()
        {
            Active.Remove(this);
            if (_stage != null) _stage.Close();
            _stage = null;
        }

        // Dùng vị trí tâm cho cả ra/vào và giảm sát thương, không tính phần rìa collider.
        private void Update() => CheckEntries();

        private void CheckEntries()
        {
            if (_trait.StunSeconds <= 0 && _trait.DrainCurrentPercent <= 0) return;
            foreach (Damageable foe in _zone.Find(!_friendly))
            {
                if (!_zone.Rolled.Add(foe)) continue;
                foe.TryGetComponent(out StatusEffects status);
                int scale = status != null && status.IsBoss ? _trait.BossEffectPercent : 100;
                if (_trait.StunSeconds > 0 && status != null)
                {
                    float duration = _trait.StunSeconds * scale / 100f;
                    if (!status.ApplyDomainStun(duration)) continue;
                    CombatText.Show(foe.transform.position + Vector3.up, $"Choáng {duration:0.#}s", CombatText.Notice);
                }
                if (_trait.DrainCurrentPercent > 0)
                {
                    int percent = _trait.DrainCurrentPercent * scale / 100;
                    var stats = foe.Stats;
                    foe.DrainHealth((long)(stats.Hp * (decimal)percent / 100), _caster);
                    stats.DrainKi((long)(stats.Ki * (decimal)percent / 100));
                    CombatText.Show(foe.transform.position + Vector3.up, $"-{percent}% HP/KI", CombatText.Notice);
                }
                if (_frames != null && _frames.Length > 0)
                    FrameFx.Burst("Skill8_Seal", _frames, null, _color, foe.transform.position, 0.5f, 12);
            }
        }

        public static float SpeedFactor(Damageable actor) => Factor(actor, false);
        public static float DamageFactor(MaPhap.Stats.CharacterStats source) =>
            Active.Count == 0 || source == null ? 1f : Factor(Damageable.Find(source), true);

        private static float Factor(Damageable actor, bool damage)
        {
            if (actor == null) return 1f;
            foreach (DomainField f in Active)
            {
                if (actor.gameObject.scene != f.gameObject.scene || !f._zone.Allows(actor) || actor.Friendly == f._friendly || !f._zone.Contains(actor.transform.position)) continue;
                float scale = actor.TryGetComponent(out StatusEffects status) && status.IsBoss ? f._trait.BossEffectPercent / 100f : 1f;
                return 1f - (damage ? f._trait.DamageCutPercent : f._trait.SlowPercent) * scale / 100f;
            }
            return 1f;
        }
    }
}
