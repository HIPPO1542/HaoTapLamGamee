using System.Collections;
using MaPhap.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace MaPhap.Tests
{
    public class GameUiThemeTests
    {
        [Test]
        public void VietnameseFontsContainAllPrecomposedLetters()
        {
            foreach (var face in new[] { GameUiTheme.Bold,GameUiTheme.Regular,GameUiTheme.Display })
            {
                Assert.IsNotNull(face);
                Assert.AreNotEqual("LegacyRuntime",face.name);
                foreach (char c in "ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúýĂăĐđĨĩŨũƠơƯư")
                    Assert.IsTrue(face.HasCharacter(c),face.name+" "+c);
                for (char c='Ạ'; c<='ỹ'; ++c)
                    Assert.IsTrue(face.HasCharacter(c),face.name+" "+c);
            }
            foreach (char c in "₫•–→—›…−▼↓←“”")
            {
                Assert.IsTrue(GameUiTheme.Bold.HasCharacter(c),c.ToString());
                Assert.IsTrue(GameUiTheme.Regular.HasCharacter(c),c.ToString());
            }
        }

        [UnityTest]
        public IEnumerator TitleAndAccountUseWarmType()
        {
            yield return SceneManager.LoadSceneAsync("Map_KhoiDau");
            yield return null;
            var title = GameObject.Find("Chọn nhân vật");
            var play = title.transform.Find("Title/Play").GetComponentInChildren<Text>();
            Assert.AreSame(GameUiTheme.Bold,play.font);
            Assert.AreEqual(new Vector2(1,-1),play.GetComponent<Shadow>().effectDistance);
            title.transform.Find("Title/ChooseAccount").GetComponent<Button>().onClick.Invoke();
            var field = title.GetComponentInChildren<InputField>().textComponent;
            Assert.AreEqual((Color)GameUiTheme.Ink,field.color);
            Assert.IsFalse(field.GetComponent<Shadow>());
            Assert.AreSame(GameUiTheme.Display,title.transform.Find("Chọn quê hương").GetComponentInChildren<Text>().font);
        }
    }
}
