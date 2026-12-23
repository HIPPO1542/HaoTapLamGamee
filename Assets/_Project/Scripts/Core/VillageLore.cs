using MaPhap.Elements;

namespace MaPhap.Core
{
    public sealed class VillageLore
    {
        public readonly string Name, Role, Elder, Mentor, Smith, Shop, Courier;
        public readonly string First, Second, Story, ClueA, ClueB, Training;
        public readonly int[] Goals;

        private VillageLore(string name, string role, string elder, string mentor, string smith,
            string shop, string courier, string first, string second, string story, string a,
            string b, string training, params int[] goals)
        {
            Name = name; Role = role; Elder = elder; Mentor = mentor; Smith = smith;
            Shop = shop; Courier = courier; First = first; Second = second;
            Story = story; ClueA = a; ClueB = b; Training = training; Goals = goals;
        }

        public static VillageLore For(ElementType type) => type switch
        {
            ElementType.Kim => new VillageLore("Kim Vân Thôn", "Đánh nhanh, duy trì sát thương",
                "Kim Kha", "Bạch Tâm", "Thiết An", "Bà Lan", "Đồng Tử",
                "Búa chưa rơi", "Sáu nhịp chắc tay", "Chuông vang sáu tiếng, nhưng búa vẫn buộc dây. Con ra cầu xem thử.",
                "Kiểm tra dây chuông", "Nhặt vòng đồng", "Khóa cọc giữa bằng Tab hoặc bấm cọc. Dùng ô 1.", 0, 6, 0),
            ElementType.Moc => new VillageLore("Thanh Diệp Thôn", "Hồi phục và giải hiệu ứng xấu",
                "Diệp Bà", "Thanh Y", "Trúc Sinh", "Chị Mầm", "Lá Nhỏ",
                "Lá đen", "Cứu vườn ươm", "Sau hồi chuông, lá cạnh giếng hóa đen. Con so với lá bên suối nhé.",
                "Xem lá bờ suối", "Hái lá đen cạnh giếng", "Đánh mỗi cọc 2 lần bằng ô 1 rồi mở van tưới.", 2, 2, 2),
            ElementType.Thuy => new VillageLore("Bích Hải Thôn", "Đóng băng và làm chậm kẻ địch",
                "Hải Ông", "Lam Khê", "Sa Vũ", "Dì San", "Hà Lưu",
                "Phao ngược dòng", "Mộc nhân bên bến", "Sáu tiếng chuông vừa dứt thì nước chảy ngược. Con thử thả phao đi.",
                "Thả phao chân cầu", "Theo phao tới guồng", "Dùng ô 1 đánh mộc nhân bên bến 4 lần.", 4),
            ElementType.Hoa => new VillageLore("Xích Viêm Thôn", "Dồn sát thương trong thời gian ngắn",
                "Hồng Nương", "Liệt Phong", "Xích Đào", "Chú Tro", "Đốm",
                "Tro biết cháy", "Đúng lúc mở lò", "Lò đã nguội mà tro đỏ lên khi chuông vang. Con tìm lò còn lửa.",
                "Đóng cửa gió", "Soi hai lò, lấy tro đỏ", "Dùng ô 1 khi cửa cọc mở và đèn chuyển xanh.", 3),
            _ => new VillageLore("Huyền Sơn Thôn", "Đỡ đòn và bảo vệ đồng đội",
                "Sơn Bá", "Thạch Bình", "Nham Công", "Cô Sỏi", "A Lĩnh",
                "Đá vỡ ngược", "Giữ cửa", "Sau tiếng chuông thứ sáu, đá nứt từ bên trong. Con gõ thử hai trụ cầu.",
                "Gõ trụ phía tây", "Gõ trụ rỗng, lấy đá", "Đứng giữa xe và cọc. Dùng ô 1 lên từng cọc sáng.", 3, 3)
        };
    }
}
