# Bản đồ Cụm 2–5 trong Unity

## Xem và chỉnh bản đồ trong Unity

Mở **Assets > _Project > Scenes** rồi chọn **Cum2** (7–12), **Cum3** (13–17), **Cum4** (18–23 và 29–31) hoặc **Cum5** (24–28 và 32–34). Nhấp đúp Scene, bật 2D, chọn gốc bản đồ trong Hierarchy rồi nhấn F để xem toàn cảnh.

Mỗi Scene liên kết với một Prefab ở [Prefabs/Resources/Atlas](../Assets/_Project/Prefabs/Resources/Atlas). Để áp dụng thay đổi vào game, mở Prefab gốc hoặc dùng **Overrides** và **Apply** riêng các thay đổi muốn giữ. Tránh **Apply All** vì vị trí và tỉ lệ ba lớp nền trong Scene chỉ dùng để xem toàn cảnh. Lưu riêng Scene chỉ thay đổi bản xem.

Các Scene này nằm ngoài danh sách build. Bắt đầu chơi từ **Map_KhoiDau**. Menu **MaPhap > Tạo Scene còn thiếu cho Cụm 2–5** chỉ tạo file chưa có. Menu dựng lại bản đồ có thể ghi đè Prefab nguồn.

## Vào game

Từ Đường Mòn của một trong năm tuyến, trả MQ-06 cho Đạo Sư rồi qua cổng phải. Cổng trái Thác Bạc quay về đúng tuyến vừa đi. Trả MQ-12 để qua cổng 11 → 13. Cổng 17 → 18 yêu cầu hạ Thủ Vệ và đạt 1 tỷ TL. Các điều kiện sau đó chưa được nối đầy đủ. Sau MQ-06, bản lưu ở Map 12 còn phải qua kiểm tra cửa map ẩn.

**MQ-12 trong bản chơi đơn.** Nhận ở Map 7 khi đủ 200 triệu TL và đã trả MQ-06 (tạm chờ chuỗi MQ-07–11). Cửa 11 → 12 và tải lưu tại Map 12 áp dụng [ngoại lệ trần TL](MAP_AN.md) trong khi còn mục tiêu trong động. Trả MQ-12 tại Map 7 rồi qua cổng 11 → 13.

Để duyệt toàn bộ tuyến, Play tại Map_KhoiDau. Khi còn ở màn hình chọn nhân vật, dùng **MaPhap > Thử bản đồ từ Thác Bạc đến cuối game**. Nhân vật Khách dùng hồ sơ tạm, không ghi vào ô nhân vật. Dừng Play để thoát. Cổng mép bản đồ cho phép đi bộ hoặc bay qua. Đứng gần cửa trong map và nhấn S hoặc bấm cửa.

| Cụm | Tuyến | Lối khác |
|---|---|---|
| 2 | 7 Thác Bạc → 8 Hạ Lưu → 9 Rừng Trúc → 10 Vách Đá → 11 Chân Thác | Cửa cao 9 ↔ 10, đường về 10 → 8, 11 ↔ 12 Động Sau Thác |
| 3 | 11 → 13 Pháo Đài → 14 Hẻm Núi → 15 Đầu Cầu → 16 Cầu Gãy → 17 Đài Canh | Năm nhịp tách rời ở map 16. Rơi xuống mất 5% HP hiện tại và trở về nhịp cầu |
| 4 | 17 → 18 Trạm Gác → 19 Rừng Rậm → 20 Đầm Lầy → 21 Đất Chết → 22 Đền Cổ → 23 Lõi Rừng | 21 ↔ 23, từ 18 và 22 tới Lôi Trì, Khe Vực Ám Ảnh, Tế Đàn Khế Ước. Phong vẫn khóa |
| 5 | 23 → 24 Cổng Thành → 25 Ngoại Ô → 27 Đại Lộ → 28 Quảng Trường | Từ 24 hoặc 25 xuống ga 26, từ ga vào Khoang Dịch Chuyển. Từ 27 tới Tháp Chuông hoặc Đài Kính |

