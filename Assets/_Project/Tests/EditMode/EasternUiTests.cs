using System.Collections.Generic;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class EasternUiTests
    {
        [Test]
        public void PoolOnlyGrowsAtNewHighWaterMark()
        {
            var pool = new UiPool<object>();
            int created=0;
            object Make() { created++; return new object(); }
            var first=pool.Take(Make);
            for (int i=1;i<80;i++) pool.Take(Make);
            for (int pass=0;pass<24;pass++)
            {
                pool.Reset(_=>{});
                Assert.AreSame(first,pool.Take(Make));
                for(int i=1;i<(pass%2==0?30:80);i++) pool.Take(Make);
            }
            Assert.AreEqual(80,created);
        }

        [Test]
        public void CombatBurstHasTwelveDistinctLanes()
        {
            var occupied = new HashSet<Vector2>();
            for(int i=0;i<12;i++) Assert.IsTrue(occupied.Add(HudPresenter.DamageOffset(i)));
        }

        [Test]
        public void ThemeUsesPointSlicedButtonsAndSemanticColors()
        {
            foreach(var s in new[]{GameUiTheme.Frame,GameUiTheme.Normal,GameUiTheme.Active,GameUiTheme.Parchment})
            {
                Assert.AreEqual(FilterMode.Point,s.texture.filterMode);
                Assert.Greater(s.border.x,0);
            }
            Assert.AreEqual("D9383A",ColorUtility.ToHtmlStringRGB(GameUiTheme.Health));
            Assert.AreEqual("2F80ED",ColorUtility.ToHtmlStringRGB(GameUiTheme.Energy));
            Assert.AreEqual("F59E0B",ColorUtility.ToHtmlStringRGB(GameUiTheme.Rarity("legendary")));
        }
    }
}
