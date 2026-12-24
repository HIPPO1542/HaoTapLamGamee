using System;
using MaPhap.Core;
using UnityEngine;

namespace MaPhap.World
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class HiddenMaps
    {
        [Serializable]
        internal sealed class Table
        {
            public MapDefinition[] maps = Array.Empty<MapDefinition>();
            public int zoneCapacity = 0;
            public int[] worldBossHours = Array.Empty<int>();
            public int huntMinutes = 0;
            public int seed = 0, petGrowthHits = 0, zones = 0, limit = 0, lifetime = 0, recover = 0, trigger = 0, rearm = 0, nightStart = 0, nightMinutes = 0, nightInterval = 0, nightCount = 0, petRespawnSeconds = 0;
            public Form[] forms = Array.Empty<Form>();
            public Loot elite = new Loot(), leader = new Loot();
        }

        [Serializable]
        public sealed class Form
        {
            public string name;
            public int template, contract;
            public long hp, attack, armor; public bool young;
        }

        [Serializable]
        public sealed class Loot
        {
            public int minGold;
            public float respawn, upgrade, gem, gear, hammer, guard;
        }

        private static Table _table;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => _table = null;

        internal static Table Data
        {
            get
            {
                if (_table != null) return _table;
                var data = Resources.Load<TextAsset>("HiddenMaps");
                var table = JsonUtility.FromJson<Table>(data.text);
                foreach (var row in table.maps) row.Validate();
                if (table.forms.Length != 9 || table.forms[2].contract != OriginBag.AwakenedContract ||
                    table.forms[0].contract != 0 || table.forms[1].contract != 0 || Array.Exists(table.forms, f => f.hp < 1 || f.attack < 1) ||
                    table.petGrowthHits < 1 || table.lifetime < 1 || table.zones < 1 || table.nightInterval < 1 || table.petRespawnSeconds < 1 ||
                    table.zoneCapacity < 1 || table.huntMinutes is < 1 or > 60 || table.worldBossHours.Length == 0 ||
                    Array.Exists(table.worldBossHours, h => h < 0 || h > 23) ||
                    table.elite.respawn <= 0 || table.leader.respawn <= 0)
                    throw new InvalidOperationException("Thiếu cấu hình khu hoặc hồi sinh");
                return _table = table;
            }
        }

        public static Loot Drops(bool leader) => leader ? Data.leader : Data.elite;
        public static int[] WorldBossHours => Data.worldBossHours;
        public static int HuntMinutes => Data.huntMinutes;
        public static Form[] Forms => Data.forms;
        public static int GrowthHits => Data.petGrowthHits;
        public static int Zones => Data.zones;
        public static int Respawn => Data.petRespawnSeconds;
        public static int Seed => Data.seed;
        public static int ZoneCapacity => Data.zoneCapacity;

        public static MapDefinition Find(string map)
        {
            foreach (var row in Data.maps)
                if (row.key == map && row.isHiddenMap) return row;
            return null;
        }

        // Xét khi vào hoặc nối lại phiên, không đẩy người đang đánh ra giữa trận.
        public static string Denial(string map, long tinh, int occupants = 0, OriginProfile profile = null)
        {
            var rule = Find(map);
            if (rule == null || profile?.IsTrial == true) return Server.World.MapAccess.HasSpace(occupants, ZoneCapacity) ? null : "Khu đã đầy.";
            if (tinh > rule.maxPower && profile != null && !profile.Pass.Allows(map,profile.Local,profile.Element))
            {
                if(map=="Map_W12" && tinh>=200000000 && !profile.Pass.Reported)
                    return profile.Pass.Ready ? "Đã xong trong động. Về gặp Trình Khải." : "Vượt 150 triệu TL. Nhận MQ-12 ở Thác Bạc.";
                return $"Vượt trần {rule.maxPower:N0} TL.";
            }
            if (!Server.World.MapAccess.Unlocked(rule, tinh, profile != null && profile.Pass.Allows(map,profile.Local,profile.Element)))
                return $"Khu ẩn yêu cầu từ {rule.minPower:N0} đến {rule.maxPower:N0} TL. Bạn có {tinh:N0} TL.";
            return Server.World.MapAccess.HasSpace(occupants, ZoneCapacity) ? null : "Khu đã đầy. Hãy chọn khu khác.";
        }
    }
}
