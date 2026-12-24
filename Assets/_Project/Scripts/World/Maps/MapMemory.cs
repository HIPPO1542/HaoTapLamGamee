using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace MaPhap.World
{
    /// <summary>Rương theo nhân vật. Giờ boss hồi sinh theo địa điểm trong phiên chơi.</summary>
    [NoAutoStaticsCleanup]
    public static class MapMemory
    {
        private static readonly HashSet<string> OpenedChests = new HashSet<string>();
        private static readonly Dictionary<string, float> LiveTimers = new();
        private static readonly Dictionary<string, float> TrialTimers = new();
        private static Dictionary<string, float> RespawnAt => TrialSession ? TrialTimers : LiveTimers;
        public static bool TrialSession { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            OpenedChests.Clear();
            LiveTimers.Clear();
            TrialTimers.Clear();
            TrialSession = false;
            BossHunt.ResetHunts();
        }

        public static void BeginCharacter(bool trial = false)
        {
            OpenedChests.Clear();
            if (!trial && !TrialSession) return;
            BossHunt.ResetHunts();
            TrialTimers.Clear();
            TrialSession = trial;
        }

        // Gọi trong Start sau khi sceneLoaded đã chọn đúng tuyến, kể cả chuyến sang làng khác.
        public static string Location(GameObject owner)
        {
            var journey = Object.FindAnyObjectByType<OriginJourney>();
            return journey != null && journey.gameObject.scene == owner.scene ? journey.LocationId + (journey.Profile.Zone>1?"/K"+journey.Profile.Zone:"") : owner.scene.name;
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
