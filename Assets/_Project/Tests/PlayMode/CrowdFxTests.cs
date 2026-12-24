using System.Collections;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MaPhap.Tests
{
    public class CrowdFxTests
    {
        [UnityTest]
        public IEnumerator NumberRestoresColorSizeAndLifetime()
        {
            yield return TestArena.Load();
            var first = DamageNumbers.Spawn(Vector3.zero, 25, true, false);
            yield return new WaitForSeconds(1f);
            Assert.IsFalse(first.gameObject.activeSelf);
            var second = DamageNumbers.Spawn(Vector3.right, 12, false, true);
            Assert.AreSame(first, second);
            Assert.AreEqual("-12", second.Text);
            Assert.AreEqual(Vector3.right, second.transform.position);
            foreach (var mesh in second.GetComponentsInChildren<TextMesh>())
            {
                Assert.AreEqual(1f, mesh.color.a);
                Assert.AreEqual(0.085f, mesh.characterSize);
            }
            yield return null;
            Assert.IsTrue(second.isActiveAndEnabled);
        }

        [UnityTest]
        public IEnumerator RainReusesLayersAndRestoresLocalDetail()
        {
            yield return TestArena.Load();
            var element = Object.FindAnyObjectByType<PlayerElement>();
            element.Set(ElementType.Thuy);
            var e = element.Current;
            RainFx Make(bool reduced) => RainFx.Spawn(Vector2.zero, 3, 0.3f, e.AreaLoop, e.Drop,
                e.AreaFrames, null, 7, reduced);
            int Count(RainFx fx) => fx.GetComponentsInChildren<SpriteRenderer>().Count(x => x.enabled && x.name == "Drop");
            var first = Make(false);
            int count = Count(first);
            Assert.Greater(count, 0);
            yield return new WaitForSeconds(0.45f);
            var second = Make(true);
            Assert.AreSame(first, second);
            Assert.AreEqual(count / 2, Count(second));
            yield return new WaitForSeconds(0.45f);
            Assert.AreEqual(count, Count(Make(false)));
        }

        [UnityTest]
        public IEnumerator ToggleOnlyAffectsOtherAttackers()
        {
            yield return TestArena.Load();
            yield return null;
            const string key = "display.otherDamage";
            bool saved = PlayerPrefs.HasKey(key);
            int original = PlayerPrefs.GetInt(key, 1);
            var hud = Object.FindAnyObjectByType<HudController>();
            hud.ShowTab(4);
            var button = hud.GetComponentsInChildren<Button>(true)
                .Single(b => b.name == "Entry_3" && b.transform.parent.name == "Win_ChucNang");
            var main = Object.FindAnyObjectByType<PlayerMotor2D>();
            var peer = Object.Instantiate(main);
            var other = peer.GetComponent<CharacterStatsComponent>().Stats;
            var mine = main.GetComponent<CharacterStatsComponent>().Stats;
            int Count() => Object.FindObjectsByType<FloatingNumber>().Length;
            try
            {
                if (original != 0) button.onClick.Invoke();
                int start = Count();
                SkillTestRig.Dummy.ReceiveHit(10, false, 100, other);
                Assert.AreEqual(start, Count());
                SkillTestRig.Dummy.ReceiveHit(10, false, 100, mine);
                Assert.AreEqual(start + 1, Count());
                button.onClick.Invoke();
                SkillTestRig.Dummy.ReceiveHit(10, false, 100, other);
                Assert.AreEqual(start + 2, Count());
            }
            finally
            {
                if (PlayerPrefs.GetInt(key, 1) != original) button.onClick.Invoke();
                if (!saved) PlayerPrefs.DeleteKey(key);
            }
        }
    }
}
