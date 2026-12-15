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
            if (!TryBegin(out _)) return false;
            ShowPose(_castSprite);

            if (radius > 0f)
            {
                Color tint = v.Color;
                tint.a = 0.6f;
                float show = v.Type == VariantType.TrieuHoan ? c.ControlDuration : 0.5f;
                SkillZone.Circle(this, "Skill7_Zone", center, radius, show, show, null).WithVisual(v.ControlFx, tint, 12);
                SkillTargets.InCircle(center, radius, false, _found);
            }
            else
            {
                SpawnLine(v.ControlFx, center, target.transform.position, c.ControlDuration * 0.5f);
                _found.Clear();
                _found.Add(target);
            }

            foreach (Damageable d in _found.ToArray())
            {
                HitTarget(null, _level, d, c.HitPercent, false, d == target);
                SpawnImpact(v, d.transform.position, 1.1f);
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
    }
}
