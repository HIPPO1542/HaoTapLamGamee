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
    /// <summary>Đổi 5 hệ cho Chiêu 1: hiệu ứng đổi theo hệ, sát thương/KI/hồi chiêu như nhau.</summary>
    public class ElementPlayTests
    {
        private PlayerElement _element;
        private MeleeStrikeSkill _skill;
        private CharacterStats _me;
        private CharacterStats _dummy;
        private HudController _hud;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Map_BiaRung", LoadSceneMode.Single);
            var motor = Object.FindAnyObjectByType<PlayerMotor2D>();
            _element = motor.GetComponent<PlayerElement>();
            _skill = motor.GetComponent<MeleeStrikeSkill>();
            _me = motor.GetComponent<CharacterStatsComponent>().Stats;
            _dummy = GameObject.Find("CocTap").GetComponent<Damageable>().Stats;
            _hud = Object.FindAnyObjectByType<HudController>();
            yield return new WaitForSeconds(0.8f);
            motor.GetComponent<Rigidbody2D>().position = new Vector2(3f, 0.75f);
            yield return new WaitForFixedUpdate();
        }

        [UnityTest]
        public IEnumerator Player_HasFiveDistinctElements_StartsWithHoa()
        {
            Assert.IsNotNull(_element);
            Assert.AreSame(_element, _skill.Element);
            Assert.AreEqual(5, _element.Elements.Count);
            var types = new HashSet<ElementType>();
            var colors = new HashSet<Color>();
            foreach (ElementDefinition e in _element.Elements)
            {
                types.Add(e.Type);
                colors.Add(e.EnergyColor);
                Assert.IsNotNull(e.StrikeSprite, $"{e.DisplayName} thiếu hình hiệu ứng");
                Assert.IsNotNull(e.Icon, $"{e.DisplayName} thiếu icon");
            }
            Assert.AreEqual(5, types.Count, "Đủ Kim, Mộc, Thủy, Hỏa, Thổ");
            Assert.AreEqual(5, colors.Count, "Mỗi hệ một màu");
            Assert.AreEqual(ElementType.Hoa, _element.Current.Type);
            Assert.AreEqual("Hệ Hỏa", _hud.ElementText);
            yield break;
        }

        [UnityTest]
        public IEnumerator Next_CyclesElements_UpdatesHudAndStrikeEffect()
        {
            _element.Next();
            Assert.AreEqual(ElementType.Tho, _element.Current.Type);
            yield return null;
            Assert.AreEqual("Hệ Thổ", _hud.ElementText);
            _element.Next();
            Assert.AreEqual(ElementType.Kim, _element.Current.Type, "Hết vòng quay lại Kim");

            Assert.IsTrue(_element.Set(ElementType.Thuy));
            Assert.IsTrue(_skill.TryStrike());
            var fx = GameObject.Find("Strike_Energy");
            Assert.IsNotNull(fx, "Đánh phải có hiệu ứng");
            Assert.AreSame(_element.Current.StrikeSprite, fx.GetComponent<SpriteRenderer>().sprite);
        }

        private IEnumerator StrikeAs(ElementType t)
        {
            Assert.IsTrue(_element.Set(t));
            yield return new WaitForSeconds(_skill.Definition.Cooldown + 0.05f);
            _dummy.RestoreAll();
            Assert.IsTrue(_skill.TryStrike(), $"Hệ {t} phải đánh được");
        }

        [UnityTest]
        public IEnumerator Elements_DifferentDamage_SameKiAndCooldown()
        {
            _me.GainTinh(10_000_000);
            Assert.IsTrue(_me.TryUpgrade(StatType.CongLuc, 100)); // Công Lực gốc 110
            foreach (ElementType t in System.Enum.GetValues(typeof(ElementType)))
            {
                ElementDefinition e = null;
                foreach (ElementDefinition d in _element.Elements) if (d.Type == t) e = d;
                _skill.SetRandom(new System.Random(42));
                Assert.IsTrue(_element.Set(t)); // đổi hệ có thể đổi KI tối đa, nên đo KI sau khi đổi
                long ki = _me.Ki;
                yield return StrikeAs(t);
                long dmg = _dummy.MaxHp - _dummy.Hp;
                double expected = _me.CongLuc * _skill.Definition.DamagePercent / 100.0 * e.Combat.DamagePercent / 100.0;
                if (dmg > expected * 1.11 + 1) dmg /= 2; // chí mạng (Kim +3%) gấp đôi
                Assert.That(dmg, Is.InRange((long)(expected * 0.89), (long)(expected * 1.11) + 1), $"Hệ {t}: {e.Combat.DamagePercent}% sát thương");
                Assert.AreEqual(ki - _skill.Definition.KiCost, _me.Ki, $"Hệ {t} tốn KI như nhau");
                Assert.AreEqual(_skill.Definition.Cooldown, _skill.CooldownRemaining, 0.02f);
            }
        }

        [UnityTest]
        public IEnumerator Hoa_BurnsTargetOverTime()
        {
            yield return StrikeAs(ElementType.Hoa);
            long afterHit = _dummy.Hp;
            Assert.IsTrue(_dummy_status().State.Burning, "Hỏa đốt mục tiêu");
            yield return new WaitForSeconds(2.2f);
            Assert.Less(_dummy.Hp, afterHit, "Đốt gây thêm sát thương sau 2 giây");
            Assert.IsFalse(_dummy_status().State.Burning);
        }

        [UnityTest]
        public IEnumerator Thuy_Slows_Tho_Weakens_Moc_Heals()
        {
            yield return StrikeAs(ElementType.Thuy);
            Assert.AreEqual(0.7f, _dummy_status().MoveSpeedMultiplier, 1e-4f, "Thủy làm chậm 30%");

            yield return StrikeAs(ElementType.Tho);
            Assert.AreEqual(0.85f, _dummy_status().OutgoingDamageMultiplier, 1e-4f, "Thổ làm yếu 15%");

            Assert.IsTrue(_element.Set(ElementType.Moc));
            _me.TakeDamage(100);
            long hp = _me.Hp;
            yield return StrikeAs(ElementType.Moc);
            Assert.Greater(_me.Hp, hp, "Mộc hồi HP khi đánh trúng");
        }

        [UnityTest]
        public IEnumerator Elements_BuffDifferentStats()
        {
            Assert.AreEqual(110, _me.MaxKi, "Hỏa +10% KI");
            Assert.AreEqual(200, _me.MaxHp);
            _element.Set(ElementType.Moc);
            Assert.AreEqual(260, _me.MaxHp, "Mộc +30% HP");
            Assert.AreEqual(100, _me.MaxKi);
            _element.Set(ElementType.Thuy);
            Assert.AreEqual(220, _me.MaxHp, "Thủy +10% HP");
            Assert.AreEqual(130, _me.MaxKi, "Thủy +30% KI");
            _element.Set(ElementType.Kim);
            Assert.AreEqual(11, _me.CongLuc, "Kim +5% Công Lực (10 → 10,5 làm tròn 11)");
            Assert.AreEqual(3, _me.ChiMang, "Kim +3% Chí Mạng");
            Assert.AreEqual(10, _me.GetBase(StatType.CongLuc), "Chỉ số gốc không đổi");
            _element.Set(ElementType.Tho);
            Assert.AreEqual(230, _me.MaxHp, "Thổ +15% HP");
            Assert.LessOrEqual(_me.Hp, _me.MaxHp);
            yield break;
        }

        private StatusEffects _dummy_status() => GameObject.Find("CocTap").GetComponent<StatusEffects>();
    }
}
