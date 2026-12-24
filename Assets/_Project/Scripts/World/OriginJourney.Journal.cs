using MaPhap.Core;
using MaPhap.Elements;
using UnityEngine;
using static MaPhap.UI.NumberFormat;

namespace MaPhap.World
{
    public sealed partial class OriginJourney
    {
        private string DenName => OriginRoute.Name(Profile.Element,"Map_HangSoi");
        private string SideTitle => Q.Side switch
        {
            Bridge.Samples => "MQ-05A   Lần dấu mạch đen",
            Bridge.Caravan => "MQ-05B   Đoàn xe qua dốc",
            Bridge.Pipe => "MQ-05C   Dấu răng trong đá",
            _ => "Đã xong cả ba chặng"
        };
        private bool FollowingSide => Q.SideOpen && (!Q.Accepted && !CanAccept ||
            Q.Stage == Chapter.Finished && (_mark != null || Q.Defending || Q.SideReady));
        private string CampaignTitle => FollowingSide ? SideTitle : Q.Stage switch
        {
            Chapter.Forest => "MQ-03   Bóng Đêm Bìa Rừng",
            Chapter.Forge => "MQ-04   Rèn Đúc Khí Giới",
            Chapter.Road => "MQ-05   Đường Mòn Nguy Hiểm",
            Chapter.Den => "MQ-06   Săn Lùng Đầu Đàn",
            _ => "Cụm 2   Thác Bạc"
        };

        private string Clue => Profile.Element switch
        {
            ElementType.Kim => "Dây chuông tự rung giữa đêm như gọi hồn người chết.",
            ElementType.Moc => "Lá quanh giếng đen thối từ rễ vì thứ nước ngầm tanh.",
            ElementType.Thuy => "Phao trôi ngược dòng kéo theo bùn đen từ lòng đất.",
            ElementType.Hoa => "Tro dưới đáy lò nguội bỗng đỏ rực như máu đông.",
            _ => "Trụ đá nứt toác từ mặt trong như bị thứ gì gõ từ dưới."
        };

        private string Story(Chapter stage) => stage switch
        {
            Chapter.Forest => "Nọc độc bám ngoài nanh! Chúng vừa cắn thứ gì đó rỉ máu đen dưới đất.",
            Chapter.Forge => $"{_homeLore.Smith} gắp ra mạt đồng gỉ trong nanh thú. Mở gấp đường tiếp tế!",
            Chapter.Road => "Bốn thư từ Vân Môn đều chỉ cùng một khắc! Dưới hang có tiếng nước chảy ngược.",
            _ => $"{_homeLore.Mentor} nhìn mẩu ống: “Nó cắn đứt để bảo vệ đàn con... ai vừa nối lại?”"
        };

        private string ExtraReward(Chapter chapter) => chapter switch
        {
            Chapter.Forest => $"Ô 4, phiếu rèn và {Data.PracticeStones} đá khóa",
            Chapter.Forge => "Ô 5, Đá Hộ Thể và 1 Tinh Thạch",
            Chapter.Road => "Viên Nang Không Gian",
            _ => "1 Tinh Thạch và cổng Thác Bạc"
        };

        private string SideGoal
        {
            get
            {
                if (!Q.SideOpen) return "Đã hoàn thành ba chặng.";
                if (Q.SideReady)
                {
                    long left = Data.BridgeThreshold(Q.Side) - Stats.TinhLuc;
                    if (left > 0) return $"Cần thêm {Full(left)} TL để trả chặng.";
                    return Q.Side switch
                    {
                        Bridge.Samples => "Đưa mẫu cho " + _homeLore.Mentor,
                        Bridge.Caravan => "Xác nhận ở bến " + _homeLore.Name,
                        _ => "Gặp Vân Chi tại Trạm Vân Môn"
                    };
                }
                if (_mark != null && !Q.Defending) return $"{_markName} • Nhấn F";
                if (Q.Side == Bridge.Caravan) return Q.Defending
                    ? $"Chốt {Q.Posts+1}/3 • Đường Mòn\n{_targets.road.DisplayName}  {Q.Guards}/{Data.GuardGoal}"
                    : $"Đến chốt {Q.Posts+1}/3 ở Đường Mòn";
                if (Q.Side == Bridge.Pipe) return (Q.Marks & 1) == 0 ? "Xem khe nứt ở Đường Mòn" : "Kiểm tra cửa " + DenName;
                return (Q.Marks & 1) == 0 ? "Đo cọc ao ở Cánh Đồng" :
                    (Q.Marks & 2) == 0 ? "Đo cọc gốc cây ở Bìa Rừng" : "Đo cọc van ở Đường Mòn";
            }
        }

