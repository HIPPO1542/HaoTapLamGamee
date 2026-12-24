using System;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace MaPhap.Combat
{
    /// <summary>Chữ nổi trong trận (hồi máu, thiếu KI...). Giao diện nghe sự kiện này rồi vẽ.</summary>
    [NoAutoStaticsCleanup]
    public static class CombatText
    {
        public static readonly Color Heal = new Color(0.45f, 1f, 0.45f);
        public static readonly Color Ki = new Color(0.45f, 0.8f, 1f);
        public static readonly Color Notice = new Color(1f, 0.9f, 0.6f);

        public static event Action<Vector3, string, Color> Shown;

        public static void Show(Vector3 position, string text, Color color) => Shown?.Invoke(position, text, color);
    }
}
