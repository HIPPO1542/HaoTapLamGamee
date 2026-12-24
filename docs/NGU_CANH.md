# Ghi chú bàn giao

Bắt đầu từ [mục lục hiện hành](INDEX.md) và [lộ trình](../PLAN.md). Ghi chú dưới đây giữ lại bối cảnh quyết định. Kiểm tra [hệ chiến đấu](HE_CHIEN_DAU.md) và [trạng thái săn thú](TRANG_THAI_SAN_THU.md) trước khi dùng số liệu cũ.

## Tiến trình và điều khiển

- Không có cấp nhân vật. Mỗi HP thực mất của quái cho 1 Tinh Lực và 1 Tinh Năng, kể cả sát thương theo thời gian. Không thưởng thêm khi kết liễu. Cọc tập không cho điểm. Tinh Lực tích lũy, Tinh Năng dùng nâng chỉ số với giá theo chỉ số gốc hiện có. Giữ Chí Mạng.
- Khởi đầu HP 200, KI 100, Công Lực 10, Giáp 0. Hồi HP/KI tự nhiên bằng 0. Có hồi từ quần, giày, đá khảm, vật phẩm, ngoại lệ kỹ năng Mộc hồi HP và Thổ hồi KI khi khiên ô 5 đỡ đòn theo giới hạn. Chết hiện bia mộ, về nhà miễn phí đầy HP/KI, giữ TL/TN. Hồi sinh tại chỗ tốn Vàng để sau.
- A/D di chuyển, W/↑/Space nhảy, bấm lại trên không để bay. Bay tốn KI. Mức 1% KI tối đa/giây, ít nhất 1, và rơi sau 1 giây không thao tác hay ra chiêu là thông số thử.
- Ưu tiên mục tiêu chọn bằng tay, Tab hoặc nút đổi mục tiêu. Bấm quái lần hai để tự đánh chỉ bằng chiêu 1. K mở nhân vật. Giữ âm thanh tắt đến khi Hào yêu cầu bật. Không thêm lại rung màn hình.

## Quyết định bổ sung · 21/12/2026 (Hào chốt hướng thiết kế)

- **Thức tỉnh hệ thứ 2 (Dị Biến) và thứ 3 (Lĩnh Vực):** Người chơi đạt mốc Tinh Lực tối thiểu (1 tỷ / 10 tỷ TL) và farm quái tại vùng dị thường tương ứng để rơi Tinh Thể theo hệ (ví dụ Lôi Trì rơi Tinh Thể Lôi, tương tự cho Ám Ảnh, Triệu Hoán và các hệ Lĩnh Vực). Thức tỉnh xong mới mở khóa hệ và trần chỉ số; người chơi chưa có sẵn chiêu mà phải quay về gặp **Đạo Sư** để học kỹ năng cấp 1 (giữ vai trò truyền thụ chiêu thức của Đạo Sư). Nên có cơ chế mảnh ghép / bảo đảm rơi từ boss vùng để tránh kẹt vì RNG.
- **Lên cấp kỹ năng bằng Thông Thạo:** Ngoài học/nâng ở Đạo Sư, sử dụng kỹ năng thực chiến giúp tăng điểm **Thông Thạo** để tự lên cấp. Chỉ tính điểm khi đánh trúng quái hợp lệ (không tính cọc tập hoặc đánh hụt vào không khí; chiêu buff/khiên chỉ tính khi đang giao chiến). Ngưỡng Thông Thạo mỗi cấp cân bằng theo thời gian hồi chiêu của từng ô kỹ năng.
- **Nội Tại (mở ở mốc 1 tỷ TL):** 1 ô Nội Tại quay ngẫu nhiên theo dải % chỉ số (mở thường bằng Vàng và mở cao cấp bằng Tinh Thạch dùng **chung một dải chỉ số** tới 100% trần, chỉ khác ở chỗ mở bằng Tinh Thạch có **tỷ lệ ra chỉ số cao nhỉnh hơn một chút**; khi quay lại cho phép chọn Giữ cũ hoặc Đổi mới). Chi tiết biên độ 3 nhóm xem tại [bảng Nội Tại](NOI_TAI.md). Không tạo Nội Tại phản sát thương xuyên miễn nhiễm 0% của Boss.
- **Cốt truyện dài hạn, Tổ Đội/Bang Hội, Võ Đài & Khế Ước Thú:** Đã chốt kịch bản 4 Hồi theo tông **Dark Fantasy** đồng bộ **từ Cụm 1 (`MQ-01..06` chuẩn hóa trong [NOI_DUNG_NHIEM_VU.md](NOI_DUNG_NHIEM_VU.md), chờ cập nhật vào `NpcDialogue.cs`) tới Cụm 5**, giữ nguyên **trần cường hóa +5** suốt game, lộ trình **Tổ Đội** (mở tại Thác Bạc; Phó Bản Tổ Đội dùng **4 Chìa Khóa Kết Giới cấp sẵn/ngày + 2 chìa từ Nhiệm vụ Ngày**) và **Bang Hội / Chiến Đoàn** (mở tại Pháo Đài Cầu Đá: **Chỉ số Bang cộng thêm cho thành viên** nâng bằng *Điểm Năng Động + Vàng + Tinh Thạch Bang* kiếm trong Phó Bản Bang, Cộng Hưởng +20% TN chống AFK, Tranh Đoạt Tháp Kết Giới), hệ thống **Võ Đài 3 chế độ** (kèm **Thách Đấu Đặt Cược Vàng/Tinh Thạch kiểu NRO** có thuế thắng 5% Vàng, cô lập trạng thái), **Phó Bản Tổ Đội & Bang Riêng**, [Khế Ước Thú](LINH_THU.md) (một Pet, bốn loài, bốn chiêu, chỉ người kết liễu dạng thức tỉnh nhận Pet) và **Thú Cưỡi giai đoạn sau (Cụm 3–5)** (miễn/giảm KI bay, +tốc chạy, ẩn khi tung chiêu). Xem [COT_TRUYEN.md](COT_TRUYEN.md), [CAY_NHIEM_VU.md](CAY_NHIEM_VU.md), [SU_KIEN_THUONG_NHAT.md](SU_KIEN_THUONG_NHAT.md) và [BANG_SO_LIEU_MO_RONG.md](BANG_SO_LIEU_MO_RONG.md).

## Lưu ý Unity

Project thực ở `H:\Game`. Editor tại `C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe`. Khi Editor đang mở, chạy batchmode trên bản sao đủ Assets, Packages, ProjectSettings theo [AGENTS](../AGENTS.md). Kiểm tra trạng thái Play và log trước khi đồng bộ. Chép code khi đang Play từng gây NullReference hàng loạt. Chỉ chép thay đổi trong phạm vi kèm .meta. Khi dựng lại scene, tải lại asset sau NewScene nếu tham chiếu bị mất.
