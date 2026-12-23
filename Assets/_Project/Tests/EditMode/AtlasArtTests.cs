using System.Collections.Generic;
using System.Linq;
using MaPhap.Enemies;
using MaPhap.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Tests
{
    public class AtlasArtTests
    {
        [Test]
        public void EveryZoneHasItsOwnVistaAndAnimatedRoster()
        {
            var views = new HashSet<Sprite>();
            var creatures = new Dictionary<EnemyDefinition, Sprite>();
            for (int zone=WorldAtlas.First; zone<=WorldAtlas.Last; ++zone)
            {
                var root = Resources.Load<GameObject>("Atlas/"+zone);
                var sky = root.transform.Find("AtlasLayers").GetChild(0).GetComponent<SpriteRenderer>().sprite;
                Assert.IsNotNull(sky);
                Assert.AreEqual("Zone"+zone,sky.name);
                Assert.IsTrue(views.Add(sky));
                foreach (var enemy in root.GetComponentsInChildren<EnemyController>(true))
                {
                    var form = enemy.Definition;
                    Assert.IsNotNull(form.Sprite);
                    Assert.AreSame(form.Sprite,enemy.transform.Find("Visual").GetComponent<SpriteRenderer>().sprite);
                    Assert.IsTrue(form.Sprite.name.StartsWith(form.name+"_"),form.name);
                    Assert.AreEqual(4,form.MoveFrames.Concat(form.AttackFrames).Distinct().Count(),form.name);
                    foreach (var pose in form.MoveFrames.Concat(form.AttackFrames).Concat(form.HurtFrames).Concat(form.DieFrames))
                    {
                        Assert.IsNotNull(pose,form.name);
                        Assert.AreSame(form.Sprite.texture,pose.texture);
                    }
                    creatures[form] = form.Sprite;
                }
                foreach (var sr in root.transform.Find("Canh").GetComponentsInChildren<SpriteRenderer>())
                {
                    if (sr.name=="Cau") continue;
                    Assert.IsNotNull(sr.sprite,zone+"/"+sr.name);
                    StringAssert.StartsWith("Assets/_Project/Art/World/",AssetDatabase.GetAssetPath(sr.sprite),zone+"/"+sr.name);
                }
            }
            Assert.AreEqual(55,creatures.Values.Distinct().Count());
        }
    }
}
