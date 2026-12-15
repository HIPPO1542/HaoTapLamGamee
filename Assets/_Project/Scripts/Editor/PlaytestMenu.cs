using MaPhap.Skills;
using MaPhap.Stats;
using UnityEditor;
using UnityEngine;

namespace MaPhap.Editor
{
    /// <summary>Lệnh hỗ trợ chơi thử, chỉ có trong Unity Editor khi đang Play. Không thuộc game.</summary>
    public static class PlaytestMenu
    {
        private const string GainPath = "MaPhap/Chơi thử/Thêm 10 triệu Tinh Lực + Tinh Năng";
        private const string RestorePath = "MaPhap/Chơi thử/Hồi đầy HP và KI";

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