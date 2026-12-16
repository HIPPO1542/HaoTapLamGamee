using System.Collections;
using System.Linq;
using MaPhap.Elements;
using MaPhap.Skills;
using MaPhap.Stats;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    /// <summary>Hình theo cấp: cấp 7 có linh thể và cột phụ, cấp 1 thì không; hết chiêu phải dọn sạch.</summary>
    public class SkillLookPlayTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();

        [UnitySetUp]
        public IEnumerator SetUp() => _rig.Load();

        private void SetLevel(int level)
        {
            _rig.Me.SetCapTier(2);
            _rig.Me.ResetBase(new StatSettings { BaseHp = 20_000, BaseKi = 500_000, BaseCongLuc = 10 }); // cấp cao tốn nhiều KI
            foreach (ActiveSkill s in _rig.Motor.GetComponents<ActiveSkill>()) Assert.AreEqual(level, s.SetLevel(level));
        }

        private static int Count(string name) => Object.FindObjectsByType<StagedFx>().Count(f => f.name == name);

        [UnityTest]
        public IEnumerator Slot4_HighLevel_CallsTheSpirit_LowLevelDoesNot([Values] ElementType type, [Values(1, 7)] int level)
        {
            SetLevel(level);
            _rig.Element.Set(type);
            yield return _rig.StandAt(3f);
            _rig.Input.Slot = 4;
            yield return null;
            yield return null;
            Assert.AreEqual(level == 7 ? 1 : 0, Count("Skill_Spirit"));
            bool pillars = type != ElementType.Kim && type != ElementType.Thuy;
            Assert.AreEqual(level == 7 && pillars, Count("Skill4_Side") > 0);
            yield return new WaitForSeconds(_rig.Element.Current.Skill4.Duration + 1.4f);
            Assert.AreEqual(0, Object.FindObjectsByType<StagedFx>().Length);
            Assert.AreEqual(0, Object.FindObjectsByType<RainFx>().Length + Object.FindObjectsByType<SwordVolley>().Length + Object.FindObjectsByType<ElementBurst>().Length);
        }

        [UnityTest]
        public IEnumerator Slot2_UsesHighLevelShot_FromLevel5([Values(4, 5)] int level)
        {
            SetLevel(level);
            _rig.Element.Set(ElementType.Hoa);
            yield return _rig.StandAt(-2f);
            _rig.Input.Slot = 2;
            yield return null;
            yield return null;
            Sprite sprite = Object.FindAnyObjectByType<SkillProjectile>().GetComponent<SpriteRenderer>().sprite;
            ElementDefinition element = _rig.Element.Current;
            CollectionAssert.Contains(level >= 5 ? element.AwakenShot : element.ShotFrames, sprite);
        }

        [UnityTest]
        public IEnumerator HighLevelLook_LeavesNothingBehind()
        {
            SetLevel(7);
            yield return _rig.StandAt(3f);
            foreach (int slot in new[] { 2, 3, 5, 6, 7 })
            {
                _rig.Me.RestoreAll();
                _rig.Input.Slot = slot;
                yield return new WaitForSeconds(0.6f);
            }
            yield return new WaitForSeconds(3.5f);
            string[] left = Object.FindObjectsByType<StagedFx>().Select(f => f.name).Concat(Object.FindObjectsByType<Drift>().Select(f => f.name))
                .Where(n => n != "Skill5_Mote").ToArray(); // mảnh bay lên khi còn buff ô 5
            Assert.IsEmpty(left, string.Join(", ", left));
        }
    }
}
