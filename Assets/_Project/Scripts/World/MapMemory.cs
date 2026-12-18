using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Những gì phải nhớ khi rời map rồi quay lại trong cùng lần chơi: rương đã mở, giờ Boss hồi sinh. Chưa lưu game.</summary>
    [NoAutoStaticsCleanup]
    public static class MapMemory
    {
        private static readonly HashSet<string> OpenedChests = new HashSet<string>();
        private static readonly Dictionary<string, float> RespawnAt = new Dictionary<string, float>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            OpenedChests.Clear();
            RespawnAt.Clear();
        }

        public static bool IsOpened(string chest) => OpenedChests.Contains(chest);
        public static void MarkOpened(string chest) => OpenedChests.Add(chest);
        public static string[] SnapshotChests()
        {
            var keys = new string[OpenedChests.Count];
            OpenedChests.CopyTo(keys);
            return keys;
        }

        /// <summary>Thời điểm (Time.time) con này sống lại, 0 nếu chưa từng bị hạ.</summary>
        public static float GetRespawn(string key) => RespawnAt.TryGetValue(key, out float at) ? at : 0f;
        public static void SetRespawn(string key, float at) => RespawnAt[key] = at;
    }
}
