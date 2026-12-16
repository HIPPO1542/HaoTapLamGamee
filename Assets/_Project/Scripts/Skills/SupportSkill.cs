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
        private RisingMotes _aura;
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
            // Hai vệt ngắn dựng hai bên nhân vật để phân biệt hỗ trợ với đòn bắn.
            for (int side = -1; side <= 1; side += 2)
            {
                Vector2 foot = (Vector2)transform.position + new Vector2(side * 0.45f, -0.67f);
                ShowPulse(element, foot, foot + new Vector2(-side * 0.14f, 1.3f));
            }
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
            Share(element, t);
            if (buff.Shield <= 0) ShowAura(element, t.Name);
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

        private void Share(ElementDefinition element, Skill5Trait t)
        {
            if (t.TeamPercent <= 0) return;
            SkillTargets.InCircle(transform.position, t.TeamRadius / 32f * RangeMultiplier, true, _allies);
            foreach (Damageable ally in _allies)
            {
                if (ally.transform == transform || !ally.TryGetComponent(out CombatBuffs buffs)) continue;
                var buff = new CombatBuff { Name = "Đội · " + t.Name, Duration = t.Duration };
                switch (t.Kind)
                {
                    case SupportKind.KillingIntent: buff.AttackSpeedPercent = t.TeamPercent; break;
                    case SupportKind.GoldenBody: buff.DamageTakenPercent = -t.TeamPercent; break;
                    case SupportKind.WaterArmor:
                        ally.GetComponent<StatusEffects>()?.ClearSlow();
                        buff.MoveSpeedPercent = t.TeamPercent;
                        break;
                    case SupportKind.InnerFire: buff.Bonus = new StatBonus(0, 0, 0, 0, 0, t.TeamPercent); break;
                }
                buffs.Apply(buff);
                SpawnImpact(element, ally.transform.position + Vector3.up * 0.6f, 0.56f);
            }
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
            // Cây hồi máu mọc dọc phạm vi kết giới.
            for (int i = -1; i <= 1; i++)
                StagedFx.Spawn("Skill5_Tree", element.SupportFrames, SkillGround.Below(me + new Vector2(i * radius * 0.7f, 0f)),
                    i == 0 ? 0.85f : 0.68f, 4, i == 0 ? 10f : 9f, 2, 4, t.Duration, Mathf.Abs(i) * 0.08f);
            SkillZone.Circle(this, "Skill5_Barrier", me, radius, t.Duration, 1f, z =>
            {
                foreach (Damageable d in z.Find(true)) HealAlly(d, t.HealPerSecondPercent * power);
            });
        }

        /// <summary>Mảnh năng lượng vọt lên khi còn buff.</summary>
        private void ShowAura(ElementDefinition element, string buffName)
        {
            if (_aura == null)
            {
                var go = new GameObject("Skill5_Aura");
                go.transform.SetParent(transform, false);
                _aura = go.AddComponent<RisingMotes>();
            }
            _aura.Show(element.Skill2Sprite);
            SpawnImpact(element, transform.position, 1.1f);
            _auraBuff = buffName;
        }
    }
}
