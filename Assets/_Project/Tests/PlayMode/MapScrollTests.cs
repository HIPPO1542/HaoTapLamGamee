using System.Collections;
using MaPhap.Core;
using MaPhap.Elements;
using MaPhap.UI;
using MaPhap.World;
using MaPhap.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace MaPhap.Tests
{
    public class MapScrollTests
    {
        private static void CheckMaterial(SpriteRenderer image)
        {
            Assert.IsNotNull(image.sharedMaterial, image.name);
            Assert.AreEqual("MaPhap/SceneBreeze", image.sharedMaterial.shader.name, image.name);
            Assert.IsTrue(image.sharedMaterial.IsKeywordEnabled("STILL_SPRITE"), image.name);
        }

        [UnityTest]
        public IEnumerator PracticeRoomAndPlayerAcrossGates()
        {
            yield return TestArena.Load();
            yield return null;
            CheckMaterial(GameObject.Find("Ground").GetComponent<SpriteRenderer>());
            var player = Object.FindAnyObjectByType<PlayerMotor2D>();
            var visual = player.transform.Find("Visual").GetComponent<SpriteRenderer>();
            CheckMaterial(visual);
            player.GetComponent<MaPhap.Stats.CharacterStatsComponent>().Stats.GainTinh(1_000_000);
            foreach (string map in new[] { "Map_BiaRung", "Map_HangSoi", "Map_TanTich" })
            {
                Assert.IsTrue(MapTravel.Go(player, map));
                float until = Time.realtimeSinceStartup + 15;
                while (MapTravel.Busy && Time.realtimeSinceStartup < until) yield return null;
                Assert.AreEqual(map, SceneManager.GetActiveScene().name);
                CheckMaterial(visual);
            }
        }

        [UnityTest]
        public IEnumerator NpcSamplingFollowsAnimationFrames()
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var screen = Object.FindAnyObjectByType<OriginScreen>();
            screen.StartSession(new OriginProfile { Name="Linh", Element=ElementType.Moc }, false);
            float until = Time.realtimeSinceStartup + 15;
            while (screen && Time.realtimeSinceStartup < until) yield return null;
            yield return null;
            var image = Object.FindAnyObjectByType<NpcIdle>().GetComponent<SpriteRenderer>();
            var first = image.sprite;
            var block = new MaterialPropertyBlock();
            for (int frame = 0; frame < 16; frame++)
            {
                CheckMaterial(image);
                var uv = UnityEngine.Sprites.DataUtility.GetOuterUV(image.sprite);
                image.GetPropertyBlock(block);
                Vector4 actual = block.GetVector("_Area");
                Assert.Less(Vector4.Distance(new Vector4(uv.x, uv.y, uv.z - uv.x, uv.w - uv.y), actual), 0.0001f);
                if (first != image.sprite) yield break;
                yield return new WaitForSeconds(0.1f);
            }
            Assert.Fail("NPC chưa chuyển tư thế");
        }
    }
}
