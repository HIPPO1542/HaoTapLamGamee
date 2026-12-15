using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 4: chiêu diện rộng, mỗi hệ một kiểu (số liệu ở <see cref="Skill4Trait"/>).</summary>
    public class AreaSkill : ActiveSkill
    {
        [SerializeField] private Sprite _castSprite;

        private readonly List<Damageable> _found = new List<Damageable>();

        public override Sprite Icon => CurrentElement != null ? CurrentElement.Skill4Icon : null;
        public override string Title => CurrentElement != null ? CurrentElement.Skill4.Name : "";
        public override string Describe() => CurrentElement != null ? CurrentElement.Skill4.Describe() : "";

        protected override int KiCostPercent => CurrentElement != null ? CurrentElement.Skill4.KiCostPercent : 100;

        public override bool TryCast()
        {
            ElementDefinition element = CurrentElement;
            if (element == null || element.Skill4.Duration <= 0f || !TryBegin(out _)) return false;
            Skill4Trait t = element.Skill4;
            int level = _level;
            float dir = _motor.FacingRight ? 1f : -1f, radius = t.RadiusPixels / 32f * RangeMultiplier;
            Vector2 me = transform.position;
            ShowPose(_castSprite);

            switch (t.Kind)
            {
                case AreaKind.NeedleStrip:
                    Vector2 strip = new Vector2(t.StripPixels.x * RangeMultiplier, t.StripPixels.y) / 32f;
                    SkillZone.Box(this, "Skill4_Needles", me + new Vector2(dir * (0.3f + strip.x * 0.5f), 0f), strip, t.Duration, t.Interval,
                        z => Damage(z, element, level, t.TickPercent)).WithVisual(element.Skill4Fx, Color.white, 12);
                    break;
                case AreaKind.SporeField:
                    SkillZone.Circle(this, "Skill4_Spores", me, radius, t.Duration, t.Interval, z =>
                    {
                        Damage(z, element, level, t.TickPercent);
                        foreach (Damageable d in z.Find(true)) HealAlly(d, t.HealPercent * SkillLevelRules.DamageMultiplier(level));
                    }).WithVisual(element.Skill4Fx, Tint(element, 0.55f));
                    break;
                case AreaKind.FrostField:
                    // Hệ Thủy dập lửa trên người mình và đồng đội (tương khắc ô 4–5).
                    SkillTargets.InCircle(me, radius, true, _found);
                    foreach (Damageable d in _found) d.GetComponent<StatusEffects>()?.ClearBurn();
                    var stay = new Dictionary<Damageable, int>();
                    int freezeTicks = Mathf.Max(1, Mathf.RoundToInt(t.FreezeAfter / t.Interval));
                    SkillZone.Circle(this, "Skill4_Frost", me, radius, t.Duration, t.Interval, z =>
                    {
                        List<Damageable> inside = Damage(z, element, level, t.TickPercent);
                        var left = new List<Damageable>(stay.Keys);
                        foreach (Damageable d in left) if (!inside.Contains(d)) stay.Remove(d); // bước ra là đếm lại
                        foreach (Damageable d in inside)
                        {
                            var status = d.GetComponent<StatusEffects>();
                            if (status == null) continue;
                            status.ApplySlow(t.SlowPercent, t.Interval + 0.1f);
                            stay.TryGetValue(d, out int ticks);
                            stay[d] = ++ticks;
                            if (ticks % freezeTicks == 0) status.ApplyFreeze(t.FreezeDuration, t.SlowPercent, 1f);
                        }
                    }).WithVisual(element.Skill4Fx, Tint(element, 0.55f));
                    break;
                case AreaKind.Explosion:
                    Damageable aim = FindAim(me, dir, t.CastRangePixels / 32f * RangeMultiplier);
                    Vector2 center = aim != null ? (Vector2)aim.transform.position : me;
                    SpawnImpact(element, center, 3.5f);
                    SkillZone fire = SkillZone.Circle(this, "Skill4_Fire", center, radius, t.Duration, t.Interval,
                        z => Damage(z, element, level, t.TickPercent)).WithVisual(element.Skill4Fx, Tint(element, 0.6f));
                    Damage(fire, element, level, t.BurstPercent);
                    break;
                case AreaKind.Quake:
                    _myStatus?.ClearSlow(); // hệ Thổ dùng ô 4–5 thì hết chậm (tương khắc)
                    SkillZone quake = SkillZone.Circle(this, "Skill4_Quake", me, radius, 0.5f, 0.5f, null)
                        .WithVisual(element.Skill4Fx, Tint(element, 0.6f));
                    SpawnImpact(element, me + new Vector2(0f, -0.5f), 2.5f);
                    foreach (Damageable d in Damage(quake, element, level, t.BurstPercent))
                    {
                        if (!(d.GetComponent<ICrowdControl>() is ICrowdControl cc)) continue;
                        float dx = me.x - d.transform.position.x;
                        // Kéo tới sát người là dừng, không kéo vọt qua.
                        cc.Push(Mathf.Sign(dx) * Mathf.Min(t.PullPixels / 32f, Mathf.Max(0f, Mathf.Abs(dx) - 0.6f)), 0.2f);
                        cc.Taunt(GetComponent<Damageable>(), t.TauntDuration);
                    }
                    if (_buffs != null) _buffs.Apply(new CombatBuff { Name = t.Name, Duration = t.TauntDuration, DamageTakenPercent = -t.SelfReducePercent });
                    break;
            }
            return true;
        }

        /// <summary>Đánh mọi địch trong vùng. Mỗi lần dùng chiêu, mỗi mục tiêu chỉ gieo hiệu ứng hệ một lần.</summary>
        private List<Damageable> Damage(SkillZone zone, ElementDefinition element, int level, float percent)
        {
            var hit = new List<Damageable>(zone.Find(false));
            foreach (Damageable d in hit) HitTarget(element, level, d, percent, zone.Rolled.Add(d), false);
            return hit;
        }

        private static Color Tint(ElementDefinition element, float alpha)
        {
            Color c = element.EnergyColor;
            c.a = alpha;
            return c;
        }
    }
}
