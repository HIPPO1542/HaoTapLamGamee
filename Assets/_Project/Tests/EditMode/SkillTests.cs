using MaPhap.Placeholder;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class SkillTests
    {
        [Test]
        public void Cooldown_ReadyAfterDuration()
        {
            var cd = new SkillCooldown();
            Assert.IsTrue(cd.IsReady(0f));
            cd.Trigger(1f, 0.7f);
            Assert.IsFalse(cd.IsReady(1.5f));
            Assert.AreEqual(0.2f, cd.Remaining(1.5f), 1e-4f);
            Assert.IsTrue(cd.IsReady(1.7f));
        }

        [Test]
        public void Hitbox_InFrontOfCharacter()
        {
            MeleeHitbox.Compute(new Vector2(2f, 1f), true, 1.5f, 1.2f, out Vector2 c, out Vector2 size);
            Assert.AreEqual(new Vector2(2.75f, 1f), c);
            Assert.AreEqual(new Vector2(1.5f, 1.2f), size);
            MeleeHitbox.Compute(new Vector2(2f, 1f), false, 1.5f, 1.2f, out c, out _);
            Assert.AreEqual(new Vector2(1.25f, 1f), c);
        }

        [Test]
        public void Skill1_DefaultsMatchDesign()
        {
            var s = ScriptableObject.CreateInstance<SkillDefinition>();
            Assert.AreEqual(1, s.Slot);
            Assert.AreEqual(1, s.KiCost, "Bảng KI duyệt 17/12: ô 1 cấp 1 tốn 1");
            Assert.AreEqual(0.6f, s.Cooldown, 1e-5f, "Tài liệu kỹ năng: Ô 1 hồi 0,6s ở cấp 1");
            Assert.AreEqual(48f, s.RangePixels);
            Assert.AreEqual(1.5f, s.RangeUnits, 1e-5f);
            Assert.AreEqual(100f, s.DamagePercent);
            Object.DestroyImmediate(s);
        }

        [Test]
        public void StrikePlaceholders_HaveExpectedSizes()
        {
            Assert.AreEqual(32, PlaceholderArt.CharacterM1Punch().Width);
            Assert.AreEqual(48, PlaceholderArt.CharacterM1Kick().Height);
            Assert.AreEqual(32, PlaceholderArt.StrikeEnergy().Width);
            Assert.AreEqual(24, PlaceholderArt.TrainingDummy().Width);
            // Nắm đấm nằm ở mép phải khi đấm
            Assert.Greater(PlaceholderArt.CharacterM1Punch().Get(29, 22).a, 0);
            Assert.AreEqual(0, PlaceholderArt.CharacterM1().Get(29, 22).a);
        }
    }
}
