using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 4: chiêu diện rộng, mỗi hệ một kiểu (số liệu ở <see cref="Skill4Trait"/>).</summary>
    public class AreaSkill : ActiveSkill
    {
        private static readonly Unity.Profiling.ProfilerMarker MeasureArea = new Unity.Profiling.ProfilerMarker("MaPhap.Area");
        [SerializeField] private Sprite _castSprite;

        public override Sprite Icon => CurrentElement != null ? CurrentElement.Skill4Icon : null;
        public override string Title => CurrentElement != null ? CurrentElement.Skill4.Name : "";
        public override string Describe() => CurrentElement != null ? CurrentElement.Skill4.Describe()
            + (CurrentElement.Type == ElementType.Hoa ? " +40% sát thương khi địch đang vận chiêu." : "") : "";

        protected override int KiCostPercent => CurrentElement != null ? CurrentElement.Skill4.KiCostPercent : 100;

        public override bool TryCast()
        {
            using var measurement = MeasureArea.Auto();
            ElementDefinition element = CurrentElement;
            if (element == null || element.Skill4.Duration <= 0f || !LockInRange(element.Skill4.CastRangePixels / 32f * RangeMultiplier) || !TryBegin(out _)) return false;
            Skill4Trait t = element.Skill4;
            int level = _level;
            float dir = _motor.FacingRight ? 1f : -1f, radius = t.RadiusPixels / 32f * RangeMultiplier;
            Vector2 me = transform.position;
            ShowPose(_castSprite);
            Damageable aim = FindAim(me, dir, t.CastRangePixels / 32f * RangeMultiplier);
            Vector2 center = aim != null ? (Vector2)aim.transform.position : me;
            if (aim != null) ShowPulse(element, me, center, level, true);

            var targets = UnityEngine.Pool.ListPool<Damageable>.Get();
            if (t.Kind == AreaKind.NeedleStrip)
            {
                Vector2 strip = new Vector2(t.StripPixels.x * RangeMultiplier, t.StripPixels.y) / 32f;
                if (aim == null) center = me + Vector2.right * dir * (0.3f + strip.x * 0.5f);
                SkillTargets.InBox(center, strip, false, targets, source: this);
                SwordVolley.Spawn(me, dir, t.Duration, element.AreaFrames, element.HitFrames, targets, level, _motor.LightFx);
            }
            else SkillTargets.InCircle(center, radius, false, targets, source: this);

            if (t.Kind == AreaKind.SporeField || t.Kind == AreaKind.FrostField)
            {
                var allies = UnityEngine.Pool.ListPool<Damageable>.Get();
                SkillTargets.InCircle(center, radius, true, allies, source: this);
                if (t.Kind == AreaKind.SporeField)
                    HealOverTime(allies, element, t.Duration, t.Interval, t.HealPercent * SkillLevelRules.DamageMultiplier(level), pooled: true);
                else
                {
                    foreach (Damageable ally in allies) ally.GetComponent<StatusEffects>()?.ClearBurn();
                    UnityEngine.Pool.ListPool<Damageable>.Release(allies);
                    RainFx.Spawn(center, radius, t.Duration, element.AreaLoop, element.Drop, element.AreaFrames, aim, level, _motor.ReduceParticles, _motor.LightFx);
                }
            }

            if (t.Kind == AreaKind.Quake)
            {
                _myStatus?.ClearSlow();
                if (_buffs != null) _buffs.Apply(new CombatBuff { Name = t.Name, Duration = t.TauntDuration, DamageTakenPercent = -t.SelfReducePercent });
            }

            Vector2 focal = aim != null ? center : targets.Count > 0 ? (Vector2)targets[0].transform.position : me;
            SkillLook.Rank(4, level, focal + Vector2.up * .45f, element.EnergyColor, _motor.LightFx);
            float size = SkillLook.Compact(level) * (_motor.LightFx ? 0.74f : 1f);
            int tier = SkillLook.Tier(level), shown = 0;
            // Thổ mọc chông kín chân quái, nên linh thể đứng phía sau nó.
            Vector2 post = t.Kind == AreaKind.Quake ? center + Vector2.right * (dir * 1.9f) : center;
            if (!_motor.LightFx) SkillLook.Spirit(element.Spirit, post, level, dir < 0f, Mathf.Min(0.42f, t.Duration * 0.5f), 0.72f)?.Muted();
            foreach (Damageable foe in targets)
            {
                Vector2 at = SkillGround.Below(foe.transform.position);
                if (!_motor.LightFx && shown++ < MaxDetailed) Satellites(element, t, at, tier, size);
                switch (t.Kind)
                {
                    case AreaKind.SporeField:
                        StagedFx.Spawn("Skill4_Wrap", element.AreaFrames, at, 0.92f * size, 4, 20f, 3, 4, t.Duration, parent: foe.transform)?.Muted();
                        break;
                    case AreaKind.Explosion:
                        StagedFx.Spawn("Skill4_Fx", element.AreaFrames, at, 1.05f * size, 4, 24f)?.Muted();
                        StagedFx.Spawn("Skill4_Embers", element.AreaLoop, at, 0.56f * size, 4, 12f, 0, element.AreaLoop.Length - 1,
                            t.Duration, parent: foe.transform)?.Muted();
                        break;
                    case AreaKind.Quake:
                        StagedFx.Spawn("Skill4_Fx", element.AreaFrames, at, size, 4, 26f, 2, 3, 0.26f)?.Muted();
                        break;
                }
                if (t.BurstPercent > 0) HitTarget(element, level, foe, t.BurstPercent, true, false);
                if (t.Kind != AreaKind.Quake || foe.Stats.IsDead || !(foe.GetComponent<ICrowdControl>() is ICrowdControl cc)) continue;
                float dx = center.x - foe.transform.position.x;
                cc.Push(Mathf.Sign(dx) * Mathf.Min(t.PullPixels / 32f, Mathf.Max(0f, Mathf.Abs(dx) - 0.6f)), 0.2f);
                cc.Taunt(GetComponent<Damageable>(), t.TauntDuration);
            }

            if (t.TickPercent <= 0)
            {
                UnityEngine.Pool.ListPool<Damageable>.Release(targets);
                return true;
            }
            int freezeTicks = Mathf.Max(1, Mathf.RoundToInt(t.FreezeAfter / t.Interval));
            StartCoroutine(RepeatOn(targets, false, t.Duration, t.Interval, (foe, tick) =>
            {
                HitTarget(element, level, foe, t.TickPercent, tick == 1 && t.BurstPercent <= 0, false);
                if (foe.Stats.IsDead) return;
                if (t.Kind == AreaKind.FrostField && foe.TryGetComponent(out StatusEffects status))
                {
                    status.ApplySlow(t.SlowPercent, t.Interval + 0.1f);
                    bool frozen = tick % freezeTicks == 0 && status.ApplyFreeze(t.FreezeDuration, t.SlowPercent, 1f);
                    SkillLook.Contact(element, foe.transform.position, frozen ? 1.2f : 0.42f, level);
                }
                else if (t.Kind == AreaKind.SporeField || t.Kind == AreaKind.Explosion)
                    SkillLook.Contact(element, foe.transform.position, 0.54f, level);
            }, pooled: true));
            return true;
        }

        /// <summary>Chỉ vài con đầu có cột phụ, đánh đông quái không rối màn hình.</summary>
        private const int MaxDetailed = 1;

        private static void Satellites(ElementDefinition element, in Skill4Trait t, Vector2 at, int tier, float size)
        {
            if (t.Kind == AreaKind.NeedleStrip || t.Kind == AreaKind.FrostField) return; // kiếm và mưa tự dày thêm
            if (tier < 1) return;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 spot = SkillGround.Below(at + new Vector2(side * 0.75f * size, 0.6f));
                StagedFx.Spawn("Skill4_Side", element.AreaFrames, spot, size * 0.36f, 3, 28f,
                    delay: 0.045f, flip: side < 0f)?.Muted();
            }
        }
    }
}
