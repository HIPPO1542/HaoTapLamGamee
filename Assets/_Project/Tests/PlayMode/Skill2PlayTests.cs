using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.Input;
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
    /// <summary>Ô 2: chiêu tầm xa một mục tiêu của 5 hệ.</summary>
    public class Skill2PlayTests
    {
        private class FakeInput : IPlayerInput
        {
            public Vector2 Move => Vector2.zero;
            public bool Skill2;
            public bool ConsumeJump() => false;
            public bool ConsumeAttack() => false;
            public bool ConsumeSkill(int slot)
            {
                bool v = slot == 2 && Skill2;
                if (v) Skill2 = false;
                return v;
            }
        }

        /// <summary>Luôn ra 0,5: sát thương đúng giữa khoảng ±10%, không chí mạng, không ra hiệu ứng hệ.</summary>
        private class HalfRandom : System.Random
        {
            public override double NextDouble() => 0.5;
        }

        private RangedStrikeSkill _skill;
        private Rigidbody2D _body;
        private PlayerElement _element;
        private CharacterStats _me;
        private Damageable _dummy;
        private FakeInput _input;
        private readonly List<(Damageable target, SkillHitResult result)> _hits = new List<(Damageable, SkillHitResult)>();

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return TestArena.Load();
            _skill = Object.FindAnyObjectByType<RangedStrikeSkill>();
            _body = _skill.GetComponent<Rigidbody2D>();
            _element = _skill.GetComponent<PlayerElement>();
            _me = _skill.GetComponent<CharacterStatsComponent>().Stats;
            _dummy = GameObject.Find("CocTap").GetComponent<Damageable>(); // x = 4
            _input = new FakeInput();
            _skill.GetComponent<PlayerMotor2D>().SetInput(_input);
            _skill.SetRandom(new HalfRandom());
            _hits.Clear();
            _skill.Hit += (t, r) => _hits.Add((t, r));
            yield return new WaitForSeconds(0.8f);
        }

        private IEnumerator StandAt(float x)
        {
            _body.position = new Vector2(x, 0.75f);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
        }

        private long Expected(float percent) =>
            (long)System.Math.Round(_me.CongLuc * percent * _skill.GetComponent<PlayerVariant>().Factor() / 100.0 * (100 + _me.Bonus.DamagePercent) / 100.0);

        [UnityTest]
        public IEnumerator EachElement_HitsDummyFromRange([Values] ElementType type)
        {
            Assert.IsTrue(_element.Set(type));
            Skill2Trait t = _element.Current.Skill2;
            yield return StandAt(4f - t.RangePixels / 32f * 0.75f);
            long ki = _me.Ki;
            _input.Skill2 = true; // bấm phím 2
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(2, ki - _me.Ki, "KI cấp 1");
            Assert.AreEqual(t.Count, _hits.Count, "Số viên trúng");
            foreach (var h in _hits)
            {
                Assert.AreSame(_dummy, h.target);
                Assert.AreEqual(Expected(t.DamagePercent + 0f), h.result.Dealt, 1);
            }
            Assert.AreEqual(0, Object.FindObjectsByType<SkillProjectile>().Length, "Đạn phải biến mất");
        }

        [UnityTest]
        public IEnumerator Cooldown_Lock_AndStun_BlockCasting()
        {
            yield return StandAt(0f);
            Assert.IsTrue(_skill.TryCast());
            Assert.AreEqual(3.5f, _skill.CooldownRemaining, 0.05f);
            Assert.IsFalse(_skill.TryCast(), "Đang hồi chiêu");
            yield return null;
            Assert.IsTrue(GameObject.Find("HUD/SkillBar/Slot_2/Cooldown").GetComponent<UnityEngine.UI.Image>().enabled);
            yield return new WaitForSeconds(3.6f);

            var unlocks = _skill.GetComponent<SkillUnlocks>();
            var hud = Object.FindAnyObjectByType<HudController>();
            unlocks.Set(2, false);
            Assert.IsTrue(hud.Slots[1].Locked);
            long ki = _me.Ki;
            Assert.IsFalse(_skill.TryCast(), "Ô bị khóa");
            unlocks.Set(2, true);
            Assert.IsFalse(hud.Slots[1].Locked);
            Assert.IsTrue(_skill.GetComponent<StatusEffects>().ApplyStun(0.2f, 0f));
            Assert.IsFalse(_skill.TryCast(), "Đang choáng");
            Assert.AreEqual(ki, _me.Ki, "Không dùng được thì không mất KI");
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(_skill.TryCast());
        }

        /// <summary>Hào báo chiêu 2 không gây sát thương: trước đây bay cao nửa ô là đạn qua đầu Sói.</summary>
        [UnityTest]
        public IEnumerator HitsWolf_WhileFlyingAtAnyHeight([Values] ElementType type, [Values(0.75f, 1.75f, 3f)] float height)
        {
            EnemyController wolf = Object.FindObjectsByType<EnemyController>().OrderBy(e => e.Home.x).First();
            wolf.enabled = false; // đứng yên
            _element.Set(type);
            _skill.GetComponent<PlayerMotor2D>().SetFlying(height > 1f);
            _skill.GetComponent<PlayerMotor2D>().enabled = false;
            _body.linearVelocity = Vector2.zero;
            _body.position = new Vector2(wolf.transform.position.x - 3f, height);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.IsTrue(_skill.TryCast());
            yield return new WaitForSeconds(0.6f);
            Assert.GreaterOrEqual(_hits.Count, 1, "Phải trúng Sói");
            Assert.Less(wolf.Stats.Hp, wolf.Stats.MaxHp);
            Assert.Greater(Object.FindObjectsByType<FloatingNumber>().Length, 0, "Phải hiện số sát thương");
        }

        [UnityTest]
        public IEnumerator OutOfRange_Misses()
        {
            _element.Set(ElementType.Thuy); // tầm 9 ô
            yield return StandAt(-6.5f);
            Assert.IsTrue(_skill.TryCast());
            yield return new WaitForSeconds(0.9f);
            Assert.AreEqual(0, _hits.Count);
            Assert.AreEqual(_dummy.Stats.MaxHp, _dummy.Stats.Hp);
        }

        [UnityTest]
        public IEnumerator ConditionalBonuses_SlowForThuy_PoisonForMoc_GiapForTho()
        {
            var status = _dummy.GetComponent<StatusEffects>();
            yield return StandAt(0f);
            _element.Set(ElementType.Thuy);
            status.ApplySlow(30, 10f);
            Assert.IsTrue(_skill.TryCast());
            yield return new WaitForSeconds(3.6f);
            Assert.AreEqual(Expected(280f * 1.4f), _hits.Single().result.Dealt, 1);

            _hits.Clear();
            _element.Set(ElementType.Moc);
            status.ApplyPoison(10f, 0, 0);
            Assert.IsTrue(_skill.TryCast());
            yield return new WaitForSeconds(3.6f);
            Assert.AreEqual(3, _hits.Count);
            Assert.AreEqual(Expected(90f * 1.3f), _hits[0].result.Dealt, 1);

            _hits.Clear();
            _element.Set(ElementType.Tho);
            _me.ResetBase(new StatSettings { BaseHp = 200, BaseKi = 100, BaseCongLuc = 10, BaseGiap = 100 });
            long giap = _me.Giap;
            Assert.IsTrue(_skill.TryCast());
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(Expected(200f) + System.Math.Round(30 * giap * _skill.GetComponent<PlayerVariant>().Factor()), _hits.Single().result.Dealt, 2);
        }

        [UnityTest]
        public IEnumerator HitsOnlyFirstEnemy_AndEnemyChasesShooter()
        {
            _element.Set(ElementType.Hoa);
            EnemyController[] wolves = Object.FindObjectsByType<EnemyController>().OrderBy(e => e.Home.x).Take(2).ToArray();
            wolves[1].transform.position = wolves[0].transform.position + new Vector3(0.5f, 0f, 0f);
            yield return StandAt(wolves[0].transform.position.x - 7f);
            Assert.IsTrue(_skill.TryCast());
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(1, _hits.Count, "Chỉ trúng một mục tiêu");
            EnemyController hit = wolves.Single(w => w.GetComponent<Damageable>() == _hits[0].target);
            Assert.AreEqual(EnemyState.Chase, hit.State, "Bắn từ xa vẫn bị quái đuổi");
            Assert.AreEqual(_hits[0].result.Dealt, _me.TinhLuc);
            Assert.AreEqual(1, wolves.Count(w => w.Stats.Hp == w.Stats.MaxHp));
        }

        [UnityTest]
        public IEnumerator Hud_Slot2IconFollowsElement()
        {
            var hud = Object.FindAnyObjectByType<HudController>();
            Sprite previous=null;
            foreach (ElementType t in new[] { ElementType.Kim, ElementType.Tho })
            {
                _element.Set(t);
                yield return null;
                Assert.AreSame(_element.Current.ShotFrames[0], hud.Slots[1].IconSprite);
                var stamp=hud.Slots[1].DisplayIcon;
                Assert.IsNotNull(stamp);
                Assert.AreNotSame(previous,stamp);
                Assert.AreEqual(32,stamp.rect.width);
                previous=stamp;
                StringAssert.Contains(_element.Current.Skill2.Name, hud.SkillInfoText);
            }
        }
    }
}
