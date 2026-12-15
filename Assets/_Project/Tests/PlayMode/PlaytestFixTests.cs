using System.Collections;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Player;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MaPhap.Tests
{
    /// <summary>Các lỗi tìm ra khi chơi thử 15/12, giữ lại để không tái phát.</summary>
    public class PlaytestFixTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();

        [UnitySetUp]
        public IEnumerator Load() => _rig.Load();

        private IEnumerator TakeOff()
        {
            _rig.Input.Jump = true;
            yield return new WaitForSeconds(0.2f);
            _rig.Input.Jump = true;
            yield return new WaitForSeconds(0.1f);
        }

        [UnityTest]
        public IEnumerator FlyingUp_StopsInsideScreen()
        {
            yield return TakeOff();
            Assert.IsTrue(_rig.Motor.IsFlying);
            _rig.Input.MoveValue = Vector2.up;
            yield return new WaitForSeconds(6f);
            Camera cam = Camera.main;
            float head = _rig.Motor.GetComponent<Collider2D>().bounds.max.y;
            Assert.LessOrEqual(head, cam.transform.position.y + cam.orthographicSize + 0.05f, "Đầu nhân vật còn trong màn hình");
        }

        [UnityTest]
        public IEnumerator LowPlatform_WalkUnder_AndJumpOntoIt()
        {
            yield return _rig.StandAt(4.5f);
            _rig.Input.MoveValue = Vector2.right;
            yield return new WaitForSeconds(1.5f);
            _rig.Input.MoveValue = Vector2.zero;
            Assert.Greater(_rig.Body.position.x, 10.5f, "Đi qua dưới bục không bị chặn");

            yield return _rig.StandAt(8f);
            Assert.AreEqual(0.75f, _rig.Body.position.y, 0.03f, "Đứng dưới bục không bị ép xuống đất");
            _rig.Input.Jump = true;
            yield return new WaitForSeconds(1.2f);
            Assert.Greater(_rig.Body.position.y, 2.9f, "Nhảy từ dưới lên đứng được trên bục");
        }

        [UnityTest]
        public IEnumerator Revived_ByAnyMeans_HidesTombstone()
        {
            var respawn = _rig.Motor.GetComponent<PlayerRespawn>();
            _rig.Me.TakeDamage(1_000_000);
            Assert.IsTrue(respawn.TombstoneVisible);
            _rig.Me.RestoreAll();
            Assert.IsFalse(respawn.TombstoneVisible);
            yield return null;
        }

        [UnityTest]
        public IEnumerator AutoFocus_FollowsNearest_ButKeepsManualChoice()
        {
            var focus = _rig.Motor.GetComponent<PlayerFocus>();
            Assert.AreEqual("Cọc tập", focus.Current.DisplayName);
            FocusTarget wolf = _rig.Enemies[0].GetComponent<FocusTarget>();
            yield return _rig.StandAt(wolf.transform.position.x - 1.5f);
            yield return null;
            Assert.AreSame(wolf, focus.Current, "Đứng cạnh Sói thì tự chọn Sói, không giữ cọc tập ở xa");

            FocusTarget other = _rig.Enemies[1].GetComponent<FocusTarget>();
            Assert.IsTrue(focus.Focus(other));
            yield return null;
            yield return null;
            Assert.AreSame(other, focus.Current, "Người chơi đã tự chọn thì giữ");
        }

        [UnityTest]
        public IEnumerator HudButtons_DoNotCatchKeyboard()
        {
            Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include);
            Assert.IsNotEmpty(buttons);
            Assert.IsTrue(buttons.All(b => b.navigation.mode == Navigation.Mode.None));
            Button menu = buttons.First(b => b.name == "MenuButton");
            ExecuteEvents.Execute(menu.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerDownHandler);
            yield return null;
            Assert.IsNull(EventSystem.current.currentSelectedGameObject, "Bấm chuột xong nút không giữ phím Enter");
        }
    }
}
