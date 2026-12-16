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
                ShowPulse(element, foot, foot + new Vector2(-side * 0.14f, 1.3f * SkillLook.Size(_level)), _level);
            }
            SkillLook.Scatter(element.Skill2Sprite, (Vector2)transform.position + Vector2.down * 0.3f, SkillLook.Motes(_level), SkillLook.Size(_level));
            for (int i = 0; i < 2 * SkillLook.Tier(_level); i++) // khí của hệ nổ dồn từ chân lên vai
                StagedFx.Spawn("Skill5_Rise", element.HitFrames, (Vector2)transform.position + new Vector2((i % 2 == 0 ? 0.75f : -0.75f) - (i % 2 == 0 ? 0.12f : -0.12f) * (i / 2), -0.5f + 0.5f * (i / 2)),
                    0.5f * SkillLook.Size(_level), 4, 20f, delay: 0.07f * (i / 2));
            float facing = _motor == null || _motor.FacingRight ? 1f : -1f;
            // Mộc có cây hồi máu ngay giữa, nên linh thể đứng lùi ra sau.
            Vector3 behind = t.Kind == SupportKind.HealBarrier ? Vector3.left * (facing * 1.9f) : Vector3.zero;
            SkillLook.Spirit(element.Spirit, transform.position + behind, _level, facing < 0f, 0.7f, 0.9f);
            switch (t.Kind)
            {
                case SupportKind.HealBarrier:
                    Barrier(element, t, power);
                    return true; // hồi theo danh sách phe mình lúc ra chiêu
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
                _orbit.Show(me, element.Skill2Sprite, _level); // Thổ: đá, Thủy: giọt nước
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
                SpawnImpact(element, ally.transform.position + Vector3.up * 0.6f, 0.56f, _level);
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
            StagedFx.Spawn("Skill5_Tree", element.SupportFrames, SkillGround.Below(me), 0.88f * SkillLook.Size(_level), 4, 13f, 2, 4, 0.8f);
            HealOverTime(new List<Damageable>(_allies), element, t.Duration, 1f, t.HealPerSecondPercent * power);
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
            _aura.Show(element.Skill2Sprite, _level);
            SpawnImpact(element, transform.position, 1.1f, _level);
            _auraBuff = buffName;
        }
    }
}
