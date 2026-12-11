using MaPhap.Placeholder;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class ParallaxAndArtTests
    {
        [Test]
        public void Parallax_FactorOne_FollowsCamera()
        {
            Vector3 p = ParallaxLayer.ComputePosition(new Vector3(1, 2, 0), Vector3.zero, new Vector3(10, 5, -10), Vector2.one);
            Assert.AreEqual(new Vector3(11, 7, 0), p);
        }

        [Test]
        public void Parallax_FactorZero_StaysInWorld()
        {
            Vector3 p = ParallaxLayer.ComputePosition(new Vector3(1, 2, 0), Vector3.zero, new Vector3(10, 5, -10), Vector2.zero);
            Assert.AreEqual(new Vector3(1, 2, 0), p);
        }

        [Test]
        public void Parallax_HalfFactor_MovesHalf()
        {
            Vector3 p = ParallaxLayer.ComputePosition(Vector3.zero, new Vector3(2, 0, 0), new Vector3(12, 4, 0), new Vector2(0.5f, 0.25f));
            Assert.AreEqual(new Vector3(5, 1, 0), p);
        }

        [Test]
        public void Placeholder_Sizes()
        {
            Assert.AreEqual((32, 48), Size(PlaceholderArt.CharacterM1()));
            Assert.AreEqual((256, 384), Size(PlaceholderArt.Sky()));
            Assert.AreEqual((32, 96), Size(PlaceholderArt.Ground()));
        }

        [Test]
        public void Placeholder_CharacterHasTransparentBackground()
        {
            PixelCanvas c = PlaceholderArt.CharacterM1();
            Assert.AreEqual(0, c.Get(0, 0).a);
            Assert.AreEqual(0, c.Get(31, 47).a);
            Assert.AreEqual(255, c.Get(16, 35).a); // mặt
        }

        [Test]
        public void Placeholder_TilingLayersAreSeamless()
        {
            AssertSeamless(PlaceholderArt.Mountains());
            AssertSeamless(PlaceholderArt.Hills());
        }

        private static (int, int) Size(PixelCanvas c) => (c.Width, c.Height);

        // Cột trái và cột phải khác nhau ít -> lặp ngang không thấy đường nối rõ.
        private static void AssertSeamless(PixelCanvas c)
        {
            int diff = 0;
            for (int y = 0; y < c.Height; y++)
                if ((c.Get(0, y).a > 0) != (c.Get(c.Width - 1, y).a > 0)) diff++;
            Assert.LessOrEqual(diff, 4, "Mép trái/phải lệch quá nhiều");
        }
    }
}
