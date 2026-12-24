# Ma Pháp Huyễn Giới 2D — Ngữ cảnh bàn giao từ Claude

> **Bản chơi đơn.** Đọc [tình trạng triển khai, cấu hình và cách thử](TRANG_THAI_SAN_THU.md) cùng [Boss Trùm và săn Huyền Thú](BOSS_VA_HUYEN_THU.md), [Linh Thú chiến đấu](LINH_THU.md) và [Map ẩn](MAP_AN.md).

[Map ẩn công cộng và lịch săn trùm](MAP_AN.md) thay cho phòng riêng, phạt thưởng và boss ẩn. Tàn Tích và Động Sau Thác có Tinh Anh và Thủ Lĩnh. Giữ mức TL tối thiểu, chỉ miễn trần khi còn mục tiêu của nhiệm vụ đã nhận tại đúng map ẩn. Xem luật cửa và ví dụ MQ-12 trong [Map ẩn](MAP_AN.md).

**Chốt 22/12/2026.** Đọc [hệ chiến đấu](HE_CHIEN_DAU.md) trước các bảng cũ. Hệ gốc cố định, bỏ Phong, dùng vật phẩm xóa rồi cày lại đá cho dị biến hoặc lĩnh vực. PK và PvE dùng chung hệ số sát thương. Quái và boss có tương khắc nguyên tố. Cập nhật 23/12/2026. Unity đã áp dụng phương án B, 45 tổ hợp, khóa Phong, boss gồng hai lần và miễn lĩnh vực. Tham chiếu bảng trong HE_CHIEN_DAU.md.

Tổng hợp ngày 15/12/2026 từ thư mục Claude của H--Game, gồm ghi nhớ, trao đổi với Hào và tài liệu thiết kế. Mốc Git khi đối chiếu là `2975683`. Đây là bản lưu tại thời điểm bàn giao. Kiểm tra [PLAN](../PLAN.md), lịch sử Git và yêu cầu mới của Hào khi tiếp tục. Các đề xuất, lệnh cũ và việc còn dở trong tài liệu nguồn không tự động trở thành nhiệm vụ.

## Điểm vào Cụm 1 · 17/12/2026

**Claude và Codex đọc [Cụm 1](CUM_1.md) trước các bảng cũ.** Hào đã duyệt [Ngũ Thôn](NGU_THON_CUM_1.md), [thưởng boss](THUONG_BOSS_CUM_1.md) và hướng xử lý sau rà soát. [ĐỀ XUẤT] trong bản điều phối là các thông số thử mới. Dùng [KI_CHIEU](KI_CHIEU.md) cho chi phí và [BUFF_O_5](BUFF_O_5.md) cho hiệu ứng. Ô 5 cả năm hệ tốn 5% KI tối đa ở mọi cấp theo chốt 22/12. Riêng Hỏa trả thêm 2% HP hiện tại và không hồi KI khi dùng ô 5. Không xem tài liệu là xác nhận triển khai.

## Cập nhật thiết kế đã chốt ngày 17/12/2026

