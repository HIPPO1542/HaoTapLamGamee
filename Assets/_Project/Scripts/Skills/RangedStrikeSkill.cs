using System;
using System.Collections.Generic;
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

        private readonly List<Collider2D> _overlaps = new List<Collider2D>();

        protected override int KiCostPercent => CurrentElement != null ? CurrentElement.Skill2.KiCostPercent : 100;

        /// <summary>(mục tiêu, kết quả) mỗi lần một viên trúng.</summary>
        public event Action<Damageable, SkillHitResult> Hit;

        private void Update()
        {
            if (_motor == null || _motor.Input == null || _skill == null) return;
            if (_motor.Input.ConsumeSkill(_skill.Slot)) TryCast();
        }

        public bool TryCast()
        {
            ElementDefinition element = CurrentElement;
            if (element == null || element.Skill2.Count <= 0 || !TryBegin(out _)) return false;
            Skill2Trait t = element.Skill2;
            bool right = _motor == null || _motor.FacingRight;
            float dir = right ? 1f : -1f;
            float range = t.RangePixels / 32f * SkillLevelRules.RangeMultiplier(_level);
            Vector2 origin = (Vector2)transform.position + new Vector2(dir * 0.35f, 0.05f);
            var cast = new Cast(element, _level);

            if (t.Arc)
            {
                // Ném vòng cung: rơi đúng chỗ mục tiêu gần nhất phía trước, không có ai thì rơi ở cuối tầm.
                Damageable aim = NearestAhead(origin, dir, range);
                Vector2 end = aim != null ? (Vector2)aim.transform.position : origin + new Vector2(dir * range, -0.6f);
                SkillProjectile.Launch(this, cast, t, element, origin, end - origin);
            }
            else
            {
                for (int i = 0; i < t.Count; i++)
                {
                    float angle = t.Count > 1 ? Mathf.Lerp(t.SpreadDegrees * 0.5f, -t.SpreadDegrees * 0.5f, i / (t.Count - 1f)) : 0f;
                    float rad = angle * Mathf.Deg2Rad;
                    SkillProjectile.Launch(this, cast, t, element, origin, new Vector2(dir * Mathf.Cos(rad), Mathf.Sin(rad)) * range);
                }
            }
            ShowPose(_castSprite);
            return true;
        }

        /// <summary>Viên đạn chạm mục tiêu (SkillProjectile gọi).</summary>
        public void OnProjectileHit(Cast cast, Damageable target)
        {
            CharacterStats me = _stats.Stats;
            Skill2Trait t = cast.Element.Skill2;
            float power = SkillLevelRules.DamageMultiplier(cast.Level) * (100 + me.Bonus.DamagePercent) / 100f;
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
            Hit?.Invoke(target, SkillHit.Deal(me, cast.Element, target, spec, _rng));
        }

        private Damageable NearestAhead(Vector2 origin, float dir, float range)
        {
            _overlaps.Clear();
            Physics2D.OverlapBox(origin + new Vector2(dir * range * 0.5f, 0f), new Vector2(range, 4f), 0f, ContactFilter2D.noFilter, _overlaps);
            Damageable best = null;
            float bestDistance = float.MaxValue;
            foreach (Collider2D col in _overlaps)
            {
                Damageable d = col.GetComponentInParent<Damageable>();
                if (d == null || d.transform == transform || d.Stats.IsDead) continue;
                float dx = (d.transform.position.x - origin.x) * dir;
                if (dx < 0f || dx > range || dx >= bestDistance) continue;
                best = d;
                bestDistance = dx;
            }
            return best;
        }

        /// <summary>Một lần bấm chiêu: giữ hệ và cấp lúc bắn, dù người chơi đổi hệ khi đạn đang bay.</summary>
        public class Cast
        {
            public readonly ElementDefinition Element;
            public readonly int Level;
            public bool ProcRolled;

            public Cast(ElementDefinition element, int level)
            {
                Element = element;
                Level = level;
            }
        }
    }
}
