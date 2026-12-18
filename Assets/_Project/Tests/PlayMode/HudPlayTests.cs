using System.Collections;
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
    public class HudPlayTests
    {
        private HudController _hud;
        private CharacterStats _stats;
        private MeleeStrikeSkill _skill;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return TestArena.Load();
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
        public IEnumerator AdventureHudKeepsTargetsClearAndRestoresControls()
        {
            var icons=Resources.Load<HudIcons>("HudIcons");
            foreach(HudIcon icon in System.Enum.GetValues(typeof(HudIcon)))
            {
                Assert.IsNotNull(icons[icon],icon.ToString());
                Assert.AreEqual(icon.ToString(),icons[icon].name);
                Assert.AreEqual(32,icons[icon].pixelsPerUnit);
                Assert.AreEqual(FilterMode.Point,icons[icon].texture.filterMode);
            }
            var root=_hud.transform;
            var target=root.Find("TargetFrame").GetComponent<CanvasGroup>();
            var avatar=root.Find("PlayerFrame").gameObject;
            var bar=root.Find("SkillBar").gameObject;
            Assert.AreEqual(0.5f,((RectTransform)target.transform).anchorMin.x);
            _hud.SetMenuOpen(true);
            Assert.IsFalse(avatar.activeSelf);
            Assert.IsFalse(bar.activeSelf);
            Assert.AreEqual(0,target.alpha);
            _hud.SetMenuOpen(false);
            Assert.IsTrue(avatar.activeSelf);
            Assert.IsTrue(bar.activeSelf);
            Assert.AreEqual(1,target.alpha);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Menu_SwitchesFiveTabs_AndShowsEquippedStats()
        {
            Assert.IsFalse(_hud.MenuOpen);
            _hud.ToggleMenu();
            Assert.AreEqual(1, _hud.CurrentTab);
            Transform panel = _hud.transform.Find("MenuPanel");
            string[] pages = { "NhiemVu", "HanhTrang", "KyNang", "BangHoi", "ChucNang" };
            for (int i = 0; i < pages.Length; i++)
            {
                var button = panel.Find("Tabs/Open_" + pages[i]).GetComponent<Button>();
                Assert.IsTrue(button.gameObject.activeInHierarchy);
                button.onClick.Invoke();
                Assert.IsFalse(button.interactable);
                Assert.AreEqual(i, _hud.CurrentTab);
                foreach (string page in pages)
                    Assert.AreEqual(page == pages[i], panel.Find("Win_" + page).gameObject.activeInHierarchy);
            }
            _hud.ShowTab(1);
            var bag = panel.Find("Win_HanhTrang/Viewport/Content");
            Assert.IsNotNull(bag.Find("Equipment_5"));
            Assert.IsNotNull(bag.Find("BagSlot_29"));
            var summary = panel.Find("Header/Summary").GetComponent<Text>();
            StringAssert.Contains("200 / 200", summary.text);
            _stats.TakeDamage(50);
            StringAssert.Contains("150 / 200", summary.text);
            _skill.GetComponent<MaPhap.Player.PlayerWallet>().Add(1234);
            Assert.AreEqual("Vàng: 1.234", panel.Find("Wallet/Gold").GetComponent<Text>().text);
            _hud.ShowTab(2);
            var training = panel.Find("Win_KyNang/Viewport/Content");
            for (int i = 1; i <= 8; i++)
            {
                Transform slot = training.Find("Skill_" + i);
                Assert.IsNotNull(slot.Find("Frame/Icon").GetComponent<Image>().sprite);
                StringAssert.EndsWith("/7", slot.Find("Level").GetComponent<Text>().text);
                slot.GetComponent<Button>().onClick.Invoke();
                var detail = panel.Find("Win_KyNang/Detail");
                Assert.IsTrue(detail.gameObject.activeInHierarchy);
                StringAssert.Contains(slot.Find("Name").GetComponent<Text>().text,
                    detail.Find("InfoView/Description").GetComponent<Text>().text);
                detail.Find("Return").GetComponent<Button>().onClick.Invoke();
                Assert.IsFalse(detail.gameObject.activeSelf);
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator Avatar_OpensPotential_AndUpgradesStatWithTinhNang()
        {
            _hud.transform.Find("PlayerFrame/PortraitFrame").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(_hud.MenuOpen);
            Assert.AreEqual(2, _hud.CurrentTab);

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
            Assert.IsTrue(menu.Find("Win_KyNang").gameObject.activeSelf);
            Assert.IsFalse(menu.Find("Win_HanhTrang").gameObject.activeSelf, "Tab khác phải ẩn");

            _hud.SetMenuOpen(false);
            Assert.IsFalse(_hud.MenuOpen);
        }
    }
}
