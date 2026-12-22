# Kế hoạch triển khai · 5 hệ và hiệu năng giao tranh

Đọc cùng [thiết kế chiến đấu](THIET_KE_CHIEN_DAU_5_HE.md), [PLAN](../PLAN.md) và [ngữ cảnh](NGU_CANH.md). Mốc khảo sát `5dbf7b9`. **[ĐỀ XUẤT]** Toàn bộ gói việc dưới đây đang chờ triển khai. Các cột nghiệm thu là yêu cầu cho lần làm sau. Chưa có phép đo sau thiết kế này.

## 1. Chọn việc đầu tiên bằng số liệu

Máy thử dùng Iris Xe và hai luồng CPU logic, một Unity job worker. Bài đo PlayMode 10 nhân vật tại Hang Sói, hai người mỗi hệ, cả tám ô cấp 7. Mỗi trường hợp lấy trung vị ba lượt 12 giây. Biến thể này mở kỹ năng ngoài tiến trình để ép tải. Chưa đại diện cho máy yếu thật, bản phát hành hay máy chủ.

| Sau lần tối ưu trước | FPS | P99 (ms) | Khung trên 16,67 ms | Lệnh vẽ trung bình |
|---|---:|---:|---:|---:|
| 720p lệch nhịp | 121,7 | 29,8 | 5,27% | 149 |
| 720p đồng loạt | 130,9 | 28,2 | 5,13% | 150 |
| 1080p lệch nhịp | 113,9 | 30,1 | 7,02% | 150 |
| 1080p đồng loạt | 126,5 | 25,7 | 4,08% | 151 |

Trong 17.565 khung của `Logs/Weak-Optimized/finalfx.csv` có 855 khung chậm. 41/228 khung có ít nhất 5 lượt tung chiêu bị chậm (17,98%). Nhưng 482/855 khung chậm không ghi nhận lượt tung hay trúng mới. Chỉ tối ưu lúc bấm phím sẽ bỏ sót phần lớn các khung chậm. Cần tách chi phí hiệu ứng đang chạy, HUD, cập nhật nền, GPU, chờ trình điều khiển, gom rác và Editor. Đây là tương quan, chưa kết luận nguyên nhân. Tệp đo và kịch bản nằm trong Logs cục bộ, không đi theo Git.

**Mục tiêu thử.** Trên máy yếu thật, ưu tiên 720p mức Thấp, 10 người cùng boss. Đo không khóa FPS trước, phấn đấu P99 ≤ 16,67 ms và không quá 1% khung vượt 16,67 ms ở cả hai kiểu đánh. Kiểm tra thêm bản khóa 60 Hz bằng khoảng cách giữa khung trình chiếu, đếm các lần lỡ nhịp 33,3 ms và chuỗi khựng liên tiếp. Đạt P99 không đồng nghĩa mọi khung đều đạt. 1080p và 20/30 người là bài thử sức chịu tải riêng.

## 2. Chia việc và bàn giao

Mỗi hàng là một thay đổi độc lập có kiểm thử. Các vai trò dưới đây phân định người phụ trách khi triển khai. Không sửa đồng thời cùng tệp. Lưu mốc trước và sau mỗi gói, giữ nguyên dữ liệu kỹ năng khi đo hiệu năng.

