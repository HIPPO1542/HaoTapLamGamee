using MaPhap.Elements;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class ElementCounterTests
    {
        [Test]
        public void Cycle_KimMocThoThuyHoa()
        {
            Assert.AreEqual(ElementType.Moc, ElementCounter.Beats(ElementType.Kim));
            Assert.AreEqual(ElementType.Tho, ElementCounter.Beats(ElementType.Moc));
            Assert.AreEqual(ElementType.Thuy, ElementCounter.Beats(ElementType.Tho));
            Assert.AreEqual(ElementType.Hoa, ElementCounter.Beats(ElementType.Thuy));
            Assert.AreEqual(ElementType.Kim, ElementCounter.Beats(ElementType.Hoa));
        }

        [Test]
        public void CounterStrength_IsSymmetricAndOptional()
        {
            Assert.AreEqual(2, ElementCounter.DamagePercent(ElementType.Kim, ElementType.Moc, 2));
            Assert.AreEqual(-2, ElementCounter.DamagePercent(ElementType.Moc, ElementType.Kim, 2));
            Assert.AreEqual(0, ElementCounter.DamagePercent(ElementType.Kim, ElementType.Thuy, 4));
            Assert.AreEqual(0, ElementCounter.DamagePercent(ElementType.Kim, ElementType.Kim, 4));
            Assert.AreEqual(4, ElementCounter.DamagePercent(ElementType.Kim, ElementType.Moc, 4));
        }

        [Test]
        public void Affinity_FoundOnTarget()
        {
            var go = new GameObject("Quai");
            Assert.IsFalse(ElementAffinity.TryGet(go.transform, out _), "Không gắn = không có hệ");
            go.AddComponent<ElementAffinity>().Set(ElementType.Thuy);
            Assert.IsTrue(ElementAffinity.TryGet(go.transform, out ElementType t));
            Assert.AreEqual(ElementType.Thuy, t);
            Object.DestroyImmediate(go);
        }
    }
}
