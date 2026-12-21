using System;
using MaPhap.Enemies;

namespace MaPhap.Core
{
    // Giá trị 0 cho phép hồ sơ đã qua MQ-02 trước đây tiếp tục thẳng vào MQ-03.
    public enum Chapter { Forest, Forge, Road, Den, Finished }
    public enum Bridge { Samples, Caravan, Pipe, Finished }

    [Serializable]
    public sealed class OriginCampaign
    {
        public Chapter Stage;
        public int Forest, Road, Elites;
        public bool Accepted, Boss, Capsule;
        public int Stones, Retry, IssuedMask;
        public Bridge Side;
        public int Marks, Posts, Guards;
        public bool Defending;

        public int Fangs(OriginSettings data) => Forest / data.FangInterval;
        public bool FailedPractice;
        public bool Retrying => Stage == Chapter.Forge && FailedPractice && Stones == 0;
        public bool SideOpen => Stage >= Chapter.Den && Side != Bridge.Finished;
        public bool SideReady => SideOpen && Side switch
        {
            Bridge.Samples => Marks == 7,
            Bridge.Caravan => Posts == 3,
            Bridge.Pipe => Marks == 3,
            _ => false
        };

        public bool Ready(OriginBag bag, OriginSettings data) => Stage switch
        {
            Chapter.Forest => Forest >= data.ForestGoal,
            Chapter.Forge => bag.ReadyForForge,
            Chapter.Road => Road >= data.RoadGoal,
            Chapter.Den => Accepted && Boss && Elites >= data.EliteGoal,
            _ => false
        };

        public bool AcceptDen(long tl, OriginSettings data)
        {
            if (Stage != Chapter.Den || Accepted || tl < data.DenThreshold) return false;
            Accepted = true;
            return true;
        }

        // Chỉ gọi cho một lần chết đã xác nhận có đóng góp trên tuyến quê.
        public bool Record(string map, EnemyDefinition victim, OriginSettings.Hunt targets, OriginSettings data)
        {
            if (map == "Map_BiaRung" && victim == targets.forest)
            {
                if (Stage == Chapter.Forest && Forest < data.ForestGoal) Forest++;
                else if (Retrying)
                {
                    if (++Retry == data.RetryGoal) { Retry = 0; Stones = data.PracticeStones; }
                }
                else return false;
                return true;
            }
            if (map == "Map_DuongMon" && victim == targets.road)
            {
                if (Stage == Chapter.Road && Road < data.RoadGoal) Road++;
                else if (SideOpen && Side == Bridge.Caravan && Defending)
                {
                    if (++Guards == data.GuardGoal) { Guards = 0; Posts++; Defending = false; }
                }
                else return false;
                return true;
            }
            if (map != "Map_HangSoi" || Stage != Chapter.Den || !Accepted) return false;
            if (victim == targets.elite && Elites < data.EliteGoal) Elites++;
            else if (victim == targets.boss && !Boss) Boss = true;
            else return false;
            return true;
        }

        public bool Inspect(int index)
        {
            if (!SideOpen || SideReady || index < 0 || index >= (Side == Bridge.Pipe ? 2 : 3)) return false;
            if (Side == Bridge.Caravan)
            {
                if (Defending || index != Posts) return false;
                Defending = true;
            }
            else
            {
                int bit = 1 << index;
                if ((Marks & bit) != 0) return false;
                Marks |= bit;
            }
            return true;
        }

        public int ReportSide(long tl, OriginSettings data)
        {
            if (!SideReady || tl < data.BridgeThreshold(Side)) return 0;
            int reward = data.BridgeTinh(Side);
            Marks = 0;
            Side++;
            return reward;
        }

