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
                    Name = "Mai", Element = element, Map = map, Step = Lesson.Complete, Tl = 1_000_000
                }, false);
                float until = Time.realtimeSinceStartup + 15;
                while (screen && Time.realtimeSinceStartup < until) yield return null;
                yield return null;
                yield return null;
                var depth = Object.FindAnyObjectByType<MapDepth>();
                Assert.IsTrue(depth, map);
                Assert.AreEqual(map, depth.gameObject.scene.name);
                Assert.IsNull(depth.transform.Find("Tiền cảnh"));
                Assert.IsNull(depth.transform.Find("Sườn xa"));
                var shadow = depth.transform.Find("Bóng chân");
                Assert.IsTrue(shadow);
                Assert.IsEmpty(shadow.GetComponentsInChildren<Collider2D>());
                var sky = depth.transform.Find(map == "Map_Lang" ? "Toàn cảnh" : "Phong cảnh");
                if (map == "Map_HangSoi") sky = depth.transform.Find("Parallax/L1_Troi");
                Assert.IsTrue(sky, map);
                var camera = Camera.main;
                camera.GetComponent<CameraFollow2D>().enabled = false;
                camera.transform.position = new Vector3(1, 4, -10);
                yield return null;
                float x = sky.position.x;
                var terrain = depth.transform.position;
                camera.transform.position += Vector3.right * 2;
                yield return null;
                Assert.That(sky.position.x - x, Is.InRange(1.5f, 2.01f), map);
                Assert.AreEqual(terrain, depth.transform.position);
            }
        }
    }
}
