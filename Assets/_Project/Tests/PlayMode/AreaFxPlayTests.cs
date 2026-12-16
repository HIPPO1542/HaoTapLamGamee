using System.Collections;
using System.Linq;
using MaPhap.Elements;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Hình của chiêu phạm vi và Lĩnh Vực: có hiện, mọc từ mặt đất, hết chiêu thì dọn sạch.</summary>
    public class AreaFxPlayTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();

        [UnitySetUp]
        public IEnumerator SetUp() => _rig.Load();

        private static int Leftovers() =>
            Object.FindObjectsByType<StagedFx>().Length + Object.FindObjectsByType<RainFx>().Length
            + Object.FindObjectsByType<ElementBurst>().Length
            + Object.FindObjectsByType<SwordVolley>().Length + Object.FindObjectsByType<DomainStage>().Length;

        [UnityTest]
        public IEnumerator Slot4_ShowsAndCleansUp([Values] ElementType type)
        {
            _rig.Element.Set(type);
            yield return _rig.StandAt(3f);
            _rig.Input.Slot = 4;
            yield return null;
            yield return null;
            Assert.Greater(Leftovers(), 0, "Ra chiêu phải thấy hình ngay");
            if (type == ElementType.Thuy)
            {
                var rain = Object.FindAnyObjectByType<RainFx>();
                var layers = rain.GetComponentsInChildren<SpriteRenderer>();
                Assert.GreaterOrEqual(layers.Count(s => s.name == "Storm"), 2);
                Assert.AreEqual(32, layers.Count(s => s.name == "Drop"));
                Assert.IsTrue(layers.Any(s => s.name == "Drop" && Mathf.Abs(s.transform.up.x) > 0.05f));
            }
            yield return new WaitForSeconds(0.12f);
            foreach (StagedFx fx in Object.FindObjectsByType<StagedFx>().Where(f => f.name == "Skill4_Fx"))
                Assert.AreEqual(0f, fx.transform.position.y, 0.05f, "Mọc từ mặt đất");
            yield return new WaitForSeconds(_rig.Element.Current.Skill4.Duration + 1.2f);
            Assert.AreEqual(0, Leftovers());
        }

        [UnityTest]
        public IEnumerator Domain_StageClosesWithTheField()
        {
            yield return _rig.StandAt(3f);
            _rig.Input.Slot = 8;
            yield return new WaitForSeconds(0.1f);
            Assert.AreEqual(1, Object.FindObjectsByType<DomainStage>().Length, "Vận chiêu là trời tối");
            DomainTrait t = _rig.Motor.GetComponent<PlayerDomain>().Current.Trait;
            yield return new WaitForSeconds(t.CastTime + 0.3f);
            Assert.IsTrue(Object.FindObjectsByType<StagedFx>().Any(f => f.name == "Skill8_Core"));
            var stage = Object.FindAnyObjectByType<DomainStage>();
            Assert.IsNull(stage.transform.Find("Flash"));
            var core = stage.transform.Find("Skill8_Core").GetComponent<SpriteRenderer>();
            Assert.AreEqual(t.RadiusPixels / 16f, core.bounds.size.x, 0.1f);
            Assert.AreEqual(2, stage.GetComponentsInChildren<StagedFx>().Count(f => f.name == "Skill8_Edge"));
            yield return new WaitForSeconds(t.Duration + 0.8f);
            Assert.AreEqual(0, Leftovers());
        }
    }
}
