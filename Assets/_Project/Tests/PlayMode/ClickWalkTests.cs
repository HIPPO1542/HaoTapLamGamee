using System.Collections;
using System.Linq;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Stats;
using MaPhap.UI;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    public class ClickWalkTests
    {
        private OriginJourney _journey;
        private PlayerMotor2D _motor;
        private PlayerFocus _focus;
        private SkillTestRig.TestInput _input;

        private IEnumerator StartAt(string map)
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var screen = Object.FindAnyObjectByType<OriginScreen>();
            screen.StartSession(new OriginProfile { Name="Linh", Element=ElementType.Moc,
                Step=Lesson.Complete, Map=map }, false);
            float until = Time.realtimeSinceStartup + 15;
            while (screen && Time.realtimeSinceStartup < until) yield return null;
            yield return null;
            yield return null;
            _journey = Object.FindAnyObjectByType<OriginJourney>();
            _motor = _journey.GetComponent<PlayerMotor2D>();
            _focus = _journey.GetComponent<PlayerFocus>();
            _input = new SkillTestRig.TestInput();
            _motor.SetInput(_input);
            Assert.AreEqual(map, _journey.Here);
        }

        [UnityTest]
        public IEnumerator RedirectThenYieldToManualMovement()
        {
            yield return StartAt("Map_Nha");
            float x = _motor.transform.position.x;
            _focus.ClickAt(new Vector2(x+5, 2f));
            yield return new WaitForSeconds(0.3f);
            Assert.Greater(_motor.transform.position.x, x);
            _focus.ClickAt(new Vector2(x-2, 2f));
            yield return new WaitForSeconds(1.6f);
            Assert.AreEqual(x-2, _motor.transform.position.x, 0.18f);
            Assert.AreEqual(Vector2.zero, _motor.AutoMove);
            _focus.ClickAt(new Vector2(x+4, 2f));
            _input.MoveValue = Vector2.left;
            yield return null;
            yield return null;
            Assert.AreEqual(Vector2.zero, _motor.AutoMove);
        }

        [UnityTest]
        public IEnumerator FlyToSkyPointAndHover()
        {
            yield return StartAt("Map_Nha");
            yield return new WaitForSeconds(0.3f);
            var stats = _motor.GetComponent<CharacterStatsComponent>().Stats;
            long before = stats.Ki;
            Vector2 goal = (Vector2)_motor.transform.position + new Vector2(3, 5);
            _focus.ClickAt(goal);
            yield return new WaitForSeconds(1.6f);
            Assert.IsTrue(_motor.IsFlying);
            Assert.Less(stats.Ki, before);
            Assert.AreEqual(Vector2.zero, _motor.AutoMove);
            Assert.Less(Vector2.Distance(goal, _motor.transform.position), 0.22f);
            _focus.ClickAt(goal + Vector2.left * 4);
            _input.MoveValue = Vector2.down;
            yield return null;
            yield return null;
            Assert.AreEqual(Vector2.zero, _motor.AutoMove);
        }

        [UnityTest]
        public IEnumerator EmptyKiStopsAutoFlight()
        {
            yield return StartAt("Map_Nha");
            yield return new WaitForSeconds(0.3f);
            var stats = _motor.GetComponent<CharacterStatsComponent>().Stats;
            Assert.IsTrue(stats.TrySpendKi(stats.Ki));
            _focus.ClickAt((Vector2)_motor.transform.position + Vector2.up * 5);
            yield return new WaitForSeconds(1.2f);
            Assert.IsFalse(_motor.IsFlying);
            Assert.IsTrue(_motor.IsGrounded);
            Assert.AreEqual(Vector2.zero, _motor.AutoMove);
        }

        [UnityTest]
        public IEnumerator FlyOverTallWallAndFinishOnFoot()
        {
            yield return StartAt("Map_Nha");
            yield return new WaitForSeconds(0.3f);
            Vector2 start = _motor.transform.position;
            // Nhà rộng 24 unit. Đi về trái để cả vách lẫn điểm đáp cách xa cổng phải.
            float goal=start.x-6f;
            var wall = new GameObject("TestWall");
            wall.transform.position = start + new Vector2(-2.4f, 1.5f);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(1, 6);
            Physics2D.SyncTransforms();
            _focus.ClickAt(new Vector2(goal, 1.4f));
            bool flew = false;
            float until = Time.time + 4;
            while (Time.time < until && _motor.AutoMove != Vector2.zero)
            {
                flew |= _motor.IsFlying;
                yield return null;
            }
            Object.Destroy(wall);
            yield return new WaitForSeconds(0.5f);
            Assert.IsTrue(flew);
            Assert.IsTrue(_motor.IsGrounded);
            Assert.AreEqual("Map_Nha",_journey.Here);
            Assert.AreEqual(goal, _motor.transform.position.x, 0.25f);
            Assert.AreEqual(Vector2.zero, _motor.AutoMove);
        }

        [UnityTest]
        public IEnumerator CrossWallAndLandBeforeNpcDialogue()
        {
            yield return StartAt("Map_Lang");
            Vector2 start = _journey.Layout.Standing(14f);
            _motor.transform.position = start;
            _motor.GetComponent<Rigidbody2D>().position = start;
            var wall = new GameObject("NpcWall");
            wall.transform.position = new Vector2(10, 4);
            wall.AddComponent<BoxCollider2D>().size = new Vector2(1, 6);
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(0.35f);
            GameObject.Find("Hành trình/TalkTo_" + _journey.Lore.Smith)
                .GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            float until = Time.time + 7;
            bool flew = false;
            while (!GameObject.Find("Đối thoại") && Time.time < until)
            {
                flew |= _motor.IsFlying;
                yield return null;
            }
            Object.Destroy(wall);
            Assert.IsTrue(flew);
            Assert.IsNotNull(GameObject.Find("Đối thoại"), $"player {_motor.transform.position}");
            Assert.AreEqual(_journey.Lore.Smith, _journey.ActionText());
            Assert.IsTrue(_motor.IsGrounded);
            Assert.AreEqual(Vector2.zero, _motor.AutoMove);
        }

        private IEnumerator WalkThrough(string id, float offset, string destination)
        {
            var gate = Object.FindObjectsByType<MapExit>().Single(g => g.name == id);
            Vector2 point = gate.transform.position;
            Vector2 start = point + Vector2.right * offset + Vector2.up * 1.5f;
            _motor.transform.position = start;
            _motor.GetComponent<Rigidbody2D>().position = start;
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(0.45f);
            _focus.ClickAt(point);
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(MapTravel.Busy);
            Assert.Less(Mathf.Abs(_motor.transform.position.x-point.x), Mathf.Abs(offset));
            float until = Time.realtimeSinceStartup + 10;
            while ((_journey.Here != destination || MapTravel.Busy) && Time.realtimeSinceStartup < until)
                yield return null;
            Assert.AreEqual(destination, _journey.Here, $"gate {point}, player {_motor.transform.position}");
            Assert.AreEqual(Vector2.zero, _motor.AutoMove);
        }

        [UnityTest]
        public IEnumerator SideThenDoorTravelOnceInRange()
        {
            yield return StartAt("Map_Lang");
            yield return WalkThrough("Exit_CongLang", -6, "Map_CanhDong");
            yield return WalkThrough("Exit_VuonNha", 5, "Map_Nha");
        }
    }
}
