using System.Collections.Generic;
using MaPhap.Elements;
using MaPhap.Placeholder;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class ElementTests
    {
        [Test]
        public void NextIndex_WrapsAround()
        {
            Assert.AreEqual(1, PlayerElement.NextIndex(0, 5));
            Assert.AreEqual(0, PlayerElement.NextIndex(4, 5));
            Assert.AreEqual(0, PlayerElement.NextIndex(0, 0));
        }

        [Test]
        public void PlaceholderArt_FiveElements_DistinctColorsAndNames()
        {
            var colors = new HashSet<Color>();
            var names = new HashSet<string>();
            foreach (ElementType t in System.Enum.GetValues(typeof(ElementType)))
            {
                colors.Add(PlaceholderElementArt.EnergyColor(t));
                names.Add(PlaceholderElementArt.DisplayName(t));
                PixelCanvas fx = PlaceholderElementArt.Strike(t);
                Assert.AreEqual(PlaceholderElementArt.FxSize, fx.Width);
                int opaque = 0;
                foreach (Color32 p in fx.Pixels) if (p.a > 0) opaque++;
                Assert.Greater(opaque, 100, $"Hiệu ứng {t} phải có hình");
            }
            Assert.AreEqual(5, colors.Count);
            CollectionAssert.AreEquivalent(new[] { "Kim", "Mộc", "Thủy", "Hỏa", "Thổ" }, names);
        }
    }
}
