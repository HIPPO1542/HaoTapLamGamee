using System;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>
    /// Ô 2: chiêu tầm xa một mục tiêu, mỗi hệ một kiểu (số liệu ở <see cref="Skill2Trait"/>).
    /// Viên đạn bay thật, trúng mục tiêu đầu tiên trên đường bay; mục tiêu tránh được.
    /// </summary>
    public class RangedStrikeSkill : ActiveSkill
    {
        [SerializeField] private Sprite _castSprite;

        public override Sprite Icon => CurrentElement == null ? null : CurrentElement.ShotFrames.Length > 0 ? CurrentElement.ShotFrames[0] : CurrentElement.Skill2Sprite;
        public override string Title => CurrentElement != null ? CurrentElement.Skill2.Name : "";
        public override string Describe() => CurrentElement != null ? CurrentElement.Skill2.Describe() : "";

        protected override int KiCostPercent => CurrentElement != null ? CurrentElement.Skill2.KiCostPercent : 100;

        public override bool TryCast()
        {
            ElementDefinition element = CurrentElement;
            if (element == null || element.Skill2.Count <= 0 || !LockInRange(element.Skill2.RangePixels / 32f * RangeMultiplier) || !TryBegin(out _)) return false;
            Skill2Trait t = element.Skill2;
            bool right = _motor == null || _motor.FacingRight;
            float dir = right ? 1f : -1f;
            float range = t.RangePixels / 32f * SkillLevelRules.RangeMultiplier(_level);
            Vector2 body = (Vector2)transform.position + new Vector2(0f, 0.05f);
            var cast = new Cast(element, _level, CastTarget);
            // Ngắm vào quái đang chọn (hoặc con gần nhất) ở phía trước, kể cả khi mình đang bay. Không có ai thì bắn thẳng.
            Damageable aim = FindAim(body, dir, range);
            Vector2 toAim = aim != null ? (Vector2)aim.transform.position - body : new Vector2(dir * range, 0f);
            Vector2 aimDir = toAim.sqrMagnitude > 1e-4f ? toAim.normalized : new Vector2(dir, 0f);
            Vector2 origin = body + aimDir * Mathf.Min(0.35f, toAim.magnitude * 0.5f);

            if (t.Arc)
            {
                // Ném vòng cung: rơi đúng chỗ mục tiêu, không có ai thì rơi ở cuối tầm.
                Vector2 end = aim != null ? (Vector2)aim.transform.position : body + new Vector2(dir * range, -0.6f);
                SkillProjectile.Launch(this, cast, t, element, origin, end - origin);
            }
            else
            {
                for (int i = 0; i < t.Count; i++)
                {
                    float angle = CastTarget == null && t.Count > 1 ? Mathf.Lerp(t.SpreadDegrees * 0.5f, -t.SpreadDegrees * 0.5f, i / (t.Count - 1f)) : 0f;
                    Vector2 d = Quaternion.Euler(0f, 0f, angle) * aimDir;
                    SkillProjectile.Launch(this, cast, t, element, origin, d * range);
                }
            }
            ShowPose(_castSprite);
            return true;
        }

        /// <summary>Viên đạn chạm mục tiêu (SkillProjectile gọi).</summary>
        /// <param name="weakenPercent">% sát thương mất vì bay qua Lĩnh Vực Không Gian của địch.</param>
        public void OnProjectileHit(Cast cast, Damageable target, int weakenPercent)
        {
            CharacterStats me = _stats.Stats;
            Skill2Trait t = cast.Element.Skill2;
            float power = SkillLevelRules.DamageMultiplier(cast.Level) * (100 + me.Bonus.DamagePercent) / 100f * (100 - weakenPercent) / 100f;
            var status = target.GetComponent<StatusEffects>();
            if (status != null)
            {
                float now = Time.time;
                if (t.BonusVsPoisoned > 0 && status.State.IsPoisoned(now)) power *= 1f + t.BonusVsPoisoned / 100f;
                if (t.BonusVsSlowed > 0 && (status.State.IsSlowed(now) || status.State.IsFrozen(now))) power *= 1f + t.BonusVsSlowed / 100f;
            }
            var spec = new SkillHitSpec
            {
                Percent = t.DamagePercent * _skill.DamagePercent / 100f * power,
                Flat = (long)Math.Round(t.GiapMultiplier * me.Giap * (double)power),
                CritBonus = t.CritBonus,
                CritMultiplier = t.CritMultiplier,
                ProcBonus = SkillLevelRules.ProcChanceBonus(cast.Level),
                // Bắn nhiều viên chỉ gieo hiệu ứng một lần, để Mộc không hơn hẳn các hệ khác.
                CanProc = !cast.ProcRolled,
            };
            cast.ProcRolled = true;
            SkillHitResult result = SkillHit.Deal(me, cast.Element, target, spec, _rng);
            RaiseDirectHit(target);
            RaiseHit(target, result);
        }

        /// <summary>Một lần bấm chiêu: giữ hệ và cấp lúc bắn, dù người chơi đổi hệ khi đạn đang bay.</summary>
        public class Cast
        {
            public readonly ElementDefinition Element;
            public readonly int Level;
            public bool ProcRolled;
            public bool SpiritShown;
            public readonly Damageable Locked;

            public Cast(ElementDefinition element, int level, Damageable locked)
            {
                Locked = locked;
                Element = element;
                Level = level;
            }
        }
    }
}