| Mã · phụ trách | Sau | Phạm vi và đầu ra | Điều kiện nghiệm thu |
|---|---|---|---|
| A1 · Kiểm thử | Đầu tiên | Chuẩn hóa lại bài đo từ CrowdPerf.cs.txt trong Logs cho bản build thử. Ghi thời gian khung, CPU chính, render, GPU nếu có, GC, bộ nhớ, lượt tung/trúng, số người trong camera, số thực thể | Chạy lại được từ checkout sạch. Ghi máy và cấu hình. Không tính lúc tải map vào giao tranh, báo thời gian tải riêng |
| A2 · Chiến đấu | A1 | Khóa bộ kiểm thử về thời điểm trúng, danh sách đích, KI, HP, phe, khiên, khống chế và thưởng. Đối chiếu AreaSkill, SupportSkill, SkillTargets, DashSkill | Hai người lạ không nhận buff đội. Hai đội cùng map và hai map trùng tọa độ không tác động chéo. Có trận đối chứng trước thay đổi |
| A3 · Hiệu năng | A1 | Gắn mốc đo cho tìm đích, xử lý đòn, cập nhật HUD, hiệu ứng tồn tại và dựng nền. So đứng yên, chạy/bay, đánh không hình phụ, đánh đủ hiệu ứng. So bản độc lập với Editor | Xác định ba nguồn tốn thời gian nhất theo P99 và số khung chậm. Không quy lỗi cho CPU khi chưa kiểm tra GPU |
| B1 · Chiến đấu | A2, A3 | Tái sử dụng danh sách mục tiêu từng lượt trong AreaSkill, tách danh sách hồi. Đo lại SkillZone, StagedFx, HitSpark, số sát thương. Chỉ chuẩn bị trước loại phát sinh nhiều | Hai lần tung chồng nhau không thay danh sách của nhau. Không hụt nhịp, không tăng bộ nhớ liên tục sau 20 trận |
| B2 · Đồ họa | A2, A3 | DomainStage, DomainContour, DomainField. Tái sử dụng phần hiển thị và bộ đệm độ cao, đo việc dùng chung vật liệu với tham số riêng. Tách vòng đời hình và logic | Thử 10 người cùng vận, ngắt, thay vùng, đổi map. Không sót lớp tối, lệch dốc, rò vật liệu hay dùng nhầm địa hình |
| B3 · Đồ họa và UI | B1, B2 | Mở rộng CombatDetail theo khoảng cách và số người thấy được. Gộp hình phụ ở điểm trúng. Giữ tùy chọn số sát thương | Thấp/Vừa/Cao có cùng nhật ký chiến đấu với đầu vào cố định. Đổi mức giữa trận không xóa cảnh báo |
| B4 · Thế giới | A3 | Tách nhịp thay sprite khỏi camera, chỉnh NPC, quái, cỏ, lá, mây, lớp xa. Kiểm tra ParallaxLayer và vật gắn đất | Chạy và bay qua 35 địa điểm cùng Trạm. Dốc, cổng, đá, cây, bóng chân không trôi hoặc giật. NPC dùng khung vẽ, không co ảnh |
| B5 · Tài nguyên | A3 | Thử atlas ở một tuyến và một bộ kỹ năng trước. Đối chiếu Frame Debugger, VRAM, lượt vẽ, tải map và rò mép | Chỉ mở rộng nếu có lợi đo được. Thử 10 lần qua lại giữa hai làng, không nhân đôi texture hay mất icon |
| C1 · Thiết kế hình | A2, B3 | Làm mẫu Thủy 3–4 và Mộc 3–4 trước, đối chiếu clip solo và 10 người. Sau đó Kim, Hỏa, Thổ và ô 1–2, 5 của cả năm hệ | Thấy lướt ngay khung đầu, mây ghép rõ, hồi đúng người. Nhận ra hệ khi tắt màu. Tín hiệu xuất hiện đúng nhịp ở cấp 1, 4, 7 |
| C2 · Chiến đấu và UI | C1, B2 | Dị Biến, Lĩnh Vực, biểu tượng trạng thái, báo miễn nhiễm, mô tả ngắn tại tab Kỹ năng | Phân biệt 4 Dị Biến và 3 vùng. Địa hình che đúng, vùng bám dốc. Không hiện đóng băng giả, không làm tối chồng |
| C3 · Cân bằng | C1, C2 | Chạy riêng 5 hệ solo, 5 người khác hệ, đội trùng hệ, thiếu hồi hoặc thiếu tank, 10 người tranh boss, 25 cặp PK có thứ tự và 3v3 | Ghi thời gian hạ mục tiêu, sát thương 4 giây và 60 giây, hồi thực, khiên hấp thụ, KI, thời gian bị khóa, cơ hội phản ứng. Đề xuất chỉnh từng hệ số sau khi có dữ liệu |
| D1 · Kiểm thử phát hành | B3–B5, C3 | Chạy ma trận ở mục 4, báo cáo so sánh theo từng cấu hình. Xác định nút thắt còn lại | Đạt mục tiêu ở cả hai kiểu đánh hoặc ghi rõ trường hợp chưa đạt và gói cần mở lại. Không suy ra FPS từ số lệnh vẽ |

**Thứ tự làm trước.** A1 → A2 và A3 → B1 hoặc B2 tùy số liệu. B4 có thể làm riêng khi số liệu chỉ ra tải nền. Không chờ làm đủ Cụm 2–5 mới đo. Dùng Phòng Thử cho các hệ thống chưa có nội dung thật. Mỗi thay đổi kèm cách tắt hoặc hoàn tác riêng, chạy EditMode và PlayMode liên quan trên bản sao khi Unity đang mở.

## 3. Quy chuẩn hình ảnh và tải máy [ĐỀ XUẤT]

