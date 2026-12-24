using System.Collections.Generic;
using System.Linq;
using MaPhap.Enemies;
using MaPhap.Server.World;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;

namespace MaPhap.Tests
{
    public class WorldAtlasTests
    {
        [Test]
        public void EveryDestinationHasLandingAndRouteBack()
        {
            var paths=new Dictionary<int,List<int>>();
            for(int i=7;i<=34;i++)
            {
                var p=Resources.Load<GameObject>("Atlas/"+i);
                Assert.IsNotNull(p,"Map "+i);
                Assert.AreEqual(i,WorldAtlas.Number(WorldAtlas.Key(i)));
                Assert.AreEqual(WorldAtlas.Safe(i),!p.GetComponentInChildren<EnemyController>(),p.name);
                Assert.IsTrue(p.GetComponentsInChildren<PolygonCollider2D>().Length>0);
                var layers=p.transform.Find("AtlasLayers");
                Assert.AreEqual(3,layers.childCount);
                foreach (var image in layers.GetComponentsInChildren<SpriteRenderer>())
                {
                    Assert.IsNotNull(image.sprite,p.name);
                    Assert.AreEqual(32,image.sprite.pixelsPerUnit);
                    Assert.AreEqual(FilterMode.Point,image.sprite.texture.filterMode);
                }
                Assert.AreEqual(1,p.GetComponentsInChildren<RegionalMap>().Length);
                paths[i]=new List<int>();
                foreach(var e in p.GetComponentsInChildren<MapExit>())
                {
                    int n=WorldAtlas.Number(e.TargetScene);
                    if (i==7 && e.name=="Exit_Nha") continue;
                    Assert.IsTrue(WorldAtlas.Linked(i,n),i+" -> "+n);
                    var target=Resources.Load<GameObject>("Atlas/"+n);
                    Assert.IsTrue(target.GetComponentsInChildren<MapExit>().Any(x=>x.name==e.TargetExit),i+" -> "+n);
                    paths[i].Add(n);
                    Assert.That(e.ArrivePosition.x,Is.InRange(-10f,(float)WorldAtlas.Right(i)),p.name);
                }
                for(int n=7;n<=34;n++)
                {
                    if (WorldAtlas.Linked(i,n)) Assert.Contains(n,paths[i],i+" -> "+n);
                }
            }
            for(int i=7;i<=34;i++)
            {
                var seen=new HashSet<int>{i};
                var queue=new Queue<int>();
                queue.Enqueue(i);
                while(queue.Count>0)
                    foreach(int next in paths[queue.Dequeue()]) if(seen.Add(next)) queue.Enqueue(next);
                Assert.AreEqual(28,seen.Count,"From "+i);
            }
        }

        [Test]
        public void QuestGatesAndResume()
        {
            for(int i=7;i<=34;i++)
            {
                var key=WorldAtlas.Key(i);
                Assert.AreEqual("Map_Lang",MapAccess.Resume(key,false));
                Assert.AreEqual(i<=12?key:"Map_Lang",MapAccess.Resume(key,true));
                for(int j=7;j<=34;j++)
                {
                    Assert.IsFalse(MapAccess.CanTravel(key,WorldAtlas.Key(j),false,false,false,false));
                    Assert.AreEqual(WorldAtlas.Linked(j,i) && WorldAtlas.Requirement(j,i)==null,
                        MapAccess.CanTravel(key,WorldAtlas.Key(j),true,false,false,false));
                }
            }
        }
    }
}
