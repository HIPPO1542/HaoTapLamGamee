using System.Collections;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Core;
using MaPhap.Elements;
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
    public class SkyPatrolTests
    {
        private static IEnumerator Enter(ElementType element, string scene)
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var screen = Object.FindAnyObjectByType<OriginScreen>();
            screen.StartSession(new OriginProfile { Name = "Mây", Element = element,
                Step = Lesson.Complete, Map = scene }, false);
            float until = Time.realtimeSinceStartup + 15;
            while (screen && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsFalse(screen);
            yield return null;
            yield return null;
            Physics2D.SyncTransforms();
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator WideMapsHaveClearFlightLanes([Values] ElementType element)
        {
            foreach (string scene in new[] { "Map_CanhDong", "Map_BiaRung", "Map_DuongMon" })
            {
                yield return Enter(element, scene);
                var level = Object.FindAnyObjectByType<RegionalMap>();
                var birds = level.GetComponentsInChildren<EnemyController>().Where(e => e.IsFlying).ToArray();
                Assert.AreEqual(scene == "Map_DuongMon" ? 2 : 3, birds.Length);
                var journey = Object.FindAnyObjectByType<OriginJourney>();
                foreach (var bird in birds)
                {
                    string label = $"{element}/{scene} {bird.Home}";
                    Assert.AreEqual(12, bird.Definition.MoveFrames.Distinct().Count(), label);
                    Assert.AreEqual(EnemyRank.Thuong, bird.Definition.Rank, label);
                    Assert.AreNotSame(journey.Data.Scorpion, bird.Definition.Archetype, label);
                    Assert.AreNotSame(journey.Data.Wolf, bird.Definition.Archetype, label);
                    foreach (var exit in level.GetComponentsInChildren<MapExit>())
                        Assert.Greater(Mathf.Abs(exit.ArrivePosition.x - bird.Home.x), 5f, label);
                    foreach (var other in birds)
                        if (bird != other) Assert.Greater(Mathf.Abs(other.Home.x - bird.Home.x), 10, label);
                    var hits = Physics2D.OverlapBoxAll(bird.Home + Vector2.down * .4f, new Vector2(5.4f, 4.8f), 0);
                    Assert.IsFalse(hits.Any(c => !c.isTrigger), label);
                }
            }
        }

        [UnityTest]
        public IEnumerator FlightMovesTheTargetAndCanBeAttacked()
        {
            yield return Enter(ElementType.Thuy, "Map_CanhDong");
            var bird = Object.FindObjectsByType<EnemyController>().First(e => e.IsFlying);
            var target = bird.GetComponent<FocusTarget>();
            var player = Object.FindAnyObjectByType<PlayerMotor2D>();
            var focus = player.GetComponent<PlayerFocus>();
            var start = bird.transform.position;
            float dx = 0, dy = 0;
            for (int i = 0; i < 70; i++)
            {
                yield return new WaitForFixedUpdate();
                var delta = bird.transform.position - start;
                dx = Mathf.Max(dx, Mathf.Abs(delta.x));
                dy = Mathf.Max(dy, Mathf.Abs(delta.y));
            }
            Assert.Greater(dx, .15f);
            Assert.Greater(dy, .1f);
            Assert.IsTrue(target.Contains(bird.transform.position, 0));
            var foot = bird.Home + new Vector2(-1, -2.4f);
            player.transform.position = foot;
            player.GetComponent<Rigidbody2D>().position = foot;
            Physics2D.SyncTransforms();
            focus.ClickAt(bird.transform.position);
            Assert.AreSame(target, focus.Current);
            long hp = bird.Stats.Hp;
            focus.ClickAt(bird.transform.position);
            yield return new WaitForSeconds(2.4f);
            Assert.Less(bird.Stats.Hp, hp);
            bird.Spawn(false);
            Assert.AreEqual(EnemyState.Patrol, bird.State);
            Assert.That(Vector2.Distance(bird.Home, bird.transform.position), Is.LessThan(.1f));
        }
    }
}