- Tọa độ hiển thị của người chơi, camera, đạn, mây và nền cuộn nội suy theo từng khung. Tần suất thay sprite thử nghiệm gồm đứng 8, chạy 12–15, đánh 18–24, kỹ năng 20–24, quái nghỉ 6–8, quái đi 12, NPC 6–8 khung/giây. Duy trì đúng thời lượng gốc. Không ép các sprite vốn ít khung phải cập nhật nhiều hơn.
- Cây cỏ thử 8–12, mây 10, chi tiết xa 5–8 lần/giây cho trạng thái trang trí. Chia pha cập nhật giữa các cây. Không hạ tần suất quét va chạm, điều khiển, sát thương hay dịch chuyển camera. Tắt hình ngoài khung có lề, giữ thời gian sống, âm báo cần thiết và trạng thái khi hiện lại.
- Mức Thấp thử chia gần/xa tại 60% nửa chiều rộng camera tính từ người chơi, dùng ngưỡng trở về 50% để tránh bật tắt liên tục. Bản thân và nguy hiểm hướng vào mình luôn ưu tiên. Người gần giữ đòn chính, còn khoảng 30% hạt phụ. Người xa bỏ hạt, dư ảnh và hào quang trang trí. Nếu nhiều người đánh một điểm, giữ một chớp phụ mỗi loại trong 50 ms tại điểm đó. Không gộp sự kiện sát thương hoặc đổi quyền Last Hit.
- Mức Vừa giữ tạo hình chính và giảm trang trí khi đông. Cao giữ chi tiết. Luôn đọc được hướng đạn, vùng nguy hiểm, điểm rơi của đòn boss, mất điều khiển và thời hạn buff. Hiển thị trạng thái bằng cả hình dạng. Không thay tùy chọn số sát thương người khác khi chuyển mức.
- Thử atlas theo nhóm nhân vật, UI, quái từng cụm và kỹ năng theo tần suất cùng xuất hiện. So atlas chung cho đòn cơ bản với tách 5 hệ trong cảnh đủ 5 hệ. Không mặc định tách càng nhiều càng tốt. Point, không nén, 32 px/unit, chừa mép, sprite gắn qua dữ liệu hoặc prefab. Không gỡ tài nguyên HUD hay hiệu ứng còn người dùng khi đổi map.

## 4. Bài đo và kiểm thử công bằng

1. Tách bài đúng tiến trình Cụm 1 chỉ ô đã học, bài ép tải đủ 8 ô, bài 5 người đã có tổ đội và bài 10 người chia hai đội. Soát 1/5/10/20/30 nhân vật, 720p/1080p, Thấp/Vừa/Cao. Thử lần lượt theo gói, chạy đủ ma trận khi bàn giao. Tách Pet, linh thú triệu hoán, thú cưỡi và quái bay thành lượt riêng.
2. Dùng cùng bản đồ, camera, seed, lịch đầu vào, cấp, trang bị và cấu hình máy. Khởi động 10 giây, đo 60 giây × 3 mỗi kịch bản chính, đảo thứ tự trước/sau. Tách đo chiêu đầu lúc chưa có bộ đệm. Chạy thêm 12 giây theo kịch bản cũ để so lịch sử, không trộn mẫu khác độ dài.
3. Ghi P50/P95/P99, FPS, tỷ lệ trên 16,67 và 33,33 ms, khung tệ nhất, GC mỗi khung, đỉnh RAM/VRAM và số lần giật liên tiếp. Kịch bản đủ 10 người trong hình phải kiểm tra từng khung. Nếu có người ra khỏi camera, báo riêng. Tách số liệu Profiler có chi phí đo khỏi bản chạy thường.
4. So nhật ký theo từng lượt dùng và mục tiêu với thời gian mô phỏng cố định. Cùng trạng thái cuối, đòn chí mạng, HP/KI, thời điểm khống chế, kết liễu, nhiệm vụ và quyền thưởng. Tránh để random của hình ảnh dùng chung chuỗi ngẫu nhiên chiến đấu.
5. Kiểm tra cọc, đánh hụt, đổi map giữa chừng, người đến muộn, mất đích, boss hai pha và người vào/ra vùng nhiều lần. Hai người chơi cùng tên hay cùng tọa độ ở hai phòng phải được tách bằng định danh.
6. 1.000 người trên 100 map là bài máy chủ tương lai. Mỗi map 10 người và một boss. Chỉ gửi sự kiện cho người quan sát hợp lệ. Đo thời gian xử lý nhịp máy chủ P99, lượng tin gửi/nhận, RAM, độ trễ và tính đúng khi đổi phòng hoặc tranh Last Hit. Không dựng 100 cảnh trên máy người chơi rồi dùng FPS đó kết luận sức chứa server.

## 5. Tích hợp tám tài liệu mới theo tiến trình

