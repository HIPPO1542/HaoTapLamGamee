# Trạng thái săn thú trong bản chơi đơn

Các quy tắc đích nằm ở [Linh Thú](LINH_THU.md), [Boss Trùm và Huyền Thú](BOSS_VA_HUYEN_THU.md) và [Map ẩn](MAP_AN.md). Chưa có máy chủ đồng bộ người thật.

## Cách thử từ Map_KhoiDau

1. Mở Chức năng → Linh Thú. Người có khế ước cũ chọn một trong bốn loài ở Khế ước. Nút Đổi khu cho chọn 1–10. Lịch trùm báo địa điểm và khu trong khung giờ.
2. Sau MQ-06 đi qua Đường Mòn tới Thác Bạc. Tìm thú non trên bãi thường Cụm 2–4. Khóa mục tiêu, giữ thú sống dưới 20% rồi chờ hồi ít nhất 90%. Đủ 10 lượt hoặc trúng đợt tự nhiên lúc 23h–01h sẽ đổi dạng. Hạ trong 30 phút, mở Khế ước để xem chỉ số và chọn nhận. Xem rương ở Luyện thú.
3. Ở trang Đồng hành, chọn Tấn công hoặc Luyện tập, xem TL và TN tăng rồi kiểm tra bốn ô kỹ năng. Đổi Pet có hai bước xác nhận. Đồ cũ vào kho trang bị Pet. Đặt ngưỡng tự ăn sau khi có thức ăn.
4. Gặp Trình Khải ở Thác Bạc hoặc mở Luyện thú tại đây để nhận MQ-12 ở 200 triệu TL. Hạ 10 Cự Giải, 40 Dơi và Thủ Lĩnh ở Động Sau Thác. Đủ mục tiêu thì về trả ở Map 7. Người vượt 150 triệu TL ra khỏi động sau đó không vào lại được. Với Tàn Tích, nhận giấy than tại Trạm sau MQ-03 và chà bản khắc tại Tàn Tích tuyến quê trong trang Luyện thú.
5. Qua cổng Map 11 → 13 gặp Dã Lang. Học khế ước và xác nhận đã có Pet, cùng Pet hạ 50 quái, thử Nhập Thể khi đang giao chiến. Kiểm tra chuyển map, tự tách sau 60 giây, hồi từ lúc bật 120 giây.
6. Chạy BeastTests, OriginPlayTests, MapTravelTests và AtlasPlayTests. Giờ giả lập của bài thử tách khỏi lịch lưu trên máy. Không cần đổi giờ hệ điều hành.

## Phạm vi và thông số dùng thử

- [HiddenMaps.json](../Assets/_Project/Data/Resources/HiddenMaps.json) quản lý cửa, lịch và chỉ số hai dạng. Bản đồ hiện có 16 bãi hợp lệ theo danh mục Cụm 2–4, kể cả các bãi Dị Biến còn khóa tiến trình. Tối đa 32 con nếu lấp đầy, cấu hình giới hạn 50 vị trí. Bản này khởi tạo 24 con để chừa chỗ đổi map sau khi hạ. Lịch và trạng thái bãi lưu cục bộ bằng PlayerPrefs. Các khu mô phỏng không có 12 người thật.
- [Companions.json](../Assets/_Project/Data/Resources/Companions.json) chứa các mốc, tỷ lệ, chỉ số, chiêu và chi phí. [ĐỀ XUẤT] Số dùng thử cho phần chưa có bảng chính thức gồm phí đúc 20/40/80 nghìn vàng, rương Top 1 / tham gia / giữ Pet cũ 1.500/1.200/500 vàng, hồi ở nhà 1% mỗi giây. Đồ Thú Sơ đang dùng đầu trên khoảng chỉ số. Hình linh thú là sprite tạm tạo tại [BeastArt.cs](../Assets/_Project/Scripts/Placeholder/BeastArt.cs).
- Bản chơi đơn chưa có đầy đủ MQ-07–11 và MQ-13. Tạm dùng MQ-06 + 200 triệu TL để nhận MQ-12 và cho gặp Dã Lang sau khi mở Cầu Đá. Ngoại truyện giấy than dùng thao tác tại map. Chưa có giao dịch trang bị giữa người chơi, nguồn phó bản/bang, chia thưởng trực tuyến hoặc kiểm tra sức chứa với người thật. Dùng mốc tham gia trùm để ghi nhận, không tự phát quà mốc chưa có giá trị được duyệt.
- Khi nối máy chủ, lấy giờ và quyền kết liễu từ máy chủ. Cần lưu đóng góp từng nhân vật theo mạng boss để phát thưởng cho cả người không kết liễu. Gọi SetDuel trên Pet khi có đối thủ hợp lệ và xóa khi kết thúc. Chưa kiểm chứng PK/Võ Đài thật, chưa đo lại FPS 12 người và chưa có bộ hình cuối cho Nhập Thể.
