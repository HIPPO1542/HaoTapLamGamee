using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 7: chiêu khống chế Dị Biến (số liệu ở <see cref="VariantControl"/>). Siêu Quái miễn tê liệt, trói và giam.</summary>
    public class VariantControlSkill : ActiveSkill
    {
        [SerializeField] private Sprite _castSprite;
        [SerializeField] private PlayerVariant _variant;
        [Tooltip("Ô 6, để biết linh thú đang ở đâu")]
        [SerializeField] private VariantAttackSkill _summoner;

        private readonly List<Damageable> _found = new List<Damageable>();

        private VariantDefinition Current => _variant != null ? _variant.Current : null;

        public override Sprite Icon => Current != null ? Current.ControlIcon : null;
        public override string Title => Current != null ? $"[{Current.DisplayName}] {Current.Control.Name}" : "";
        public override string Describe() => Current != null ? Current.DescribeControl() : "";

        protected override int KiCostPercent => Current != null ? Current.KiCostPercent : 100;

        public override bool TryCast()
        {
            VariantDefinition v = Current;
            if (v == null || !IsReady) return false;
            VariantControl c = v.Control;
            float dir = _motor.FacingRight ? 1f : -1f, radius = c.RadiusPixels / 32f * RangeMultiplier;
            Vector2 center = transform.position;
            Damageable target = null;
            if (c.RangePixels > 0f)
            {
                target = FindAim(center, dir, c.RangePixels / 32f * RangeMultiplier);
                if (target == null)
                {
                    Notice("Không có mục tiêu");
                    return false;
                }
                if (radius > 0f) center = target.transform.position;
            }
            else if (v.Type == VariantType.TrieuHoan)
            {
                if (_summoner == null || _summoner.Pet == null)
                {
                    Notice("Cần có linh thú");
                    return false;
                }
                center = _summoner.Pet.transform.position;
            }
            if (radius > 0f && c.RangePixels <= 0f && Chosen != null)
            {
                if (Vector2.Distance(center, Chosen.transform.position) > radius)
                {
                    Notice("Mục tiêu ngoài tầm");
                    return false;
                }
                target = Chosen;
                center = target.transform.position;
            }
            if (!TryBegin(out _)) return false;
            ShowPose(_castSprite);
            if (SkillLook.Tier(_level) == 0) CastFlare(v, true);
            else SkillLook.Rank(7, _level, target != null ? (Vector2)target.transform.position : center, v.Color, _motor.LightFx);
            if (!_motor.ReduceParticles)
                SkillLook.Spirit(v.Spirit, (Vector2)transform.position - Vector2.right * (dir * .72f),
                    _level, dir < 0f, .38f, .68f)?.Muted();

            if (radius > 0f)
            {
                ShowZone(v, center, radius, c.ControlDuration, _level);
                SkillTargets.InCircle(center, radius, false, _found, source: this);
            }
            else
            {
                SpawnLine(v.ControlFx, center, target.transform.position, Mathf.Min(0.32f, c.ControlDuration * 0.5f), _level);
                _found.Clear();
                _found.Add(target);
            }

            foreach (Damageable d in _found.ToArray())
            {
                HitTarget(null, _level, d, c.HitPercent, false, d == target);
                SpawnImpact(v, d.transform.position, 0.46f, _level);
                if (d.Stats.IsDead) continue;
                var status = d.GetComponent<StatusEffects>();
                var body = d.GetComponent<ICrowdControl>();
                switch (v.Type)
                {
                    case VariantType.Loi:
                        body?.Interrupt(); // ngắt đòn cả với Siêu Quái, Boss
                        if (status != null) status.ApplyParalyze(c.ControlDuration, c.AfterPercent, c.AfterDuration);
                        break;
                    case VariantType.Phong:
                        float dx = d.transform.position.x - center.x;
                        body?.Push((dx >= 0f ? 1f : -1f) * c.PushPixels / 32f, 0.3f);
                        break;
                    case VariantType.AmAnh:
                        if (status != null) status.ApplyRoot(c.ControlDuration);
                        break;
                    case VariantType.TrieuHoan:
                        body?.Confine(center.x, radius, c.ControlDuration);
                        break;
                }
            }
            if (v.Type == VariantType.Phong && _buffs != null)
                _buffs.Apply(new CombatBuff { Name = c.Name, Duration = c.AfterDuration, MoveSpeedPercent = c.AfterPercent });
            return true;
        }

        /// <summary>Sét giáng khắp vùng, đao gió chém ra hai phía, hoặc nanh linh hồn cắm thành chuồng.</summary>
        private void ShowZone(VariantDefinition v, Vector2 center, float radius, float duration, int level)
        {
            Sprite[] frames = v.ControlFrames;
            float size = SkillLook.Size(level);
            int tier = DetailTier(level);
            switch (v.Type)
            {
                case VariantType.Loi:
                    for (int i = 0; i < 3; i++)
                    {
                        float x = center.x + (i == 0 ? 0f : (i % 2 == 0 ? 1f : -1f) * radius * 0.88f);
                        StagedFx.Spawn("Skill7_Bolt", frames, SkillGround.Below(new Vector2(x, center.y)), i == 0 ? 0.66f : 0.43f, 4, 24f, delay: i * 0.05f,
                            flip: i % 2 == 0, widthScale: (i == 0 ? 0.34f : 0.24f) * size)?.Muted();
                    }
                    break;
                case VariantType.Phong:
                    for (int wave = 0; wave <= Mathf.Min(1, tier); wave++)
                        for (int side = -1; side <= 1; side += 2)
                            StagedFx.Spawn("Skill7_Wind", frames, SkillGround.Below(center) + new Vector2(side * 0.8f, 0f), (0.82f - 0.1f * wave) * size, 4, 13f, 0, -1, 0f, wave * 0.08f, side < 0)
                                ?.Moving(new Vector2(side * radius / 0.38f, 0f));
                    break;
                case VariantType.TrieuHoan:
                    for (int i = 0; i < 4; i++)
                    {
                        float at = i < 2 ? 1f : 0.45f, side = i % 2 == 0 ? 1f : -1f;
                        StagedFx.Spawn("Skill7_Fang", frames, SkillGround.Below(center + new Vector2(side * radius * at, 0f)), (i < 2 ? 0.9f : 0.48f) * size, 4,
                            18f, 2, 4, duration, i < 2 ? 0f : 0.07f, side > 0f);
                    }
                    break;
            }
        }
    }
}
