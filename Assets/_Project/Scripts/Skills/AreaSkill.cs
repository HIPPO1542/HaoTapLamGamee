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
            if (element == null || element.Skill4.Duration <= 0f || !LockInRange(element.Skill4.CastRangePixels / 32f * RangeMultiplier) || !TryBegin(out _)) return false;
            Skill4Trait t = element.Skill4;
            int level = _level;
            float dir = _motor.FacingRight ? 1f : -1f, radius = t.RadiusPixels / 32f * RangeMultiplier;
            Vector2 me = transform.position;
            ShowPose(_castSprite);
            Damageable aim = FindAim(me, dir, t.CastRangePixels / 32f * RangeMultiplier);
            Vector2 center = aim != null ? (Vector2)aim.transform.position : me;
            if (aim != null) ShowPulse(element, me, center);

            switch (t.Kind)
            {
                case AreaKind.NeedleStrip:
                    Vector2 strip = new Vector2(t.StripPixels.x * RangeMultiplier, t.StripPixels.y) / 32f;
                    Vector2 stripCenter = aim != null ? center : me + Vector2.right * dir * (0.3f + strip.x * 0.5f);
                    SkillZone.Box(this, "Skill4_Needles", stripCenter, strip, t.Duration, t.Interval,
                        z => Damage(z, element, level, t.TickPercent));
                    SwordVolley.Spawn(me, dir, stripCenter, strip, t.Duration, element.AreaFrames, element.HitFrames, CastTarget);
                    break;
                case AreaKind.SporeField:
                    var wraps = new Dictionary<Damageable, StagedFx>();
                    float wither = Time.time + t.Duration;
                    Spread(element.AreaFrames, center, radius, 2f, 0.75f, 4, 18f, 3, 4, t.Duration);
                    SkillTargets.InCircle(center, radius, false, _found);
                    SkillTargets.Restrict(_found, CastTarget);
                    Wrap(wraps, _found, element.AreaFrames, wither);
                    SkillZone.Circle(this, "Skill4_Spores", center, radius, t.Duration, t.Interval, z =>
                    {
                        Wrap(wraps, Damage(z, element, level, t.TickPercent), element.AreaFrames, wither);
                        foreach (Damageable d in z.Find(true)) HealAlly(d, t.HealPercent * SkillLevelRules.DamageMultiplier(level));
                    });
                    break;
                case AreaKind.FrostField:
                    // Hệ Thủy dập lửa trên người mình và đồng đội (tương khắc ô 4–5).
                    SkillTargets.InCircle(center, radius, true, _found);
                    foreach (Damageable d in _found) d.GetComponent<StatusEffects>()?.ClearBurn();
                    var stay = new Dictionary<Damageable, int>();
                    int freezeTicks = Mathf.Max(1, Mathf.RoundToInt(t.FreezeAfter / t.Interval));
                    SkillZone.Circle(this, "Skill4_Frost", center, radius, t.Duration, t.Interval, z =>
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
                    });
                    RainFx.Spawn(center, radius, t.Duration, element.AreaLoop, element.Drop, element.AreaFrames);
                    break;
                case AreaKind.Explosion:
                    // Cột lửa giữa vùng phụt trước, hai bên phụt theo, rồi cả mặt đất cháy tới hết giờ.
                    Spread(element.AreaFrames, center, radius, 2f, 0.85f, 3, 23f);
                    Spread(element.AreaLoop, center, radius, 1.6f, 0.72f, 3, 10f, 0, element.AreaLoop.Length - 1, t.Duration);
                    SkillZone fire = SkillZone.Circle(this, "Skill4_Fire", center, radius, t.Duration, t.Interval,
                        z => Damage(z, element, level, t.TickPercent));
                    Damage(fire, element, level, t.BurstPercent);
                    break;
                case AreaKind.Quake:
                    _myStatus?.ClearSlow(); // hệ Thổ dùng ô 4–5 thì hết chậm (tương khắc)
                    SkillZone quake = SkillZone.Circle(this, "Skill4_Quake", center, radius, 0.5f, 0.5f, null);
                    // Chông đá đâm lên từ tâm ra hai bên.
                    Spread(element.AreaFrames, center, radius, 1.45f, 0.85f, 3, 20f, 2, 3, 0.5f);
                    foreach (Damageable d in Damage(quake, element, level, t.BurstPercent))
                    {
                        if (!(d.GetComponent<ICrowdControl>() is ICrowdControl cc)) continue;
                        float dx = center.x - d.transform.position.x;
                        // Gom quanh mục tiêu là dừng, không kéo vọt qua.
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

        /// <summary>Dựng một hàng hiệu ứng mọc từ mặt đất, lan từ giữa ra hai mép vùng.</summary>
        private static void Spread(Sprite[] frames, Vector2 center, float radius, float step, float scale, int order, float fps,
            int loopFrom = 0, int loopTo = -1, float hold = 0f)
        {
            int half = Mathf.Max(1, Mathf.FloorToInt(radius / step));
            step = Mathf.Max(0f, radius - 0.4f) / half;
            for (int i = -half; i <= half; i++)
            {
                int far = Mathf.Abs(i);
                Vector2 at = SkillGround.Below(new Vector2(center.x + i * step, center.y));
                float size = scale * (far == 0 ? 1.15f : far % 2 == 0 ? 1f : 0.8f), delay = far * 0.04f;
                StagedFx.Spawn("Skill4_Fx", frames, at, size, Mathf.Min(4, order + far % 2), fps, loopFrom, loopTo, Mathf.Max(0f, hold - delay), delay, i < 0);
            }
        }

        /// <summary>Mộc: địch còn trong vùng thì bị dây quấn chặt (chỉ là hình), ra khỏi vùng hoặc gục thì dây héo.</summary>
        private static void Wrap(Dictionary<Damageable, StagedFx> wraps, List<Damageable> inside, Sprite[] frames, float until)
        {
            foreach (Damageable d in new List<Damageable>(wraps.Keys))
            {
                if (d != null && !d.Stats.IsDead && inside.Contains(d)) continue;
                if (wraps[d] != null) wraps[d].End();
                wraps.Remove(d);
            }
            float left = until - Time.time;
            if (left <= 0.1f) return;
            foreach (Damageable d in inside)
                if (!d.Stats.IsDead && !wraps.ContainsKey(d))
                    wraps[d] = StagedFx.Spawn("Skill4_Wrap", frames, SkillGround.Below(d.transform.position), 0.82f, 4, 20f, 3, 4, left, 0f, false, d.transform);
        }

    }
}
