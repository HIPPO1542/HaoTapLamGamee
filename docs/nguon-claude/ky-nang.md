# TÀI LIỆU THIẾT KẾ HỆ THỐNG KỸ NĂNG & NÂNG CẤP

Dự án: Ma Pháp Huyễn Giới 2D • Phiên bản chuẩn hóa cân bằng 8 Ô Kỹ Năng & 7 Cấp Độ

I. HỆ THỐNG NGŨ HÀNH & HIỆU ỨNG NGUYÊN TỐ CƠ BẢN

Lưu ý cân bằng: Chỉ số nội tại chỉ nhận từ Hệ Khởi Đầu. Các hiệu ứng khống chế cứng (Đóng băng, Choáng) áp dụng Thời gian hồi nội tại (ICD) 6s - 8s trên cùng một mục tiêu để chống khóa chết (Stunlock).

| Hệ | Tỷ lệ kích hoạt | Hiệu ứng gây ra | Chỉ số nội tại | Chi tiết cơ chế hiệu ứng |
| --- | --- | --- | --- | --- |
| Kim | 15% | Chảy máu (4s) | +6% Sát thương | Mục tiêu chịu thêm 25% sát thương chí mạng từ mọi đòn đánh và mất nhẹ máu theo % sát thương vật lý mỗi giây. |
| Mộc | 15% | Trúng độc (4s) | +10% Máu | Giảm 25% giáp và giảm 30% hiệu quả hồi phục (máu/năng lượng) của đối thủ trong suốt 4s. |
| Thủy | 12% | Đóng băng (1.5s) | +10% Năng lượng | Tê cứng 1.5s (không thể di chuyển/dùng chiêu). Hết đóng băng bị làm chậm 35% tốc chạy & tốc đánh trong 2.5s. |
| Hỏa | 15% | Thiêu đốt (4s) | +4% Sát thương +5% Năng lượng | Mỗi giây đốt 1.5% máu tối đa (tổng 6% máu trong 4s; có giới hạn sát thương tối đa/giây khi đánh Boss). |
| Thổ | 15% | Choáng (1.2s) | +5% Máu +8% Giáp | Choáng 1.2s (không thể cử động/xài kỹ năng). Hết choáng bị áp chế mất khả năng bay trong 2.5s. |

II. BỘ KỸ NĂNG QUA TỪNG GIAI ĐOẠN ĐỘT PHÁ (8 Ô KỸ NĂNG)

1. Bảng 1: Giai đoạn Khởi đầu – Ngũ Hành Cơ Bản (Mở Ô 1 đến Ô 5)

Mỗi hệ đảm nhận một vai trò chiến thuật riêng biệt thông qua Ô 4 và Ô 5. Ô 1 giữ nguyên quy tắc cận chiến đấm/đá bọc nguyên tố (không dùng vũ khí).

