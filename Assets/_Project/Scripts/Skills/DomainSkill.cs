using System.Collections;
using MaPhap.Combat;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 8: Lĩnh Vực (số liệu ở <see cref="DomainTrait"/>). Vận chiêu rồi mở vùng tại chỗ đang đứng.</summary>
    public class DomainSkill : ActiveSkill
    {
        private const float StatusInterval = 0.25f;

        [SerializeField] private Sprite _castSprite;
        [SerializeField] private PlayerDomain _domain;

        private bool _casting;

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

        private IEnumerator Cast(DomainDefinition d, int level)
        {
            DomainTrait t = d.Trait;
            _casting = true;
            ShowPose(_castSprite);
            // Trời sập tối và năng lượng trồi dưới chân: báo đang vận chiêu.
            DomainStage stage = DomainStage.Begin(d.White, d.Color, t.CastTime);
            StagedFx charge = StagedFx.Spawn("Skill8_Charge", d.EdgeFrames, SkillGround.Below(transform.position), 0.9f, 12, 9f,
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
            float power = SkillLevelRules.DamageMultiplier(level);
            int seconds = 0;
            int perSecond = Mathf.RoundToInt(1f / StatusInterval), ticks = 0;
            SkillZone zone = SkillZone.Circle(this, "Skill8_Domain", transform.position, t.RadiusPixels / 32f * SkillLevelRules.RangeMultiplier(level),
                t.Duration, StatusInterval, z =>
                {
                    ticks++;
                    Weaken(z, t, ticks * StatusInterval);
                    if (ticks % perSecond == 0) EverySecond(z, t, level, power, ++seconds);
                });
            stage.Open(zone.Center, zone.Radius, t.Duration, d.CoreFrames, d.EdgeFrames, d.Type == DomainType.Quang);
            DomainField.Open(zone, t, true, _buffs);
            Weaken(zone, t, 0f);
            if (t.CooldownSpeedPercent > 0 && _buffs != null)
                _buffs.Apply(new CombatBuff { Name = t.Name, Duration = t.Duration, CooldownSpeedPercent = t.CooldownSpeedPercent });
        }

        /// <summary>Tâm Linh: đảo hướng và giảm Giáp khi còn trong vùng.</summary>
        private static void Weaken(SkillZone zone, in DomainTrait t, float elapsed)
        {
            if (t.GiapReducePercent <= 0 && t.ReverseDuration <= 0f) return;
            foreach (Damageable foe in zone.Find(false))
            {
                var status = foe.GetComponent<StatusEffects>();
                if (status == null) continue;
                float scale = status.IsBoss ? t.BossEffectPercent / 100f : 1f;
                status.ApplyGiapBreak(Mathf.RoundToInt(t.GiapReducePercent * scale), StatusInterval + 0.1f);
                float left = t.ReverseDuration * scale - elapsed;
                if (left > 0f) status.ApplyConfuse(Mathf.Min(left, StatusInterval + 0.1f));
            }
        }

        private void EverySecond(SkillZone zone, in DomainTrait t, int level, float power, int second)
        {
            if (t.HealPercent > 0f)
                foreach (Damageable ally in zone.Find(true))
                {
                    HealAlly(ally, t.HealPercent * power);
                    if (t.CleanseEvery > 0 && second % t.CleanseEvery == 0 && ally.TryGetComponent(out StatusEffects status)) status.CleanseOne();
                }
            if (t.TrueDamagePercent <= 0f && t.KiDrainPercent <= 0f) return;
            foreach (Damageable foe in zone.Find(false))
            {
                if (t.KiDrainPercent > 0f)
                {
                    bool boss = foe.TryGetComponent(out StatusEffects status) && status.IsBoss;
                    foe.Stats.DrainKi((long)(foe.Stats.MaxKi * t.KiDrainPercent * (boss ? t.BossEffectPercent / 100f : 1f) / 100f));
                }
                // Hiện chỉ có quái; khi có PvP thì chỉ áp cho người chơi hệ Ám Ảnh.
                if (t.TrueDamagePercent > 0f) HitTarget(null, level, foe, t.TrueDamagePercent, false, false, 100);
            }
        }
    }
}