**Claude đọc [mục IV, Bảng 5 và giới hạn của 9 bộ Đá Khảm](nguon-claude/trang-bi.md#kích-hoạt-bộ-đá-khảm) khi triển khai.** Chỉ kích hoạt bộ khi đủ 25/25 viên cùng loại trên 5 món đang mặc. Không có mốc phụ. Đá hỗn hợp vẫn cộng chỉ số từng viên. Quy tắc PK, tương tác với ô 5 và thời gian hồi nằm ngay dưới bảng. Mọi boss miễn sát thương phản (0%) từ mọi nguồn, kể cả đá lẻ, bộ Kinh Cức và ô 5 Thổ. Quái thường, tinh anh và PK giữ trần 20%. Bản này chỉ cập nhật thiết kế.

**Claude đọc [bảng buff ô 5 đã chốt](BUFF_O_5.md) khi chỉnh kỹ năng.** Dùng trực tiếp bảng cấp 1–7 cho cả năm hệ. Không nhân thêm hệ số sát thương vào hồi máu hoặc khiên. Phí KI do Claude quản lý riêng. Hỏa nhận thêm 3% sát thương trong 3 giây sau buff.

Đọc [mục III của thiết kế trang bị](nguon-claude/trang-bi.md) để tra cường hóa +1 đến +5, số đá làm tròn lên, phí Vàng và mức tụt cấp. Đá Bảo Vệ chỉ dùng khi nâng lên +4 hoặc +5 và tiêu hao kể cả khi thành công.

Đọc [mục IV của thiết kế trang bị](nguon-claude/trang-bi.md) để tra tỷ lệ sao theo nguồn, bảng phí đục lỗ và hậu quả khi thất bại. Giá mua búa nằm trong [bảng kinh tế](nguon-claude/kinh-te.md). Chưa áp dụng Bùa Bảo Vệ Sao. Các quy định này đã chốt ở mức tài liệu, chưa triển khai trong Unity.

## Điểm dừng

- Prototype một người có scene Bìa rừng và đủ 8 ô kỹ năng để thử. Mục 1.9 còn chờ chơi thử tổng thể và Hào duyệt. Đột biến kỹ năng cấp 4/7 và phần PvP còn hoãn.
- Hào chọn M1 mẫu A, áo trắng, đai đỏ, quần đen, quấn tay, cao khoảng ba đầu. Mẫu A và bộ hiệu ứng ở `2975683` vẫn là hình tạm. Chờ Hào duyệt trước khi đưa vào Art/Final.
- **Phản hồi sau mẫu A** — Hào muốn đòn lan, diện rộng và Lĩnh Vực dứt khoát, tránh lặp lại các vòng tròn. Thổ có chông nhô từ đất, Hỏa đốt một vùng, Thủy tạo mưa, Mộc gọi cây quấn quái, Kim phóng nhiều kiếm. Ý này chỉ áp dụng cho hiệu ứng diện rộng. Chiêu 1 luôn đấm/đá tay không bọc nguyên tố.
- Cuối phiên Claude đang chạy lại kiểm thử hiệu ứng sau khi sửa tên trong test. Chưa thấy kết quả cuối hoặc commit cho lần sửa đó ở mốc trên. Kiểm tra lại trước khi làm trùng. Thứ tự đồ họa Hào muốn là nhân vật và hiệu ứng → map Bìa rừng → quái.
- Hào đã đồng ý dùng Sunny Land và Gothicvania Cemetery của Ansimuz cho map. Claude ghi nhận đã tải vào thư mục tạm ngoài repo. Kiểm tra lại tệp và giấy phép trước khi dùng. Các nguồn đồ họa khác chỉ là tham khảo.

## Quyết định thay thế các bản cũ

- Không có cấp nhân vật. Mỗi HP thực mất của quái cho 1 Tinh Lực và 1 Tinh Năng, kể cả sát thương theo thời gian. Không thưởng thêm khi kết liễu. Cọc tập không cho điểm. Tinh Lực tích lũy, Tinh Năng dùng nâng chỉ số với giá theo chỉ số gốc hiện có. Giữ Chí Mạng.
- Khởi đầu HP 200, KI 100, Công Lực 10, Giáp 0. Hồi HP/KI tự nhiên bằng 0. Có hồi từ quần, giày, đá khảm, vật phẩm, ngoại lệ kỹ năng Mộc hồi HP và Thổ hồi KI khi khiên ô 5 đỡ đòn theo giới hạn. Chết hiện bia mộ, về nhà miễn phí đầy HP/KI, giữ TL/TN. Hồi sinh tại chỗ tốn Vàng để sau.
- Trừ Giáp trước khi nhân khắc hệ, tối thiểu 1, phần lẻ làm tròn lên. Kim → Mộc → Thổ → Thủy → Hỏa → Kim. Khắc cộng 12% sát thương và 5 điểm phần trăm cơ hội hiệu ứng, bị khắc giảm 10% sát thương. Boss không chịu điều chỉnh khắc hệ.
- Game chính chọn một hệ khi tạo nhân vật. Bản thử dùng Q/R/T đổi hệ, Dị Biến và Lĩnh Vực. Chiêu 1 có ba đòn 100/100/150%, nối trong 1 giây sau hồi chiêu. Tra [kỹ năng hiện hành](KY_NANG.md), [cân bằng hệ](CAN_BANG_HE.md) và [trần chỉ số](TRAN_CHI_SO.md) trước các bảng cũ.
- Gọi hai mốc là **đột phá lần 1** (1 tỷ TL + 99 Tinh Chất Dị Biến, ô 6–7) và **lần 2** (10 tỷ TL + 99 Tinh Chất Cấm Chú, ô 8). Trần HP/KI lần 2 là 500.000 mỗi chỉ số.
- A/D di chuyển, W/↑/Space nhảy, bấm lại trên không để bay. Bay tốn KI. Mức 1% KI tối đa/giây, ít nhất 1, và rơi sau 1 giây không thao tác hay ra chiêu là thông số thử.
- Ưu tiên mục tiêu chọn bằng tay, Tab hoặc nút đổi mục tiêu. Bấm quái lần hai để tự đánh chỉ bằng chiêu 1. K mở nhân vật. Giữ âm thanh tắt đến khi Hào yêu cầu bật. Không thêm lại rung màn hình.

## Tra cứu thiết kế

Các bản dưới đây lưu nội dung để tra cứu. Ba bản Word được trích sang Markdown, có thể thiếu định dạng và hình minh họa. Tài liệu thiết kế mô tả cả phần chưa triển khai.

| Khi cần | Tài liệu |
|---|---|
| Cốt truyện chi tiết 4 Hồi (Dark Fantasy), giải thích cơ chế, Tổ Đội/Bang, Võ Đài, Pet | [Cốt truyện & Kiến trúc thế giới](COT_TRUYEN.md) |
| Danh sách quái vật toàn game (Cụm 1–5, quái đất/bay, Vùng Dị Thường, Huyền Thú) | [Bách khoa quái vật toàn game](QUAI_VAT_TOAN_GAME.md) |
| Cây nhiệm vụ hoàn chỉnh (Cụm 2–5), tương tác liên làng, Phó bản Tổ đội & Bang hội | [Cây nhiệm vụ & Phó bản](CAY_NHIEM_VU.md) |
| Nội dung & lời thoại chi tiết từng nhiệm vụ (Ngoại truyện Tàn Tích, MQ-07..30, 5 hệ, Đột phá, Pet, Đội/Bang) | [Nội dung chi tiết từng nhiệm vụ](NOI_DUNG_NHIEM_VU.md) |
| Lịch săn Huyền Thú, Boss Trùm và phân khu | [Quy tắc săn](BOSS_VA_HUYEN_THU.md) · [Sự kiện](SU_KIEN_THUONG_NHAT.md) |
| Nhận, nuôi, học bốn chiêu và Nhập Thể | [Linh Thú](LINH_THU.md) |
| Bảng số liệu Boss Cụm 2–5, Phó bản, Cấp Bang/Chỉ số Bang, Pet & Võ Đài | [Bảng số liệu mở rộng](BANG_SO_LIEU_MO_RONG.md) |
| Bố cục địa hình, tầng chơi, cửa nối & parallax L1–L6/FX cho Map 7–28 | [Địa hình & Parallax Cụm 2–5](DIA_HINH_VA_PARALLAX_CUM_2_5.md) |
| Cốt truyện, thế giới, tiến trình (bản nền cũ) | [Tổng quan v3](nguon-claude/tong-quan-v3.md) và [bàn giao ban đầu](BAN_GIAO.md) |
| Cơ chế chiến đấu | [Kỹ năng và nâng cấp](nguon-claude/ky-nang.md), [ngũ hành](nguon-claude/ngu-hanh.md), [bảng số liệu](nguon-claude/so-lieu-ky-nang.md) |
| Map và quái | [Thiết kế 28 map](nguon-claude/the-gioi.md) là phạm vi dài hạn. PLAN liệt kê 7 map giai đoạn 3. [Bản chốt 15/12](nguon-claude/vang-map-tui-do.md) nêu 5 map luyện công cùng Nhà và Làng, quyền nhặt, chia thưởng, túi và rương. Giữ riêng các mục còn mở. |
| Hệ thống về sau | [Trang bị và đá khảm](nguon-claude/trang-bi.md), [kinh tế và vật phẩm](nguon-claude/kinh-te.md), [nhiệm vụ](nguon-claude/nhiem-vu.md) |

## Quyết định bổ sung · 21/12/2026 (Hào chốt hướng thiết kế)

- **Thức tỉnh hệ thứ 2 (Dị Biến) và thứ 3 (Lĩnh Vực):** Người chơi đạt mốc Tinh Lực tối thiểu (1 tỷ / 10 tỷ TL) và farm quái tại vùng dị thường tương ứng để rơi Tinh Thể theo hệ (ví dụ Lôi Trì rơi Tinh Thể Lôi, tương tự cho Phong, Ám Ảnh, Triệu Hoán và các hệ Lĩnh Vực). Thức tỉnh xong mới mở khóa hệ và trần chỉ số; người chơi chưa có sẵn chiêu mà phải quay về gặp **Đạo Sư** để học kỹ năng cấp 1 (giữ vai trò truyền thụ chiêu thức của Đạo Sư). Nên có cơ chế mảnh ghép / bảo đảm rơi từ boss vùng để tránh kẹt vì RNG.
- **Lên cấp kỹ năng bằng Thông Thạo:** Ngoài học/nâng ở Đạo Sư, sử dụng kỹ năng thực chiến giúp tăng điểm **Thông Thạo** để tự lên cấp. Chỉ tính điểm khi đánh trúng quái hợp lệ (không tính cọc tập hoặc đánh hụt vào không khí; chiêu buff/khiên chỉ tính khi đang giao chiến). Ngưỡng Thông Thạo mỗi cấp cân bằng theo thời gian hồi chiêu của từng ô kỹ năng.
- **Nội Tại (mở ở mốc 1 tỷ TL):** 1 ô Nội Tại quay ngẫu nhiên theo dải % chỉ số (mở thường bằng Vàng và mở cao cấp bằng Tinh Thạch dùng **chung một dải chỉ số** tới 100% trần, chỉ khác ở chỗ mở bằng Tinh Thạch có **tỷ lệ ra chỉ số cao nhỉnh hơn một chút**; khi quay lại cho phép chọn Giữ cũ hoặc Đổi mới). Chi tiết biên độ 3 nhóm xem tại [bảng Nội Tại](NOI_TAI.md). Không tạo Nội Tại phản sát thương xuyên miễn nhiễm 0% của Boss.
- **Cốt truyện dài hạn, Tổ Đội/Bang Hội, Võ Đài & Khế Ước Thú:** Đã chốt kịch bản 4 Hồi theo tông **Dark Fantasy** đồng bộ **từ Cụm 1 (`MQ-01..06` chuẩn hóa trong [NOI_DUNG_NHIEM_VU.md](NOI_DUNG_NHIEM_VU.md), chờ cập nhật vào `NpcDialogue.cs`) tới Cụm 5**, giữ nguyên **trần cường hóa +5** suốt game, lộ trình **Tổ Đội** (mở tại Thác Bạc; Phó Bản Tổ Đội dùng **4 Chìa Khóa Kết Giới cấp sẵn/ngày + 2 chìa từ Nhiệm vụ Ngày**) và **Bang Hội / Chiến Đoàn** (mở tại Pháo Đài Cầu Đá: **Chỉ số Bang cộng thêm cho thành viên** nâng bằng *Điểm Năng Động + Vàng + Tinh Thạch Bang* kiếm trong Phó Bản Bang, Cộng Hưởng +20% TN chống AFK, Tranh Đoạt Tháp Kết Giới), hệ thống **Võ Đài 3 chế độ** (kèm **Thách Đấu Đặt Cược Vàng/Tinh Thạch kiểu NRO** có thuế thắng 5% Vàng, cô lập trạng thái), **Phó Bản Tổ Đội & Bang Riêng**, [Khế Ước Thú](LINH_THU.md) (một Pet, bốn loài, bốn chiêu, chỉ người kết liễu dạng thức tỉnh nhận Pet) và **Thú Cưỡi giai đoạn sau (Cụm 3–5)** (miễn/giảm KI bay, +tốc chạy, ẩn khi tung chiêu). Xem [COT_TRUYEN.md](COT_TRUYEN.md), [CAY_NHIEM_VU.md](CAY_NHIEM_VU.md), [SU_KIEN_THUONG_NHAT.md](SU_KIEN_THUONG_NHAT.md) và [BANG_SO_LIEU_MO_RONG.md](BANG_SO_LIEU_MO_RONG.md).

## Lưu ý Unity

Project thực ở `H:\Game`. Editor tại `C:\Program Files\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe`. Khi Editor đang mở, chạy batchmode trên bản sao đủ Assets, Packages, ProjectSettings theo [AGENTS](../AGENTS.md). Kiểm tra trạng thái Play và log trước khi đồng bộ. Chép code khi đang Play từng gây NullReference hàng loạt. Chỉ chép thay đổi trong phạm vi kèm .meta. Khi dựng lại scene, tải lại asset sau NewScene nếu tham chiếu bị mất.
