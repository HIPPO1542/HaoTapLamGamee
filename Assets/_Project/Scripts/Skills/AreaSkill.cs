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
            if (aim != null)
            {
                ShowPulse(element, me, center, level);
                if (t.Kind != AreaKind.NeedleStrip) ElementBurst.Show(element, aim, level);
            }

            var targets = new List<Damageable>();
            if (t.Kind == AreaKind.NeedleStrip)
            {
                Vector2 strip = new Vector2(t.StripPixels.x * RangeMultiplier, t.StripPixels.y) / 32f;
                if (aim == null) center = me + Vector2.right * dir * (0.3f + strip.x * 0.5f);
                SkillTargets.InBox(center, strip, false, targets);
                SwordVolley.Spawn(me, dir, t.Duration, element.AreaFrames, element.HitFrames, targets, level);
            }
            else SkillTargets.InCircle(center, radius, false, targets);

            if (t.Kind == AreaKind.SporeField || t.Kind == AreaKind.FrostField)
            {
                var allies = new List<Damageable>();
                SkillTargets.InCircle(center, radius, true, allies);
                if (t.Kind == AreaKind.SporeField)
                    HealOverTime(allies, element, t.Duration, t.Interval, t.HealPercent * SkillLevelRules.DamageMultiplier(level));
                else
                {
                    foreach (Damageable ally in allies) ally.GetComponent<StatusEffects>()?.ClearBurn();
                    RainFx.Spawn(center, radius, t.Duration, element.AreaLoop, element.Drop, element.AreaFrames, aim, level);
                }
            }

            if (t.Kind == AreaKind.Quake)
            {
                _myStatus?.ClearSlow();
                if (_buffs != null) _buffs.Apply(new CombatBuff { Name = t.Name, Duration = t.TauntDuration, DamageTakenPercent = -t.SelfReducePercent });
            }

            float size = SkillLook.Size(level);
            int tier = SkillLook.Tier(level), shown = 0;
            // Thổ mọc chông kín chân quái, nên linh thể đứng phía sau nó.
            Vector2 post = t.Kind == AreaKind.Quake ? center + Vector2.right * (dir * 1.9f) : center;
            SkillLook.Spirit(element.Spirit, post, level, dir < 0f, Mathf.Min(1.1f, t.Duration * 0.5f));
            foreach (Damageable foe in targets)
            {
                Vector2 at = SkillGround.Below(foe.transform.position);
                if (shown++ < MaxDetailed) Satellites(element, t, at, tier, size);
                switch (t.Kind)
                {
                    case AreaKind.SporeField:
                        StagedFx.Spawn("Skill4_Wrap", element.AreaFrames, at, 1.05f * size, 4, 17f, 3, 4, t.Duration, parent: foe.transform);
                        break;
                    case AreaKind.Explosion:
                        StagedFx.Spawn("Skill4_Fx", element.AreaFrames, at, 1.05f * size, 4, 17f);
                        StagedFx.Spawn("Skill4_Embers", element.AreaLoop, at, 0.74f * size, 4, 12f, 0, element.AreaLoop.Length - 1,
                            t.Duration, parent: foe.transform);
                        break;
                    case AreaKind.Quake:
                        StagedFx.Spawn("Skill4_Fx", element.AreaFrames, at, size, 4, 22f, 2, 3, 0.44f);
                        break;
                }
                if (t.BurstPercent > 0) HitTarget(element, level, foe, t.BurstPercent, true, false);
                if (t.Kind != AreaKind.Quake || foe.Stats.IsDead || !(foe.GetComponent<ICrowdControl>() is ICrowdControl cc)) continue;
                float dx = center.x - foe.transform.position.x;
                cc.Push(Mathf.Sign(dx) * Mathf.Min(t.PullPixels / 32f, Mathf.Max(0f, Mathf.Abs(dx) - 0.6f)), 0.2f);
                cc.Taunt(GetComponent<Damageable>(), t.TauntDuration);
            }

            if (t.TickPercent <= 0) return true;
            int freezeTicks = Mathf.Max(1, Mathf.RoundToInt(t.FreezeAfter / t.Interval));
            StartCoroutine(RepeatOn(targets, false, t.Duration, t.Interval, (foe, tick) =>
            {
                HitTarget(element, level, foe, t.TickPercent, tick == 1 && t.BurstPercent <= 0, false);
                if (foe.Stats.IsDead) return;
                if (t.Kind == AreaKind.FrostField && foe.TryGetComponent(out StatusEffects status))
                {
                    status.ApplySlow(t.SlowPercent, t.Interval + 0.1f);
                    bool frozen = tick % freezeTicks == 0 && status.ApplyFreeze(t.FreezeDuration, t.SlowPercent, 1f);
                    SpawnImpact(element, foe.transform.position, frozen ? 1.2f : 0.52f, level);
                }
                else if (t.Kind == AreaKind.SporeField || t.Kind == AreaKind.Explosion)
                    SpawnImpact(element, foe.transform.position, 0.54f, level);
            }));
            return true;
        }

        /// <summary>Chỉ vài con đầu có cột phụ, đánh đông quái không rối màn hình.</summary>
        private const int MaxDetailed = 3;

        /// <summary>Từ cấp 3: cột phụ mọc lan ra hai bên quái, mỗi bậc thêm một cặp, càng xa càng thấp và trễ hơn.</summary>
        private static void Satellites(ElementDefinition element, in Skill4Trait t, Vector2 at, int tier, float size)
        {
            if (t.Kind == AreaKind.NeedleStrip || t.Kind == AreaKind.FrostField) return; // kiếm và mưa tự dày thêm
            for (int i = 0; i < tier * 2; i++)
            {
                int pair = i / 2;
                float side = i % 2 == 0 ? 1f : -1f;
                Vector2 spot = SkillGround.Below(at + new Vector2(side * (0.85f + pair * 0.72f) * size, 0.6f));
                StagedFx.Spawn("Skill4_Side", element.AreaFrames, spot, size * (0.66f - pair * 0.13f), 3, 18f, delay: 0.09f + pair * 0.08f, flip: side < 0f);
            }
        }
    }
}
