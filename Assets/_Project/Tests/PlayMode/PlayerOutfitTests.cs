using System.Collections;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    public class PlayerOutfitTests
    {
        [UnityTest]
        public IEnumerator HomeUsesEquippedSpritesWithoutPreview()
        {
            var rig = new SkillTestRig();
            yield return rig.Load("Map_Nha");
            var sprite = rig.MyBody.Visual.sprite;
            Assert.That(sprite.texture.name, Is.EqualTo("VanThuy"));
            Assert.That(sprite.pixelsPerUnit, Is.EqualTo(32f));
            Assert.That(sprite.texture.filterMode, Is.EqualTo(FilterMode.Point));
            Assert.That(rig.MyBody.Visual.transform.localScale.x, Is.EqualTo(.5f).Within(.01f));
            Assert.That(sprite.pivot, Is.EqualTo(new Vector2(80, 64)).Using(
                UnityEngine.TestTools.Utils.Vector2EqualityComparer.Instance));
        }

        [UnityTest]
        public IEnumerator ComboAlternatesHandsAndRecovers()
        {
            var rig = new SkillTestRig();
            yield return rig.Load();
            foreach (var enemy in rig.Enemies) enemy.enabled = false;
            yield return rig.StandAt(0);
            rig.Element.Set(ElementType.Kim);
            var animator = rig.Motor.GetComponent<PlayerAnimator>();
            var strike = rig.Skill<MeleeStrikeSkill>();
            var idle = rig.MyBody.Visual.sprite;
            foreach (var move in new[] { PlayerAnim.Punch, PlayerAnim.Kick, PlayerAnim.Finisher })
            {
                float limit = Time.time + 2;
                while (strike.CooldownRemaining > 0 && Time.time < limit) yield return null;
                Assert.IsTrue(strike.TryStrike());
                Assert.AreEqual(move, animator.Current);
                var seen = new System.Collections.Generic.HashSet<string>();
                while (animator.Acting && Time.time < limit)
                {
                    seen.Add(rig.MyBody.Visual.sprite.name);
                    yield return null;
                }
                Assert.AreSame(idle, rig.MyBody.Visual.sprite);
                string[] contacts = move switch
                {
                    PlayerAnim.Punch => new[] { "VanThuy_68", "VanThuy_79" },
                    PlayerAnim.Kick => new[] { "VanThuy_74" },
                    _ => new[] { "VanThuy_69", "VanThuy_77", "VanThuy_78" }
                };
                Assert.IsTrue(seen.Overlaps(contacts), move + " " + string.Join(", ",seen));
            }
        }

        [UnityTest]
        public IEnumerator WaterCastsUseDistinctFramesAndOtherElementsKeepTheirOwnPose()
        {
            var rig = new SkillTestRig();
            yield return rig.Load();
            foreach (var enemy in rig.Enemies) enemy.enabled = false;
            yield return rig.StandAt(2.85f);
            rig.Element.Set(ElementType.Thuy);
            var animator = rig.Motor.GetComponent<PlayerAnimator>();
            var frames = new System.Collections.Generic.HashSet<Sprite>();
            for (int slot = 1; slot <= 5; slot++)
            {
                if (slot == 1) Assert.IsTrue(rig.Skill<MeleeStrikeSkill>().TryStrike());
                else rig.Input.Slot = slot;
                yield return null;
                yield return null;
                Assert.IsTrue(animator.Acting, $"Ô {slot}");
                Assert.IsTrue(frames.Add(rig.MyBody.Visual.sprite), $"Trùng dáng ô {slot}");
                yield return new WaitForSeconds(.5f);
            }
            rig.Element.Set(ElementType.Hoa);
            Assert.IsTrue(rig.Skill<MeleeStrikeSkill>().TryStrike());
            Assert.IsFalse(frames.Contains(rig.MyBody.Visual.sprite));
        }
    }
}
