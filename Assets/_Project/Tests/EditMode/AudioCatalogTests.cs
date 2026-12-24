using System;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEditor;

namespace MaPhap.Tests
{
    public sealed class AudioCatalogTests
    {
        [Test]
        public void EachSkillSoundHasAnImportedClip()
        {
            var configs = AssetDatabase.FindAssets("t:SkillFeedbackConfig", new[] { "Assets/_Project" });
            Assert.IsNotEmpty(configs);
            foreach (string guid in configs)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var config = AssetDatabase.LoadAssetAtPath<SkillFeedbackConfig>(path);
                Assert.IsTrue(config, path);
                foreach (Sfx sound in Enum.GetValues(typeof(Sfx)))
                {
                    var clip = config.Clip(sound);
                    Assert.IsTrue(clip, $"{path} / {sound}");
                    Assert.Greater(clip.samples, 0, $"{path} / {sound}");
                }
            }
        }
    }
}
