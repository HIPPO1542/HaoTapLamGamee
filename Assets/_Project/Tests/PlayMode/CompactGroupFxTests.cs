using System.Collections;
using MaPhap.Elements;
using MaPhap.Player;
using MaPhap.Skills;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    public class CompactGroupFxTests
    {
        [UnityTest]
        public IEnumerator FiveCasters_KeepSparksBounded_AndClearZones()
        {
            var rig = new SkillTestRig();
            yield return rig.Load();
            yield return rig.StandAt(-5f);
            var actors = new PlayerMotor2D[5];
            actors[0] = rig.Motor;
            for (int i = 1; i < actors.Length; i++)
            {
                actors[i] = Object.Instantiate(rig.Motor, new Vector3(-5f + i * 1.75f, 0.75f, 0f), Quaternion.identity);
                actors[i].SetInput(new SkillTestRig.TestInput());
            }
            yield return null;
            for (int i = 0; i < actors.Length; i++)
            {
                actors[i].GetComponent<SupportSkill>().SetParty(1);
                actors[i].GetComponent<PlayerElement>().Set((ElementType)i);
                Assert.IsTrue(actors[i].GetComponent<AreaSkill>().TryCast());
            }
            yield return new WaitForSeconds(0.21f);
            Assert.AreEqual(1, Object.FindObjectsByType<RainFx>().Length);
            foreach (var actor in actors)
                Assert.IsTrue(actor.GetComponent<SupportSkill>().TryCast());
            yield return new WaitForSeconds(0.24f);

            var middle = actors[2].GetComponent<MaPhap.Combat.CombatBuffs>();
            Assert.AreEqual(1.04f, middle.AttackSpeedMultiplier, 0.001f);
            Assert.AreEqual(1.08f, actors[1].GetComponent<MaPhap.Combat.CombatBuffs>().MoveSpeedMultiplier, 0.001f);
            Assert.IsTrue(middle.Has("Đội · " + actors[4].GetComponent<PlayerElement>().Current.Skill5.Name));
            Assert.IsTrue(middle.Has("Đội · " + actors[3].GetComponent<PlayerElement>().Current.Skill5.Name));
            foreach (var actor in actors)
            {
                Assert.AreEqual(1, actor.GetComponents<HitSpark>().Length);
                var sparks = actor.GetComponent<HitSpark>();
                var sprite = actor.GetComponent<PlayerElement>().Current.Icon;
                for (int i = 0; i < 10; i++)
                    sparks.Emit(sprite, actor.transform.position, 1, Color.white, 10, 3f);
                int count = 0;
                foreach (Transform child in actor.transform)
                    if (child.name == "Hit_Spark") count++;
                // Khi đông, nhân vật chính vẫn đủ tia, đồng đội dùng giới hạn thấp hơn.
                Assert.AreEqual(actor == rig.Motor ? 12 : 8, count, actor.name);
            }
            yield return new WaitForSeconds(6.5f);
            Assert.IsEmpty(Object.FindObjectsByType<StagedFx>());
            Assert.IsEmpty(Object.FindObjectsByType<RainFx>());
            Assert.IsEmpty(Object.FindObjectsByType<SwordVolley>());
            foreach (var actor in actors)
                foreach (Transform child in actor.transform)
                    if (child.name == "Hit_Spark") Assert.IsFalse(child.GetComponent<SpriteRenderer>().enabled);
        }
    }
}
