using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MaPhap.Editor
{
    /// <summary>
    /// Giữ cho bản chơi thử luôn đúng: đang Play thì không nạp code mới (tránh lỗi đỏ hàng loạt),
    /// và scene trên đĩa vừa đổi thì mở lại trước khi Play (tránh chơi nhầm scene cũ trong bộ nhớ).
    /// </summary>
    [InitializeOnLoad]
    public static class PlayGuard
    {
        private const string LockedKey = "MaPhap.PlayGuard.Locked", StampKey = "MaPhap.PlayGuard.Stamp.";

        static PlayGuard()
        {
            if (Application.isBatchMode && !System.Environment.CommandLine.Contains("-testPlayGuard")) return;
            EditorApplication.playModeStateChanged += OnPlayMode;
            EditorSceneManager.sceneOpened += (scene, _) => Remember(scene);
            EditorSceneManager.sceneSaved += Remember;
            EditorApplication.projectChanged += () => ReloadIfStale();
            EditorApplication.delayCall += () => ReloadIfStale();
        }

        private static string DiskStamp(string path) => File.Exists(path) ? File.GetLastWriteTimeUtc(path).Ticks.ToString() : "";

        private static void Remember(Scene scene)
        {
            if (!string.IsNullOrEmpty(scene.path)) SessionState.SetString(StampKey + scene.path, DiskStamp(scene.path));
        }

        /// <summary>Mở lại scene nếu file trên đĩa mới hơn bản đang mở. Scene đang sửa dở thì hỏi trước.</summary>
        public static bool ReloadIfStale()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode && EditorApplication.isPlaying) return false;
            Scene scene = SceneManager.GetActiveScene();
            if (SceneManager.sceneCount != 1 || !scene.path.StartsWith("Assets/_Project/") || !File.Exists(scene.path)) return false;
            if (SessionState.GetString(StampKey + scene.path, "") == DiskStamp(scene.path)) return false;
            if (scene.isDirty && !Application.isBatchMode && !EditorUtility.DisplayDialog("Scene có bản mới",
                    $"{scene.name} trên đĩa vừa được cập nhật, còn bản đang mở có chỉnh sửa chưa lưu.", "Mở bản mới (bỏ chỉnh sửa)", "Giữ bản đang mở"))
            {
                Remember(scene); // đã chọn giữ thì không hỏi lại
                return false;
            }
            Scene opened = EditorSceneManager.OpenScene(scene.path, OpenSceneMode.Single);
            Debug.Log($"[MaPhap] Đã mở lại {opened.name} bản mới nhất.");
            return true;
        }

        private static void OnPlayMode(PlayModeStateChange change)
        {
            switch (change)
            {
                case PlayModeStateChange.EnteredPlayMode:
                    if (SessionState.GetBool(LockedKey, false)) return;
                    SessionState.SetBool(LockedKey, true);
                    AssetDatabase.DisallowAutoRefresh();
                    EditorApplication.LockReloadAssemblies();
                    break;
                case PlayModeStateChange.EnteredEditMode:
                    if (!SessionState.GetBool(LockedKey, false)) return;
                    SessionState.SetBool(LockedKey, false);
                    EditorApplication.UnlockReloadAssemblies();
                    AssetDatabase.AllowAutoRefresh();
                    AssetDatabase.Refresh();
                    EditorApplication.delayCall += () => ReloadIfStale();
                    break;
            }
        }
    }
}
