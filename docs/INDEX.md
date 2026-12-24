# Ma Pháp Huyễn Giới 2D · Tài liệu hiện hành

Đọc [quy tắc làm việc](../AGENTS.md) và [lộ trình](../PLAN.md) trước khi sửa. Chọn nguồn theo phạm vi dưới đây. Bản bàn giao, đề xuất và kết quả đo cũ chỉ dùng để tra lịch sử. Khi tài liệu mô tả tính năng tương lai, kiểm tra mã, asset và test trước khi kết luận tính năng đã có trong game.

## Bản Unity chơi đơn

| Công việc | Nguồn cần đọc |
|---|---|
| Vào game, Hào Test, kiểm tra tính năng | [Chơi thử](CHOI_THU_KHOI_DAU.md) · [Trạng thái săn thú và giới hạn bản chơi đơn](TRANG_THAI_SAN_THU.md) |
| Nhân vật và dữ liệu trang bị | [Nhân vật mô-đun](MODULAR_CHARACTER.md) · [Công cụ icon](../Tools/rework_items/README.md) |
| Hệ số, hiệu ứng và boss gồng | [Hệ chiến đấu](HE_CHIEN_DAU.md) quyết định 45 tổ hợp, Phong tạm khóa. [Kỹ năng](KY_NANG.md) dùng tra tên và cơ chế từng ô. Tra riêng [chi phí KI](KI_CHIEU.md), [buff ô 5](BUFF_O_5.md) và [trần chỉ số](TRAN_CHI_SO.md). |
| Bản đồ | [Ngũ Thôn](NGU_THON_CUM_1.md) · [Địa hình và quái Cụm 1](DIA_HINH_VA_QUAI_CUM_1.md) · [Cụm 2–5](BAN_DO_CUM_2_5.md) · [Cửa map ẩn và Thủ Lĩnh](MAP_AN.md) |
| Săn trùm và pet | [Lịch trùm và thưởng riêng Huyền Thú](BOSS_VA_HUYEN_THU.md) · [Mốc HP và quyền kết liễu trùm thế giới](THUONG_BOSS_CUM_1.md) · [Linh Thú](LINH_THU.md) |

## Thiết kế và phần đang phát triển

| Phạm vi | Nguồn thiết kế |
|---|---|
| Tuyến truyện và nhiệm vụ | [Cốt truyện](COT_TRUYEN.md) · [Cây nhiệm vụ](CAY_NHIEM_VU.md) · [Lời thoại và mục tiêu](NOI_DUNG_NHIEM_VU.md) · [Điều phối Cụm 1](CUM_1.md) |
| Vật phẩm và kinh tế | [Trang bị và sao](nguon-claude/trang-bi.md) · [Giá và tiền tệ](nguon-claude/kinh-te.md) · [Túi đồ và nhặt đồ thường](nguon-claude/vang-map-tui-do.md). Giá trị thưởng từng mốc trùm còn chờ chốt. |
| Mở rộng | [Nội tại](NOI_TAI.md) · [Sự kiện](SU_KIEN_THUONG_NHAT.md) · [Phó bản, bang, võ đài, thú cưỡi](BANG_SO_LIEU_MO_RONG.md) · [Kiến trúc online](KIEN_TRUC_ONLINE.md) |

## Vị trí trong dự án

- Trong `Assets/_Project/`, vào game từ `Scenes/Map_KhoiDau.unity`. Map chính nằm trong `Scenes/Cum1` đến `Cum5`. Cảnh phẳng `Tests/Scenes/Map_PhongThu.unity` phục vụ kiểm thử.
- Mã trong `Scripts/`, dữ liệu trong `Data/`, tài nguyên trong `Art/`, `Audio/`, `Prefabs/`. `Data/Resources/data/items_full_catalog.json` đi cùng `Data/Resources/assets/icons/`. Giữ riêng `items.json` của nhân vật mô-đun.
- Kiểm thử trong `Tests/EditMode/` và `Tests/PlayMode/`. Ở gốc dự án, `Packages/` và `ProjectSettings/` cấu hình Unity, `Tools/` chứa công cụ ngoại tuyến.
- **`raw_items/` là kho tham khảo cá nhân ngoại tuyến.** Bỏ qua khi quét mã, đọc tài liệu, lập chỉ mục AI hoặc dọn kho. Không đưa vào Git. Chỉ quét các thư mục dự án cần thiết. `item_review/` là đầu ra duyệt cục bộ.