## Dữ liệu và hiệu năng

- [WorldAtlas](../Assets/_Project/Scripts/Shared/World/WorldAtlas.cs) lưu tên, kích thước, sơ đồ nối và điều kiện. Mã nội bộ 29–34 dành cho sáu nhánh. Bốn map 7, 13, 18, 24 an toàn.
- [AtlasBuilder](../Assets/_Project/Scripts/Editor/AtlasBuilder.cs) dùng bộ dựng Cụm 1 cho mặt đất, cầu, cổng và quái. Menu dựng lại chỉ dùng khi sửa dữ liệu. Tên và HP, Công Lực của 37 cấu hình chính theo bảng quái. 18 cấu hình nhánh đang dùng chỉ số mẫu. Chưa chốt kinh tế hay giá trị rơi mới.
- Scene Map_BiaRung cung cấp camera, HUD, điều khiển. Khi chuyển map, hệ thống tắt địa hình, quái và cổng mẫu rồi nạp prefab đích trong Prefabs/Resources/Atlas. [AtlasIllustration](../Assets/_Project/Scripts/Editor/AtlasIllustration.cs) gắn hình vào prefab trong Editor. Trong game, nền toàn cảnh, tia sáng và sương di chuyển theo ba tốc độ. Khung nhìn khi bay và khi đổi tỉ lệ cửa sổ được tính trong [AtlasStage](../Assets/_Project/Scripts/World/Maps/AtlasStage.cs).
- [Bộ hình thế giới](../Assets/_Project/Art/World) có 7 tấm Vista, mỗi tấm 4 toàn cảnh theo thứ tự từ trên xuống. Hai tấm Scenery chứa 32 vật trang trí. 11 tấm Bestiary có 5 loài mỗi tấm và 4 tư thế mỗi loài. Ảnh nhập ở 32 PPU, Point, không nén. Giữ .meta và các vùng cắt khi thay tấm hình.
- Dữ liệu từng loài trong Data/Enemies/Atlas gắn tư thế đứng, di chuyển, ra đòn, trúng đòn và gục. Mỗi loài dùng lại một số tư thế giữa các trạng thái. Quái bay lấy hình từ chính dữ liệu của loài. Phần hoạt động của quái, chỉ số và vùng va chạm tách khỏi hình mới.
- Cầu, mặt đất và nước vẫn dùng bộ dựng địa hình Cụm 1. Hiệu ứng môi trường giới hạn 48 đối tượng mỗi khu. Chế độ chi tiết thấp cập nhật hiệu ứng tối đa 30 lần mỗi giây. Chưa đo FPS hay bộ nhớ trên thiết bị đích.
- Phần việc tiếp theo gồm hiệu ứng địa hình đặc thù, AI riêng, pha boss, NPC, nhiệm vụ và lối vào phó bản. Chưa chốt tốc độ mạnh lên trước khi có kinh tế và trang bị.

## Kiểm tra ngày 23/12/2026

Unity chạy đạt 186/186 bài EditMode. PlayMode chọn hai bài VisitEveryZone và RouteGateNeedsTurnInAndReturnsToVisitedTrail, cả hai đạt. Kiểm tra đi qua cổng theo dữ liệu, vị trí đáp, rơi cầu, vùng an toàn, quái bay và trở về tuyến gốc. Vẫn cần chơi thủ công để duyệt đường chạy, nhảy, bay và hình ảnh từng khu.

Bản cập nhật hình ảnh kiểm tra riêng 28 toàn cảnh và 55 bộ hình quái qua AtlasArtTests. Lượt PlayMode có thêm WorldArtCapture trên bản sao để chụp hình 28 khu, đạt tổng cộng 3/3. Ảnh xem cục bộ trong `Logs/WorldArt/index.html`, không đóng gói vào game.
