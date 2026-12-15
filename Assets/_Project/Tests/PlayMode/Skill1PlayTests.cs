using System.Collections;
using MaPhap.Combat;
using MaPhap.Input;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Chơi thử tự động Chiêu 1 đấm/đá với cọc tập.</summary>
    public class Skill1PlayTests
    {
        private class FakeInput : IPlayerInput
        {
            public Vector2 MoveValue;
            public bool Attack;
            public Vector2 Move => MoveValue;
            public bool ConsumeJump() => false;
            public bool ConsumeAttack() { bool v = Attack; Attack = false; return v; }
        }

        private PlayerMotor2D _motor;
        private MeleeStrikeSkill _skill;
        private CharacterStats _me;
        private CharacterStats _dummy;
        private FakeInput _input;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Map_BiaRung", LoadSceneMode.Single);
            _motor = Object.FindAnyObjectByType<PlayerMotor2D>();
            _skill = _motor.GetComponent<MeleeStrikeSkill>();
            _me = _motor.GetComponent<CharacterStatsComponent>().Stats;
            _dummy = GameObject.Find("CocTap").GetComponent<Damageable>().Stats;
            _input = new FakeInput();
            _motor.SetInput(_input);
            _skill.SetRandom(new System.Random(7));
            yield return new WaitForSeconds(0.8f);
        }

        private IEnumerator PlaceAt(float x, bool faceRight)
        {
            _motor.GetComponent<Rigidbody2D>().position = new Vector2(x, 0.75f);
            _input.MoveValue = faceRight ? Vector2.right : Vector2.left;
            yield return null;
            _input.MoveValue = Vector2.zero;
            _motor.GetComponent<Rigidbody2D>().position = new Vector2(x, 0.75f);
            yield return new WaitForFixedUpdate();
        }

        private IEnumerator PressAttack()
        {
            _input.Attack = true;
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator Strike_HitsDummyInFront_CostsTwoKi_DamageFromCongLuc()
        {
            yield return PlaceAt(3f, true);
            long ki0 = _me.Ki, hp0 = _dummy.Hp;
            yield return PressAttack();
            Assert.AreEqual(ki0 - 2, _me.Ki, "Chiêu 1 tốn 1 KI");
            long dmg = hp0 - _dummy.Hp;
            Assert.That(dmg, Is.InRange(9, 12), "Sát thương = Công Lực 10 × 100% × 104% (hệ Hỏa +4%) ±10%, cọc Giáp 0");
        }

        [UnityTest]
        public IEnumerator Strike_RespectsCooldown()
        {
            yield return PlaceAt(3f, true);
            yield return PressAttack();
            long ki = _me.Ki, hp = _dummy.Hp;
            yield return PressAttack();
            Assert.AreEqual(ki, _me.Ki, "Đang hồi chiêu thì không đánh");
            Assert.AreEqual(hp, _dummy.Hp);
            yield return new WaitForSeconds(0.75f);
            yield return PressAttack();
            Assert.AreEqual(ki - 2, _me.Ki, "Hết 0,7 giây thì đánh được");
            Assert.Less(_dummy.Hp, hp);
        }

        [UnityTest]
        public IEnumerator Strike_MissesWhenFacingAway_OrOutOfRange()
        {
            yield return PlaceAt(3f, false);
            long hp = _dummy.Hp;
            Assert.IsTrue(_skill.TryStrike());
            Assert.AreEqual(hp, _dummy.Hp, "Vùng đánh chỉ ở phía trước mặt");

            yield return new WaitForSeconds(0.75f);
            yield return PressAttack();
            Assert.Less(_dummy.Hp, hp, "Bấm phím đánh khi con đang chọn ở sau lưng thì tự quay lại");
            hp = _dummy.Hp;

            yield return new WaitForSeconds(0.75f);
            yield return PlaceAt(1.5f, true); // cọc ở x=4, tầm 1,5 unit (48px) chỉ tới 3
            yield return PressAttack();
            Assert.AreEqual(hp, _dummy.Hp, "Ngoài tầm 48px thì không trúng");
        }

        [UnityTest]
        public IEnumerator Strike_AlternatesPunchAndKick_AndNeedsKi()
        {
            yield return PlaceAt(3f, true);
            bool? first = null, second = null;
            _skill.Struck += r => { if (first == null) first = r.Kick; else second ??= r.Kick; };
            yield return PressAttack();
            yield return new WaitForSeconds(0.75f);
            yield return PressAttack();
            Assert.AreEqual(false, first, "Lần 1 là đấm");
            Assert.AreEqual(true, second, "Lần 2 là đá");

            _me.TrySpendKi(_me.Ki); // hết KI
            yield return new WaitForSeconds(0.75f);
            long hp = _dummy.Hp;
            Assert.IsFalse(_skill.TryStrike(), "Hết KI thì không đánh được");
            Assert.AreEqual(hp, _dummy.Hp);
        }

        [UnityTest]
        public IEnumerator Level_CappedByBreakthrough_ChangesKiAndCooldown()
        {
            Assert.AreEqual(4, _skill.SetLevel(7), "Khởi đầu: tối đa cấp 4");
            Assert.AreEqual(700, _skill.CurrentKiCost);
            Assert.AreEqual(0.54f, _skill.CurrentCooldown, 1e-4f);
            _me.SetCapTier(2);
            Assert.AreEqual(7, _skill.SetLevel(7), "Đột phá lần 2: mở cấp 7");
            Assert.AreEqual(8_400, _skill.CurrentKiCost);
            yield return null;
        }
    }
}