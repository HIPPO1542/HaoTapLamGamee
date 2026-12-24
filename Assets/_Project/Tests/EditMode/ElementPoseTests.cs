using System.Collections.Generic;
using MaPhap.Elements;
using MaPhap.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Tests
{
    public class ElementPoseTests
    {
        [Test]
        public void FiveElementsHaveDistinctAttacksAtTheSameWorldScale()
        {
            var book = AssetDatabase.LoadAssetAtPath<PlayerAnimationSet>("Assets/_Project/Data/M1Animation.asset").Equipped;
            var atlas = book.Get(PlayerAnim.Idle).Frames[0].texture;
            var attacks = new HashSet<Sprite>();
            foreach (ElementType type in System.Enum.GetValues(typeof(ElementType)))
            {
                var element = AssetDatabase.LoadAssetAtPath<ElementDefinition>($"Assets/_Project/Data/Elements/Element_{type}.asset");
                foreach (var anim in new[] { PlayerAnim.Punch, PlayerAnim.Kick, PlayerAnim.Finisher })
                    Assert.NotNull(book.Skill(type, anim, 1), $"{type} {anim}");

                for (int slot = 1; slot <= 5; slot++)
                {
                    var clip = book.Skill(type, slot == 1 ? PlayerAnim.Punch : PlayerAnim.Cast, slot);
                    Assert.NotNull(clip, $"{type} {slot}");
                    Assert.IsTrue(attacks.Add(clip.Frames[1]), $"{type} {slot}");
                    foreach (var frame in clip.Frames)
                    {
                        Assert.AreSame(atlas, frame.texture);
                        Assert.That(frame.pivot.y * book.DisplayScale, Is.EqualTo(32f).Within(.01f));
                        Assert.AreEqual(32, frame.pixelsPerUnit);
                    }
                    if (slot == 3)
                        Assert.That(clip.Frames.Length / clip.Fps, Is.EqualTo(element.Skill3.Duration).Within(.001f));
                }
                Assert.IsNull(book.Skill(type, PlayerAnim.Cast, 6));
            }
        }
    }
}