| Ô Kỹ Năng | Kim (Sát thủ / Phá Boss) | Mộc (Trị liệu / Độc sư) | Thủy (Khống chế / Bảo kê) | Hỏa (Pháp sư Dọn quái) | Thổ (Đỡ đòn / Tanker) |
| --- | --- | --- | --- | --- | --- |
| Ô 1: Cận chiến | Thiết Quyền Kim Quang Đấm/đá bọc kim khí, đòn thứ 3 tăng tỷ lệ gây Chảy máu. | Đằng Mộc Cước Cú đá quấn dây leo gai, có tỷ lệ gây Trúng độc và hút nhẹ máu. | Hàn Băng Chưởng Đấm/đá mang hàn khí, làm chậm nhẹ và tích tụ Đóng băng. | Viêm Long Quyền Đấm/đá bùng lửa gây sát thương lan phía trước, dễ gây Thiêu đốt. | Bàn Thạch Cước Đòn đánh bọc đá tảng, đẩy lùi nhẹ và có tỷ lệ gây Choáng. |
| Ô 2: Đơn mục tiêu | Xuyên Tâm Chỉ Bắn luồng kim khí tốc độ cao, sát thương chí mạng cực lớn. | Độc Châm Liên Xạ Bắn 3 gai độc tầm xa, cộng dồn sát thương nếu địch đang Trúng độc. | Thủy Tiễn Xoáy Bắn mũi tên nước xoáy sâu, tăng sát thương lên địch bị làm chậm. | Hỏa Cầu Nén Phóng cầu lửa phát nổ tại điểm chạm, sát thương bùng nổ đơn mục tiêu. | Phi Thạch Kích Ném tảng đá lớn vào 1 kẻ địch, sát thương tính theo % Giáp hiện tại. |
| Ô 3: Cơ động | Ảnh Kim Độn Lướt cực nhanh xuyên qua kẻ địch, để lại tàn ảnh chém phụ phía sau. | Lướt Dây Leo Phóng dây leo kéo bản thân tới vị trí chỉ định hoặc bật lùi giữ khoảng cách. | Thủy Lưu Bộ Hóa thành dòng nước lướt đi, miễn nhiễm làm chậm trong lúc di chuyển. | Hỏa Diệm Xung Bùng nổ lửa dưới chân để lướt tới, để lại vệt lửa đốt nhẹ trên đường qua. | Địa Long Độn Lặn xuống mặt đất lao tới mục tiêu và húc văng nhẹ kẻ địch khi trồi lên. |
| Ô 4: Chuyên biệt vai trò | Loạn Vũ Kim Châm Trút mưa kim châm dồn dập vào vùng hẹp (chuyên dồn sát thương Boss). | Vùng Bào Tử Sinh Mệnh Tạo bãi cỏ độc rút máu quái và hồi máu liên tục cho đồng đội. | Hàn Băng Trận Tạo vùng sương giá diện rộng làm chậm quái và tích nhanh Đóng băng. | Liệt Hỏa Bạo Oanh Triệu hồi cột lửa khổng lồ diện rộng (AOE lớn nhất để dọn bãi quái). | Địa Chấn Khiêu Khích Dậm mạnh xuống đất tạo sóng xung kích kéo quái lại gần và hút sát thương. |
| Ô 5: Hỗ trợ / Sinh tồn | Sát Ý Bộc Phát Tăng mạnh sát thương chí mạng và tốc độ đánh trong 5s, giảm 15% giáp. | Kết Giới Mộc Linh Tạo vòng bảo hộ hồi lượng máu lớn và xóa hiệu ứng xấu cho đồng đội. | Thủy Giáp Hộ Thể Tạo giáp nước hấp thụ sát thương và giảm 20% sát thương nhận vào. | Cuồng Viêm Nội Tức Hy sinh 10% máu hiện tại để hồi ngay 35% năng lượng và tăng 20% sát thương. | Bất Hoại Kim Thân Tạo khiên đá dày theo % máu tối đa, tăng mạnh giáp và phản sát thương. |

2. Bảng 2: Đột phá lần 1 (Mốc 1 tỷ TL) – Hệ Dị Biến (Mở Ô 6 và Ô 7)

Người chơi được tự do chọn 1 trong 4 hệ Dị Biến bất kể hệ khởi đầu. Không cộng thêm chỉ số nội tại; áp dụng giảm 50% thời gian khống chế nếu nối tiếp khống chế cứng trong vòng 6s.

| Ô Kỹ Năng | Lôi (Sát thương lan / Ngắt chiêu) | Phong (Gom quái / Đẩy lùi) | Ám Ảnh (Suy yếu / Khóa chân) | Triệu Hoán (Hỗ trợ chiến đấu / Giam cầm) |
| --- | --- | --- | --- | --- |
| Ô 6: Tấn công đặc trưng | Thiên Lôi Giáng Thế Giật tia sét lớn đánh trúng 1 mục tiêu rồi nảy lan tối đa 3 kẻ địch xung quanh (sát thương giảm 20% mỗi lần nảy). | Cuồng Phong Trảm Tạo cơn lốc xoáy di chuyển về phía trước, hút gom quái vật trên đường đi vào tâm bão và gây sát thương liên tục. | Ám Hồn Thực Tâm Phóng luồng hắc khí ăn mòn mục tiêu, gây sát thương duy trì 4s và giảm 30% khả năng hồi máu / tầm nhìn của địch. | Triệu Hồi Linh Thú Gọi linh thú nguyên tố tồn tại 10s (máu bằng 30% máu chủ nhân), tự động tấn công và chia sẻ 15% sát thương nhận vào. |
| Ô 7: Khống chế Dị Biến | Lôi Ngục Tê Liệt Tạo lưới điện gây Tê liệt 1.2s, ngắt lập tức kỹ năng đang vận lực của Boss và giảm 30% tốc đánh sau đó. | Bão Tố Đẩy Lùi Bung luồng gió cực mạnh đẩy lùi toàn bộ kẻ địch áp sát ra xa (không đẩy được Boss lớn) và tăng 25% tốc chạy bản thân trong 3s. | Xiềng Xích Bóng Tối Triệu hồi bóng đen Trói chân mục tiêu tại chỗ trong 1.8s (địch vẫn đánh trả và dùng chiêu được, chỉ không thể di chuyển). | Lồng Giam Hư Không Ra lệnh cho linh thú tạo Kết giới giam cầm nhốt kẻ địch trong vùng nhỏ 2s (địch di chuyển được bên trong nhưng không thể ra ngoài). |
| Điểm yếu / Cân bằng | Tiêu hao Mana cao hơn 20% so với hệ khác; giảm hiệu quả lên mục tiêu đang có Khiên đá (Thổ). | Sát thương cơ bản thấp nhất trong 4 hệ Dị Biến; thiên về điều hướng và thả diều. | Sát thương dồn tức thì yếu; bị khắc chế mạnh bởi Lĩnh Vực Quang. | Linh thú có thể bị đánh chết sớm; thời gian hồi chiêu chỉ bắt đầu đếm sau khi linh thú biến mất. |

