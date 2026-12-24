using System;
using System.Text;
using MaPhap.Elements;
using MaPhap.Stats;
using UnityEngine;

namespace MaPhap.Core
{
    public enum Lesson { Elder, Inspect, Collect, Mentor, Practice, Valve, Graduate, Harvest, Report, Hunt, Return, Complete }

    [Serializable]
    public sealed class OriginProfile
    {
#if UNITY_EDITOR
        public bool IsTrial { get; internal set; }
#else
        public bool IsTrial => false;
#endif
        public string Name;
        public ElementType Element;
        // 0 là quê mặc định của các bản lưu cũ. 1–5 là làng vừa ghé.
        public int LastVillage;
        public int Zone = 1;
        public HuntProgress Hunting = new HuntProgress();
        public HuntProgress Pass => Hunting ??= new HuntProgress();
        public bool AtStation;
        // Lesson.Complete chỉ xác nhận trả MQ-02. Quyền qua cổng do bước trả MQ-06 cấp.
        public bool Mq06TurnedIn;
        public OriginCampaign Campaign = new OriginCampaign();
        public OriginCampaign Quests => Campaign ??= new OriginCampaign();
        public bool CanEnterClusterTwo => Step == Lesson.Complete && Mq06TurnedIn;
        public ElementType Local => LastVillage is >= 1 and <= 5 ? (ElementType)(LastVillage - 1) : Element;
        public OriginBag Bag = new OriginBag();
        public OriginBag Inventory => Bag ??= new OriginBag();
        public long CombatUntil, PotionEnd, NextPotion;
        public Lesson Step;
        public int[] Hits = new int[3];
        public int Scorpions, Wolves, Crystals, Fruits, StoredFruit, Potions;
        public int Ripe = 1;
        public long GrowthFrom, CanEatAt;
        public bool Harvested;
        public string Map = "Map_Lang";
        public string[] OpenedChests = Array.Empty<string>();
        public StatSettings Base = StatSettings.Default;
        public long Hp = -1, Ki, Gold, Tl, Tn;

        public static string CleanName(string candidate)
        {
            string name = (candidate ?? "").Normalize(NormalizationForm.FormC).Trim();
            if (name.Length < 2 || name.Length > 16 || name.Contains("  ")) return null;
            foreach (char c in name)
                if (!char.IsLetterOrDigit(c) && c != ' ') return null;
            return name;
        }

        public int OpenSlots => IsTrial ? 8 : Step != Lesson.Complete ? (Step >= Lesson.Harvest ? 2 : 1) :
            Mq06TurnedIn || Quests.Stage >= Chapter.Road ? 5 : Quests.Stage == Chapter.Forge ? 4 : 3;

        public bool Advance(Lesson expected)
        {
            if (Step != expected) return false;
            switch (Step)
            {
                case Lesson.Elder: case Lesson.Inspect: case Lesson.Collect: case Lesson.Mentor:
                case Lesson.Valve: case Lesson.Graduate: case Lesson.Report: case Lesson.Return:
                    Step++;
                    if (Step == Lesson.Harvest && Harvested) Step = Lesson.Report;
                    return true;
                default: return false;
            }
        }

        public int NextPost(VillageLore lore)
        {
            for (int i = 0; i < lore.Goals.Length; ++i)
                if (Hits[i] < lore.Goals[i]) return i;
            return -1;
        }

        public bool Strike(VillageLore lore, int index, bool valid)
        {
            if (!valid || Step != Lesson.Practice || index < 0 || index >= lore.Goals.Length ||
                Hits[index] >= lore.Goals[index] || Element == ElementType.Tho && index != NextPost(lore)) return false;
            Hits[index]++;
            if (NextPost(lore) < 0) Step = Element == ElementType.Moc ? Lesson.Valve : Lesson.Graduate;
            return true;
        }

        public bool CountKill(bool scorpion, OriginSettings data)
        {
            if (Step != Lesson.Hunt) return false;
            if (scorpion) Scorpions = Math.Min(Scorpions + 1, data.ScorpionGoal);
            else Wolves = Math.Min(Wolves + 1, data.WolfGoal);
            if (Scorpions >= data.ScorpionGoal && Wolves >= data.WolfGoal) Step = Lesson.Return;
            return true;
        }

        public void Grow(long now, OriginSettings data)
        {
            long ticks = (now - GrowthFrom) / data.HarvestSeconds;
            if (ticks <= 0 || Ripe >= data.Capacity) return;
            Ripe = (int)Math.Min(data.Capacity, Ripe + ticks);
            GrowthFrom += ticks * data.HarvestSeconds;
        }

        public int Harvest(long now, OriginSettings data)
        {
            Grow(now, data);
            if (Fruits == 0 && Inventory.Used(this) >= Inventory.Size) return 0;
            int count = Math.Min(Ripe, 99 - Fruits);
            if (count <= 0) return 0;
            if (Ripe == data.Capacity) GrowthFrom = now;
            Ripe -= count;
            Fruits += count;
            Harvested = true;
            if (Step == Lesson.Harvest) Step = Lesson.Report;
            return count;
        }

        public static string Key(ElementType type) => "MaPhap.Origin.v1." + (int)type;

        public static OriginProfile Load(ElementType type)
        {
            string json = PlayerPrefs.GetString(Key(type), "");
            if (string.IsNullOrEmpty(json)) return null;
            var profile = JsonUtility.FromJson<OriginProfile>(json);
            if (profile == null || profile.Element != type || CleanName(profile.Name) == null ||
                profile.Hits == null || profile.Hits.Length != 3) throw new FormatException("Dữ liệu nhân vật không hợp lệ.");
            return profile;
        }

        public void Save()
        {
            if (IsTrial) return;
            PlayerPrefs.SetString(Key(Element), JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }
    }
}
