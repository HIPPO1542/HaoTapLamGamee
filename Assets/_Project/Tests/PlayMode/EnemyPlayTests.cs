using System.Collections;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Enemies;
using MaPhap.Input;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Quái thật ở Bìa rừng: bị động, đánh trả, chết, hồi sinh, rơi Vàng; nhân vật gục và sống lại.</summary>
    public class EnemyPlayTests
    {
        private class FakeInput : IPlayerInput
        {
            public Vector2 MoveValue;
            public Vector2 Move => MoveValue;
            public bool ConsumeJump() => false;
            public bool ConsumeAttack() => false;
        }

        /// <summary>Luôn ra 0,5: có rơi Vàng (75%), không ra Siêu Quái (2%).</summary>
        private class HalfRandom : System.Random
        {
            public override double NextDouble() => 0.5;
        }

        private MeleeStrikeSkill _skill;
        private Rigidbody2D _body;
        private CharacterStats _me;
        private FakeInput _input;
        private EnemyController _wolf;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return TestArena.Load();
            _skill = Object.FindAnyObjectByType<MeleeStrikeSkill>();
            _body = _skill.GetComponent<Rigidbody2D>();
            _me = _skill.GetComponent<CharacterStatsComponent>().Stats;
            _input = new FakeInput();
            _skill.GetComponent<PlayerMotor2D>().SetInput(_input);
            _wolf = Object.FindObjectsByType<EnemyController>()
                .Where(e => e.Definition.DisplayName.StartsWith("Sói")).OrderBy(e => e.Home.x).First();
            _wolf.SetRandom(new HalfRandom());
            yield return null;
        }

        [UnityTest]
        public IEnumerator Boss_ChannelsTwice_ChillAndBreak()
        {
            var definition = Object.Instantiate(_wolf.Definition);
            definition.SetupRank(EnemyRank.Boss, 1f, 0f, 10f, 0.5f, 2f);
            _wolf.Setup(definition, null, _wolf.GetComponent<Collider2D>(), _wolf.Nameplate);
            _wolf.Spawn(false);
            var stats = _wolf.Stats;
            stats.ResetBase(new StatSettings { BaseHp = 10000, BaseKi = 100 });
            stats.PayHp(3500);
            yield return null;
            Assert.IsTrue(_wolf.Healing);
            _wolf.ChillChannel();
            yield return new WaitForSeconds(2.65f);
            Assert.AreEqual(7100, stats.Hp);
            stats.PayHp(4100);
            yield return null;
            Assert.IsTrue(_wolf.Healing);
            stats.PayHp(650);
            Assert.IsFalse(_wolf.Healing);
            yield return new WaitForSeconds(2.65f);
            Assert.AreEqual(2350, stats.Hp);
            Assert.IsFalse(_wolf.Healing);
            Object.Destroy(definition);
        }

        private IEnumerator StandNextToWolf()
        {
            _body.position = (Vector2)_wolf.transform.position + new Vector2(-0.9f, 0.3f);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
        }

        [UnityTest]
        public IEnumerator Scene_HasWolvesAndBears_AwayFromDummy()
        {
            var all = Object.FindObjectsByType<EnemyController>();
            Assert.AreEqual(7, all.Count(e => e.Definition.DisplayName == "Sói Xám Mắt Đỏ"));
            Assert.AreEqual(6, all.Count(e => e.Definition.DisplayName == "Gấu Rừng Độc Giáp"));
            foreach (EnemyController e in all)
            {
                Assert.Greater(e.Home.x, 10f);
                Assert.That(e.Stats.MaxHp, Is.InRange(e.Definition.HpMin, e.Definition.HpMax));
            }
            yield break;
        }

        [UnityTest]
        public IEnumerator Wolf_IsPassive_ThenHitsBack_AndPlayerGainsTinh()
        {
            yield return StandNextToWolf();
            yield return new WaitForSeconds(2.5f);
            Assert.AreEqual(_me.MaxHp, _me.Hp, "Quái thường không tự đánh");

            yield return StandNextToWolf();
            Assert.IsTrue(_skill.TryStrike());
            long lost = _wolf.Stats.MaxHp - _wolf.Stats.Hp;
            Assert.Greater(lost, 0, "Đấm phải trúng Sói");
            Assert.GreaterOrEqual(_me.TinhLuc, lost);
            Assert.AreEqual(EnemyState.Chase, _wolf.State);
            Assert.Less(_wolf.Nameplate.FillRatio, 1f);
            bool bite = false;
            for (float t = Time.time + 1.5f; Time.time < t; bite |= _wolf.GetComponent<EnemyAnimator>().Current == EnemyAnim.Attack) yield return null;
            Assert.IsTrue(bite, "Đánh trả phải có hoạt ảnh");
            Assert.Less(_me.Hp, _me.MaxHp, "Bị đánh thì Sói đánh trả");
        }

        [UnityTest]
        public IEnumerator Wolf_GivesUpWhenPlayerIsFar_AndGoesHome()
        {
            yield return StandNextToWolf();
            _wolf.GetComponent<Damageable>().ReceiveHit(5, false, 0, _me);
            Assert.AreEqual(EnemyState.Chase, _wolf.State);
            _body.position = new Vector2(0f, 0.75f);
            yield return new WaitForSeconds(0.2f);
            Assert.AreNotEqual(EnemyState.Chase, _wolf.State);
            yield return new WaitForSeconds(1.5f);
            Assert.AreEqual(EnemyState.Patrol, _wolf.State);
            Assert.AreEqual(_me.MaxHp, _me.Hp);
        }

        [UnityTest]
        public IEnumerator Wolf_Dies_DropsGoldForTopDamage_RespawnsAfter5s()
        {
            yield return StandNextToWolf();
            long hp = _wolf.Stats.MaxHp;
            _wolf.GetComponent<Damageable>().ReceiveHit(hp, false, 0, _me);
            Assert.AreEqual(hp, _me.TinhNang, "TL/TN = đúng số máu quái, không thưởng thêm khi chết");
            yield return null;
            yield return null;
            Assert.AreEqual(EnemyState.Dead, _wolf.State);
            Assert.IsFalse(_wolf.GetComponent<Collider2D>().enabled);
            Assert.AreEqual(EnemyAnim.Die, _wolf.GetComponent<EnemyAnimator>().Current);
            Assert.AreEqual(1, GoldPickup.Active.Count);
            GoldPickup pile = GoldPickup.Active[0];
            Assert.AreEqual(20, pile.Amount, "Giữa khoảng 15–25");
            Assert.AreEqual(0, pile.TryPick(new CharacterStats(StatSettings.Default)), "15 giây đầu người khác không nhặt được");
            Assert.AreEqual(20, _skill.GetComponent<PlayerLootPicker>().TryPickNearest());
            Assert.AreEqual(20, _skill.GetComponent<PlayerWallet>().Gold);
            Assert.AreEqual("Vàng: 20", Object.FindAnyObjectByType<HudController>().GoldText);
            Assert.AreEqual(0, GoldPickup.Active.Count);

            yield return new WaitForSeconds(4.5f);
            Assert.AreEqual(EnemyState.Dead, _wolf.State);
            Assert.IsFalse(_wolf.GetComponent<Damageable>().Visual.enabled, "Nằm xuống rồi biến mất");
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(EnemyState.Patrol, _wolf.State);
            Assert.IsFalse(_wolf.IsSuper);
            Assert.AreEqual(_wolf.Stats.MaxHp, _wolf.Stats.Hp);
            Assert.IsTrue(_wolf.GetComponent<Collider2D>().enabled);
            Assert.IsTrue(_wolf.GetComponent<Damageable>().Visual.enabled);
            Assert.AreEqual(_me.MaxHp, _me.Hp, "Hồi sinh xong lại hiền");
        }

        [UnityTest]
        public IEnumerator SuperWolf_FiveTimesHp_ImmuneToHardControl()
        {
            _wolf.Spawn(true);
            Assert.GreaterOrEqual(_wolf.Stats.MaxHp, _wolf.Definition.HpMin * 5);
            StringAssert.StartsWith("Siêu Quái", _wolf.Nameplate.NameText);
            var status = _wolf.GetComponent<StatusEffects>();
            Assert.IsFalse(status.ApplyStun(1f, 0f));
            Assert.IsFalse(status.ApplyFreeze(1f, 50, 1f));
            Assert.IsTrue(status.CanAct);
            _wolf.Spawn(false);
            Assert.IsTrue(status.ApplyStun(1f, 0f), "Quái thường vẫn bị choáng");
            yield break;
        }

        [UnityTest]
        public IEnumerator Player_Dies_ShowsTombstone_WaitsForChoice_GoHomeKeepsTinhAndGold()
        {
            yield return StandNextToWolf();
            _skill.GetComponent<Damageable>().ReceiveHit(_me.Hp - 1, false);
            _wolf.GetComponent<Damageable>().ReceiveHit(1, false, 0, _me);
            _skill.GetComponent<PlayerWallet>().Add(55);
            var respawn = _skill.GetComponent<PlayerRespawn>();
            var hud = Object.FindAnyObjectByType<HudController>();
            Assert.IsFalse(respawn.GoHome(), "Còn sống thì không dùng được Về nhà");
            Assert.IsFalse(hud.DeathPanelOpen);
            float limit = Time.time + 4f;
            while (!_me.IsDead && Time.time < limit) yield return null;
            Assert.IsTrue(_me.IsDead, "Sói phải hạ được nhân vật còn 1 HP");

            Assert.IsTrue(hud.DeathPanelOpen);
            Assert.IsTrue(respawn.TombstoneVisible);
            Assert.IsFalse(_skill.TryStrike());
            _input.MoveValue = Vector2.left;
            float x = _body.position.x;
            yield return new WaitForSeconds(3.5f);
            Assert.IsTrue(_me.IsDead, "Không tự sống lại, phải chờ người chơi chọn");
            Assert.AreEqual(x, _body.position.x, 0.3f, "Chết thì không đi được");
            Assert.AreNotEqual(EnemyState.Chase, _wolf.State);
            _input.MoveValue = Vector2.zero;

            long tl = _me.TinhLuc, tn = _me.TinhNang;
            Assert.Greater(tl, 0);
            hud.GoHomeButton.onClick.Invoke();
            for (float end = Time.time + 5f; (MapTravel.Busy || SceneManager.GetActiveScene().name != "Map_Nha") && Time.time < end;) yield return null;
            Assert.AreEqual("Map_Nha", SceneManager.GetActiveScene().name);
            Assert.AreEqual("Nhà", hud.MapName);
            Assert.AreEqual(_me.MaxHp, _me.Hp);
            Assert.AreEqual(_me.MaxKi, _me.Ki);
            Assert.AreEqual(tl, _me.TinhLuc);
            Assert.AreEqual(tn, _me.TinhNang);
            Assert.AreEqual(55, _skill.GetComponent<PlayerWallet>().Gold);
            Assert.AreEqual(Object.FindAnyObjectByType<MapInfo>().StartPosition.x, _body.position.x, 0.5f);
            Assert.IsFalse(respawn.TombstoneVisible);
            Assert.IsFalse(hud.DeathPanelOpen);
        }
    }
}