3. Bảng 3: Đột phá lần 2 (Mốc 10 tỷ TL) – Lĩnh Vực / Quy Tắc (Mở Ô 8)

Người chơi tự do chọn 1 trong 3 Lĩnh Vực. Tại một khu vực chỉ tồn tại 1 Lĩnh Vực duy nhất (Lĩnh Vực bật sau sẽ đè hoặc triệt tiêu Lĩnh Vực bật trước nếu ngang lực chiến).

| Ô Kỹ Năng | Lĩnh Vực Không Gian (Khống chế chiến trường) | Lĩnh Vực Tâm Linh (Áp chế & Đảo lộn) | Lĩnh Vực Quang (Thanh tẩy & Trừng phạt) |
| --- | --- | --- | --- |
| Ô 8: Lĩnh Vực Tối Thượng (Duy trì 5s) | Hư Không Đoạn Tuyệt Tạo kết giới không gian méo mó. Cấm mọi kỹ năng dịch chuyển/lướt (Ô 3) bên trong vùng; giảm 35% sát thương đạn đạo tầm xa bay qua vùng; tăng 15% tốc độ hồi chiêu cho chủ nhân. | Huyễn Cảnh Mê Tâm Bao phủ chiến trường bằng sóng tinh thần. Kẻ địch trong vùng bị Hoảng loạn (đảo ngược phím di chuyển trong 1.5s đầu), giảm 20% phòng thủ và mất nhẹ năng lượng mỗi giây. | Thánh Quang Thẩm Phán Triệu hồi cột sáng rực rỡ. Xóa bỏ 1 hiệu ứng xấu cho đồng minh mỗi 2s và hồi 3% máu tối đa/giây; gây sát thương chuẩn liên tục lên kẻ địch hệ Ám Ảnh và Quái vật. |
| Ưu thế & Bất lợi | Ưu thế: Khắc chế cứng hệ đánh nhanh, thả diều (Kim, Phong, Thủy). Bất lợi: Không tăng sát thương trực tiếp, yếu khi bị tanker lao vào tay đôi. | Ưu thế: Phá vỡ đội hình, làm rối loạn nhịp combo đối thủ. Bất lợi: Người chơi kỹ năng cao vẫn căn phím đi ngược được; giảm 50% tác dụng lên Boss. | Ưu thế: Cực mạnh khi đánh tổ đội, đi phó bản, chống độc/lửa. Bất lợi: Phạm vi vùng nhỏ nhất; bị đẩy ra khỏi vùng là mất toàn bộ tác dụng. |

III. CHỈ SỐ KỸ NĂNG THEO TỪNG CẤP ĐỘ (CẤP 1 ĐẾN CẤP 7)

Mọi kỹ năng (kể cả Ô 1) đều tiêu hao Mana. Nâng cấp không tăng thời gian khống chế cứng (Choáng/Đóng băng/Tê liệt/Trói) để tránh mất cân bằng PvP.

1. Bảng 4: Hệ Số Tăng Trưởng Chi Tiết Từ Cấp 1 Đến Cấp 7

