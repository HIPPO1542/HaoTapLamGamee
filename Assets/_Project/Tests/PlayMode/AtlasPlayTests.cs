#if UNITY_EDITOR
using System.Collections;
using System.Linq;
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
    public class AtlasPlayTests
    {
#if UNITY_EDITOR
        [SetUp]
        public void SetHuntClock() => MaPhap.World.BossHunt.TestTime = 86400L + 6 * 3600;

        [TearDown]
        public void ClearHuntClock() => MaPhap.World.BossHunt.TestTime = null;
#endif
        [UnityTest]
        public IEnumerator VisitEveryZone()
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var screen=Object.FindAnyObjectByType<OriginScreen>();
            screen.StartSession(new OriginProfile { Name="Atlas",Element=ElementType.Kim,Step=Lesson.Complete,
                Mq06TurnedIn=true,Tl=15_000_000,Map=MapCatalog.Town },false);
            float end=Time.realtimeSinceStartup+18;
            while(screen && Time.realtimeSinceStartup<end) yield return null;
            yield return null;
            var j=Object.FindAnyObjectByType<OriginJourney>();
            Assert.IsTrue(j && j.Town);
            var player=j.GetComponent<PlayerMotor2D>();
            AtlasStage.Preview=true;
            try
            {
                int previous=7;
                foreach(int n in new[]{8,9,10,8,9,10,11,12,11,13,14,15,16,17,18,29,22,30,18,31,22,21,20,19,18,19,20,21,22,23,24,26,32,26,25,27,33,27,34,27,28})
                {
                    var gate=Object.FindObjectsByType<MapExit>().First(e=>e.TargetScene==WorldAtlas.Key(n));
                    string landing=gate.TargetExit;
                    Assert.IsTrue(MapTravel.Go(player,gate.TargetScene,gate.TargetExit),previous+"->"+n);
                    end=Time.realtimeSinceStartup+18;
                    while(MapTravel.Busy && Time.realtimeSinceStartup<end) yield return null;
                    Assert.AreEqual(WorldAtlas.Key(n),j.Here);
                    var map=Object.FindAnyObjectByType<MapInfo>();
                    Assert.AreEqual(WorldAtlas.Name(n),map.DisplayName);
                    Assert.AreEqual(WorldAtlas.Safe(n),map.SafeZone);
                    var at=Object.FindObjectsByType<MapExit>().Single(e=>e.name==landing);
                    Assert.That(player.transform.position.x,Is.EqualTo(at.ArrivePosition.x).Within(.4f));
                    Assert.AreEqual(1,Object.FindObjectsByType<AtlasStage>().Length);
                    Assert.AreEqual(1,Object.FindObjectsByType<PlayerMotor2D>().Length);
                    Assert.LessOrEqual(map.transform.Find("Không khí").childCount,48);
                    if (n==12)
                    {
                        var enemies = Object.FindObjectsByType<EnemyController>();
                        Assert.IsTrue(enemies.All(e => e.Definition.Rank is EnemyRank.ThuLinh or EnemyRank.TinhAnh));
                        Assert.AreEqual(1,enemies.Count(e=>e.Definition.Rank==EnemyRank.ThuLinh));
                    }
                    if (n==8) Assert.IsTrue(Object.FindObjectsByType<EnemyController>().Any(e=>e.IsFlying));
                    if (n==16)
                    {
                        var body=player.GetComponent<Rigidbody2D>();
                        long health=j.Stats.Hp;
                        body.position=new Vector2(5,-1.2f);
                        yield return new WaitForFixedUpdate();
                        yield return new WaitForFixedUpdate();
                        Assert.That(body.position.y,Is.GreaterThan(2));
                        Assert.AreEqual(health-health/20,j.Stats.Hp);
                    }
                    Assert.AreEqual(map.SafeZone,!Object.FindAnyObjectByType<EnemyController>());
                    Assert.IsTrue(player.transform.position.y>-.5f,"Landing "+n);
                    Assert.IsFalse(j.Stats.IsDead,"Arrival "+n);
                    if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-atlasScreens")>=0)
                        ScreenCapture.CaptureScreenshot("Logs/Atlas"+n+".png");
                    previous=n;
                }
            }
            finally { AtlasStage.Preview=false; }
        }
    }
}
#endif
