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
        public void Damage_Plus12_Minus10_NeutralZero_BossZero()
        {
            Assert.AreEqual(12, ElementCounter.DamagePercent(ElementType.Kim, ElementType.Moc, false));
            Assert.AreEqual(-10, ElementCounter.DamagePercent(ElementType.Moc, ElementType.Kim, false));
            Assert.AreEqual(0, ElementCounter.DamagePercent(ElementType.Kim, ElementType.Thuy, false));
            Assert.AreEqual(0, ElementCounter.DamagePercent(ElementType.Kim, ElementType.Kim, false));
            Assert.AreEqual(0, ElementCounter.DamagePercent(ElementType.Kim, ElementType.Moc, true), "Không áp lên Boss");
            Assert.AreEqual(5, ElementCounter.ProcBonus(ElementType.Hoa, ElementType.Kim, false));
            Assert.AreEqual(0, ElementCounter.ProcBonus(ElementType.Kim, ElementType.Hoa, false));
            Assert.AreEqual(0, ElementCounter.ProcBonus(ElementType.Hoa, ElementType.Kim, true));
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
