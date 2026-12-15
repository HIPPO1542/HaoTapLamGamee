using System.Collections;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Gây 1 HP sát thương = 1 Tinh Lực + 1 Tinh Năng.</summary>
    public class TinhGainPlayTests
    {
        private MeleeStrikeSkill _skill;
        private PlayerElement _element;
        private CharacterStats _me;
        private Damageable _dummy;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Map_BiaRung", LoadSceneMode.Single);
            _skill = Object.FindAnyObjectByType<MeleeStrikeSkill>();
            _element = _skill.GetComponent<PlayerElement>();
            _me = _skill.GetComponent<CharacterStatsComponent>().Stats;
            _dummy = GameObject.Find("CocTap").GetComponent<Damageable>();
            Assert.IsFalse(_dummy.GivesTinh, "Cọc tập không cho Tinh Lực");
            _dummy.GivesTinh = true; // dùng cọc tập làm quái cho test
            yield return new WaitForSeconds(0.8f);
            _skill.GetComponent<Rigidbody2D>().position = new Vector2(3f, 0.75f);
            yield return new WaitForFixedUpdate();
        }

        [UnityTest]
        public IEnumerator Strike_GainsExactlyHpLost_AndHudShowsIt()
        {
            Assert.IsTrue(_element.Set(ElementType.Moc)); // không có sát thương theo giây
            Assert.IsTrue(_skill.TryStrike());
            long lost = _dummy.Stats.MaxHp - _dummy.Stats.Hp;
            Assert.Greater(lost, 0);
            Assert.AreEqual(lost, _me.TinhLuc);
            Assert.AreEqual(lost, _me.TinhNang);

            var hud = Object.FindAnyObjectByType<HudController>();
            hud.ToggleMenu();
            yield return null;
            StringAssert.Contains("trần 60.000", hud.StatRows[0].InfoText);
            StringAssert.Contains($"Tinh Năng: {lost}", HudController.MenuTinhText(_me));
        }

        [UnityTest]
        public IEnumerator Burn_And_Bleed_GiveTinhToTheCaster()
        {
            foreach (ElementType t in new[] { ElementType.Hoa, ElementType.Kim })
            {
                Assert.IsTrue(_element.Set(t));
                long tl = _me.TinhLuc, hp = _dummy.Stats.Hp;
                Assert.IsTrue(ElementOnHit.Apply(_element.Current.Combat, _me, _dummy));
                yield return new WaitForSeconds(4.3f);
                long lost = hp - _dummy.Stats.Hp;
                Assert.Greater(lost, 0, $"{t} phải gây sát thương theo giây");
                Assert.AreEqual(lost, _me.TinhLuc - tl, $"{t}");
            }
        }

        [UnityTest]
        public IEnumerator Overkill_GivesOnlyRemainingHp_AndPlayersGiveNothing()
        {
            _dummy.ReceiveHit(_dummy.Stats.Hp - 30, false);
            Assert.AreEqual(0, _me.TinhLuc, "Không rõ người đánh thì không ai nhận");
            Assert.AreEqual(30, _dummy.ReceiveHit(5000, false, 0, _me));
            Assert.AreEqual(30, _me.TinhLuc, "Chỉ tính phần máu còn lại");

            long tl = _me.TinhLuc;
            var mine = _skill.GetComponent<Damageable>();
            Assert.IsFalse(mine.GivesTinh);
            mine.ReceiveHit(10, false, 0, _me);
            Assert.AreEqual(tl, _me.TinhLuc, "Đánh người chơi không cho Tinh Lực");
            yield return null;
        }
    }
}