        private string CampaignObjective()
        {
            if (Station) return Q.Side == Bridge.Pipe && Q.SideReady ? SideGoal : "Gặp Lâm Phong để về " + _homeLore.Name;
            if (Town) return "Cổng trái trở về " + OriginRoute.Name(Profile.Local,"Map_DuongMon");
            if (!LocalRoute) return Village ? "Ra bến về " + _homeLore.Name : "Về bến " + Lore.Name + " để về quê";
            if (Home) return "Ra cửa phải về " + Lore.Name;
            if (CompleteGoal) return $"Về báo {_homeLore.Mentor} • {_homeLore.Name}";
            if (CanAccept) return $"Nhận MQ-06 tại {_homeLore.Mentor}";
            if (FollowingSide) return SideGoal;
            if (Q.Retrying) return $"Bìa Rừng • Lấy lại đá\n{_targets.forest.DisplayName}  {Q.Retry}/{Data.RetryGoal}";
            return Q.Stage switch
            {
                Chapter.Forest => $"Bìa Rừng • Nanh {Q.Fangs(Data)}/{Data.ForestGoal/Data.FangInterval}\n{_targets.forest.DisplayName}  {Q.Forest}/{Data.ForestGoal}",
                Chapter.Forge => $"Gặp {_homeLore.Smith} tại lò\nMặc đủ bộ, rèn một món +1",
                Chapter.Road => $"Đường Mòn • Dọn đường\n{_targets.road.DisplayName}  {Q.Road}/{Data.RoadGoal}",
                Chapter.Den when !Q.Accepted => $"Cần thêm {Data.DenThreshold-Stats.TinhLuc:N0} TL",
                Chapter.Den => $"{_targets.elite.DisplayName}  {Q.Elites}/{Data.EliteGoal}\n{_targets.boss.DisplayName}  {(Q.Boss ? 1 : 0)}/1",
                _ => "Qua cổng phải Đường Mòn đến Thác Bạc"
            };
        }

        public string QuestDetails
        {
            get
            {
                if(Profile.Pass.Cave && !Profile.Pass.Reported || Profile.Pass.Training==3) return Objective;
                if (Profile.Step==Lesson.Complete)
                {
                    if (Q.Stage==Chapter.Den || Q.Stage==Chapter.Finished) return DenDetails;
                    if (Q.Stage==Chapter.Forest)
                        return $"{Clue} Mỗi {Data.FangInterval} {_targets.forest.DisplayName} rớt một Nanh Nhiễm Độc.";
                    if (Q.Stage==Chapter.Forge)
                        return $"Bộ {OriginBag.Set(Profile.Element)} • {Q.Stones} Đá Chiến Thần khóa. Rèn tại lò {_homeLore.Smith} để giữ mạng.";
                    return $"{_homeLore.Smith} thấy mạt đồng gỉ. Quét {_targets.road.DisplayName} trên Đường Mòn khai thông đường máu.";
                }
                return Profile.Step switch
                {
                    Lesson.Elder => $"Đến gần {_homeLore.Elder} tại {_homeLore.Name}. Nhấn F hoặc bấm nút tương tác để nói chuyện.",
                    <= Lesson.Mentor => $"{_homeLore.Story}\n{_homeLore.ClueA}  •  {_homeLore.ClueB}\nMang vật chứng tới {_homeLore.Mentor}.",
                    <= Lesson.Graduate => $"{_homeLore.Training}\nHoàn tất bài tập rồi gặp {_homeLore.Mentor} để học chiêu 2.",
                    <= Lesson.Report => $"Về Nhà hái Linh Thảo để giữ sợi chỉ hồn. Dùng H hồi HP/KI, rồi báo lại {_homeLore.Mentor}.",
                    _ => $"Tuần tra tại {OriginRoute.Name(Profile.Element,"Map_CanhDong")}.\nĐã hạ {Profile.Scorpions}/{Data.ScorpionGoal} và {Profile.Wolves}/{Data.WolfGoal} quái. Về báo {_homeLore.Mentor} khi đủ cả hai nhóm."
                };
            }
        }

