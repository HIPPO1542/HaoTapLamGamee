using MaPhap.Skills;
using MaPhap.Stats;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MaPhap.Editor
{
    /// <summary>Lệnh hỗ trợ chơi thử, chỉ có trong Unity Editor khi đang Play. Không thuộc game.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class PlaytestMenu
    {
        private const string GainPath = "MaPhap/Chơi thử/Thêm 10 triệu Tinh Lực + Tinh Năng";
        private const string RestorePath = "MaPhap/Chơi thử/Hồi đầy HP và KI (phím F8)";

        [InitializeOnLoadMethod]
        private static void ListenKey()
        {
            EditorApplication.update -= CheckKey;
            EditorApplication.update += CheckKey;
        }

        private static int _keyFrame;

        private static void CheckKey()
        {
            if (!Application.isPlaying || Time.frameCount == _keyFrame) return;
            _keyFrame = Time.frameCount;
            if (Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame) Restore();
        }

        private static CharacterStats Player()
        {
            var skill = Object.FindAnyObjectByType<MeleeStrikeSkill>();
            return skill != null ? skill.GetComponent<CharacterStatsComponent>().Stats : null;
        }

        [MenuItem(GainPath)]
        private static void Gain() => Player()?.GainTinh(10_000_000);

        [MenuItem(RestorePath)]
        private static void Restore() => Player()?.RestoreAll();

        [MenuItem(GainPath, true)]
        [MenuItem(RestorePath, true)]
        private static bool OnlyWhenPlaying() => Application.isPlaying;
    }
}