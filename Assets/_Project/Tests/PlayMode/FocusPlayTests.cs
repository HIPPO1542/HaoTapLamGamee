using System.Collections;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Enemies;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MaPhap.Tests
{
    /// <summary>Chọn mục tiêu: tự chọn, đổi, bấm chọn, tam giác trên đầu và khung thông tin.</summary>
    public class FocusPlayTests
    {
        private PlayerFocus _focus;
        private Rigidbody2D _body;
        private TargetFrameView _frame;
        private FocusTarget[] _wolves;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Map_BiaRung", LoadSceneMode.Single);
            _focus = Object.FindAnyObjectByType<PlayerFocus>();
            _body = _focus.GetComponent<Rigidbody2D>();
            _frame = Object.FindAnyObjectByType<TargetFrameView>();
            EnemyController[] enemies = Object.FindObjectsByType<EnemyController>().OrderBy(e => e.Home.x).ToArray();
            _wolves = enemies.Take(2).Select(e => e.GetComponent<FocusTarget>()).ToArray(); // x = 14 và 19
            yield return null;
            foreach (EnemyController e in enemies) e.enabled = false; // đứng yên cho dễ kiểm
        }

        private IEnumerator StandAt(float x)
        {
            _body.position = new Vector2(x, 0.75f);
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            yield return null;
        }

        [UnityTest]
        public IEnumerator AutoFocusesNearest_ShowsMarkerAndFrame()
        {
            yield return StandAt(15.5f);
            _focus.Focus(_wolves[0]);
            yield return null;
            Assert.AreSame(_wolves[0], _focus.Current);
            Assert.IsTrue(_focus.Marker.enabled);
            Assert.AreEqual(_wolves[0].transform.position.x, _focus.Marker.transform.position.x, 0.01f);
            Assert.Greater(_focus.Marker.transform.position.y, _wolves[0].transform.position.y + 1f, "Tam giác ở trên đầu");

            _wolves[0].GetComponent<Damageable>().ReceiveHit(100, false);
            _wolves[0].GetComponent<StatusEffects>().ApplyPoison(5f, 25, 30);
            yield return null;
            CharacterStats s = _wolves[0].Damageable.Stats;
            Assert.IsTrue(_frame.Visible);
            Assert.AreEqual("Sói Xám Mắt Đỏ", _frame.NameText);
            Assert.AreEqual($"{s.Hp}/{s.MaxHp}", _frame.HpText);
            Assert.AreEqual((float)s.Hp / s.MaxHp, _frame.HpFill, 0.001f);
            StringAssert.Contains($"Công Lực {s.CongLuc}", _frame.InfoText);
            StringAssert.Contains("Trúng độc", _frame.StatusText);
        }

        [UnityTest]
        public IEnumerator NextAndClick_ChangeTarget()
        {
            yield return StandAt(16f);
            _focus.Focus(_wolves[0]);
            _focus.FocusNext();
            Assert.AreSame(_wolves[1], _focus.Current);
            Assert.IsTrue(_focus.FocusAt(_wolves[0].transform.position));
            Assert.AreSame(_wolves[0], _focus.Current);
            Assert.IsFalse(_focus.FocusAt(new Vector2(16.5f, 6f)), "Bấm chỗ trống thì giữ mục tiêu");
            yield return null;
            Assert.AreSame(_wolves[0], _focus.Current);
        }

        [UnityTest]
        public IEnumerator ChosenTarget_IsKept_WhenHittingOrStandingNearAnother()
        {
            yield return StandAt(_wolves[0].transform.position.x - 0.9f);
            _focus.Focus(_wolves[1]);
            yield return null;
            long hp = _wolves[0].Damageable.Stats.Hp;
            Assert.IsTrue(_focus.GetComponent<MeleeStrikeSkill>().TryStrike());
            yield return null;
            Assert.AreEqual(hp, _wolves[0].Damageable.Stats.Hp, "Không đánh nhầm con đứng gần");
            Assert.AreSame(_wolves[1], _focus.Current, "Nhưng mục tiêu người chơi tự chọn được giữ");
        }

        [UnityTest]
        public IEnumerator Shot_IgnoresBlockerEvenAfterChangingFocus()
        {
            yield return StandAt(12f);
            _focus.GetComponent<MaPhap.Elements.PlayerElement>().Set(MaPhap.Elements.ElementType.Kim);
            _focus.Focus(_wolves[1]);
            long hp = _wolves[0].Damageable.Stats.Hp, targetHp = _wolves[1].Damageable.Stats.Hp;
            Assert.IsTrue(_focus.GetComponent<RangedStrikeSkill>().TryCast());
            _focus.Focus(_wolves[0]);
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(hp, _wolves[0].Damageable.Stats.Hp);
            Assert.Less(_wolves[1].Damageable.Stats.Hp, targetHp);
        }

        [UnityTest]
        public IEnumerator LockedRain_HitsInitialNeighboursEvenAfterMoving()
        {
            yield return StandAt(12f);
            _wolves[1].transform.position = _wolves[0].transform.position + Vector3.right;
            Physics2D.SyncTransforms();
            _focus.GetComponent<MaPhap.Elements.PlayerElement>().Set(MaPhap.Elements.ElementType.Thuy);
            _focus.Focus(_wolves[1]);
            long hp = _wolves[0].Damageable.Stats.Hp;
            Assert.IsTrue(_focus.GetComponent<AreaSkill>().TryCast());
            _focus.ClickAt(new Vector2(15f, 7f));
            Assert.IsNull(_focus.Chosen);
            _wolves[0].transform.position += Vector3.left * 6f;
            Physics2D.SyncTransforms();
            yield return new WaitForSeconds(0.7f);
            Assert.Less(_wolves[0].Damageable.Stats.Hp, hp);
            Assert.Less(_wolves[0].GetComponent<StatusEffects>().MoveSpeedMultiplier, 1f);
            Assert.Less(_wolves[1].GetComponent<StatusEffects>().MoveSpeedMultiplier, 1f);
        }

        [UnityTest]
        public IEnumerator LockedArea_OutOfRangeNeverFallsBack()
        {
            yield return StandAt(11f);
            _focus.Focus(_wolves[1]);
            var area = _focus.GetComponent<AreaSkill>();
            long ki = _focus.GetComponent<Damageable>().Stats.Ki;
            Assert.IsFalse(area.TryCast());
            Assert.AreEqual(ki, _focus.GetComponent<Damageable>().Stats.Ki);
            Assert.AreEqual(0f, area.CooldownRemaining);
        }

        [UnityTest]
        public IEnumerator LockedDomain_CutsOnlyChosenDamageAndSpeed()
        {
            yield return StandAt(16f);
            _focus.Focus(_wolves[1]);
            _focus.GetComponent<MaPhap.Elements.PlayerDomain>().Select((int)MaPhap.Elements.DomainType.KhongGian);
            Assert.IsTrue(_focus.GetComponent<DomainSkill>().TryCast());
            yield return new WaitForSeconds(0.85f);
            Assert.AreEqual(1f, DomainField.DamageFactor(_wolves[0].Damageable.Stats));
            Assert.AreEqual(0.7f, DomainField.DamageFactor(_wolves[1].Damageable.Stats), 0.001f);
            Assert.AreEqual(1f, DomainField.SpeedFactor(_wolves[0].Damageable));
            Assert.AreEqual(0.6f, DomainField.SpeedFactor(_wolves[1].Damageable), 0.001f);
        }

        [UnityTest]
        public IEnumerator SwitchButton_ChangesTarget()
        {
            yield return StandAt(16f);
            _focus.Focus(_wolves[0]);
            Button button = Object.FindObjectsByType<Button>().First(b => b.name == "SwitchTargetButton");
            button.onClick.Invoke();
            Assert.AreSame(_wolves[1], _focus.Current);
            yield return null;
            Assert.AreSame(_wolves[1], _focus.Current);
        }

        [UnityTest]
        public IEnumerator DeadOrFarTarget_IsDropped()
        {
            yield return StandAt(16f);
            _focus.Focus(_wolves[0]);
            _wolves[0].Damageable.ReceiveHit(99_999, false);
            yield return null;
            Assert.AreSame(_wolves[1], _focus.Current, "Con đang chọn chết thì chọn con gần nhất còn sống");

            yield return StandAt(-8f); // xa mọi con, cọc tập ở x = 4 cách 12
            Assert.IsNull(_focus.Current);
            Assert.IsFalse(_frame.Visible);
            Assert.IsFalse(_focus.Marker.enabled);
        }
    }
}
