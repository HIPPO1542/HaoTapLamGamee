using UnityEngine;

namespace MaPhap.Core
{
    // Chỉ ảnh hưởng phần hình, không đổi số mục tiêu, thời gian hay sát thương.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class CombatDetail
    {
        private const string Key = "display.combatDetail";
        private static int _level = -1;
        internal static int Level
        {
            get
            {
                if (_level < 0)
                {
                    bool integrated = SystemInfo.graphicsDeviceVendorID == 0x8086;
                    int initial = integrated || SystemInfo.systemMemorySize <= 4096 ? 0 : 1;
                    _level = Mathf.Clamp(PlayerPrefs.GetInt(Key, initial), 0, 2);
                }
                return _level;
            }
        }

        internal static bool Low => Level == 0;
        internal static string Label => Level switch { 0 => "Thấp", 1 => "Vừa", _ => "Cao" };
        internal static event System.Action Changed;
        internal static void Next()
        {
            _level = (Level + 1) % 3;
            PlayerPrefs.SetInt(Key, _level);
            Changed?.Invoke();
        }
    }
}
