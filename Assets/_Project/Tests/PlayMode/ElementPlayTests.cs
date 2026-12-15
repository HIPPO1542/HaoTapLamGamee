using System.Collections;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>5 hệ của Chiêu 1: buff chỉ số và hiệu ứng lên mục tiêu theo bảng Hào chốt.</summary>
    public class ElementPlayTests
    {
        private PlayerElement _element;
        private MeleeStrikeSkill _skill;
        private PlayerMotor2D _motor;
        private CharacterStats _me;
        private Damageable _dummyDmg;
        private CharacterStats _dummy;
        private HudController _hud;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Map_BiaRung", LoadSceneMode.Single);
            _motor = Object.FindAnyObjectByType<PlayerMotor2D>();
            _element = _motor.GetComponent<PlayerElement>();
            _skill = _motor.GetComponent<MeleeStrikeSkill>();
            _me = _motor.GetComponent<CharacterStatsComponent>().Stats;
            _dummyDmg = GameObject.Find("CocTap").GetComponent<Damageable>();
            _dummy = _dummyDmg.Stats;
            _hud = Object.FindAnyObjectByType<HudController>();
            yield return new WaitForSeconds(0.8f);
            _motor.GetComponent<Rigidbody2D>().position = new Vector2(3f, 0.75f);
            yield return new WaitForFixedUpdate();
        }

        private ElementDefinition Def(ElementType t)
        {
            foreach (ElementDefinition d in _element.Elements) if (d.Type == t) return d;
            return null;
        }

        private StatusEffects DummyStatus => _dummyDmg.GetComponent<StatusEffects>();

        [UnityTest]
        public IEnumerator Player_HasFiveElements_WithTableValues()
        {
            Assert.AreEqual(5, _element.Elements.Count);
            var colors = new HashSet<Color>();
            foreach (ElementDefinition e in _element.Elements)
            {
                colors.Add(e.EnergyColor);
                Assert.IsNotNull(e.StrikeSprite);
                Assert.IsNotNull(e.Icon);
            }
            Assert.AreEqual(5, colors.Count, "Mỗi hệ một màu");
            Assert.AreEqual(ElementType.Hoa, _element.Current.Type);
            Assert.AreEqual("Hệ Hỏa", _hud.ElementText);

            Assert.AreEqual(15, Def(ElementType.Kim).Combat.ProcChance);
            Assert.AreEqual(ElementEffectKind.Bleed, Def(ElementType.Kim).Combat.Effect);
            Assert.AreEqual(15, Def(ElementType.Moc).Combat.ProcChance);
            Assert.AreEqual(ElementEffectKind.Poison, Def(ElementType.Moc).Combat.Effect);
            Assert.AreEqual(12, Def(ElementType.Thuy).Combat.ProcChance);
            Assert.AreEqual(ElementEffectKind.Freeze, Def(ElementType.Thuy).Combat.Effect);
            Assert.AreEqual(15, Def(ElementType.Hoa).Combat.ProcChance);
            Assert.AreEqual(ElementEffectKind.Burn, Def(ElementType.Hoa).Combat.Effect);
            Assert.AreEqual(15, Def(ElementType.Tho).Combat.ProcChance, "Thổ 15% (Hào chốt)");
            Assert.AreEqual(ElementEffectKind.Stun, Def(ElementType.Tho).Combat.Effect);
            yield break;
        }

        [UnityTest]
        public IEnumerator Elements_BuffStats()
        {
            Assert.AreEqual(105, _me.MaxKi, "Hỏa +5% KI");
            Assert.AreEqual(4, _me.Bonus.DamagePercent, "Hỏa +4% sát thương");
            _element.Set(ElementType.Kim);
            Assert.AreEqual(6, _me.Bonus.DamagePercent, "Kim +6% sát thương");
            Assert.AreEqual(100, _me.MaxKi);
            _element.Set(ElementType.Moc);
            Assert.AreEqual(220, _me.MaxHp, "Mộc +10% máu");
            _element.Set(ElementType.Thuy);
            Assert.AreEqual(110, _me.MaxKi, "Thủy +10% năng lượng");
            Assert.AreEqual(200, _me.MaxHp);
            _element.Set(ElementType.Tho);
            Assert.AreEqual(210, _me.MaxHp, "Thổ +5% máu");
            Assert.AreEqual(8, _me.Bonus.GiapPercent, "Thổ +8% giáp");
            yield break;
        }

        [UnityTest]
        public IEnumerator Strike_SameKiAndCooldown_DamageBuffApplies()
        {
            _me.GainTinh(10_000_000);
            Assert.IsTrue(_me.TryUpgrade(StatType.CongLuc, 100)); // Công Lực 110
            foreach (ElementType t in System.Enum.GetValues(typeof(ElementType)))
            {
                Assert.IsTrue(_element.Set(t));
                // Chờ hết cửa sổ nối để đòn nào cũng là đòn 1 (100%).
                yield return new WaitForSeconds(_skill.Definition.Cooldown + _skill.Definition.ComboWindow + 0.1f);
                _dummy.RestoreAll();
                _skill.SetRandom(new System.Random(42));
                long ki = _me.Ki;
                Assert.IsTrue(_skill.TryStrike(), $"Hệ {t} đánh được");
                long dmg = _dummy.MaxHp - _dummy.Hp;
                double expected = _me.CongLuc * _skill.Definition.DamagePercent / 100.0 * (100 + _me.Bonus.DamagePercent) / 100.0;
                Assert.That(dmg, Is.InRange((long)(expected * 0.89), (long)(expected * 1.11) + 1), $"Hệ {t}");
                Assert.AreEqual(ki - _skill.CurrentKiCost, _me.Ki);
                Assert.AreEqual(_skill.Definition.Cooldown, _skill.CooldownRemaining, 0.02f);
            }
        }

        [UnityTest]
        public IEnumerator ProcRate_RoughlyMatchesTable()
        {
            // Hỏa 15%: 400 lần gieo thì khoảng 60 lần gây hiệu ứng.
            var rng = new System.Random(1);
            int procs = 0;
            ElementCombat c = Def(ElementType.Hoa).Combat;
            for (int i = 0; i < 400; i++) if (ElementOnHit.RollProc(c.ProcChance, rng)) procs++;
            Assert.That(procs, Is.InRange(40, 80));
            yield break;
        }

        [UnityTest]
        public IEnumerator Hoa_Burn_LosesMaxHpPercentPerSecond()
        {
            Assert.IsTrue(ElementOnHit.Apply(Def(ElementType.Hoa).Combat, _me, _dummyDmg));
            long hp = _dummy.Hp;
            yield return new WaitForSeconds(1.1f);
            Assert.AreEqual(hp - 1500, _dummy.Hp, "1,5% của 100.000 máu tối đa mỗi giây");
            yield return new WaitForSeconds(3.2f);
            Assert.AreEqual(hp - 6000, _dummy.Hp, "4 giây = 4 lần");
        }

        [UnityTest]
        public IEnumerator Hoa_Burn_CappedOnBoss()
        {
            DummyStatus.IsBoss = true;
            Assert.IsTrue(ElementOnHit.Apply(Def(ElementType.Hoa).Combat, _me, _dummyDmg));
            long hp = _dummy.Hp;
            yield return new WaitForSeconds(1.1f);
            Assert.AreEqual(hp - 20, _dummy.Hp, "Boss: mỗi giây tối đa 200% Công Lực người đánh (10)");
        }

        [UnityTest]
        public IEnumerator Kim_Bleed_DotAndMoreCritTaken()
        {
            Assert.IsTrue(ElementOnHit.Apply(Def(ElementType.Kim).Combat, _me, _dummyDmg));
            long hp = _dummy.Hp;
            Assert.AreEqual(100, _dummyDmg.ReceiveHit(80, true), "Chí mạng nhận thêm 25%");
            Assert.AreEqual(80, _dummyDmg.ReceiveHit(80, false), "Đòn thường không đổi");
            yield return new WaitForSeconds(1.1f);
            Assert.AreEqual(hp - 180 - 1, _dummy.Hp, "Mỗi giây mất 10% Công Lực (10) = 1 máu");
        }

        [UnityTest]
        public IEnumerator Moc_Poison_ReducesHealing()
        {
            // M1 tự trúng độc để thử phần hồi phục; phần giảm Giáp kiểm ở EditMode.
            var mine = _motor.GetComponent<StatusEffects>();
            mine.ApplyPoison(4f, 25, 30);
            _me.TakeDamage(150);
            long hp = _me.Hp;
            _me.Heal(100);
            Assert.AreEqual(hp + 70, _me.Hp, "Hồi phục giảm 30%");
            Assert.AreEqual(25, mine.GiapReducePercent);
            yield break;
        }

        [UnityTest]
        public IEnumerator Thuy_Freeze_ThenSlow_PlayerCannotMoveOrStrike()
        {
            var mine = _motor.GetComponent<StatusEffects>();
            mine.ApplyFreeze(1.5f, 35, 2.5f);
            Assert.IsFalse(mine.CanAct);
            Assert.IsFalse(_skill.TryStrike(), "Đóng băng không đánh được");
            var body = _motor.GetComponent<Rigidbody2D>();
            float x0 = body.position.x;
            _motor.SetInput(new FakeMove { MoveValue = Vector2.right });
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(x0, body.position.x, 0.05f, "Đóng băng không đi được");
            yield return new WaitForSeconds(1.1f);
            Assert.IsTrue(mine.CanAct);
            Assert.AreEqual(0.65f, mine.MoveSpeedMultiplier, 1e-4f, "Hết băng: chậm 35%");
            Assert.AreEqual(0.65f, mine.AttackSpeedMultiplier, 1e-4f);
            Assert.IsTrue(_skill.TryStrike());
            Assert.AreEqual(_skill.Definition.Cooldown / 0.65f, _skill.CooldownRemaining, 0.03f, "Tốc đánh chậm: hồi chiêu lâu hơn");
        }

        [UnityTest]
        public IEnumerator Tho_Stun_ThenNoFly()
        {
            var mine = _motor.GetComponent<StatusEffects>();
            var input = new FakeMove();
            _motor.SetInput(input);
            mine.ApplyStun(1.2f, 2.5f);
            Assert.IsFalse(_skill.TryStrike(), "Choáng không dùng kỹ năng");
            yield return new WaitForSeconds(1.4f);
            Assert.IsTrue(mine.CanAct);
            yield return DoubleJump(input);
            Assert.IsFalse(_motor.IsFlying, "Hết choáng vẫn chưa bay được");
            yield return new WaitForSeconds(2.5f);
            yield return DoubleJump(input);
            Assert.IsTrue(_motor.IsFlying, "Hết 2,5 giây thì nhảy 2 lần bay được");
        }

        private static IEnumerator DoubleJump(FakeMove input)
        {
            input.Jump = true;
            yield return new WaitForSeconds(0.2f);
            input.Jump = true;
            yield return new WaitForSeconds(0.1f);
        }

        private class FakeMove : MaPhap.Input.IPlayerInput
        {
            public Vector2 MoveValue;
            public bool Jump;
            public Vector2 Move => MoveValue;
            public bool ConsumeJump() { bool v = Jump; Jump = false; return v; }
            public bool ConsumeAttack() => false;
        }
    }
}
