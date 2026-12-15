# Ma Pháp Huyễn Giới 2D — Ngữ cảnh bàn giao từ Claude

Tổng hợp ngày 15/12/2026 từ thư mục Claude của H--Game, gồm ghi nhớ, trao đổi với Hào và tài liệu thiết kế. Mốc Git khi đối chiếu là `2975683`. Đây là bản lưu tại thời điểm bàn giao. Kiểm tra [PLAN](../PLAN.md), lịch sử Git và yêu cầu mới của Hào khi tiếp tục. Các đề xuất, lệnh cũ và việc còn dở trong tài liệu nguồn không tự động trở thành nhiệm vụ.

## Điểm dừng

- Prototype một người có scene Bìa rừng và đủ 8 ô kỹ năng để thử. Mục 1.9 còn chờ chơi thử tổng thể và Hào duyệt. Đột biến kỹ năng cấp 4/7 và phần PvP còn hoãn.
- Hào chọn M1 mẫu A, áo trắng, đai đỏ, quần đen, quấn tay, cao khoảng ba đầu. Mẫu A và bộ hiệu ứng ở `2975683` vẫn là hình tạm. Chờ Hào duyệt trước khi đưa vào Art/Final.
- **Phản hồi sau mẫu A** — Hào muốn đòn lan, diện rộng và Lĩnh Vực dứt khoát, tránh lặp lại các vòng tròn. Thổ có chông nhô từ đất, Hỏa đốt một vùng, Thủy tạo mưa, Mộc gọi cây quấn quái, Kim phóng nhiều kiếm. Ý này chỉ áp dụng cho hiệu ứng diện rộng. Chiêu 1 luôn đấm/đá tay không bọc nguyên tố.
- Cuối phiên Claude đang chạy lại kiểm thử hiệu ứng sau khi sửa tên trong test. Chưa thấy kết quả cuối hoặc commit cho lần sửa đó ở mốc trên. Kiểm tra lại trước khi làm trùng. Thứ tự đồ họa Hào muốn là nhân vật và hiệu ứng → map Bìa rừng → quái.
- Hào đã đồng ý dùng Sunny Land và Gothicvania Cemetery của Ansimuz cho map. Claude ghi nhận đã tải vào thư mục tạm ngoài repo. Kiểm tra lại tệp và giấy phép trước khi dùng. Các nguồn đồ họa khác chỉ là tham khảo.

## Quyết định thay thế các bản cũ

- Không có cấp nhân vật. Mỗi HP thực mất của quái cho 1 Tinh Lực và 1 Tinh Năng, kể cả sát thương theo thời gian. Không thưởng thêm khi kết liễu. Cọc tập không cho điểm. Tinh Lực tích lũy, Tinh Năng dùng nâng chỉ số với giá theo chỉ số gốc hiện có. Giữ Chí Mạng.
- Khởi đầu HP 200, KI 100, Công Lực 10, Giáp 0. Không tự hồi HP/KI. Có vật phẩm, ngoại lệ kỹ năng Mộc hồi HP và Hỏa ô 5 hồi KI. Chết hiện bia mộ, về nhà miễn phí đầy HP/KI, giữ TL/TN. Hồi sinh tại chỗ tốn Vàng để sau.
- Trừ Giáp trước khi nhân khắc hệ, tối thiểu 1, phần lẻ làm tròn lên. Kim → Mộc → Thổ → Thủy → Hỏa → Kim. Khắc cộng 12% sát thương và 5 điểm phần trăm cơ hội hiệu ứng, bị khắc giảm 10% sát thương. Boss không chịu điều chỉnh khắc hệ.
- Game chính chọn một hệ khi tạo nhân vật. Bản thử dùng Q/R/T đổi hệ, Dị Biến và Lĩnh Vực. Chiêu 1 có ba đòn 100/100/150%, nối trong 1 giây sau hồi chiêu. Tra [kỹ năng hiện hành](KY_NANG.md), [cân bằng hệ](CAN_BANG_HE.md) và [trần chỉ số](TRAN_CHI_SO.md) trước các bảng cũ.
- Gọi hai mốc là **đột phá lần 1** (1 tỷ TL + 99 Tinh Chất Dị Biến, ô 6–7) và **lần 2** (10 tỷ TL + 99 Tinh Chất Cấm Chú, ô 8). Trần HP/KI lần 2 là 500.000 mỗi chỉ số.
- A/D di chuyển, W/↑/Space nhảy, bấm lại trên không để bay. Bay tốn KI. Mức 1% KI tối đa/giây, ít nhất 1, và rơi sau 1 giây không thao tác hay ra chiêu là thông số thử.
- Ưu tiên mục tiêu chọn bằng tay, Tab hoặc nút đổi mục tiêu. Bấm quái lần hai để tự đánh chỉ bằng chiêu 1. K mở nhân vật. Giữ âm thanh tắt đến khi Hào yêu cầu bật. Không thêm lại rung màn hình.

## Tra cứu thiết kế

Các bản dưới đây lưu nội dung để tra cứu. Ba bản Word được trích sang Markdown, có thể thiếu định dạng và hình minh họa. Tài liệu thiết kế mô tả cả phần chưa triển khai.

| Khi cần | Tài liệu |
|---|---|
| Cốt truyện, thế giới, tiến trình | [Tổng quan v3](nguon-claude/tong-quan-v3.md) và [bàn giao ban đầu](BAN_GIAO.md) |
| Cơ chế chiến đấu | [Kỹ năng và nâng cấp](nguon-claude/ky-nang.md), [ngũ hành](nguon-claude/ngu-hanh.md), [bảng số liệu](nguon-claude/so-lieu-ky-nang.md) |
| Map và quái | [Thiết kế 28 map](nguon-claude/the-gioi.md) là phạm vi dài hạn. PLAN liệt kê 7 map giai đoạn 3. [Bản chốt 15/12](nguon-claude/vang-map-tui-do.md) nêu 5 map luyện công cùng Nhà và Làng, quyền nhặt, chia thưởng, túi và rương. Giữ riêng các mục còn mở. |
| Hệ thống về sau | [Trang bị và đá khảm](nguon-claude/trang-bi.md), [kinh tế và vật phẩm](nguon-claude/kinh-te.md), [nhiệm vụ](nguon-claude/nhiem-vu.md) |

## Lưu ý Unity

Project thực ở `H:\Game`. Editor tại `C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe`. Khi Editor đang mở, chạy batchmode trên bản sao đủ Assets, Packages, ProjectSettings theo [AGENTS](../AGENTS.md). Kiểm tra trạng thái Play và log trước khi đồng bộ. Chép code khi đang Play từng gây NullReference hàng loạt. Chỉ chép thay đổi trong phạm vi kèm .meta. Khi dựng lại scene, tải lại asset sau NewScene nếu tham chiếu bị mất.
