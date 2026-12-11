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

        [UnityTest]
        public IEnumerator AllElements_SameDamageKiAndCooldown()
        {
            // Cân bằng: cùng một lần tung xúc xắc thì mọi hệ gây đúng cùng sát thương, tốn cùng KI, cùng hồi chiêu.
            _me.GainTinh(10_000_000);
            Assert.IsTrue(_me.TryUpgrade(StatType.CongLuc, 100), "Tăng Công Lực để thấy rõ chênh lệch nếu có");
            var damages = new List<long>();
            foreach (ElementType t in System.Enum.GetValues(typeof(ElementType)))
            {
                Assert.IsTrue(_element.Set(t));
                _dummy.RestoreAll();
                _skill.SetRandom(new System.Random(42));
                long ki = _me.Ki, hp = _dummy.Hp;
                Assert.IsTrue(_skill.TryStrike(), $"Hệ {t} phải đánh được");
                Assert.AreEqual(ki - _skill.Definition.KiCost, _me.Ki, $"Hệ {t} tốn KI như nhau");
                Assert.AreEqual(_skill.Definition.Cooldown, _skill.CooldownRemaining, 0.02f, $"Hệ {t} hồi chiêu như nhau");
                damages.Add(hp - _dummy.Hp);
                yield return new WaitForSeconds(_skill.Definition.Cooldown + 0.05f);
            }
            Assert.Greater(damages[0], 0);
            for (int i = 1; i < damages.Count; i++) Assert.AreEqual(damages[0], damages[i], "Mọi hệ cùng sát thương");
        }
    }
}
