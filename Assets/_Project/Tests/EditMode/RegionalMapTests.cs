using System.Collections.Generic;
using System.Linq;
using MaPhap.Elements;
using MaPhap.Enemies;
using MaPhap.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Tests
{
    public sealed class RegionalMapTests
    {
        [Test]
        public void RoadsReachTheirGates()
        {
            foreach(ElementType type in System.Enum.GetValues(typeof(ElementType)))
            {
                var village=VillageLayout.For(type);
                Assert.GreaterOrEqual(village.Path.Last().x,RegionalMap.RightEdge("Map_Lang"));
                foreach(float x in new[]{village.Smith,village.Shop,village.Elder,village.Mentor,village.Yard})
                    Assert.That(x,Is.InRange(-10,59),type.ToString());
            }
        }

        [TestCase("Map_Nha", 0)]
        [TestCase("Map_CanhDong", 9)]
        [TestCase("Map_BiaRung", 8)]
        [TestCase("Map_DuongMon", 9)]
        [TestCase("Map_HangSoi", 7)]
        [TestCase("Map_TanTich", 9)]
        public void EachRouteHasUniqueSolidGroundAndResidents(string map, int count)
        {
            var profiles = new HashSet<string>();
            var otherRoutes = new HashSet<string>();
            for (int i=0; i<5; i++)
            {
                var path = RegionalMap.Path((ElementType)i,map);
                var level = Resources.Load<GameObject>(path);
                Assert.IsNotNull(level,path);
                var gate=level.GetComponentsInChildren<MapExit>().Single(e=>e.Kind==MapExitKind.Side && e.transform.position.x>0);
                Assert.AreEqual(RegionalMap.RightEdge(map)-0.3f,gate.transform.position.x,0.01f,path);
                var floor = level.GetComponentInChildren<PolygonCollider2D>();
                Assert.IsTrue(profiles.Add(string.Join("|",floor.GetPath(0).Select(p=>p.ToString("F2")))),path);
                var surface = floor.GetPath(0);
                for (int j=1; j<surface.Length-2; j++)
                {
                    var step = surface[j]-surface[j-1];
                    Assert.LessOrEqual(Mathf.Abs(step.y),step.x*0.5f+0.001f,$"{path} dốc tại {surface[j]}");
                }
                var enemies = level.GetComponentsInChildren<EnemyController>();
                Assert.IsEmpty(level.GetComponentsInChildren<TreasureChest>(true),path);
                Assert.AreEqual(count,enemies.Length,path);
                Assert.AreEqual(map=="Map_HangSoi" || map=="Map_TanTich" ? 1 : 0,
                    enemies.Count(e=>e.Definition.Rank==EnemyRank.ThuLinh),path);
                Assert.AreEqual(map=="Map_HangSoi" ? 4 : 0,
                    enemies.Count(e=>e.Definition.Rank==EnemyRank.TinhAnh),path);
                CheckPatrols(path,enemies,level.GetComponentsInChildren<MapExit>());
                if (map=="Map_CanhDong")
                    CollectionAssert.AreEqual(new[] { 4, 5 }, enemies.GroupBy(e=>e.Definition.Archetype)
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

        private static void CheckPatrols(string path, EnemyController[] enemies, MapExit[] exits)
        {
            var lanes = new List<(Vector2 Range, float Feet, float Radius)>();
            foreach (var enemy in enemies)
            {
                var def = enemy.Definition;
                Vector2 center = enemy.transform.position;
                Vector2 half = def.Sprite.bounds.extents * def.BodyScale;
                float feet = center.y-half.y;
                using var data = new SerializedObject(enemy);
                var range = data.FindProperty("_patrolRange").vector2Value;
                string label = $"{path} {def.DisplayName} {center}";
                Assert.That(center.x,Is.InRange(range.x,range.y),label);
                foreach (var exit in exits)
                {
                    Vector2 arrival = exit.ArrivePosition;
                    float dy = Mathf.Abs(center.y-arrival.y);
                    float dx = Mathf.Abs(arrival.x-Mathf.Clamp(arrival.x,range.x,range.y));
                    if (exit.Kind==MapExitKind.Side || dy<3.2f)
                        Assert.GreaterOrEqual(dx-half.x,2.99f,label+" sát "+exit.name);
                    if (dy<=def.AttackHeight+1.5f)
                        Assert.Greater(dx,def.AggroRange,label+" có thể đuổi người vừa tới "+exit.name);
                }
                foreach (var other in lanes)
                {
                    if (Mathf.Abs(feet-other.Feet)>=3.19f) continue;
                    float distance = Mathf.Max(range.x-other.Range.y,other.Range.x-range.y);
                    Assert.GreaterOrEqual(distance-half.x-other.Radius,1.59f,label+" tuần tra quá sát quái khác");
                }
                lanes.Add((range,feet,half.x));
            }
        }
    }
}