        public string Outfit(OriginProfile player, OriginSettings data)
        {
            if (Stage != Chapter.Forge || !OriginBag.Served(player)) return "Hãy tới lò quê khi làm MQ-04.";
            var bag = player.Inventory;
            int budget = data.PracticeBudget;
            for (int slot = 0; slot < 4; slot++)
            {
                int id = OriginBag.GearId(player.Element,slot);
                if ((IssuedMask & (1 << slot)) != 0) budget -= data.Price(id);
            }
            for (int slot = 0; slot < 4; slot++)
            {
                if (bag.Worn[slot]) continue;
                int id = OriginBag.GearId(player.Element,slot);
                if (bag.Counts[id] > 0) { bag.Change(player,id,true); continue; }
                int bit = 1 << slot;
                if ((IssuedMask & bit) == 0)
                {
                    if (budget < data.Price(id)) return "Đã hết hạn mức phiếu thực hành.";
                    budget -= data.Price(id);
                    IssuedMask |= bit;
                }
                // Nếu món khóa mất, cấp lại đúng ô đó ở +0. Rương Nhà hiện chỉ cất Linh Đan.
                bag.BoundMask |= bit;
                bag.UpgradedMask &= ~bit;
                bag.StoredMask &= ~bit;
                bag.Worn[slot] = true;
            }
            return bag.ReadyForForge ? "Đủ điều kiện. Về báo Đạo Sư." : "Đã mặc đủ bộ. Chọn găng hoặc giày để rèn.";
        }

        public string Practice(OriginProfile player, OriginSettings data, int slot, int roll)
        {
            var bag = player.Inventory;
            if (Stage != Chapter.Forge || !OriginBag.Served(player) || slot is not (2 or 3))
                return "Chỉ rèn găng hoặc giày tại lò quê trong MQ-04.";
            if (bag.ReadyForForge || (bag.UpgradedMask & 15) != 0) return "Đã có món +1. Mặc đủ bộ rồi báo Đạo Sư.";
            if (!bag.Worn[slot] || (bag.StoredMask & (1 << slot)) != 0) return "Hãy mặc món thực hành trước.";
            if (Stones < data.PracticeStones) return $"Về Bìa Rừng hạ thêm {data.RetryGoal-Retry} con để nhận lại đá và phí.";
            Stones -= data.PracticeStones;
            FailedPractice = roll >= data.PracticeChance;
            if (FailedPractice) return $"Rèn trượt, món đồ vẫn +0. Hạ {data.RetryGoal} con ở Bìa Rừng để thử lại.";
            bag.UpgradedMask |= 1 << slot;
            return OriginBag.Name(OriginBag.GearId(player.Element,slot)) + " đã lên +1!";
        }

        // Vật chứng, phiếu và viên nang nằm trong sổ riêng, không chiếm ô hành trang.
        public bool Report(OriginProfile player, OriginSettings data)
        {
            var bag = player.Inventory;
            if (player.Step != Lesson.Complete || !OriginBag.Served(player) || !Ready(bag,data)) return false;
            switch (Stage)
            {
                case Chapter.Forest: Stones = data.PracticeStones; break;
                case Chapter.Forge:
                    if (!bag.Fits(player,22)) return false;
                    bag.Counts[22]++;
                    player.Crystals++;
                    Stones = Retry = IssuedMask = 0;
                    FailedPractice = false;
                    break;
                case Chapter.Road: Capsule = true; break;
                case Chapter.Den:
                    player.Crystals++;
                    player.Mq06TurnedIn = true;
                    break;
            }
            Stage++;
            return true;
        }

        public bool UseCapsule(OriginProfile player, int stone)
        {
            if (!Capsule) return false;
            var bag = player.Inventory;
            if (bag.Size < OriginBag.Maximum) bag.AdditionalSlots += 5;
            else
            {
                if (stone < OriginBag.BoundArmor || stone > OriginBag.BoundOrb || !bag.Fits(player,stone)) return false;
                bag.BoundStones[stone-OriginBag.BoundArmor]++;
            }
            Capsule = false;
            return true;
        }
    }
}
