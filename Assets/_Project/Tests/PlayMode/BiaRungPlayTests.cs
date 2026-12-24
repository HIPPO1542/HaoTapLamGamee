using System.Collections;
using MaPhap.Input;
using MaPhap.Player;
using MaPhap.Stats;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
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
            yield return TestArena.Load();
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
        public IEnumerator JumpIntoHorizontalFlightKeepsAltitude()
        {
            _input.MoveValue=Vector2.right;
            _input.Jump=true;
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(_motor.IsGrounded);
            _input.Jump=true;
            yield return new WaitForSeconds(0.1f);
            Assert.IsTrue(_motor.IsFlying);
            Assert.AreEqual(0,_motor.Velocity.y,0.01f);
            float height=_motor.transform.position.y;
            _input.MoveValue=Vector2.left;
            yield return new WaitForSeconds(0.25f);
            Assert.Less(_motor.Velocity.x,0);
            Assert.AreEqual(height,_motor.transform.position.y,0.05f);
        }

        private IEnumerator DoubleJump()
        {
            _input.Jump = true;
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(_motor.IsFlying, "Nhảy 1 lần chưa bay");
            _input.Jump = true;
            yield return new WaitForSeconds(0.1f);
            Assert.IsTrue(_motor.IsFlying, "Nhảy lần 2 trên không thì bay");
        }

        [UnityTest]
        public IEnumerator M1_HoldingUpOnGround_DoesNotFly()
        {
            _input.MoveValue = Vector2.up;
            yield return new WaitForSeconds(0.5f);
            Assert.IsFalse(_motor.IsFlying);
            Assert.IsTrue(_motor.IsGrounded);
        }

        [UnityTest]
        public IEnumerator M1_DoubleJumpFlies_MovesFreely_LandsOnGround()
        {
            _motor.transform.position = new Vector3(19f, 1f, 0f); // bay trái 1,5 giây vẫn chưa tới mép map
            yield return new WaitForSeconds(0.3f);
            yield return DoubleJump();
            _input.MoveValue = Vector2.up;
            yield return new WaitForSeconds(1f);
            Assert.Greater(_motor.transform.position.y, 5f);

            float x0 = _motor.transform.position.x;
            _input.MoveValue = Vector2.left;
            yield return new WaitForSeconds(0.4f); // hết đà bay lên
            float yHigh = _motor.transform.position.y;
            yield return new WaitForSeconds(1.1f); // tổng cộng lâu hơn thời gian lơ lửng
            Assert.IsTrue(_motor.IsFlying, "Đang di chuyển thì không rơi");
            Assert.Less(_motor.transform.position.x, x0 - 5f);
            Assert.AreEqual(yHigh, _motor.transform.position.y, 0.05f, "Bay ngang giữ độ cao");

            _input.MoveValue = Vector2.down;
            yield return new WaitForSeconds(2f);
            Assert.IsFalse(_motor.IsFlying);
            Assert.IsTrue(_motor.IsGrounded);
        }

        /// <summary>Đi qua PlayerInputReader thật bằng bàn phím giả: giữ W từ lần nhảy đầu rồi bấm Space vẫn bay.</summary>
        [UnityTest]
        public IEnumerator Keyboard_WThenSpace_Flies()
        {
            var reader = _motor.GetComponent<PlayerInputReader>();
            _motor.SetInput(reader);
            // Cửa sổ game không có focus khi chạy batchmode: cho nhận phím bất kể focus.
            InputSettings settings = InputSystem.settings;
            var oldBackground = settings.backgroundBehavior;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            var oldEditor = settings.editorInputBehaviorInPlayMode;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            var kb = InputSystem.AddDevice<Keyboard>();
            try
            {
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.W));
                yield return new WaitForSeconds(0.2f);
                Assert.IsFalse(_motor.IsGrounded, "W là nhảy");
                Assert.IsFalse(_motor.IsFlying, "Giữ W chưa bay");
                InputSystem.QueueStateEvent(kb, new KeyboardState(Key.W, Key.Space));
                yield return new WaitForSeconds(0.1f);
                Assert.IsTrue(_motor.IsFlying, "Bấm lần nữa khi đang trên không thì bay");
            }
            finally
            {
                InputSystem.RemoveDevice(kb);
                settings.backgroundBehavior = oldBackground;
#if UNITY_EDITOR
                settings.editorInputBehaviorInPlayMode = oldEditor;
#endif
            }
        }

        [UnityTest]
        public IEnumerator M1_HoversThenFalls_CanFlyAgainWhileFalling()
        {
            yield return DoubleJump();
            _input.MoveValue = Vector2.up;
            yield return new WaitForSeconds(1f);
            _input.MoveValue = Vector2.zero;
            yield return new WaitForSeconds(0.5f);
            float yHover = _motor.transform.position.y;
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(yHover, _motor.transform.position.y, 0.05f, "Vừa thả phím thì lơ lửng");
            yield return new WaitForSeconds(0.45f);
            Assert.IsFalse(_motor.IsFlying, "Hết 1 giây thì rơi");
            Assert.Less(_motor.transform.position.y, yHover);
            _input.Jump = true;
            yield return new WaitForSeconds(0.1f);
            Assert.IsTrue(_motor.IsFlying, "Đang rơi bấm nhảy thì bay lại");
            yield return new WaitForSeconds(3f);
            Assert.IsTrue(_motor.IsGrounded);
            Assert.IsFalse(_motor.IsFlying);
        }

        [UnityTest]
        public IEnumerator M1_FlyingCostsKi_FallsWhenOut()
        {
            CharacterStats s = _motor.GetComponent<CharacterStatsComponent>().Stats;
            s.TrySpendKi(s.Ki - 3); // còn đủ 3 giây bay (1 KI mỗi giây)
            yield return DoubleJump();
            Assert.AreEqual(2, s.Ki, "Cất cánh trả trước 1 giây");
            _input.MoveValue = Vector2.up;
            yield return new WaitForSeconds(2.5f);
            Assert.AreEqual(0, s.Ki);
            Assert.IsTrue(_motor.IsFlying);
            yield return new WaitForSeconds(0.6f);
            Assert.IsFalse(_motor.IsFlying, "Hết KI thì rơi");
            _input.MoveValue = Vector2.zero;
            _input.Jump = true;
            yield return new WaitForSeconds(0.1f);
            Assert.IsFalse(_motor.IsFlying, "Hết KI thì không cất cánh được");
        }

        [UnityTest]
        public IEnumerator M1_AttackingInAir_KeepsHovering()
        {
            yield return DoubleJump();
            _input.MoveValue = Vector2.up;
            yield return new WaitForSeconds(0.6f);
            _input.MoveValue = Vector2.zero;
            for (int i = 0; i < 4; i++)
            {
                _input.Attack = true;
                yield return new WaitForSeconds(0.7f);
                Assert.IsTrue(_motor.IsFlying, "Đang đánh thì không rơi");
            }
        }

        [UnityTest]
        public IEnumerator Camera_FollowsPlayer_AndGroundDoesNotParallax()
        {
            Transform ground = GameObject.Find("Ground").transform;
            Vector3 groundPos = ground.position;
            Assert.IsNull(ground.GetComponentInParent<ParallaxLayer>(), "Mặt đất không được có parallax");

            Transform hills = GameObject.Find("L3_RungGiua").transform;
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
