using System.Collections;
using MaPhap.Input;
using MaPhap.Player;
using MaPhap.Stats;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Chơi thử tự động scene Bìa rừng với input giả.</summary>
    public class BiaRungPlayTests
    {
        private class FakeInput : IPlayerInput
        {
            public Vector2 MoveValue;
            public bool Jump;
            public Vector2 Move => MoveValue;
            public bool ConsumeJump() { bool v = Jump; Jump = false; return v; }
            public bool Attack;
            public bool ConsumeAttack() { bool v = Attack; Attack = false; return v; }
        }

        private PlayerMotor2D _motor;
        private FakeInput _input;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Map_BiaRung", LoadSceneMode.Single);
            _motor = Object.FindAnyObjectByType<PlayerMotor2D>();
            Assert.IsNotNull(_motor, "Không thấy M1 trong scene");
            _input = new FakeInput();
            _motor.SetInput(_input);
            yield return new WaitForSeconds(1f); // rơi xuống đất
        }

        [UnityTest]
        public IEnumerator M1_StandsOnGround()
        {
            Assert.IsTrue(_motor.IsGrounded, "M1 phải đứng trên đất");
            Assert.AreEqual(0.75f, _motor.transform.position.y, 0.1f, "Chân M1 phải ở mặt đất y=0");
            yield break;
        }

        [UnityTest]
        public IEnumerator M1_WalksRightAndLeft()
        {
            float x0 = _motor.transform.position.x;
            _input.MoveValue = Vector2.right;
            yield return new WaitForSeconds(1f);
            float x1 = _motor.transform.position.x;
            Assert.Greater(x1 - x0, 3.5f, "Đi phải 1 giây phải được > 3.5 unit");
            Assert.IsTrue(_motor.FacingRight);

            _input.MoveValue = Vector2.left;
            yield return new WaitForSeconds(0.5f);
            Assert.Less(_motor.transform.position.x, x1);
            Assert.IsFalse(_motor.FacingRight);
        }

        [UnityTest]
        public IEnumerator M1_JumpsAndLands()
        {
            float y0 = _motor.transform.position.y;
            _input.Jump = true;
            float maxY = y0;
            for (float t = 0; t < 0.6f; t += Time.deltaTime)
            {
                maxY = Mathf.Max(maxY, _motor.transform.position.y);
                yield return null;
            }
            Assert.Greater(maxY - y0, 1.5f, "Nhảy phải cao hơn 1.5 unit");
            yield return new WaitForSeconds(1.5f);
            Assert.IsTrue(_motor.IsGrounded, "Phải rơi lại xuống đất");
            Assert.AreEqual(y0, _motor.transform.position.y, 0.1f);
        }

        [UnityTest]
        public IEnumerator M1_PressUpFlies_Hovers_PressDownLands()
        {
            _input.MoveValue = Vector2.up; // W: bật bay và bay lên luôn
            yield return new WaitForSeconds(1f);
            Assert.IsTrue(_motor.IsFlying);
            float yHigh = _motor.transform.position.y;
            Assert.Greater(yHigh, 4f, "Bay lên 1 giây phải cao hơn 4 unit");

            _input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.5f);
            float yHover = _motor.transform.position.y;
            yield return new WaitForSeconds(0.5f);
            Assert.AreEqual(yHover, _motor.transform.position.y, 0.05f, "Khi bay không bấm gì thì đứng yên trên không");

            _input.MoveValue = Vector2.down; // S: hạ xuống, chạm đất thì đáp
            yield return new WaitForSeconds(2f);
            Assert.IsFalse(_motor.IsFlying, "Chạm đất khi bấm xuống thì hết bay");
            Assert.IsTrue(_motor.IsGrounded);

            _input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(_motor.IsFlying, "Thả phím trên đất thì vẫn đứng đất");
        }

        [UnityTest]
        public IEnumerator Camera_FollowsPlayer_AndGroundDoesNotParallax()
        {
            Transform ground = GameObject.Find("Ground").transform;
            Vector3 groundPos = ground.position;
            Assert.IsNull(ground.GetComponentInParent<ParallaxLayer>(), "Mặt đất không được có parallax");

            Transform hills = GameObject.Find("L3_Hills").transform;
            Vector3 hills0 = hills.position;
            Camera cam = Camera.main;
            float cam0 = cam.transform.position.x;

            _input.MoveValue = Vector2.right;
            yield return new WaitForSeconds(3f);

            float camMoved = cam.transform.position.x - cam0;
            Assert.Greater(camMoved, 5f, "Camera phải đi theo M1");
            Assert.AreEqual(_motor.transform.position.x, cam.transform.position.x, 1.5f);
            Assert.AreEqual(groundPos, ground.position, "Mặt đất phải giữ tọa độ thế giới");
            float hillsMoved = hills.position.x - hills0.x;
            Assert.AreEqual(camMoved * 0.6f, hillsMoved, 0.05f, "Đồi L3 di chuyển theo hệ số 0.6");
        }

        [UnityTest]
        public IEnumerator M1_HasStats_AndKiDoesNotAutoRegenerate()
        {
            var comp = _motor.GetComponent<CharacterStatsComponent>();
            Assert.IsNotNull(comp, "M1 phải có CharacterStatsComponent");
            CharacterStats s = comp.Stats;
            Assert.Greater(s.MaxHp, 0);
            Assert.Greater(s.MaxKi, 0);
            Assert.AreEqual(s.MaxHp, s.Hp);
            Assert.AreEqual(s.MaxKi, s.Ki);

            Assert.IsTrue(s.TrySpendKi(20));
            long afterSpend = s.Ki;
            yield return new WaitForSeconds(4f);
            Assert.AreEqual(afterSpend, s.Ki, "KI chỉ hồi bằng vật phẩm, không tự hồi");
        }

        [UnityTest]
        public IEnumerator M1_CannotLeaveMapLeft()
        {
            _input.MoveValue = Vector2.left;
            yield return new WaitForSeconds(4f);
            Assert.GreaterOrEqual(_motor.transform.position.x, -10f);
        }
    }
}
