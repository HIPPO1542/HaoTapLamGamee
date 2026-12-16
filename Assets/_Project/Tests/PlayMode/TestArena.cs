using UnityEngine;
using UnityEngine.SceneManagement;

namespace MaPhap.Tests
{
    /// <summary>Phòng thử phẳng, tách khỏi map thật. Không nằm trong Build Settings.</summary>
    public static class TestArena
    {
        private const string Path = "Assets/_Project/Tests/Scenes/Map_PhongThu.unity";

        public static AsyncOperation Load()
        {
#if UNITY_EDITOR
            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(Path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            return SceneManager.LoadSceneAsync("Map_PhongThu", LoadSceneMode.Single);
#endif
        }
    }
}
