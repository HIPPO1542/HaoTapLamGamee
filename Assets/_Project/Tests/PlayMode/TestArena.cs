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
            // Tách chỉ số thử tự động khỏi chế độ F6 và hồi KI của người chơi.
            UnityEditor.SessionState.SetBool("MaPhap.TestArena.Active", true);
            UnityEditor.EditorApplication.playModeStateChanged -= ResetPreview;
            UnityEditor.EditorApplication.playModeStateChanged += ResetPreview;
            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(Path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            return SceneManager.LoadSceneAsync("Map_PhongThu", LoadSceneMode.Single);
#endif
        }
#if UNITY_EDITOR
        private static void ResetPreview(UnityEditor.PlayModeStateChange state)
        {
            if (state != UnityEditor.PlayModeStateChange.ExitingPlayMode) return;
            UnityEditor.SessionState.EraseBool("MaPhap.TestArena.Active");
            UnityEditor.EditorApplication.playModeStateChanged -= ResetPreview;
        }
#endif
    }
}
