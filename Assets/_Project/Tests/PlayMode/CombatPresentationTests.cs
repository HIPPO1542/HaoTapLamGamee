using System.Collections;
using MaPhap.Skills;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MaPhap.Tests
{
    public class CombatPresentationTests
    {
        [UnityTest]
        public IEnumerator ToolbarLeavesRoomForTargetButtonAndCooldownClears()
        {
            yield return TestArena.Load();
            yield return null;
            var hud = Object.FindAnyObjectByType<HudController>();
            Canvas.ForceUpdateCanvases();
            var bar = (RectTransform)hud.transform.Find("SkillBar");
            var swap = (RectTransform)hud.transform.Find("SwitchTargetButton");
            var corners = new Vector3[4];
            bar.GetWorldCorners(corners);
            float right = corners[2].x;
            swap.GetWorldCorners(corners);
            Assert.Less(right, corners[0].x);
            var timer = bar.Find("Slot_1/Seconds").GetComponent<Text>();
            hud.Slots[0].SetCooldown(0.5f, 2.2f);
            Assert.IsTrue(timer.enabled);
            Assert.AreEqual("3", timer.text);
            hud.Slots[0].SetCooldown(0);
            Assert.IsFalse(timer.enabled);
        }

        [UnityTest]
        public IEnumerator SupportDoesNotLeakToStrangersOrOtherParties()
        {
            var rig = new SkillTestRig();
            yield return rig.Load();
            rig.Element.Set(MaPhap.Elements.ElementType.Thuy);
            var skill = rig.Skill<SupportSkill>();
            var strangers = new SupportSkill[3];
            for (int i = 0; i < strangers.Length; i++)
            {
                var actor = Object.Instantiate(rig.Motor);
                actor.SetInput(new SkillTestRig.TestInput());
                strangers[i] = actor.GetComponent<SupportSkill>();
                strangers[i].SetParty(i);
            }
            yield return null;
            skill.SetParty(1);
            Physics2D.SyncTransforms();
            Assert.IsTrue(skill.TryCast());
            for (int i = 0; i < strangers.Length; i++)
                Assert.AreEqual(i == 1, strangers[i].GetComponent<MaPhap.Combat.CombatBuffs>().Has("Đội · " + skill.Title));
        }

        [UnityTest]
        public IEnumerator SoloMocDoesNotHealAnUnrelatedPlayer()
        {
            var rig = new SkillTestRig();
            yield return rig.Load();
            yield return rig.StandAt(2f);
            rig.Element.Set(MaPhap.Elements.ElementType.Moc);
            var other = Object.Instantiate(rig.Motor, new Vector3(3f, 0.75f), Quaternion.identity);
            other.SetInput(new SkillTestRig.TestInput());
            yield return null;
            var stranger = other.GetComponent<MaPhap.Combat.Damageable>().Stats;
            stranger.PayHp(80);
            rig.Me.PayHp(80);
            long mine = rig.Me.Hp, theirs = stranger.Hp;
            Assert.IsTrue(rig.Skill<SupportSkill>().TryCast());
            yield return new WaitForSeconds(1.2f);
            Assert.Greater(rig.Me.Hp, mine);
            Assert.AreEqual(theirs, stranger.Hp);
        }

        [UnityTest]
        public IEnumerator ReusedDomainResetsTargetsAndLifetime()
        {
            yield return TestArena.Load();
            yield return null;
            var skill = Object.FindAnyObjectByType<DomainSkill>();
            SkillZone Spawn() => SkillZone.Circle(skill, "Skill8_Domain", Vector2.zero, 2, 0.08f, 0.08f, null);
            var first = Spawn();
            first.Rolled.Add(SkillTestRig.Dummy);
            first.Velocity = Vector2.right;
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(first.gameObject.activeSelf);
            var next = Spawn();
            Assert.AreSame(first, next);
            Assert.AreEqual(Vector2.zero, next.Velocity);
            Assert.IsEmpty(next.Rolled);
            Assert.IsTrue(next.gameObject.activeSelf);
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(next.gameObject.activeSelf);
        }
    }
}
