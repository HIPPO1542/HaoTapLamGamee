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

        public override Sprite Icon => CurrentElement != null ? CurrentElement.Skill3Icon : null;
        public override string Title => CurrentElement != null ? CurrentElement.Skill3.Name : "";
        public override string Describe() => CurrentElement != null ? CurrentElement.Skill3.Describe() : "";

        protected override void Awake()
        {
            base.Awake();
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        public override bool TryCast()
        {
            ElementDefinition element = CurrentElement;
            if (element == null || _motor == null || _motor.IsDashing || (_myStatus != null && !_myStatus.CanMove)) return false;
            Skill3Trait t = element.Skill3;
            if (t.DistancePixels <= 0f) return false;
            if (DomainField.BlocksDash(transform.position, true))
            {
                Notice("Không lướt được trong Lĩnh Vực");
                return false;
            }
            if (!TryBegin(out _)) return false;

            float dir = _motor.FacingRight ? 1f : -1f;
            float range = t.DistancePixels / 32f * RangeMultiplier;
            Vector2 input = _motor.Input != null ? _motor.Input.Move : Vector2.zero;
            Vector2 from = _rigidbody.position;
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

        private IEnumerator Dash(ElementDefinition element, Skill3Trait t, int level, Vector2 from, Vector2 delta, float dir, Damageable target)
        {
            // Lướt ngắn hơn thì xong sớm hơn, tốc độ không đổi.
            float duration = t.Duration * Mathf.Max(0.3f, delta.magnitude / (t.DistancePixels / 32f * SkillLevelRules.RangeMultiplier(level)));
            if (t.Kind == DashKind.Water && _myStatus != null) _myStatus.BlockSlow(duration + t.SlowImmuneAfter);
            _motor.StartDash(delta, duration);
            Color ghost = Color.Lerp(Color.white, element.EnergyColor, 0.7f);
            ghost.a = 0.6f;
            bool burrow = t.Kind == DashKind.Burrow;
            int step = 0;
            while (_motor.IsDashing)
            {
                if (_body != null)
                {
                    if (step++ % 3 == 0) FadeOut.Spawn("Dash_Ghost", _body.sprite, _body.transform.position, ghost, 0.3f, 9).flipX = _body.flipX;
                    if (burrow) _body.color = new Color(1f, 1f, 1f, 0.25f); // hình tạm cho lúc lặn đất
                }
                yield return new WaitForFixedUpdate();
            }
            if (burrow && _body != null) _body.color = Color.white;

            Vector2 end = _rigidbody.position;
            Vector2 middle = (from + end) * 0.5f;
            var path = new Vector2(Mathf.Abs(end.x - from.x) + 0.6f, Mathf.Abs(end.y - from.y) + 1.4f);
            switch (t.Kind)
            {
                case DashKind.Vine:
                    SpawnLine(element.Skill3Fx, from, end, 0.35f);
                    break;
                case DashKind.AfterImage:
                    yield return new WaitForSeconds(t.Delay);
                    SpawnLine(element.Skill3Fx, from, end, 0.3f);
                    SkillTargets.InBox(middle, path, false, _found);
                    foreach (Damageable d in _found.ToArray()) HitTarget(element, level, d, t.DamagePercent, true, true);
                    break;
                case DashKind.FireTrail:
                    SkillZone.Box(this, "Skill3_FireTrail", middle, path, t.TrailDuration, t.TrailInterval, z =>
                    {
                        foreach (Damageable d in z.Find(false)) HitTarget(element, level, d, t.DamagePercent, z.Rolled.Add(d), false);
                    }).WithVisual(element.Skill3Fx, Color.white, 8);
                    break;
                case DashKind.Burrow:
                    SpawnImpact(element, end + new Vector2(dir * 0.5f, 0f), 1.4f);
                    if (!SkillTargets.IsFoe(target) || Vector2.Distance(end, target.transform.position) > 1.6f)
                    {
                        // Lao hụt mục tiêu (hoặc không có ai để ngắm): húc con đứng ngay trước mặt lúc trồi lên.
                        SkillTargets.InBox(end + new Vector2(dir * 0.75f, 0f), new Vector2(1.5f, 1.4f), false, _found);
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
