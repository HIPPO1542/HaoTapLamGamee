using System.Collections;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 8: Lĩnh Vực (số liệu ở <see cref="DomainTrait"/>). Vận chiêu rồi mở vùng tại chỗ đang đứng.</summary>
    public class DomainSkill : ActiveSkill
    {

        [SerializeField] private Sprite _castSprite;
        [SerializeField] private PlayerDomain _domain;

        private bool _casting;
        public bool Casting => _casting;

        private DomainDefinition Current => _domain != null ? _domain.Current : null;

        public override Sprite Icon => Current != null ? Current.Icon : null;
        public override string Title => Current != null ? $"[{Current.DisplayName}] {Current.Trait.Name}" : "";
        public override string Describe() => Current != null ? Current.Describe() : "";

        public override bool TryCast()
        {
            DomainDefinition d = Current;
            if (d == null || _casting || !TryBegin(out _)) return false;
            StartCoroutine(Cast(d, _level));
            return true;
        }

        public override void CancelRunning()
        {
            base.CancelRunning();
            _casting = false;
        }

        private IEnumerator Cast(DomainDefinition d, int level)
        {
            DomainTrait t = d.Trait;
            _casting = true;
            ShowPose(_castSprite);
            // Nền tối nhẹ và năng lượng trồi dưới chân: báo đang vận chiêu.
            SkillLook.Rank(8, level, (Vector2)transform.position + Vector2.up * 1.04f, d.Color, _motor.LightFx);
            DomainStage stage = DomainStage.Begin(d.White, d.Color, t.CastTime, _motor && _motor.LightFx);
            StagedFx charge = StagedFx.Spawn("Skill8_Charge", d.EdgeFrames, SkillGround.Below(transform.position), 0.72f * SkillLook.Size(level), -1, 9f,
                0, d.EdgeFrames.Length - 1, t.CastTime, 0f, false, transform);
            float end = Time.time + t.CastTime;
            while (Time.time < end && CanAct && !_stats.Stats.IsDead) yield return null;
            _casting = false;
            if (!CanAct || _stats.Stats.IsDead)
            {
                if (charge != null) Destroy(charge.gameObject);
                stage.Close();
                Notice("Bị ngắt chiêu");
                yield break;
            }
            OpenField(d, level, stage);
        }

        private void OpenField(DomainDefinition d, int level, DomainStage stage)
        {
            DomainTrait t = d.Trait;
            SkillZone zone = SkillZone.Circle(this, "Skill8_Domain", transform.position,
                t.RadiusPixels / 32f * SkillLevelRules.RangeMultiplier(level), t.Duration, t.Duration, null);
            stage.Open(zone.Center, zone.Radius, t.Duration, d.CoreFrames, d.EdgeFrames, d.Spirit, level, _motor != null && !_motor.FacingRight);
            DomainField.Open(zone, t, true, stage, d.EdgeFrames, d.Color, _stats.Stats);
        }
    }
}
