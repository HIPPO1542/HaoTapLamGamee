using System.Collections;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 3: chiêu cơ động, mỗi hệ một kiểu (số liệu ở <see cref="Skill3Trait"/>). Đụng tường thì dừng, xuyên qua quái.</summary>
    public class DashSkill : ActiveSkill
    {
        private readonly List<Damageable> _found = new List<Damageable>();
        private Rigidbody2D _rigidbody;
        private SkillFeedback _feedback;

        public override Sprite Icon => CurrentElement != null ? CurrentElement.Skill3Icon : null;
        public override string Title => CurrentElement != null ? CurrentElement.Skill3.Name : "";
        public override string Describe() => CurrentElement != null ? CurrentElement.Skill3.Describe()
            + (CurrentElement.Type == ElementType.Thuy ? " Khóa ô 2–8 tối đa 0,7 giây nếu địch đã chậm, cách 8 giây mỗi mục tiêu. Giảm 25% hồi máu khi boss gồng." : "") : "";

        protected override void Awake()
        {
            base.Awake();
            _rigidbody = GetComponent<Rigidbody2D>();
            _feedback = GetComponent<SkillFeedback>();
        }

        public override bool TryCast()
        {
            ElementDefinition element = CurrentElement;
            if (element == null || _motor == null || _motor.IsDashing || (_myStatus != null && !_myStatus.CanMove)) return false;
            Skill3Trait t = element.Skill3;
            if (t.DistancePixels <= 0f) return false;
            Vector2 input = _motor.Input != null ? _motor.Input.Move : Vector2.zero;
            if (input.sqrMagnitude < 0.01f && !LockInRange(t.ShotRange / 32f * RangeMultiplier)) return false;
            if (!TryBegin(out _)) return false;

            float dir = _motor.FacingRight ? 1f : -1f;
            float range = _motor.DashRange(t.DistancePixels) * RangeMultiplier;
            Vector2 from = _rigidbody.position;
            if (input.sqrMagnitude < 0.01f)
            {
                float reach = t.ShotRange / 32f * RangeMultiplier;
                Damageable foe = FindAim(from, dir, reach);
                if (foe != null)
                {
                    _motor.Face(foe.transform.position.x >= from.x);
                    Shoot(element, t, foe, from, reach);
                    return true;
                }
            }
            Vector2 delta = new Vector2(dir * range, 0f);
            Damageable target = null;
            if (t.Kind == DashKind.Vine)
            {
                if (input.y < -0.5f) delta = new Vector2(-dir * t.BackPixels / 32f * RangeMultiplier, 0f);
                else if (input.sqrMagnitude > 0.1f) delta = input.normalized * range;
            }
            else if (t.Kind == DashKind.Burrow)
            {
                target = FindAim(from, dir, range);
                if (target != null)
                {
                    // Trồi lên ngay trước mặt mục tiêu.
                    Vector2 to = (Vector2)target.transform.position - from;
                    delta = new Vector2(to.x - Mathf.Sign(to.x) * Mathf.Min(0.6f, Mathf.Abs(to.x)), Mathf.Abs(to.y) > 0.6f ? to.y : 0f);
                }
            }
            StartCoroutine(Dash(element, t, _level, from, delta, dir, target));
            return true;
        }

        /// <summary>Kim: các bóng vàng đứng lại dọc đường lướt, báo chỗ sắp bị chém.</summary>
        private void Shoot(ElementDefinition element, Skill3Trait t, Damageable foe, Vector2 from, float reach)
        {
            Vector2 to = foe.transform.position;
            SkillLook.Rank(3, _level, to, element.EnergyColor, _motor.LightFx, to - from);
            ShowPulse(element, from, to, _level, true);
            var status = foe.GetComponent<StatusEffects>();
            float damage = t.ShotPercent;
            if (t.Kind == DashKind.FireTrail && status != null &&
                (status.MoveSpeedMultiplier < 1f || !status.CanAct || status.GiapReducePercent > 0))
                damage *= 1f + t.UtilityPercent / 100f;
            HitTarget(element, _level, foe, damage, true, true);
            SkillLook.Contact(element, to, 0.95f, _level);
            if (t.Kind == DashKind.Vine)
            {
                SkillTargets.InCircle(from, reach, true, _found, source: this);
                Damageable lowest = null;
                foreach (Damageable ally in _found)
                    if (lowest == null || (double)ally.Stats.Hp / ally.Stats.MaxHp < (double)lowest.Stats.Hp / lowest.Stats.MaxHp)
                        lowest = ally;
                if (lowest != null) HealAlly(lowest, t.UtilityPercent);
            }
            if (!SkillTargets.IsFoe(foe)) return;
            switch (t.Kind)
            {
                case DashKind.AfterImage: status?.ApplyGiapBreak(t.UtilityPercent, t.UtilitySeconds); break;
                case DashKind.Water: status?.ApplySlow(t.UtilityPercent, t.UtilitySeconds); break;
                case DashKind.Burrow: foe.GetComponent<ICrowdControl>()?.Taunt(GetComponent<Damageable>(), t.UtilitySeconds); break;
            }
        }

        private void LeaveImages(ElementDefinition element, Vector2 from, Vector2 end, float duration, int count)
        {
            if (_body == null) return;
            Color c = element.EnergyColor;
            c.a = 0.28f;
            for (int i = 0; i < count; i++)
            {
                var image = FadeOut.Spawn("Skill3_Image", _body.sprite, Vector2.Lerp(from, end, i / (float)count), c, duration, 9);
                image.flipX = _body.flipX;
                image.transform.localScale = _body.transform.localScale;
            }
        }

        /// <summary>Kim: từng bóng kiếm chém chéo lần lượt dọc đường lướt (chỉ là hình, sát thương tính một lần).</summary>
        private IEnumerator SlashPath(ElementDefinition element, Vector2 from, Vector2 end, int level)
        {
            if (_feedback != null) _feedback.Play(Sfx.Slash, 1f);
            float flip = end.x >= from.x ? 0f : 180f;
            int cuts = level >= 5 ? 3 : 2;
            for (int i = 0; i < cuts && element.Skill3Fx != null; i++)
            {
                SpriteRenderer sword = FadeOut.Spawn("Skill3_Slash", element.Skill3Fx, Vector2.Lerp(from, end, (i + 0.5f) / cuts), Color.white, 0.11f, 19);
                SkillLook.Tone(sword);
                sword.transform.rotation = Quaternion.Euler(0f, 0f, flip + (i % 2 == 0 ? 38f : -38f));
                sword.transform.localScale = Vector3.one * (0.75f * SkillLook.Compact(level));
                yield return new WaitForSeconds(0.105f / cuts);
            }
        }

        private static void FitWake(SpriteRenderer wake, Vector2 start, Vector2 end, Vector2 direction, float height)
        {
            Vector2 axis = direction.normalized;
            float length = Mathf.Clamp(Vector2.Distance(start, end) + 0.9f, 0.9f, 3.6f);
            wake.transform.position = end - axis * (length * 0.5f) + Vector2.down * 0.25f;
            wake.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(axis.y, axis.x) * Mathf.Rad2Deg);
            wake.flipY = axis.x < 0f;
            wake.transform.localScale = new Vector3(length / wake.sprite.bounds.size.x, height, 1f);
        }

        private IEnumerator Dash(ElementDefinition element, Skill3Trait t, int level, Vector2 from, Vector2 delta, float dir, Damageable target)
        {
            // Lướt ngắn hơn thì xong sớm hơn, tốc độ không đổi.
            float duration = t.Duration * Mathf.Max(0.3f, delta.magnitude / (t.DistancePixels / 32f * SkillLevelRules.RangeMultiplier(level)));
            if (t.Kind == DashKind.Water && _myStatus != null) _myStatus.BlockSlow(duration + t.SlowImmuneAfter);
            // Chốt trước khi lướt, sau đó chỉ giữ phần đường thực sự đi được.
            var crossed = new List<Damageable>();
            if (t.Kind == DashKind.AfterImage || t.Kind == DashKind.FireTrail)
                SkillTargets.InBox(from + delta * 0.5f, new Vector2(Mathf.Abs(delta.x) + 0.6f, 1.4f), false, crossed, source: this);
            _motor.StartDash(delta, duration);
            SkillLook.Rank(3, level, from, element.EnergyColor, _motor.LightFx, delta);
            // Duy nhất một dải phía sau người, dù lướt lên, lùi hay bị tường chặn.
            SpriteRenderer wake = null;
            var frames = element.DashFrames;
            if (frames != null && frames.Length > 0 && frames[0] != null)
            {
                wake = FadeOut.Spawn("Skill3_Wake", frames[0], from, new Color(1, 1, 1, 0.85f), duration + 0.095f, 8);
                SkillLook.Tone(wake);
                FrameFx.Attach(wake, frames, 22f, true);
            }
            bool burrow = t.Kind == DashKind.Burrow;
            float wakeHeight = SkillLook.Compact(level) * (t.Kind == DashKind.Water ? 1.12f : 0.9f);
            // Tách giọt hoặc lá theo hướng ngược đà, kể cả lúc lướt trên không.
            if (!_motor.ReduceParticles && (t.Kind == DashKind.Water || t.Kind == DashKind.Vine))
            {
                bool water = t.Kind == DashKind.Water;
                Sprite bit = water ? element.Drop : element.Skill2Sprite;
                if (bit)
                    for (int i = 0; i < 3; i++)
                    {
                        var flake = FadeOut.Spawn(water ? "Skill3_Spray" : "Skill3_Leaf", bit,
                            from + Vector2.down * 0.42f, Color.white, 0.16f + 0.04f * i, 11);
                        float side = delta.x < 0f ? 1f : -1f;
                        flake.transform.localScale = Vector3.one * ((0.22f + i * 0.05f) /
                            Mathf.Max(0.05f, Mathf.Max(bit.bounds.size.x, bit.bounds.size.y)));
                        flake.transform.rotation = Quaternion.Euler(0, 0, side * (28 + i * 23));
                        SkillLook.Tone(flake);
                        Drift.Set(flake, new Vector2(side * (4 - i), (water ? 1f : 1.6f) + i * 1.5f));
                    }
            }
            int tier = SkillLook.Tier(level);

            while (_motor.IsDashing)
            {
                if (wake != null) FitWake(wake, from, _rigidbody.position, delta, wakeHeight);
                if (burrow && _body != null) _body.color = new Color(1f, 1f, 1f, 0.25f);
                yield return new WaitForFixedUpdate();
            }
            if (burrow && _body != null) _body.color = Color.white;

            Vector2 end = _rigidbody.position;
            if (wake != null) FitWake(wake, from, end, delta, wakeHeight);
            if (!_motor.ReduceParticles && tier >= 1 && t.Kind != DashKind.AfterImage) LeaveImages(element, from, end, 0.14f, 1);
            if (Mathf.Abs(end.x - from.x) + 0.05f < Mathf.Abs(delta.x))
                crossed.RemoveAll(d => !SkillTargets.IsFoe(d) || (d.transform.position.x - end.x) * dir > 0.6f);
            switch (t.Kind)
            {
                case DashKind.AfterImage:
                    LeaveImages(element, from, end, t.Delay + 0.06f, 2);
                    yield return new WaitForSeconds(t.Delay);
                    StartCoroutine(SlashPath(element, from, end, level));
                    foreach (Damageable d in crossed)
                    {
                        if (!SkillTargets.IsFoe(d)) continue;
                        SkillLook.Contact(element, d.transform.position, 1.32f, level);
                        HitTarget(element, level, d, t.DamagePercent, true, true);
                        // Đã lướt ra sau lưng địch: quay lại nhìn nó để đánh tiếp được ngay.
                        if (_motor.Input == null || _motor.Input.Move.sqrMagnitude < 0.01f)
                            _motor.Face(d.transform.position.x > transform.position.x);
                    }
                    break;
                case DashKind.FireTrail:
                    foreach (Damageable d in crossed)
                        if (SkillTargets.IsFoe(d))
                            StagedFx.Spawn("Skill3_Fire", element.AreaLoop, SkillGround.Below(d.transform.position), 0.62f * SkillLook.Compact(level), 4, 11f,
                                0, element.AreaLoop.Length - 1, t.TrailDuration, parent: d.transform)?.Muted();
                    StartCoroutine(RepeatOn(crossed, false, t.TrailDuration, t.TrailInterval,
                        (d, tick) => HitTarget(element, level, d, t.DamagePercent, tick == 1, false)));
                    break;
                case DashKind.Burrow:
                    SkillLook.Contact(element, end + new Vector2(dir * 0.5f, 0f), 1.4f, level);
                    if (!SkillTargets.IsFoe(target) || Vector2.Distance(end, target.transform.position) > 1.6f)
                    {
                        // Lao hụt mục tiêu (hoặc không có ai để ngắm): húc con đứng ngay trước mặt lúc trồi lên.
                        SkillTargets.InBox(end + new Vector2(dir * 0.75f, 0f), new Vector2(1.5f, 1.4f), false, _found, source: this);
                        SkillTargets.Restrict(_found, CastTarget);
                        target = _found.Count > 0 ? _found[0] : null;
                    }
                    if (target == null) break;
                    HitTarget(element, level, target, t.DamagePercent, true, true);
                    target.GetComponent<ICrowdControl>()?.Push(dir * t.KnockbackPixels / 32f, 0.15f);
                    break;
            }
        }
    }
}
