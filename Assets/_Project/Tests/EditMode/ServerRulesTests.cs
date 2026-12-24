using MaPhap.Elements;
using MaPhap.Server.Commerce;
using MaPhap.Server.Skills;
using MaPhap.Server.World;
using MaPhap.Skills;
using MaPhap.Stats;
using MaPhap.World;
using NUnit.Framework;

namespace MaPhap.Tests
{
    public class ServerRulesTests
    {
        [TestCase(1, 2f)]
        [TestCase(2, 2f)]
        [TestCase(3, 4f)]
        [TestCase(8, 4f)]
        public void CastChecksAreAtomic(int slot, float expected)
        {
            var actor = new CharacterStats(StatSettings.Default);
            var timer = new SkillCooldown();
            CastResult Cast(float now, bool allowed, long ki, out float duration) =>
                SkillActivation.TryBegin(actor, timer, now, allowed, ki, 2f, slot, .5f, 2f, out duration);

            Assert.AreEqual(CastResult.Blocked, Cast(0, false, 1, out _));
            Assert.AreEqual(CastResult.NotEnoughKi, Cast(0, true, actor.MaxKi + 1, out _));
            Assert.IsTrue(timer.IsReady(0));
            Assert.AreEqual(actor.MaxKi, actor.Ki);
            Assert.AreEqual(CastResult.Started, Cast(0, true, 3, out float seconds));
            Assert.AreEqual(expected, seconds);
            Assert.AreEqual(CastResult.CoolingDown, Cast(1, true, 3, out _));
            Assert.AreEqual(actor.MaxKi - 3, actor.Ki);
            Assert.AreEqual(CastResult.Started, Cast(expected, true, 0, out _));
        }

        [Test]
        public void VillageAndTravelKeepTheirGates()
        {
            Assert.IsFalse(VillageShop.Serves(ElementType.Hoa, ElementType.Thuy, false));
            Assert.IsFalse(VillageShop.Serves(ElementType.Hoa, ElementType.Hoa, true));
            Assert.IsTrue(VillageShop.Serves(ElementType.Hoa, ElementType.Hoa, false));
            Assert.AreEqual(0, VillageShop.TradingDay(17 * 3600 - 1));
            Assert.AreEqual(1, VillageShop.TradingDay(17 * 3600));
            Assert.IsFalse(MapAccess.CanTravel(MapCatalog.Town, "Map_DuongMon", false, false, false, false));
            Assert.IsFalse(MapAccess.CanTravel(MapCatalog.Town, "Map_Lang", true, false, false, false));
            Assert.IsTrue(MapAccess.CanTravel(MapCatalog.Town, "Map_DuongMon", true, false, false, false));
            Assert.IsFalse(MapAccess.CanTravel("Map_Lang", null, false, true, false, true));
            Assert.IsFalse(MapAccess.CanTravel("Map_Lang", null, false, false, true, false));
            Assert.IsTrue(MapAccess.CanTravel("Map_Lang", null, false, false, true, true));
        }

        [Test]
        public void HeadlessAssembliesDoNotDependOnClient()
        {
            foreach (var assembly in new[] { typeof(SkillActivation).Assembly, typeof(CharacterStats).Assembly })
                foreach (var dependency in assembly.GetReferencedAssemblies())
                {
                    Assert.AreNotEqual("MaPhap.Runtime", dependency.Name);
                    if (assembly == typeof(SkillActivation).Assembly)
                        StringAssert.DoesNotStartWith("Unity", dependency.Name);
                    else Assert.AreNotEqual("MaPhap.Server", dependency.Name);
                }
        }
    }
}
