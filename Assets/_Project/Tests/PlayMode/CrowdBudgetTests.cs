using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Skills;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MaPhap.Tests
{
    public class CrowdBudgetTests
    {
        [UnityTest]
        public IEnumerator SameCoordinatesInTwoScenesKeepTargetsAndDomainsSeparate()
        {
            yield return TestArena.Load();
            yield return null;
            var here = SkillTestRig.Dummy;
            var scene = SceneManager.CreateScene("OtherRoom");
            try
            {
                var copy = Object.Instantiate(here);
                SceneManager.MoveGameObjectToScene(copy.gameObject, scene);
                Physics2D.SyncTransforms();
                var targets = new List<Damageable>();
                Vector2 at = here.transform.position;
                SkillTargets.InCircle(at, 1, false, targets, here);
                Assert.Contains(here, targets);
                Assert.IsFalse(targets.Contains(copy));
                SkillTargets.InBox(at, Vector2.one * 2, false, targets, copy);
                Assert.Contains(copy, targets);
                Assert.IsFalse(targets.Contains(here));
                Assert.AreSame(copy, SkillTargets.Nearest(at, 1, source: copy));

                DomainField Cast(Damageable caster, int slow)
                {
                    var zone = SkillZone.Circle(caster, "TestZone", at, 2, 4, 1, null);
                    return DomainField.Open(zone, new DomainTrait { SlowPercent = slow }, true, null);
                }
                var first = Cast(here, 20);
                var other = Cast(copy, 40);
                Assert.IsTrue(first.enabled);
                Assert.AreEqual(0.8f, DomainField.SpeedFactor(here), 0.001f);
                Assert.AreEqual(0.6f, DomainField.SpeedFactor(copy), 0.001f);
                Cast(here, 30);
                Assert.IsFalse(first.enabled);
                Assert.IsTrue(other.enabled);
            }
            finally { SceneManager.UnloadSceneAsync(scene); }
            yield return null;
        }

        [UnityTest]
        public IEnumerator ManyDamageNumbersShareOneMeshAndExpire()
        {
            yield return TestArena.Load();
            yield return null;
            var main = Object.FindAnyObjectByType<PlayerMotor2D>();
            for (int i = 1; i < 5; i++)
                Object.Instantiate(main).SetInput(new SkillTestRig.TestInput());
            yield return null;
            for (int i = 0; i < 20; i++)
                CombatText.Show(main.transform.position, "+1.234", CombatText.Heal);
            yield return null;
            yield return null;
            var mesh = GameObject.Find("CombatNumbers").GetComponent<MeshFilter>().sharedMesh;
            Assert.GreaterOrEqual(mesh.vertexCount, 20 * 6 * 4 * 2);
            Assert.AreEqual(1, mesh.subMeshCount);
            yield return new WaitForSeconds(1.1f);
            Assert.AreEqual(0, mesh.vertexCount);
        }

        [UnityTest]
        public IEnumerator DetailButtonCyclesThreeLevels()
        {
            yield return TestArena.Load();
            yield return null;
            const string key = "display.combatDetail";
            bool saved = PlayerPrefs.HasKey(key);
            var hud = Object.FindAnyObjectByType<HudController>();
            hud.SetMenuOpen(true);
            hud.ShowTab(4);
            var button = hud.GetComponentsInChildren<Button>().Single(x => x.name == "CombatDetail");
            var state = button.transform.Find("State").GetComponent<Text>();
            string original = state.text;
            var labels = new HashSet<string>();
            for (int i = 0; i < 3; i++)
            {
                labels.Add(state.text);
                button.onClick.Invoke();
            }
            if (!saved) PlayerPrefs.DeleteKey(key);
            Assert.AreEqual(original, state.text);
            CollectionAssert.AreEquivalent(new[] { "Thấp", "Vừa", "Cao" }, labels);
        }
    }
}
