using System;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Skills
{
    /// <summary>Ô 5: buff, khiên, hồi máu, mỗi hệ một kiểu (số liệu từng cấp ở <see cref="Skill5Trait"/>).</summary>
    public class SupportSkill : ActiveSkill
    {
        private readonly List<Damageable> _allies = new List<Damageable>();
        // Chưa lập đội (Cụm 1) chỉ hưởng phần bản thân. ID do bên quản lý đội cấp.
        public int PartyId { get; private set; }
        public void SetParty(int id) => PartyId = Mathf.Max(0, id);

        private bool InParty(Damageable target) =>
            PartyId > 0 && target.TryGetComponent(out SupportSkill member) && member.PartyId == PartyId;

        private RisingMotes _aura;
        private ShieldOrbit _orbit;
        private string _auraBuff;

        public override Sprite Icon => CurrentElement != null ? CurrentElement.Skill5Icon : null;
        public override string Title => CurrentElement != null ? CurrentElement.Skill5.Name : "";
        public override string Describe() => CurrentElement != null ? CurrentElement.Skill5.Describe(_level) : "";

        protected override void Update()
        {
            base.Update();
            if (_aura == null) return;
            _aura.enabled = !_motor.LightFx && _buffs != null && _buffs.Has(_auraBuff);
        }

        public override bool TryCast()
        {
            ElementDefinition element = CurrentElement;
            if (element == null || _buffs == null || element.Skill5.Duration <= 0f || !TryBegin(out _)) return false;
            Skill5Trait t = element.Skill5;
            CharacterStats me = _stats.Stats;
            Skill5Level v = t.At(_level);
            var buff = new CombatBuff
            {
                Name = t.Name,
                Group = t.Name,
                Duration = t.Duration,
                Shield = (long)Math.Round(me.MaxHp * (double)v.ShieldPercent / 100.0),
                Bonus = new StatBonus(0, 0, 0, v.GiapPercent, v.CritBonus, v.DamagePercent),
                DamageTakenPercent = -v.ReducePercent,
                CritMultiplier = v.CritMultiplier,
                AttackSpeedPercent = v.AttackSpeedPercent,
                MoveSpeedPercent = v.MoveSpeedPercent,
                ReflectPercent = v.ReflectPercent,
                KiPercentPerBlock = t.KiPercentPerBlock,
                KiBlocksLeft = t.KiBlockLimit,
            };
            // Hai vệt ngắn dựng hai bên nhân vật để phân biệt hỗ trợ với đòn bắn.
            for (int side = -1; side <= 1 && !_motor.LightFx; side += 2)
            {
                Vector2 foot = (Vector2)transform.position + new Vector2(side * 0.45f, -0.67f);
                ShowPulse(element, foot, foot + new Vector2(-side * 0.14f, 1.3f * SkillLook.Size(_level)), _level);
            }
            if (!_motor.LightFx) SkillLook.Scatter(element.Skill2Sprite, (Vector2)transform.position + Vector2.down * 0.3f, Mathf.Min(4, SkillLook.Motes(_level)) / (_motor.ReduceParticles ? 2 : 1), SkillLook.Size(_level));
            for (int i = 0; i < (_motor.LightFx ? 2 : 2 * Mathf.Min(2, SkillLook.Tier(_level))); i++) // khí của hệ nổ dồn từ chân lên vai
                StagedFx.Spawn("Skill5_Rise", element.HitFrames, (Vector2)transform.position + new Vector2((i % 2 == 0 ? 0.75f : -0.75f) - (i % 2 == 0 ? 0.12f : -0.12f) * (i / 2), -0.5f + 0.5f * (i / 2)),
                    0.4f * SkillLook.Size(_level), 4, 20f, delay: 0.07f * (i / 2));
            float facing = _motor == null || _motor.FacingRight ? 1f : -1f;
            // Mộc có cây hồi máu ngay giữa, nên linh thể đứng lùi ra sau.
            Vector3 behind = t.Kind == SupportKind.HealBarrier ? Vector3.left * (facing * 1.9f) : Vector3.zero;
            if (!_motor.LightFx) SkillLook.Spirit(element.Spirit, transform.position + behind, _level, facing < 0f, 0.4f, 0.76f);
            switch (t.Kind)
            {
                case SupportKind.HealBarrier:
                    Barrier(element, t, v);
                    return true; // hồi theo danh sách phe mình lúc ra chiêu
                case SupportKind.WaterArmor:
                    _myStatus?.ClearSlow();
                    _myStatus?.ClearBurn(); // tương khắc ô 4–5: Thủy dập lửa, Thổ phá chậm
                    break;
                case SupportKind.GoldenBody:
                    _myStatus?.ClearSlow();
                    break;
                case SupportKind.InnerFire:
                    me.PayHp((long)Math.Round(me.Hp * t.HpCostPercent / 100.0));
                    long before = me.Ki;
                    me.RestoreKi((long)Math.Round(me.MaxKi * (double)v.KiRestorePercent / 100.0));
                    CombatText.Show(transform.position + new Vector3(0f, 0.6f, 0f), $"+{me.Ki - before} KI", CombatText.Ki);
                    break;
            }
            _buffs.Apply(buff);
            Share(element, t, v.TeamPercent);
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

        private void Share(ElementDefinition element, Skill5Trait t, float percent)
        {
            if (percent <= 0f || PartyId == 0) return;
            SkillTargets.InCircle(transform.position, t.TeamRadius / 32f * RangeMultiplier, true, _allies, source: this);
            foreach (Damageable ally in _allies)
            {
                if (ally.transform == transform || !InParty(ally) || !ally.TryGetComponent(out CombatBuffs buffs)) continue;
                var buff = new CombatBuff { Name = "Đội · " + t.Name, Group = t.Name, Duration = t.Duration };
                switch (t.Kind)
                {
                    case SupportKind.KillingIntent: buff.AttackSpeedPercent = Mathf.RoundToInt(percent); break;
                    case SupportKind.GoldenBody: buff.DamageTakenPercent = -Mathf.RoundToInt(percent); break;
                    case SupportKind.WaterArmor:
                        ally.GetComponent<StatusEffects>()?.ClearSlow();
                        buff.MoveSpeedPercent = Mathf.RoundToInt(percent);
                        break;
                    case SupportKind.InnerFire: buff.Bonus = new StatBonus(0, 0, 0, 0, 0, percent); break;
                }
                buffs.Apply(buff);
                SpawnImpact(element, ally.transform.position + Vector3.up * 0.6f, 0.56f, _level);
            }
        }

        private void Barrier(ElementDefinition element, Skill5Trait t, Skill5Level v)
        {
            Vector2 me = transform.position;
            float radius = t.TeamRadius / 32f * RangeMultiplier;
            SkillTargets.InCircle(me, radius, true, _allies, source: this);
            foreach (Damageable d in _allies)
            {
                if (d.transform != transform && !InParty(d)) continue;
                Damageable target = d;
                if (!target.TryGetComponent(out HealReceiver receiver)) receiver = target.gameObject.AddComponent<HealReceiver>();
                if (!receiver.Receive(v.HealPerSecondPercent, t.Duration, (percent, tick) => HealTick(target, element, percent, tick))) continue;
                target.GetComponent<StatusEffects>()?.CleanseOne();
                HealAlly(target, v.HealPercent);
            }
            StagedFx.Spawn("Skill5_Tree", element.SupportFrames, SkillGround.Below(me), 0.88f * SkillLook.Size(_level), 4, 13f, 2, 4, 0.8f);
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
            if (_motor.LightFx) _aura.enabled = false;
            SpawnImpact(element, transform.position, 1.1f, _level);
            _auraBuff = buffName;
        }
    }
}
