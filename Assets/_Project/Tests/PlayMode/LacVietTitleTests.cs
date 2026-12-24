using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MaPhap.Tests
{
    public class LacVietTitleTests
    {
        [UnityTest]
        public IEnumerator TitleNavigationPreservesSlots()
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            Button Find(string id) => Object.FindObjectsByType<Button>().Single(b => b.name == id);
            var play = Find("Play");
            Assert.AreEqual(Image.Type.Sliced, play.image.type);
            foreach (var sprite in new[] {play.image.sprite, play.spriteState.highlightedSprite,
                         play.spriteState.pressedSprite})
            {
                Assert.IsNotNull(sprite);
                Assert.AreEqual(FilterMode.Point, sprite.texture.filterMode);
                Assert.Greater(sprite.border.x, 0);
            }
            Find("ChooseAccount").onClick.Invoke();
            Assert.IsTrue(Find("Begin").isActiveAndEnabled);
            var field = Object.FindAnyObjectByType<InputField>();
            string original = field.text;
            Find("BackChọn quê hương").onClick.Invoke();
            Find("Settings").onClick.Invoke();
            Assert.IsTrue(Find("Detail").isActiveAndEnabled);
            Find("BackCài Đặt").onClick.Invoke();
            Find("Exit").onClick.Invoke();
            Find("BackThoát trò chơi?").onClick.Invoke();
            Find("ChooseAccount").onClick.Invoke();
            Assert.AreEqual(original, field.text);
            Find("BackChọn quê hương").onClick.Invoke();
            Assert.IsTrue(play.isActiveAndEnabled);
        }
    }
}
