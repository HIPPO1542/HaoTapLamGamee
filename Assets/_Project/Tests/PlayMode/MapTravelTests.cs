using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Enemies;
using MaPhap.Player;
using MaPhap.UI;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Đi qua lại giữa 7 map Cụm 1: tới mép là sang map, mang theo chỉ số, không bị bật ngược lại.</summary>
    public class MapTravelTests
    {
#if UNITY_EDITOR
        [SetUp]
        public void SetHuntClock() => MaPhap.World.BossHunt.TestTime = 86400L + 6 * 3600;

        [TearDown]
        public void ClearHuntClock() => MaPhap.World.BossHunt.TestTime = null;
#endif
        private static readonly string[] Maps = { "Map_Nha", "Map_Lang", "Map_CanhDong", "Map_BiaRung", "Map_DuongMon", "Map_HangSoi", "Map_TanTich" };

        private SkillTestRig _rig;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            MapMemory.Clear();
            _rig = new SkillTestRig();
            yield return _rig.Load("Map_BiaRung");
            yield return null;
        }

        private static string Here => SceneManager.GetActiveScene().name;

        private static IEnumerator Arrive(string map)
        {
            for (float end = Time.time + 8f; (Here != map || MapTravel.Busy) && Time.time < end;) yield return null;
            Assert.AreEqual(map, Here);
            Assert.IsFalse(MapTravel.Busy);
        }

        private IEnumerator Travel(string map, string exit)
        {
            if (map == "Map_TanTich") _rig.Me.GainTinh(1_000_000);
            Assert.IsTrue(MapTravel.Go(_rig.Motor, map, exit));
            yield return Arrive(map);
        }

        [UnityTest]
        public IEnumerator WalkToRightEdge_EntersNextMap_KeepsEverything_AndDoesNotBounceBack()
        {
            _rig.Motor.GetComponent<PlayerWallet>().Add(77);
            _rig.Me.TrySpendKi(5);
            _rig.Motor.GetComponent<Damageable>().ReceiveHit(9, false);
            long hp = _rig.Me.Hp, ki = _rig.Me.Ki;
            PlayerMotor2D me = _rig.Motor;

            yield return _rig.StandAt(37f, 2.6f);
            _rig.Input.MoveValue = Vector2.right;
            yield return Arrive("Map_DuongMon");
            yield return new WaitForSeconds(0.5f);
            _rig.Input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.5f);

            Assert.AreEqual("Map_DuongMon", Here);
            Assert.AreSame(me, Object.FindAnyObjectByType<PlayerMotor2D>());
            Assert.AreEqual(1, Object.FindObjectsByType<PlayerMotor2D>().Length);
            Assert.AreEqual(1, Object.FindObjectsByType<HudController>().Length);
            Assert.AreEqual("Đường Mòn Đá Cuội", Object.FindAnyObjectByType<HudController>().MapName);
            Assert.AreEqual(hp, _rig.Me.Hp);
            Assert.AreEqual(ki, _rig.Me.Ki);
            Assert.AreEqual(77, me.GetComponent<PlayerWallet>().Gold);
            Assert.Less(me.transform.position.x, 0f, "Vào từ mép trái");
            Assert.AreEqual(me.transform.position.x, Mathf.Clamp(me.transform.position.x, Camera.main.transform.position.x - 11f, Camera.main.transform.position.x + 11f));

            _rig.Input.MoveValue = Vector2.left;
            yield return Arrive("Map_BiaRung");
            _rig.Input.MoveValue = Vector2.zero;
            Assert.Greater(me.transform.position.x, 35f, "Quay lại đúng mép phải");
        }

        [UnityTest]
        public IEnumerator FlyToTopOfMeadow_EntersMountain_StillFlying()
        {
            yield return Travel("Map_CanhDong", "Exit_BiaRung");
            _rig.Body.position = new Vector2(22f, 13.4f);
            _rig.Motor.SetFlying(true);
            _rig.Input.MoveValue = Vector2.up;
            yield return Arrive("Map_DuongMon");
            _rig.Input.MoveValue = Vector2.zero;
            Assert.IsTrue(_rig.Motor.IsFlying);
            Assert.Greater(_rig.Body.position.y, 13f);
        }

        [UnityTest]
        public IEnumerator CaveDoor_NeedsPress_WalkingPastDoesNothing()
        {
            float door = GameObject.Find("Exit_HangSoi").transform.position.x;
            yield return _rig.StandAt(door);
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual("Map_BiaRung", Here);
            _rig.Input.MoveValue = Vector2.down;
            yield return Arrive("Map_HangSoi");
            _rig.Input.MoveValue = Vector2.zero;
        }

        [UnityTest]
        public IEnumerator EveryExit_HasAReturnWay_AndArrivesInsideTheMap()
        {
            var links = new List<(string map, string exit, string toMap, string toExit)>();
            var all = new HashSet<string>();
            foreach (string map in Maps)
            {
                yield return SceneManager.LoadSceneAsync(map, LoadSceneMode.Single);
                var info = Object.FindAnyObjectByType<MapInfo>();
                foreach (MapExit e in Object.FindObjectsByType<MapExit>())
                {
                    all.Add(map + "/" + e.name);
                    if (string.IsNullOrEmpty(e.TargetScene)) continue;
                    links.Add((map, e.name, e.TargetScene, e.TargetExit));
                    Assert.IsTrue(Physics2D.OverlapPointAll(e.ArrivePosition).All(c => c.isTrigger || c.GetComponent<PlayerMotor2D>() != null), $"{map}/{e.name} đến nơi bị kẹt");
                    Assert.LessOrEqual(e.ArrivePosition.y, info.HeightRange.y);
                }
                Assert.IsEmpty(Object.FindObjectsByType<TreasureChest>(FindObjectsInactive.Include),map);
                if (info.SafeZone) Assert.AreEqual(0, Object.FindObjectsByType<EnemyController>().Length, map);
                else Assert.Greater(Object.FindObjectsByType<EnemyController>().Length, 5, map);
            }
            foreach (var l in links)
            {
                Assert.IsTrue(all.Contains(l.toMap + "/" + l.toExit), $"{l.map}/{l.exit} dẫn tới lối không có");
                Assert.IsTrue(links.Any(b => b.map == l.toMap && b.exit == l.toExit && b.toMap == l.map && b.toExit == l.exit), $"{l.map}/{l.exit} không có đường về");
            }
            Assert.AreEqual(20, links.Count);
        }

        [UnityTest]
        public IEnumerator EveryLedge_InEveryMap_CanBeStoodOn()
        {
            foreach (string map in Maps)
            {
                yield return Travel(map, null);
                foreach (EnemyController e in Object.FindObjectsByType<EnemyController>()) e.gameObject.SetActive(false);
                foreach (PlatformEffector2D ledge in Object.FindObjectsByType<PlatformEffector2D>())
                {
                    Bounds b = ledge.GetComponent<BoxCollider2D>().bounds;
                    _rig.Motor.SetFlying(false);
                    yield return _rig.StandAt(b.center.x, b.max.y + 0.9f);
                    yield return new WaitForSeconds(0.35f);
                    Assert.IsTrue(_rig.Motor.IsGrounded, map + "/" + ledge.name);
                    Assert.AreEqual(b.max.y + 0.75f, _rig.Body.position.y, 0.12f, map + "/" + ledge.name);
                }
            }
        }

        [UnityTest]
        public IEnumerator Slope_WalkUpAndDown_StaysOnGround_AndDoesNotSlideWhenStanding()
        {
            yield return Travel("Map_CanhDong", null);
            foreach (EnemyController e in Object.FindObjectsByType<EnemyController>()) e.gameObject.SetActive(false);
            yield return _rig.StandAt(17f);
            yield return new WaitForSeconds(0.3f);
            foreach ((Vector2 dir, float until, float y) in new[] { (Vector2.right, 24f, 3.55f), (Vector2.left, 17f, 0.75f) })
            {
                _rig.Input.MoveValue = dir;
                int air = 0;
                float end = Time.time + 4f;
                while ((until - _rig.Body.position.x) * dir.x > 0f && Time.time < end)
                {
                    yield return new WaitForFixedUpdate();
                    if (!_rig.Motor.IsGrounded) air++;
                }
                Assert.Less(Time.time, end, "Đi bộ qua được dốc");
                Assert.LessOrEqual(air, 1, "Không bị nảy khỏi dốc");
                Assert.AreEqual(y, _rig.Body.position.y, 0.12f);
            }
            _rig.Input.MoveValue = Vector2.zero;
            yield return _rig.StandAt(20f, 2.3f);
            yield return new WaitForSeconds(0.4f);
            Vector2 still = _rig.Body.position;
            yield return new WaitForSeconds(1f);
            Assert.AreEqual(0f, Vector2.Distance(still, _rig.Body.position), 0.03f, "Đứng yên trên dốc không trượt");
        }

        [UnityTest]
        public IEnumerator EveryMap_IsShort_EnemiesStandOnGround_AndArrivalsLand()
        {
            foreach (string map in Maps)
            {
                yield return Travel(map, null);
                float width = GameObject.Find("Wall_Right").transform.position.x - GameObject.Find("Wall_Left").transform.position.x - 1f;
                Assert.LessOrEqual(width, 50.1f, map);
                yield return new WaitForSeconds(3f); // quái đi tuần một lúc
                foreach (EnemyController e in Object.FindObjectsByType<EnemyController>())
                {
                    float feet = e.transform.position.y - e.Definition.Sprite.bounds.extents.y * e.Definition.BodyScale;
                    bool stands = Physics2D.RaycastAll(new Vector2(e.transform.position.x, feet + 0.5f), Vector2.down, 1f)
                        .Any(h => !h.collider.isTrigger && h.rigidbody == null && Mathf.Abs(h.point.y - feet) < 0.15f);
                    Assert.IsTrue(stands, $"{map}/{e.name} tại {e.transform.position} không chạm đất");
                }
                foreach (EnemyController e in Object.FindObjectsByType<EnemyController>()) e.gameObject.SetActive(false);
                foreach (MapExit exit in Object.FindObjectsByType<MapExit>())
                {
                    if (exit.Kind == MapExitKind.Top) continue;
                    _rig.Motor.SetFlying(false);
                    yield return _rig.StandAt(exit.ArrivePosition.x, exit.ArrivePosition.y);
                    yield return new WaitForSeconds(0.4f);
                    if (Here != map) break;
                    Assert.IsTrue(_rig.Motor.IsGrounded, $"{map}/{exit.name} đến nơi không đứng được");
                    Assert.AreEqual(exit.ArrivePosition.y, _rig.Body.position.y, 0.35f, $"{map}/{exit.name}");
                }
            }
        }

        [UnityTest]
        public IEnumerator Meadow_ReplacesChestWithEnemy_AndDoesNotGiveFreeGold()
        {
            yield return Travel("Map_CanhDong", "Exit_BiaRung");
            Assert.AreEqual(9,Object.FindObjectsByType<EnemyController>().Length);
            yield return _rig.StandAt(25.5f,0.8f);
            Assert.AreEqual(0, _rig.Motor.GetComponent<PlayerLootPicker>().TryPickNearest());
            yield return Travel("Map_BiaRung", "Exit_CanhDong");
            yield return Travel("Map_CanhDong", "Exit_BiaRung");
            Assert.IsEmpty(Object.FindObjectsByType<TreasureChest>(FindObjectsInactive.Include));
            Assert.AreEqual(9,Object.FindObjectsByType<EnemyController>().Length);
        }

        [UnityTest]
        public IEnumerator Leader_AttacksOnSight_AndStaysDeadAfterComingBack()
        {
            yield return Travel("Map_HangSoi", "Exit_KheNut");
            EnemyController King() => Object.FindObjectsByType<EnemyController>().Single(e => e.Definition.Rank == EnemyRank.ThuLinh);
            EnemyController boss = King();
            Assert.AreEqual(18000, boss.Stats.MaxHp);
            Assert.IsFalse(boss.GetComponent<StatusEffects>().IsBoss);
            Assert.AreEqual(EnemyState.Patrol, boss.State);
            yield return _rig.StandAt(boss.transform.position.x + 5f, 0.75f);
            yield return null;
            yield return null;
            Assert.AreEqual(EnemyState.Chase, boss.State, "Vào tầm là tự đánh");
            boss.GetComponent<Damageable>().ReceiveHit(50_000, false, 100, _rig.Me);
            yield return null;
            yield return null;
            Assert.AreEqual(EnemyState.Dead, boss.State);

            yield return Travel("Map_BiaRung", "Exit_HangSoi");
            yield return Travel("Map_HangSoi", "Exit_BiaRung");
            yield return new WaitForSeconds(0.3f);
            boss = King();
            Assert.AreEqual(EnemyState.Dead, boss.State, "Thủ lĩnh chưa hết giờ hồi");
            Assert.IsFalse(boss.GetComponent<Damageable>().Visual.enabled);
        }

        [UnityTest]
        public IEnumerator Travel_InTheMiddleOfSkills_LeavesNoErrors()
        {
            EnemyController wolf = _rig.Enemies.First(e => e.Home.y < 2f);
            yield return _rig.StandAt(wolf.transform.position.x - 1.5f);
            foreach (Skills.ActiveSkill s in _rig.Motor.GetComponents<Skills.ActiveSkill>())
                if (s.Definition.Slot != 3) s.TryCast(); // đang lướt thì chưa cho sang map
            yield return new WaitForSeconds(0.15f);
            yield return Travel("Map_DuongMon", "Exit_BiaRung");
            yield return new WaitForSeconds(2f);
            Assert.IsTrue(_rig.Motor.GetComponent<Skills.DomainSkill>() != null);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
