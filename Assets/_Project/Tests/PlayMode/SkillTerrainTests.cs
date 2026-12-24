using System.Collections;
using MaPhap.Combat;
using MaPhap.Elements;
using MaPhap.Skills;
using MaPhap.Stats;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    public class SkillTerrainTests
    {
        private readonly SkillTestRig _rig = new SkillTestRig();

        [UnityTest]
        public IEnumerator BothEdgesFollowSlopeAndAffectGroundedTargets([Values] DomainType type)
        {
            yield return _rig.Load();
            var slope = new GameObject("TestSlope").AddComponent<EdgeCollider2D>();
            slope.points = new[] { new Vector2(-8, 14), new Vector2(8, 6) };
            var choice = _rig.Motor.GetComponent<PlayerDomain>();
            choice.Select((int)type);
            var def = choice.Current;
            float radius = def.Trait.RadiusPixels / 32f;
            Vector2 center = new Vector2(0, 10.75f);
            var dummy = SkillTestRig.Dummy;
            dummy.Stats.ResetBase(new StatSettings { BaseHp = 2000, BaseKi = 1000 });
            float x = radius - 0.1f;
            dummy.transform.position = center + new Vector2(x, -0.5f * x);
            Physics2D.SyncTransforms();
            Assert.Greater(Vector2.Distance(center, dummy.transform.position), radius);

            var stage = DomainStage.Begin(def.White, def.Color, def.Trait.CastTime);
            stage.Open(center, radius, 2, def.CoreFrames, def.EdgeFrames, def.Spirit, 7);
            var zone = SkillZone.Circle(_rig.Motor, "SlopeField", center, radius, 2, 2, null);
            DomainField.Open(zone, def.Trait, true, stage);
            Assert.IsTrue(zone.Contains(dummy.transform.position));
            Assert.IsTrue(zone.Contains(center + new Vector2(-x, x * 0.5f)));
            Assert.IsFalse(zone.Contains(center + new Vector2(radius + 0.05f, -radius * 0.5f)));
            Assert.IsFalse(zone.Contains(center + new Vector2(x, -0.5f * x - 2)));
            if (type == DomainType.KhongGian) Assert.Less(DomainField.SpeedFactor(dummy), 1f);
            if (type == DomainType.TamLinh) Assert.IsFalse(dummy.GetComponent<StatusEffects>().CanAct);
            if (type == DomainType.Quang) Assert.AreEqual(1000, dummy.Stats.Hp);
            int edges = 0;
            foreach (var fx in stage.GetComponentsInChildren<StagedFx>())
            {
                var sr = fx.GetComponent<SpriteRenderer>();
                Assert.Less(sr.sortingOrder, 0);
                if (fx.name == "Skill8_Core") Assert.IsTrue(sr.sharedMaterial.IsKeywordEnabled("DOMAIN_SLOPE"));
                if (fx.name != "Skill8_Edge") continue;
                edges++;
                Assert.AreEqual(10f - fx.transform.position.x * 0.5f, fx.transform.position.y, 0.04f);
            }
            Assert.AreEqual(2, edges);
            Object.Destroy(slope.gameObject);
            Object.Destroy(zone.gameObject);
            yield return null;
        }

        [UnityTest]
        public IEnumerator LevelSevenStrikeHasOneShortImpact()
        {
            yield return _rig.Load();
            _rig.Me.SetCapTier(2);
            _rig.Me.ResetBase(new StatSettings { BaseHp = 20000, BaseKi = 500000, BaseCongLuc = 10 });
            var strike = _rig.Skill<MeleeStrikeSkill>();
            Assert.AreEqual(7, strike.SetLevel(7));
            Assert.IsTrue(strike.TryStrike());
            var hit = GameObject.Find("Strike_Energy").GetComponent<SpriteRenderer>();
            Assert.AreEqual("MaPhap/SkillInk", hit.sharedMaterial.shader.name);
            Assert.Less(hit.transform.localScale.x, .45f);
#if UNITY_EDITOR
            strike.PreviewNoCooldown = true;
            int strikes = 0;
            strike.Struck += _ => strikes++;
            for (int i = 0; i < 8; i++) Assert.IsTrue(strike.TryStrike());
            Assert.AreEqual(8, strikes);
            int energy = 0, ranks = 0;
            foreach (var effect in Object.FindObjectsByType<FrameFx>())
            {
                if (effect.name == "Strike_Energy") energy++;
                if (effect.name == "Skill_Rank") ranks++;
            }
            Assert.AreEqual(1, energy);
            Assert.AreEqual(1, ranks);
#endif
            Assert.IsNull(GameObject.Find("Skill_Echo"));
            Assert.IsNull(GameObject.Find("Strike_Surge"));
            yield return new WaitForSeconds(0.28f);
            // Hiệu ứng đã hết phải tắt, kể cả khi được giữ lại để tái sử dụng.
            Assert.IsTrue(hit == null || !hit.gameObject.activeSelf);
            Assert.IsNull(GameObject.Find("Strike_Energy"));
        }
    }
}
