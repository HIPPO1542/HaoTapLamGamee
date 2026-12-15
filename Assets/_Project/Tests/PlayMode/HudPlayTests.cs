using System.Collections;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    public class HudPlayTests
    {
        private HudController _hud;
        private CharacterStats _stats;
        private MeleeStrikeSkill _skill;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return SceneManager.LoadSceneAsync("Map_BiaRung", LoadSceneMode.Single);
            yield return null;
            _hud = Object.FindAnyObjectByType<HudController>();
            Assert.IsNotNull(_hud, "Scene phải có HUD");
            var player = Object.FindAnyObjectByType<CharacterStatsComponent>();
            _skill = Object.FindAnyObjectByType<MeleeStrikeSkill>();
            _stats = _skill.GetComponent<CharacterStatsComponent>().Stats;
        }

        [UnityTest]
        public IEnumerator Bars_ShowHpAndKi_AndUpdateOnChange()
        {
            Assert.AreEqual("200/200", _hud.HpText);
            Assert.AreEqual("105/105", _hud.KiText, "Hệ Hỏa +5% KI");
            _stats.TakeDamage(50);
            _stats.TrySpendKi(25);
            yield return null;
            Assert.AreEqual("150/200", _hud.HpText);
            Assert.AreEqual(0.75f, _hud.HpFill, 1e-4f);
            Assert.AreEqual("80/105", _hud.KiText);
            Assert.AreEqual(80f / 105f, _hud.KiFill, 1e-4f);
        }

        [UnityTest]
        public IEnumerator SkillBar_Slot1Open_OthersLocked_ShowsCooldown()
        {
            Assert.AreEqual(8, _hud.Slots.Count);
            Assert.IsFalse(_hud.Slots[0].Locked);
            var unlocks = _skill.GetComponent<SkillUnlocks>();
            for (int i = 1; i < 8; i++) Assert.AreEqual(!unlocks.IsUnlocked(i + 1), _hud.Slots[i].Locked, $"Ô {i + 1}");
            unlocks.Set(2, false);
            Assert.IsTrue(_hud.Slots[1].Locked, "Khóa ô nào thì thanh kỹ năng hiện khóa ô đó");
            unlocks.Set(2, true);
            Assert.IsTrue(_skill.TryStrike());
            yield return null;
            var cd = GameObject.Find("HUD/SkillBar/Slot_1/Cooldown").GetComponent<UnityEngine.UI.Image>();
            Assert.IsTrue(cd.enabled);
            Assert.Greater(cd.fillAmount, 0.5f);
            yield return new WaitForSeconds(0.8f);
            Assert.IsFalse(cd.enabled, "Hết hồi chiêu thì lớp phủ biến mất");
        }

        [UnityTest]
        public IEnumerator Menu_OpensTabs_AndUpgradesStatWithTinhNang()
        {
            Assert.IsFalse(_hud.MenuOpen);
            _hud.ToggleMenu();
            Assert.IsTrue(_hud.MenuOpen);
            Assert.AreEqual(0, _hud.CurrentTab);

            StatRowView hpRow = null;
            foreach (StatRowView r in _hud.StatRows) if (r.Stat == StatType.Hp) hpRow = r;
            Assert.IsNotNull(hpRow);
            Assert.AreEqual("HP gốc: 200", hpRow.ValueText);
            StringAssert.Contains("+20 HP cần 1.200 Tinh Năng", hpRow.InfoText);

            // Bấm "+" trên dòng HP mở bảng cộng điểm
            Assert.IsFalse(_hud.PopupOpen);
            hpRow.Open.onClick.Invoke();
            Assert.IsTrue(_hud.PopupOpen);
            Assert.IsFalse(_hud.Popup.GetButton(0).interactable, "Chưa có Tinh Năng thì không cộng được");

            _stats.GainTinh(5000);
            yield return null;
            Assert.IsTrue(_hud.Popup.GetButton(0).interactable);
            Assert.IsFalse(_hud.Popup.GetButton(1).interactable, "+200 HP cần nhiều hơn 5.000 TN");
            StringAssert.Contains("+20 HP", _hud.Popup.GetButtonText(0));
            _hud.Popup.GetButton(0).onClick.Invoke();
            Assert.AreEqual(220, _stats.MaxHp);
            Assert.AreEqual(3800, _stats.TinhNang);
            yield return null;
            Assert.AreEqual("220/220", _hud.HpText);
            Assert.AreEqual("HP gốc: 220", hpRow.ValueText);

            _hud.Popup.Close.onClick.Invoke();
            Assert.IsFalse(_hud.PopupOpen);
            Assert.IsTrue(_hud.MenuOpen, "Đóng bảng cộng điểm không đóng menu");

            _hud.ShowTab(2);
            Assert.AreEqual(2, _hud.CurrentTab);
            Transform menu = GameObject.Find("HUD").transform.Find("MenuPanel");
            Assert.IsTrue(menu.Find("Page_KyNang").gameObject.activeSelf);
            Assert.IsFalse(menu.Find("Page_NhanVat").gameObject.activeSelf, "Tab khác phải ẩn");

            _hud.SetMenuOpen(false);
            Assert.IsFalse(_hud.MenuOpen);
        }
    }
}