| Cấp độ | Hệ số Sát thương / Hiệu quả | Hệ số Tiêu hao Mana | Thời gian hồi chiêu (CD) | Mốc Mở Khóa Đặc Biệt (Perk) |
| --- | --- | --- | --- | --- |
| Cấp 1 | 100% (Gốc) | 100% (Gốc) | 100% (Gốc) | Mở khóa kỹ năng cơ bản. |
| Cấp 2 | 115% | 105% | 97% | Tăng +5% phạm vi / tầm thi triển kỹ năng. |
| Cấp 3 | 130% | 110% | 94% | Tăng +2% tỷ lệ kích hoạt hiệu ứng nguyên tố đi kèm. |
| Cấp 4 | 150% | 115% | 90% | Đột biến bậc 1: Mở khóa hiệu ứng phụ / cải thiện cơ chế dùng chiêu (Xem Bảng 6). |
| Cấp 5 | 170% | 122% | 87% | Tăng +3% tỷ lệ kích hoạt hiệu ứng nguyên tố (Tổng +5% so với Cấp 1). |
| Cấp 6 | 195% | 130% | 84% | Tăng tốc độ ra chiêu (giảm độ trễ animation) và tăng +10% phạm vi. |
| Cấp 7 | 225% | 140% | 80% (Trần tối đa) | Đột biến bậc 2 (Max cấp): Thay đổi ngoại hình hiệu ứng + mở khóa nội tại tối thượng. |

2. Bảng 5: Chi Tiết Tiêu Hao Mana & Hồi Chiêu Theo Từng Ô Kỹ Năng (Cấp 1 -> Cấp 7)

| Ô Kỹ Năng | Vai trò | Mana Cấp 1 (% Mana tối đa) | Mana Cấp 7 (% Mana tối đa) | CD Cấp 1 | CD Cấp 7 (Trần 80%) | Điều chỉnh riêng theo Hệ |
| --- | --- | --- | --- | --- | --- | --- |
| Ô 1 | Cận chiến đánh thường | 1.5% - 2.0% | 2.1% - 2.8% | 0.6s | 0.48s | Hệ Kim giảm 15% Mana tiêu hao cho Ô 1 và Ô 2. |
| Ô 2 | Đơn mục tiêu | 5.0% - 7.0% | 7.0% - 9.8% | 3.5s | 2.80s | Hệ Kim giảm 15% Mana tiêu hao. |
| Ô 3 | Cơ động / Lướt | 6.0% - 8.0% | 8.4% - 11.2% | 6.0s | 4.80s | Đạt Cấp 7 tích trữ tối đa 2 lần lướt (2 charges). |
| Ô 4 | Chuyên biệt vai trò | 12.0% - 15.0% | 16.8% - 21.0% | 11.0s | 8.80s | Hệ Mộc tốn 18% Mana (Cấp 1) để cân bằng khả năng hồi máu. |
| Ô 5 | Hỗ trợ / Sinh tồn | 15.0% - 18.0% | 21.0% - 25.2% | 16.0s | 12.80s | Hệ Thổ hồi 1% Mana mỗi lần Khiên đá bị đánh trúng. |
| Ô 6 | Dị Biến (Tấn công) | 16.0% - 20.0% | 22.4% - 28.0% | 14.0s | 11.20s | Hệ Lôi tốn thêm 20% Mana so với Phong, Ám Ảnh, Triệu Hoán. |
| Ô 7 | Dị Biến (Khống chế) | 20.0% - 22.0% | 28.0% - 30.8% | 19.0s | 15.20s | Hệ Lôi tốn thêm 20% Mana. |
| Ô 8 | Lĩnh Vực Tối Thượng | 35.0% - 40.0% | 49.0% - 56.0% | 50.0s | 40.00s | Hệ Thủy nhờ nội tại +10% Mana nên dư sức nối combo sau khi bật. |

3. Bảng 6: Hiệu Ứng Đột Biến Tại Mốc Cấp 4 và Cấp 7 Theo Từng Ô

