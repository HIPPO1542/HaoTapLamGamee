using System;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Combat
{
    /// <summary>Chữ nổi trong trận (hồi máu, thiếu KI...). Giao diện nghe sự kiện này rồi vẽ.</summary>
    [NoAutoStaticsCleanup]
    public static class CombatText
    {
        public static readonly Color Heal = UI.GameUiTheme.Jade;
        public static readonly Color Ki = UI.GameUiTheme.Ivory;
        public static readonly Color Notice = UI.GameUiTheme.Gold;

        public static event Action<Vector3, string, Color> Shown;

        public static void Show(Vector3 position, string text, Color color) => Shown?.Invoke(position, text, color);
    }
}
