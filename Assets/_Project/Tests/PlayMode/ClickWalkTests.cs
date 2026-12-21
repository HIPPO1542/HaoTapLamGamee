using System.Collections;
using System.Linq;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.Player;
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
            _focus.ClickAt(new Vector2(x+5, 8));
            yield return new WaitForSeconds(0.3f);
            Assert.Greater(_motor.transform.position.x, x);
            _focus.ClickAt(new Vector2(x-2, 8));
            yield return new WaitForSeconds(1.6f);
            Assert.AreEqual(x-2, _motor.transform.position.x, 0.18f);
            Assert.AreEqual(Vector2.zero, _motor.AutoMove);
            _focus.ClickAt(new Vector2(x+4, 8));
            _input.MoveValue = Vector2.left;
            yield return null;
            yield return null;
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
