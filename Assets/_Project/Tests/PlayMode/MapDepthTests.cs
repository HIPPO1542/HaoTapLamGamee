using System.Collections;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.UI;
using MaPhap.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    public class MapDepthTests
    {
        [UnityTest, Timeout(120000)]
        public IEnumerator LayersRespectCameraAndTerrain([Values] ElementType element)
        {
            foreach (string map in new[] { "Map_Nha", "Map_Lang", "Map_CanhDong", "Map_BiaRung",
                         "Map_DuongMon", "Map_HangSoi", "Map_TanTich" })
            {
                yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
                yield return null;
                var screen = Object.FindAnyObjectByType<OriginScreen>();
                screen.StartSession(new OriginProfile
                {
                    Name = "Mai", Element = element, Map = map, Step = Lesson.Complete
                }, false);
                float until = Time.realtimeSinceStartup + 15;
                while (screen && Time.realtimeSinceStartup < until) yield return null;
                yield return null;
                yield return null;
                var depth = Object.FindAnyObjectByType<MapDepth>();
                Assert.IsTrue(depth, map);
                Assert.AreEqual(map, depth.gameObject.scene.name);
                var near = depth.transform.Find("Tiền cảnh");
                var mid = depth.transform.Find("Sườn xa");
                Assert.IsTrue(near);
                Assert.IsEmpty(near.GetComponentsInChildren<Collider2D>());
                Assert.AreEqual(map != "Map_HangSoi", mid != null);
                var camera = Camera.main;
                camera.GetComponent<CameraFollow2D>().enabled = false;
                camera.transform.position = new Vector3(1, 4, -10);
                yield return null;
                float x = near.position.x;
                float ridge = mid ? mid.position.x : 0;
                var terrain = depth.transform.position;
                camera.transform.position += Vector3.right * 2;
                yield return null;
                Assert.Less(near.position.x, x);
                if (mid)
                {
                    Assert.That(mid.position.x - ridge, Is.InRange(.1f, 1.9f));
                    Assert.AreSame(near.GetComponentInChildren<SpriteRenderer>().sprite.texture,
                        mid.GetComponentInChildren<SpriteRenderer>().sprite.texture);
                }
                Assert.AreEqual(terrain, depth.transform.position);
            }
        }
    }
}
