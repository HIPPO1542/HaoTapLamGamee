using System;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 5: buff, khiên, hồi máu, mỗi hệ một kiểu (số liệu ở <see cref="Skill5Trait"/>). Khiên và hồi máu tăng theo cấp.</summary>
    public class SupportSkill : ActiveSkill
    {
        private readonly List<Damageable> _allies = new List<Damageable>();
        private SpriteRenderer _aura;
        private float _auraScale = 1f;
        private ShieldOrbit _orbit;
        private string _auraBuff;

        public override Sprite Icon => CurrentElement != null ? CurrentElement.Skill5Icon : null;
        public override string Title => CurrentElement != null ? CurrentElement.Skill5.Name : "";
        public override string Describe() => CurrentElement != null ? CurrentElement.Skill5.Describe() : "";

        protected override void Update()
        {
            base.Update();
            if (_aura == null) return;
            _aura.enabled = _buffs != null && _buffs.Has(_auraBuff);
            _aura.transform.localScale = Vector3.one * (_auraScale * (1f + 0.05f * Mathf.Sin(Time.time * 7f)));
        }

        public override bool TryCast()
        {
            ElementDefinition element = CurrentElement;
            if (element == null || _buffs == null || element.Skill5.Duration <= 0f || !TryBegin(out _)) return false;
            Skill5Trait t = element.Skill5;
            CharacterStats me = _stats.Stats;
            float power = SkillLevelRules.DamageMultiplier(_level);
            var buff = new CombatBuff
            {
                Name = t.Name,
                Duration = t.Duration,
                Shield = (long)Math.Round(me.MaxHp * t.ShieldPercent * power / 100.0),
                Bonus = new StatBonus(0, 0, 0, t.GiapPercent, t.CritBonus, t.DamagePercent),
                DamageTakenPercent = -t.ReducePercent,
                CritMultiplier = t.CritMultiplier,
                AttackSpeedPercent = t.AttackSpeedPercent,
                ReflectPercent = t.ReflectPercent,
                KiPercentPerBlock = t.KiPercentPerBlock,
            };
            switch (t.Kind)
            {
                case SupportKind.HealBarrier:
                    Barrier(element, t, power);
                    return true; // kết giới nằm trên sân, không phải buff trên người
                case SupportKind.WaterArmor:
                    _myStatus?.ClearBurn(); // tương khắc ô 4–5: Thủy dập lửa, Thổ phá chậm
                    break;
                case SupportKind.GoldenBody:
                    _myStatus?.ClearSlow();
                    break;
                case SupportKind.InnerFire:
                    me.PayHp((long)Math.Round(me.Hp * t.HpCostPercent / 100.0));
                    long before = me.Ki;
                    me.RestoreKi((long)Math.Round(me.MaxKi * t.KiRestorePercent / 100.0));
                    CombatText.Show(transform.position + new Vector3(0f, 0.6f, 0f), $"+{me.Ki - before} KI", CombatText.Ki);
                    break;
            }
            _buffs.Apply(buff);
            ShowAura(element, t.Name);
            if (buff.Shield > 0 && element.Skill2Sprite != null)
            {
                if (_orbit == null)
                {
                    _orbit = new GameObject("Skill5_Shield").AddComponent<ShieldOrbit>();
                    _orbit.transform.SetParent(transform, false);
                }
                _orbit.Show(me, element.Skill2Sprite); // Thổ: đá, Thủy: giọt nước
            }
            return true;
        }

        private void Barrier(ElementDefinition element, Skill5Trait t, float power)
        {
            Vector2 me = transform.position;
            float radius = t.RadiusPixels / 32f * RangeMultiplier;
            SkillTargets.InCircle(me, radius, true, _allies);
            foreach (Damageable d in _allies)
            {
                d.GetComponent<StatusEffects>()?.CleanseOne();
                HealAlly(d, t.HealPercent * power);
            }
            Color tint = element.EnergyColor;
            tint.a = 0.5f;
            SkillZone.Circle(this, "Skill5_Barrier", me, radius, t.Duration, 1f, z =>
            {
                foreach (Damageable d in z.Find(true)) HealAlly(d, t.HealPerSecondPercent * power);
            }).WithVisual(element.Skill5Fx, tint);
        }

        /// <summary>Vầng sáng quanh người khi còn buff (hình tạm).</summary>
        private void ShowAura(ElementDefinition element, string buffName)
        {
            if (element.Skill5Fx == null) return;
            if (_aura == null)
            {
                var go = new GameObject("Skill5_Aura");
                go.transform.SetParent(transform, false);
                _aura = go.AddComponent<SpriteRenderer>();
                _aura.sortingOrder = 9;
            }
            _aura.sprite = element.Skill5Fx;
            _auraScale = 2.4f / element.Skill5Fx.bounds.size.x;
            Color c = element.EnergyColor;
            c.a = 0.85f;
            _aura.color = c;
            SpawnImpact(element, transform.position, 2.4f);
            _auraBuff = buffName;
        }
    }
}
