using System.Linq;
using MaPhap.Editor;
using MaPhap.Skills;
using MaPhap.Stats;
using NUnit.Framework;
using UnityEditor;

namespace MaPhap.Tests
{
    public class PlaytestKiTests
    {
        [Test]
        public void TrialKi_IsEnoughForEverySlot_AtEveryLevel()
        {
            var me = new CharacterStats(new StatSettings { BaseHp = 200, BaseKi = 100, BaseCongLuc = 10 });
            PlaytestMenu.RaiseKi(me);
            SkillDefinition[] skills = AssetDatabase.FindAssets("t:SkillDefinition", new[] { "Assets/_Project/Data" })
                .Select(g => AssetDatabase.LoadAssetAtPath<SkillDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            Assert.AreEqual(8, skills.Length);
            foreach (SkillDefinition s in skills)
                for (int level = 1; level <= SkillLevelRules.MaxLevel; level++)
                    Assert.LessOrEqual(s.GetKiCost(level, me.MaxKi) * 1.2, me.MaxKi, $"Ô {s.Slot} cấp {level}"); // 1,2: Mộc ô 4 và Lôi tốn thêm 20%
        }

        /// <summary>Mục tiêu bảng KI 17/12: KI đầy ở trần thì ô 1 đánh ít nhất 9 phút, xoay vòng ô 1–5 ít nhất 80 giây.</summary>
        [Test]
        public void Level7_CanBeSpammed_WithFullKi()
        {
            SkillDefinition[] skills = AssetDatabase.FindAssets("t:SkillDefinition", new[] { "Assets/_Project/Data" })
                .Select(g => AssetDatabase.LoadAssetAtPath<SkillDefinition>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            float PerSecond(SkillDefinition s) => s.GetKiCost(7, PlaytestMenu.TrialKi) / s.GetCooldown(7);
            Assert.Greater(PlaytestMenu.TrialKi / PerSecond(skills.First(s => s.Slot == 1)), 540f);
            Assert.AreEqual(25000, skills.Single(s => s.Slot == 5).GetKiCost(7, PlaytestMenu.TrialKi));
            Assert.That(PlaytestMenu.TrialKi / skills.Where(s => s.Slot <= 5).Sum(PerSecond), Is.InRange(63.9f, 64.1f));
        }
    }
}