        public string QuestReward
        {
            get
            {
                if (Profile.Pass.Cave && !Profile.Pass.Reported) return "Mở Cầu Đá • 12.000 vàng • 8 triệu TL/TN • 3 Tinh Thạch";
                if (Profile.Pass.Training==3) return "Mở Nhập Thể";
                if (Profile.Step<=Lesson.Report)
                    return $"MQ-01  •  {Full(Data.FirstGold)} Vàng, {Full(Data.FirstTinh)} TL/TN\n{Data.FirstFruit} Linh Đan và {Data.FirstCrystals} Tinh Thạch";
                if (Profile.Step!=Lesson.Complete)
                    return $"{Full(Data.SecondGold)} Vàng, {Full(Data.SecondTinh)} TL/TN, {Data.SecondPotions} Dược Thủy\nHọc chiêu 3 và mở Trạm Vân Môn";
                if (FollowingSide) return $"{Full(Data.BridgeTinh(Q.Side))} TL và TN";
                if (Q.Stage==Chapter.Finished) return "Đã mở đường tới Thị Trấn Thác Bạc.";
                return $"{Full(Data.QuestGold(Q.Stage))} Vàng  •  {Full(Data.QuestTinh(Q.Stage))} TL/TN\n{ExtraReward(Q.Stage)}";
            }
        }

        private string DenDetails
        {
            get
            {
                if (Q.Stage == Chapter.Finished) return Story(Chapter.Den) + (Q.SideOpen ? "\n" + SideTitle + " • " + SideGoal : "");
                if (Q.Stage == Chapter.Den)
                {
                    string den = !Q.Accepted ? $"MQ-06 • {Full(Stats.TinhLuc)} / {Full(Data.DenThreshold)} TL • {_homeLore.Mentor}"
                        : $"{DenName} • {_targets.elite.DisplayName} {Q.Elites}/{Data.EliteGoal} • {_targets.boss.DisplayName} {(Q.Boss ? 1 : 0)}/1";
                    if (Q.Boss && !Q.SideReady) return den + "\nThẻ đồng dính máu mang dấu đoàn Thác Bạc mắc trên cổ thú vương. Mang mẩu ống đồng về làng.";
                    if (!Q.SideOpen) return den + "\n" + Story(Chapter.Road);
                    return $"{den}\n{SideTitle} • Cần {Full(Data.BridgeThreshold(Q.Side))} TL khi trả\n{SideGoal}";
                }
                return "";
            }
        }

        public bool MarkVillage => !LocalRoute || AtMentor || NeedSmith ||
            Q.SideReady && FollowingSide && Stats.TinhLuc >= Data.BridgeThreshold(Q.Side);
        private float CampaignX()
        {
            if (Station) return Q.SideReady && Q.Side == Bridge.Pipe ? -3.3f : 6.5f;
            if (Town) return -10f;
            if (Home) return 18f;
            if (Village)
            {
                if (!LocalRoute) return Layout.Dock;
                if (AtMentor) return Layout.Mentor;
                if (NeedSmith) return Layout.Smith;
                if (Q.SideReady && FollowingSide && Stats.TinhLuc >= Data.BridgeThreshold(Q.Side))
                    return Q.Side == Bridge.Samples ? Layout.Mentor : Layout.Dock;
                return 40f;
            }
            if (!LocalRoute || AtMentor || NeedSmith) return -10f;
            if (FollowingSide && _mark != null && !Q.Defending) return _mark.position.x;
            if (FollowingSide && Q.SideReady) return Stats.TinhLuc >= Data.BridgeThreshold(Q.Side) ? -10f : transform.position.x;
            if (Here == "Map_CanhDong") return 36f;
            if (Here == "Map_DuongMon" && Q.Stage == Chapter.Finished) return 32f;
            if (Here == "Map_BiaRung" && (Q.Stage == Chapter.Road || Q.Stage == Chapter.Finished)) return 42f;
            return transform.position.x;
        }
    }
}
