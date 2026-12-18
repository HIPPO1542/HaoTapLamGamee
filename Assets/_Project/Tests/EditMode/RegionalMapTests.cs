using System.Collections.Generic;
using System.Linq;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public sealed class RegionalMapTests
    {
        [TestCase("Map_Nha", 0)]
        [TestCase("Map_CanhDong", 8)]
        [TestCase("Map_BiaRung", 8)]
        [TestCase("Map_DuongMon", 8)]
        [TestCase("Map_HangSoi", 6)]
        [TestCase("Map_TanTich", 8)]
        public void EachRouteHasUniqueSolidGroundAndResidents(string map, int count)
        {
            var profiles = new HashSet<string>();
            var otherRoutes = new HashSet<string>();
            for (int i=0; i<5; i++)
            {
                var path = RegionalMap.Path((ElementType)i,map);
                var level = Resources.Load<GameObject>(path);
                Assert.IsNotNull(level,path);
                var floor = level.GetComponentInChildren<PolygonCollider2D>();
                Assert.IsTrue(profiles.Add(string.Join("|",floor.GetPath(0).Select(p=>p.ToString("F2")))),path);
                var enemies = level.GetComponentsInChildren<EnemyController>();
                Assert.AreEqual(count,enemies.Length,path);
                if (map=="Map_CanhDong")
                    CollectionAssert.AreEqual(new[] { 3, 5 }, enemies.GroupBy(e=>e.Definition.Archetype)
                        .Select(g=>g.Count()).OrderBy(n=>n).ToArray(),path+" MQ-02");
                var occupied = new List<Bounds>();
                foreach (var enemy in enemies)
                {
                    var form = enemy.Definition;
                    var body = new Bounds(enemy.transform.position,form.Sprite.bounds.size * form.BodyScale);
                    Assert.IsFalse(occupied.Any(b=>b.Intersects(body)), $"{path} {form.DisplayName} trùng vị trí {body.center}");
                    occupied.Add(body);
                    Assert.AreNotSame(form,form.Archetype);
                    Assert.AreEqual(form.Archetype.Rank,form.Rank);
                    Assert.AreEqual(form.Archetype.HpMin,form.HpMin);
                    Assert.AreEqual(form.Archetype.HpMax,form.HpMax);
                    Assert.AreEqual(form.Archetype.GoldMax,form.GoldMax);
                    Assert.AreEqual(form.Archetype.RespawnDelay,form.RespawnDelay);
                    Assert.AreEqual($"Fauna_{(ElementType)i}",form.Sprite.texture.name);
                    Assert.AreEqual(32f,form.Sprite.pixelsPerUnit);
                    Assert.AreEqual(FilterMode.Point,form.Sprite.texture.filterMode);
                    Assert.IsFalse(otherRoutes.Contains(form.DisplayName),form.DisplayName);
                    var poses = form.IdleFrames.Concat(form.AttackFrames).Concat(form.MoveFrames).Distinct().ToArray();
                    Assert.AreEqual(4,poses.Length);
                    foreach (var sprite in poses)
                        Assert.AreEqual(form.Sprite.pivot.y,sprite.pivot.y,0.1f,form.DisplayName);
                }
                foreach(var enemy in enemies) otherRoutes.Add(enemy.Definition.DisplayName);
                foreach(var exit in level.GetComponentsInChildren<MapExit>())
                {
                    if (exit.TargetScene == "Map_Lang" || string.IsNullOrEmpty(exit.TargetScene)) continue;
                    var to = Resources.Load<GameObject>(RegionalMap.Path((ElementType)i,exit.TargetScene));
                    Assert.IsTrue(to.GetComponentsInChildren<MapExit>().Any(e=>e.name==exit.TargetExit &&
                        e.TargetScene==map && e.TargetExit==exit.name),path+" "+exit.name);
                }
            }
        }
    }
}