| Gói nội dung | Việc bàn giao | Phép thử bắt buộc |
|---|---|---|
| E1 · [Cốt truyện](COT_TRUYEN.md), [cây nhiệm vụ](CAY_NHIEM_VU.md), [lời thoại](NOI_DUNG_NHIEM_VU.md) | So khớp mã nhiệm vụ, NPC, điều kiện, thoại và phần thưởng từ MQ-01 đến MQ-30. Giữ bốn hồi, 5 tuyến quê, lời thoại theo quái thật từng hệ. Tinh linh chỉ báo tiến độ | MQ-02 mở trạm. Ghi rõ nhãn MQ-03 ở đoạn Vân Chi là mốc đề xuất cho ngoại truyện, không khóa lại trạm. MQ-06 mở đường tới Thác Bạc. MQ-07 mới mở tổ đội. Ngoại truyện không chặn chính tuyến |
| E2 · [Quái](QUAI_VAT_TOAN_GAME.md), [địa hình](DIA_HINH_VA_PARALLAX_CUM_2_5.md) | Giữ 35 loài của Cụm 1. Thử lát cắt đầu ở Thác Bạc và vùng chiến đấu kế bên rồi đến Cầu Đá, Rừng Sâu và Thành Phố. Tách quái đất/bay, bốn vùng Dị Thường và ba Điểm Quy Tắc | Đất L6 đứng yên, đủ thứ tự tám lớp, dốc đi bộ tối đa 1:2. Quái tránh dốc và cổng, không chồng nhau. Bay vượt vách tới NPC hoặc quái trên cao, không đánh xuyên phòng |
| E3 · [Nội Tại](NOI_TAI.md), Thông Thạo và thức tỉnh | Sau A2 dựng sổ lượt dùng hợp lệ, sau E1 nối điều kiện học tại Đạo Sư. Thử các mốc TL trước, đúng và sau 1 tỷ và 10 tỷ | Học chứ không tự có chiêu sau thức tỉnh. Quay Nội Tại có giữ/đổi, cùng trần hai tiền tệ. Không tính cọc, chiêu hụt hoặc cộng theo số hạt |
| E4 · [Bảng mở rộng](BANG_SO_LIEU_MO_RONG.md) | Sau E1 và A2 tách phòng tổ đội 2–5 người, phó bản 4+2 chìa/ngày, bang tại Cầu Đá, cộng hưởng TN chống AFK, ba chế độ võ đài. Phân tách chỉ số trang bị, bang và Pet | Không nhận buff từ phòng khác. Ngoài đấu trường không can thiệp người đang đấu. Khôi phục trạng thái khi thoát. Kiểm tra đối soát cược và thuế thắng 5% Vàng theo bảng trước khi mở giao dịch |
| E5 · [Sự kiện](SU_KIEN_THUONG_NHAT.md), Pet và thú cưỡi | Sau E4 kiểm tra boss hai pha, lịch ngày/tuần và bốn lễ hội. Một Pet chính, bốn ô trang bị riêng, không kích hoạt bộ 25 viên lần hai. Thú cưỡi ẩn khi tung chiêu | Không lẫn hai bảng quyền thưởng bên dưới. Tách đóng góp mỗi pha, không nhận thưởng trùng khi đổi map, ngắt kết nối hoặc chuyển ngày |

### Các điểm phải phân biệt trước khi triển khai

- **Phe và đội.** Cụm 1 cá nhân chung map, ô 5 chỉ hưởng phần bản thân. Khi có đội chốt thành viên trong tầm lúc dùng, cơ bản Mộc 96 px, còn lại 192 px. Trong SupportSkill.Share đang chọn theo phe và khoảng cách. Kiểm tra thêm tư cách thành viên trước khi dùng cho nhiều người thật. Cùng phe chưa đủ để nhận buff. Tách trường hợp thử nghiệm mô phỏng đồng đội khỏi quyền thực tế.
- **Boss thường Cụm 1.** Theo [thưởng boss](THUONG_BOSS_CUM_1.md), Last Hit không cần 5%, độc quyền đồ dưới đất 30 giây. Top 1 có rương riêng. Đóng góp ≥5% HP gốc và còn ở map nhận gói tham gia. Không tự cộng điểm xếp hạng từ hồi máu. Đo riêng nguy cơ Mộc và Thổ hụt thưởng để trình Hào nếu cần điều chỉnh.
- **Cuồng Thú.** Pet thuộc người kết liễu hợp lệ đạt ≥1% HP pha 2. Nếu không đạt thì lùi về người đánh gần cuối đủ ngưỡng. Top 1 và gói ≥5% pha 2 xét riêng, không phát Pet cho cả đội. Cần chốt xử lý nếu không có ai hợp lệ trước khi mở sự kiện.
- **Nội dung đang chỉnh.** Không ghi đè các bản sửa nhiệm vụ, thoại và tài liệu gốc đang có trong workspace. Các liên kết tài liệu mới dùng bản cục bộ của Hào. Khi chia sẻ nhánh cần đưa các tệp nguồn đã được chủ dự án duyệt đi kèm.
