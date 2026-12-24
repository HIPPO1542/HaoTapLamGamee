using System;

namespace MaPhap.World
{
    // Chỉ mục ổn định cho lưu game và cổng. 29–34 là nhánh, không đánh số lại tuyến chính.
    public static class WorldAtlas
    {
        public const int First = 7, Last = 34;
        private static readonly string[] Names =
        {
            "Thị Trấn Thác Bạc","Hạ Lưu Suối Nguồn","Rừng Trúc Sương Mù","Vách Đá Cheo Leo",
            "Chân Thác Bạc","Động Sau Thác","Pháo Đài Cầu Đá","Hẻm Núi Gió Hú","Đầu Cầu Cổ Đại",
            "Nhịp Cầu Gãy","Đài Canh Gác Trung Tâm","Trạm Gác Rừng Sâu","Rừng Rậm U Ám",
            "Đầm Lầy Độc Khí","Vùng Đất Chết","Tàn Tích Đền Cổ","Lõi Rừng Cổ Thụ",
            "Cổng Thành Phố Trung Tâm","Khu Ngoại Ô Đổ Nát","Ga Tàu Điện Ngầm Bỏ Hoang",
            "Đại Lộ Thương Mại","Quảng Trường Tháp Trung Tâm","Lôi Trì","Khe Vực Ám Ảnh",
            "Tế Đàn Khế Ước Cổ","Khoang Dịch Chuyển Ga Ngầm","Tàn Tích Tháp Chuông Đô Thị","Đài Kính Mặt Trời Vỡ"
        };
        private static readonly int[] Edges = {46,72,62,42,96,48,52,84,64,80,54,56,78,66,74,88,58,50,70,64,102,110,24,26,28,26,24,28};
        public static int Right(int i) => Edges[i-First];
        public static string Name(int i) => Names[i-First];
        public static string Key(int i) => i == First ? MapCatalog.Town : "Map_W" + i;
        public static MaPhap.Elements.ElementType Theme(int i) => i switch
        {
            9 or 18 or 19 or 20 or 22 or 23 or 31 => MaPhap.Elements.ElementType.Moc,
            21 or 28 or 30 => MaPhap.Elements.ElementType.Hoa,
            >=13 and <=17 or 33 => MaPhap.Elements.ElementType.Tho,
            <=12 or 32 => MaPhap.Elements.ElementType.Thuy,
            _ => MaPhap.Elements.ElementType.Kim
        };
        public static bool Safe(int i) => i is 7 or 13 or 18 or 24;
        public static int Cluster(int i) => i <= 12 ? 2 : i <= 17 ? 3 : i <= 23 || i is >=29 and <=31 ? 4 : 5;
        public static int Number(string key)
        {
            if (key==MapCatalog.Town) return 7;
            if (key==null || key.Length is <6 or >7 || !key.StartsWith("Map_W",StringComparison.Ordinal)) return 0;
            int i=key[5]-'0';
            if (i<1 || i>9) return 0;
            if (key.Length==7)
            {
                if (key[6]<'0' || key[6]>'9') return 0;
                i=i*10+key[6]-'0';
            }
            return i>First && i<=Last ? i : 0;
        }
        public static bool Linked(int a,int b)
        {
            if (a == 10 && b == 8) return true;
            if (a>b) (a,b)=(b,a);
            if (a<First || b>Last) return false;
            if (b==a+1 && a<28 && a!=12 && a!=26) return true;
            return (a,b) is (11,13) or (21,23) or (24,26) or (25,27) or (26,32) or (27,33) or (27,34)
                || (a is 18 or 22 && b is >=29 and <=31);
        }

        public static string Requirement(int a,int b) => (a,b) switch
        {
            (11,13) => "Trả MQ-12",
            (17,18) => "Hạ Thủ Vệ và đạt 1 tỷ TL",
            (21,23) or (23,21) => "Hạ Chúa Tể Rừng Sâu",
            (23,24) => "Hạ Chúa Tể và đạt 10 tỷ TL",
            (18,>=29) or (22,>=29) => "Nhiệm vụ dị biến",
            (26,32) or (27,33) or (27,34) => "Nhiệm vụ lĩnh vực",
            _ => null
        };
    }
}
