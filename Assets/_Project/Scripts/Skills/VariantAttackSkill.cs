using System.Collections;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>
    /// Ô 6: chiêu tấn công Dị Biến (số liệu ở <see cref="VariantAttack"/>).
    /// Không thuộc ngũ hành nên không có khắc hệ và không gieo hiệu ứng hệ.
    /// </summary>
    public class VariantAttackSkill : ActiveSkill
    {
        private const float BounceDelay = 0.1f;

        [SerializeField] private Sprite _castSprite;
        [SerializeField] private PlayerVariant _variant;

        private VariantDefinition Current => _variant != null ? _variant.Current : null;

        /// <summary>Linh thú đang có (null nếu không).</summary>
        public SpiritPet Pet { get; private set; }

        public override Sprite Icon => Current != null ? Current.AttackIcon : null;
        public override string Title => Current != null ? $"[{Current.DisplayName}] {Current.Attack.Name}" : "";
        public override string Describe() => Current != null ? Current.DescribeAttack() : "";

        protected override int KiCostPercent => Current != null ? Current.KiCostPercent : 100;

        public override bool TryCast()
        {
            VariantDefinition v = Current;
            if (v == null) return false;
            VariantAttack a = v.Attack;
            float dir = _motor.FacingRight ? 1f : -1f, range = a.RangePixels / 32f * RangeMultiplier;
            Vector2 me = transform.position;
            Damageable target = null;
            if (v.Type == VariantType.Loi || v.Type == VariantType.AmAnh)
            {
                if (!IsReady) return false;
                target = FindAim(me, dir, range);
                if (target == null)
                {
                    Notice("Không có mục tiêu"); // chiêu tốn nhiều KI nên không cho đánh hụt vào chỗ trống
                    return false;
                }
            }
            if (v.Type == VariantType.Phong && !LockInRange(range)) return false;
            if (!TryBegin(out float cooldown)) return false;
            dir = _motor.FacingRight ? 1f : -1f;
            ShowPose(_castSprite);
            CastFlare(v, false);
            if (!_motor.ReduceParticles) SkillLook.Spirit(v.Spirit, target != null ? target.transform.position : transform.position, _level, dir < 0f);
            switch (v.Type)
            {
                case VariantType.Loi:
                    StartCoroutine(Lightning(v, _level, target));
                    break;
                case VariantType.Phong:
                    Tornado(v, _level, me, dir, range);
                    break;
                case VariantType.AmAnh:
                    StagedFx.Spawn("Skill6_Claw", v.StrikeFrames, SkillGround.Below(target.transform.position), 0.78f * SkillLook.Size(_level), 4, 22f, 0, -1, 0f, 0f, dir < 0f);
                    for (int i = 0; i < DetailTier(_level); i++) // mỗi bậc thêm một vuốt cào trễ, đổi hướng
                        StagedFx.Spawn("Skill6_Claw", v.StrikeFrames, SkillGround.Below(target.transform.position + Vector3.right * ((i % 2 == 0 ? 0.6f : -0.6f) * dir)),
                            0.6f * SkillLook.Size(_level), 4, 22f, delay: 0.09f * (i + 1), flip: (i % 2 == 0) == (dir > 0f));
                    StartCoroutine(Corrode(v, _level, target));
                    break;
                case VariantType.TrieuHoan:
                    Summon(v, _level, cooldown);
                    break;
            }
            return true;
        }

        private IEnumerator Lightning(VariantDefinition v, int level, Damageable target)
        {
            VariantAttack a = v.Attack;
            var chain = new List<Damageable> { target };
            while (chain.Count <= a.Bounces)
            {
                var next = SkillTargets.Nearest(chain[chain.Count - 1].transform.position, a.BouncePixels / 32f, chain, source: this);
                if (next == null) break;
                chain.Add(next);
            }
            Vector2 from = (Vector2)target.transform.position + new Vector2(0f, 6f); // tia đầu giáng từ trên trời
            float percent = a.HitPercent;
            for (int i = 0; i < chain.Count; i++)
            {
                target = chain[i];
                if (!SkillTargets.IsFoe(target)) continue;
                Vector2 at = target.transform.position;
                if (i == 0)
                {
                    StagedFx.Spawn("Skill6_Bolt", v.ControlFrames, SkillGround.Below(at), 0.8f, 4, 24f, widthScale: 0.54f * SkillLook.Size(level));
                    for (int k = 0; k < DetailTier(level); k++) // mỗi bậc thêm một tia phụ bên cạnh
                        StagedFx.Spawn("Skill6_Bolt", v.ControlFrames, SkillGround.Below(at + Vector2.right * ((k % 2 == 0 ? 0.75f : -0.75f) * (1 + k / 2))),
                            0.6f, 3, 24f, delay: 0.06f * (k + 1), flip: k % 2 == 0, widthScale: 0.4f);
                }
                else SpawnLine(v.StrikeFrames.Length > 0 ? v.StrikeFrames[i % v.StrikeFrames.Length] : v.AttackFx, from, at, 0.11f + 0.03f * SkillLook.Tier(level), level);
                SpawnImpact(v, at, 0.78f, level);
                HitTarget(null, level, target, percent, false, i == 0);
                percent *= 1f - a.BounceFalloffPercent / 100f;
                from = at;
                yield return new WaitForSeconds(BounceDelay);
            }
        }

        private void Tornado(VariantDefinition v, int level, Vector2 me, float dir, float range)
        {
            VariantAttack a = v.Attack;
            float radius = a.PullPixels / 32f;
            Vector2 center = CastTarget != null ? (Vector2)CastTarget.transform.position : me + Vector2.right * (dir * 0.6f);
            var caught = new List<Damageable>();
            SkillTargets.InCircle(center, radius, false, caught, source: this);
            float travel = dir * range;
            StartCoroutine(RepeatOn(caught, false, a.Duration, a.Interval, (foe, tick) =>
            {
                HitTarget(null, level, foe, a.TickPercent, false, false);
                SpawnImpact(v, foe.transform.position, 0.44f, level);
                float dx = center.x + travel * Mathf.Min(1f, (tick + 1) * a.Interval / a.Duration) - foe.transform.position.x;
                foe.GetComponent<ICrowdControl>()?.Push(Mathf.Clamp(dx, -radius, radius), a.Interval);
            }));
            if (v.AttackFrames.Length == 0) return;
            float wind = radius * 2f / v.AttackFrames[0].bounds.size.x * Mathf.Lerp(1f, SkillLook.Size(level), 0.4f);
            for (int i = 0; i <= DetailTier(level); i++) // mỗi bậc thêm một lốc con chạy kèm
            {
                float side = i == 0 ? 0f : (i % 2 == 0 ? 1f : -1f) * (0.75f + 0.3f * (i / 2)) * radius;
                StagedFx.Spawn("Skill6_Wind", v.AttackFrames, SkillGround.Below(center + Vector2.right * side), i == 0 ? wind : wind * 0.55f, i == 0 ? 4 : 3, 12f + i,
                    0, v.AttackFrames.Length - 1, a.Duration - 0.1f, flip: i % 2 == 1)?.Moving(Vector2.right * (travel / a.Duration));
            }
        }

        private IEnumerator Corrode(VariantDefinition v, int level, Damageable target)
        {
            VariantAttack a = v.Attack;
            HitTarget(null, level, target, a.HitPercent, false, true);
            var status = target.GetComponent<StatusEffects>();
            if (status != null) status.ApplyWither(a.HealReducePercent, a.Duration);
            int ticks = Mathf.RoundToInt(a.Duration / a.Interval);
            for (int i = 0; i < ticks; i++)
            {
                yield return new WaitForSeconds(a.Interval);
                if (target == null || target.Stats.IsDead) yield break;
                if (status != null && !status.State.IsWithered(Time.time - 0.3f)) yield break; // đã được xóa hiệu ứng
                HitTarget(null, level, target, a.TickPercent, false, false);
            }
        }

        private readonly Placeholder.FoxArt[] _foxForms = new Placeholder.FoxArt[3];

        private void OnDestroy()
        {
            foreach (var form in _foxForms) form?.Release();
        }

        private void Summon(VariantDefinition v, int level, float cooldown)
        {
            VariantAttack a = v.Attack;
            CharacterStats me = _stats.Stats;
            long hp = System.Math.Max(1, me.MaxHp * a.PetHpPercent / 100);
            // Hồi chiêu chỉ đếm sau khi linh thú biến mất.
            _cooldown.Trigger(Time.time, a.Duration + cooldown);
            Pet = SpiritPet.Spawn(GetComponent<Damageable>(), _focus, v.AttackFx, hp, a.Duration, a.Interval,
                target =>
                {
                    SpawnImpact(v, target.transform.position, 0.62f, level);
                    HitTarget(null, level, target, a.TickPercent, false, false);
                },
                () =>
                {
                    Pet = null;
                    _cooldown.Trigger(Time.time, cooldown);
                    if (_buffs != null) _buffs.Remove(a.Name);
                });
            Pet.transform.localScale *= SkillLook.Size(level);
            int tier = SkillLook.Tier(level);
            if (tier > 0)
                Pet.ShowForm(_foxForms[tier-1] ??= new Placeholder.FoxArt(tier));
            else if (v.AttackFrames.Length > 0) FrameFx.Attach(Pet.GetComponent<SpriteRenderer>(), v.AttackFrames, 8f, true);
            if (_buffs != null)
                _buffs.Apply(new CombatBuff
                {
                    Name = a.Name, Duration = a.Duration,
                    DamageTakenPercent = -a.PetSharePercent, SharePercent = a.PetSharePercent, ShareWith = Pet.Body,
                });
        }
    }
}