| Ô Kỹ Năng | Mốc Cấp 4 (Đột biến bậc 1) | Mốc Cấp 7 (Đột biến tối thượng) |
| --- | --- | --- |
| Ô 1: Cận chiến | Đòn đánh thứ 3 trong chuỗi combo tự động gây sát thương lan hình nón nhỏ phía trước. | Đòn đánh trúng mục tiêu đang dính hiệu ứng nguyên tố (Chảy máu/Độc/Băng/Đốt/Choáng) sẽ hồi lại 50% lượng Mana đã tốn cho Ô 1. |
| Ô 2: Đơn mục tiêu | Tăng tốc độ bay của đạn/chiêu thức thêm 30%, giảm tỷ lệ bị né tránh. | Nếu kết liễu mục tiêu hoặc đánh chí mạng, giảm ngay 1.5s hồi chiêu của chính Ô 2. |
| Ô 3: Cơ động | Sau khi lướt xong, nhận trạng thái tăng 20% tốc chạy trong 1.5s. | Cho phép tích trữ tối đa 2 lần sử dụng (2 charges), hoặc để lại vệt nguyên tố tại điểm xuất phát. |
| Ô 4: Chuyên biệt | Tăng 20% bán kính vùng tác dụng (vùng độc, vùng băng, cột lửa, địa chấn, mưa châm). | Kẻ địch đứng trong tâm vùng kỹ năng chịu thêm 15% sát thương từ mọi nguồn (hệ Mộc tăng 15% hiệu quả hồi phục cho đồng minh). |
| Ô 5: Hỗ trợ / Sinh tồn | Thời gian duy trì hiệu ứng buff / khiên tăng thêm 1 giây. | Khi kích hoạt tự động xóa bỏ 1 hiệu ứng làm chậm/trói trên bản thân (hệ Hỏa giảm máu hy sinh từ 10% xuống 6%). |
| Ô 6: Dị Biến (Công) | Tăng số mục tiêu ảnh hưởng (Lôi nảy thêm 1 mục tiêu, Phong hút rộng hơn, Linh thú tăng 20% máu). | Đòn đánh bỏ qua 15% kháng phép / giáp của mục tiêu (Triệu Hoán: linh thú kế thừa hiệu ứng nguyên tố hệ gốc). |
| Ô 7: Dị Biến (Khống chế) | Tăng tầm thi triển của kỹ năng khống chế thêm 25%. | Kéo dài thời gian hiệu ứng phụ sau khống chế (giảm tốc đánh/chạy sau khi hết Tê liệt/Đẩy lùi/Trói/Giam) thêm 1s (không tăng thời gian khóa cứng). |
| Ô 8: Lĩnh Vực | Tăng bán kính Lĩnh Vực thêm 15% và giảm thời gian vận chiêu (cast time) xuống còn 0.3s. | Khi bật Lĩnh Vực, nhân vật nhận miễn nhiễm khống chế cứng trong 1.5s đầu tiên (chống ngắt chiêu giữa chừng). |

IV. QUY TẮC NÂNG GIỚI HẠN KỸ NĂNG & CƠ CHẾ HỒI MANA

1. Bảng 7: Quy Tắc Khóa Trần Cấp Kỹ Năng Theo Giai Đoạn Đột Phá

Mục đích: Ngăn người chơi dồn tài nguyên nâng tối đa Cấp 7 ngay từ đầu game làm mất cân bằng giai đoạn tân thủ, đồng thời gắn kết việc nâng cấp kỹ năng với tiến trình làm nhiệm vụ đột phá.

| Giai đoạn nhân vật | Điều kiện mở khóa | Giới hạn Ô 1 – Ô 5 | Giới hạn Ô 6 – Ô 7 | Giới hạn Ô 8 | Yêu cầu tài nguyên nâng cấp |
| --- | --- | --- | --- | --- | --- |
| Giai đoạn 1: Khởi đầu | Tạo nhân vật (< 1 tỷ TL) | Tối đa Cấp 4 | Chưa mở khóa | Chưa mở khóa | Tiềm năng sức mạnh + Vàng / Bí kíp cơ bản. |
| Giai đoạn 2: Đột phá lần 1 | Đạt mốc 1 tỷ TL + Hoàn thành NV Tinh Chất Dị Biến | Tối đa Cấp 6 | Tối đa Cấp 5 | Chưa mở khóa | Tiềm năng + Tinh Chất Nguyên Tố Dị Biến tương ứng. |
| Giai đoạn 3: Đột phá lần 2 | Đạt mốc 10 tỷ TL + Vượt ải Đền Thờ Quy Tắc | Mở khóa Cấp 7 (Max) | Mở khóa Cấp 7 (Max) | Mở khóa Cấp 7 (Max) | Bí Kíp Thất Truyền / Tinh Thạch Quy Tắc (săn Boss hoặc phó bản cấp cao). |

2. Cơ Chế Phục Hồi Mana Trong Chiến Đấu

Hồi phục: Nhân vật hồi phục bằng vật phẩm thuốc hồi phục (hồi phục máu và mana tăng theo cấp cảu thuốc).

Vật phẩm & Trang bị: vật phẩm thuốc hồi phục, hoặc kích hoạt dòng chỉ số Hút Mana trên đòn đánh ở trang bị bậc cao.
