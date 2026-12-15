using System.Collections;
using System.Collections.Generic;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Chuỗi 3 đòn của Chiêu 1 và đặc trưng từng hệ.</summary>
    public class Skill1ComboPlayTests
    {
        private PlayerMotor2D _motor;
        private MeleeStrikeSkill _skill;
        private PlayerElement _element;
        private CharacterStats _me;
        private GameObject _dummyGo;
        private CharacterStats _dummy;
        private readonly List<StrikeResult> _results = new List<StrikeResult>();

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Map_BiaRung", LoadSceneMode.Single);
            _motor = Object.FindAnyObjectByType<PlayerMotor2D>();
            _skill = _motor.GetComponent<MeleeStrikeSkill>();
            _element = _motor.GetComponent<PlayerElement>();
            _me = _motor.GetComponent<CharacterStatsComponent>().Stats;
            _dummyGo = GameObject.Find("CocTap");
            _dummy = _dummyGo.GetComponent<Damageable>().Stats;
            _skill.SetRandom(new System.Random(3));
            _results.Clear();
            _skill.Struck += r => _results.Add(r);
            yield return new WaitForSeconds(0.8f);
            _motor.GetComponent<Rigidbody2D>().position = new Vector2(3f, 0.75f);
            yield return new WaitForFixedUpdate();
        }

        private IEnumerator Hit()
        {
            yield return new WaitForSeconds(_skill.CurrentCooldown + 0.05f);
            Assert.IsTrue(_skill.TryStrike());
        }

        [UnityTest]
        public IEnumerator Combo_PunchKickFinisher_ThenBackToOne()
        {
            _me.GainTinh(10_000_000);
            Assert.IsTrue(_me.TryUpgrade(StatType.CongLuc, 100)); // Công Lực 110 cho dễ so
            for (int i = 0; i < 4; i++) yield return Hit();
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 1 }, _results.ConvertAll(r => r.Step));
            Assert.IsFalse(_results[0].Kick);
            Assert.IsTrue(_results[1].Kick);
            double one = 110 * 1.04; // Hỏa +4%
            Assert.That(_results[0].TotalDamage, Is.InRange((long)(one * 0.89), (long)(one * 1.11) + 1));
            Assert.That(_results[2].TotalDamage, Is.InRange((long)(one * 1.5 * 0.89), (long)(one * 1.5 * 1.11) + 1), "Đòn kết 150%");

            yield return new WaitForSeconds(_skill.CurrentCooldown + _skill.Definition.ComboWindow + 0.2f);
            Assert.AreEqual(1, _skill.NextComboStep, "Quá 1 giây không bấm thì về đòn 1");
        }

        [UnityTest]
        public IEnumerator Combo_ResetsWhenStunned()
        {
            yield return Hit();
            Assert.AreEqual(2, _skill.NextComboStep);
            _motor.GetComponent<StatusEffects>().ApplyStun(0.3f, 0f);
            yield return null;
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(1, _skill.NextComboStep, "Bị choáng thì về đòn 1");
        }

        [UnityTest]
        public IEnumerator Finisher_KnocksBack_ThoDouble()
        {
            var rb = _dummyGo.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            foreach (ElementType t in new[] { ElementType.Hoa, ElementType.Tho })
            {
                Assert.IsTrue(_element.Set(t));
                rb.position = new Vector2(4f, 0.75f);
                yield return new WaitForSeconds(_skill.CurrentCooldown + _skill.Definition.ComboWindow + 0.1f);
                float x0 = rb.position.x;
                yield return Hit();
                yield return Hit();
                Assert.AreEqual(x0, rb.position.x, 1e-3f, "Đòn 1, 2 không đẩy");
                yield return Hit();
                float px = t == ElementType.Tho ? 16f : 8f;
                Assert.AreEqual(x0 + px / 32f, rb.position.x, 1e-3f, $"Hệ {t} đòn kết đẩy {px} px");
            }
        }

        [UnityTest]
        public IEnumerator Moc_LifeSteal_Thuy_Slow()
        {
            _me.GainTinh(10_000_000);
            Assert.IsTrue(_me.TryUpgrade(StatType.CongLuc, 100));
            Assert.IsTrue(_element.Set(ElementType.Moc));
            _me.TakeDamage(100);
            long hp = _me.Hp;
            yield return Hit();
            long dealt = _results[_results.Count - 1].TotalDamage;
            Assert.AreEqual(hp + (long)System.Math.Round(dealt * 0.03), _me.Hp, "Mộc hút 3% sát thương");

            Assert.IsTrue(_element.Set(ElementType.Thuy));
            yield return Hit();
            Assert.AreEqual(0.9f, _dummyGo.GetComponent<StatusEffects>().MoveSpeedMultiplier, 1e-4f, "Thủy chậm 10%");
        }

        [UnityTest]
        public IEnumerator Hoa_SplashBehindTarget_HalfDamage()
        {
            var behind = Object.Instantiate(_dummyGo, new Vector3(4.6f, 0.75f, 0f), Quaternion.identity);
            yield return null;
            _motor.GetComponent<Rigidbody2D>().position = new Vector2(2.6f, 0.75f);
            yield return new WaitForFixedUpdate();
            CharacterStats b = behind.GetComponent<Damageable>().Stats;
            long hp = b.Hp;
            yield return Hit();
            Assert.AreEqual(2, _results[_results.Count - 1].Hits, "Trúng cọc và lan sang cọc phía sau");
            Assert.Less(b.Hp, hp);

            Assert.IsTrue(_element.Set(ElementType.Kim));
            b.RestoreAll();
            yield return new WaitForSeconds(_skill.CurrentCooldown + _skill.Definition.ComboWindow + 0.1f);
            yield return Hit();
            Assert.AreEqual(hp, b.Hp, "Hệ khác không lan");
        }

        [UnityTest]
        public IEnumerator Kim_CostsLessKi()
        {
            Assert.IsTrue(_element.Set(ElementType.Kim));
            _me.SetCapTier(2);
            _skill.SetLevel(7);
            Assert.AreEqual(7_140, _skill.CurrentKiCost, "8.400 × 85%");
            Assert.IsTrue(_element.Set(ElementType.Hoa));
            Assert.AreEqual(8_400, _skill.CurrentKiCost);
            yield return null;
        }
    }
}