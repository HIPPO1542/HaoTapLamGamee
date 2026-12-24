using System.Linq;
using MaPhap.Editor;
using MaPhap.World;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MaPhap.Tests
{
    public class AtlasSceneTests
    {
        [Test]
        public void EachSceneLinksItsMapAndStaysOutsideBuild()
        {
            for (int i=WorldAtlas.First; i<=WorldAtlas.Last; ++i)
            {
                string path = AtlasScenes.PathFor(i);
                Assert.IsFalse(EditorBuildSettings.scenes.Any(s=>s.path==path),path);
                var scene = EditorSceneManager.OpenPreviewScene(path);
                try
                {
                    var roots = scene.GetRootGameObjects();
                    var map = roots.Single(r=>r.GetComponent<RegionalMap>());
                    Assert.AreEqual(PrefabInstanceStatus.Connected,PrefabUtility.GetPrefabInstanceStatus(map),path);
                    Assert.AreEqual($"Assets/_Project/Prefabs/Resources/Atlas/{i}.prefab",
                        PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(map),path);
                    Assert.AreEqual(3,map.transform.Find("AtlasLayers").childCount,path);
                    Assert.IsTrue(roots.Single(r=>r.GetComponent<Camera>()).GetComponent<Camera>().orthographic,path);
                    Assert.IsTrue(roots.Any(r=>r.name=="Global Light 2D"),path);
                    Assert.IsNotEmpty(map.GetComponentsInChildren<MapExit>(true),path);
                }
                finally { EditorSceneManager.ClosePreviewScene(scene); }
            }
        }
    }
}
