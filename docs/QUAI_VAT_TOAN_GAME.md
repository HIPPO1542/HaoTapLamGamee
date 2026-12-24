# BÁCH KHOA QUÁI VẬT TOÀN GAME (CỤM 1 – CỤM 5 & VÙNG DỊ THƯỜNG)
## Ma Pháp Huyễn Giới 2D — Thiết kế gắn với Cốt truyện Dark Fantasy

> **Nguyên tắc đồng bộ:**
> - **Cụm 1** giữ nguyên toàn bộ **35 loài quái của 5 tuyến** đã triển khai tại [DIA_HINH_VA_QUAI_CUM_1.md](DIA_HINH_VA_QUAI_CUM_1.md) (đây là dữ liệu đang chạy thực tế trong Unity).
> - **Cụm 2 – Cụm 5** kế thừa các loài nền tảng từ [the-gioi.md](nguon-claude/the-gioi.md) và mở rộng đủ **quái Mặt Đất + quái Trên Không (Bay)** cho từng bản đồ lẻ, **4 Tiểu Vùng Dị Thường**, **3 Điểm Quy Tắc** và **Huyền Thú ở Cụm 2–4** (săn Khế Ước Thú).
> - **Tỷ lệ Siêu Quái:** Mọi quái thường khi hồi sinh đều có tỷ lệ xuất hiện **Siêu Quái** (HP ×5, miễn khống chế cứng, TL/TN gấp 5). **Boss** miễn nhiễm sát thương phản (`0%`) và miễn khắc hệ (`0%`).

---

## QUY CHUẨN PHÂN TẦNG DI CHUYỂN (MẶT ĐẤT vs TRÊN KHÔNG)

| Tầng di chuyển | Tập tính kỹ thuật (AI & Collider) | Vai trò trong lối chơi |
|---|---|---|
| **Mặt đất (Ground)** | `GravityScale > 0`, đi bộ trên nền và leo dốc tối đa ~26,6°; tuần tra trong đoạn ngang an toàn và quay đầu về điểm gốc khi quá tầm đuổi. | Tuyến áp sát chính; chịu tác động đầy đủ của bẫy mặt đất, chông Thổ (Ô 4) và đòn hất/đẩy. |
| **Trên không (Flying / Hover)** | `GravityScale = 0`, lơ lửng theo quỹ đạo ngang/hình sin ở tầng không trung hoặc phía trên vách sâu; biết lao bổ xuống hoặc thả đòn tầm xa khi phát hiện mục tiêu. | Ép người chơi dùng **bay (`W/Space`)**, **Ô 2 tầm xa**, **Ô 3 áp sát trên không** hoặc **Lĩnh Vực**, tránh việc chỉ đứng im một chỗ bấm Ô 1. |
| **Bám vách / Bục (Perch)** | Đứng canh trên bục cao, cầu dây, tán cây hoặc nóc hầm; chỉ rời bục khi người chơi tiến vào tầm phát hiện trên tầng cao. | Tạo chiều sâu địa hình 2D đa tầng, phục vụ cơ chế tự bay vượt vách khi truy đuổi. |

---

## CỤM 1 · VÙNG NGOẠI Ô KHỞI NGUYÊN *(Map 1 – 6 & Tàn Tích · 0 – 15 triệu TL)*

*Bối cảnh: Rìa kết giới ngoài của Ngũ Hành Thành. Dấu hiệu ma khí đầu tiên là mạt đồng rò rỉ và bùn đen quanh đường ống — thú hoang nuốt phải trở nên hung dữ, mắt đục/đỏ nhưng một số thủ lĩnh hang vẫn bản năng bảo vệ đàn.*

### 1. Bộ quái chuẩn mẫu & 5 tuyến hiện hành (35 loài — giữ nguyên từ `DIA_HINH_VA_QUAI_CUM_1.md`)

| Tuyến quê | Map 3 · Cánh Đồng *(MQ-02)* | Map 4 · Bìa Rừng & Map 5 · Đường Mòn | Map 6 · Hang *(Tinh Anh & Thủ Lĩnh)* | Tàn Tích *(Thủ Lĩnh)* |
|---|---|---|---|---|
| **Kim · Kim Vân** | Bọ Kim Dương *(Đất)*, Chồn Nanh Bạc *(Đất/Bục)* | Dê Thiết Giáp *(Đất)*, Lợn Máy Đồng *(Đất)* | **Ưng Sư** *(Bay tầng trên)*, **Bạch Hổ Kim Giáp** *(Thủ Lĩnh · Đất)* | **Kim Nghê Giữ Chuông** *(Đất)* |
| **Mộc · Thanh Diệp** | Nấm Chân Lá *(Đất)*, Bọ Ngựa Trúc *(Bục/Nhảy)* | Gấu Trúc Đỏ *(Đất)*, Thụ Nhân Rêu *(Đất)* | **Kỳ Đà Hoa** *(Bục/Đất)*, **Báo Sừng Cổ Thụ** *(Thủ Lĩnh · Đất)* | **Viên Vương Rừng Già** *(Đất)* |
| **Thủy · Bích Hải** | Cua Càng Đỏ *(Đất)*, Cá Thòi Lòi *(Đất/Lạch)* | Rái Cá Vỏ Ốc *(Đất)*, Rùa San Hô *(Đất)* | **Tôm Hùm Tím** *(Đất)*, **Giao Long Bích Hải** *(Boss · Lướt/Bay thấp)* | **Hải Tượng Tàu Đắm** *(Đất)* |
| **Hỏa · Xích Viêm** | Thằn Lằn Lửa *(Đất)*, Tê Tê Than *(Đất)* | Cáo Bờm Lửa *(Đất)*, Trâu Dung Nham *(Đất)* | **Hỏa Tích** *(Bục cao)*, **Song Đầu Hỏa Khuyển** *(Thủ Lĩnh · Đất)* | **Cự Nhân Lõi Lửa** *(Đất)* |
| **Thổ · Huyền Sơn** | Nhím Cát *(Đất)*, Chuột Chũi *(Đất)* | Tê Tê Ngọc *(Đất)*, Tê Giác Đá *(Đất)* | **Bọ Cạp Vàng** *(Đất)*, **Voi Ma Mút Cổ** *(Thủ Lĩnh · Đất)* | **Nhân Sư Sa Thạch** *(Đất/Bục)* |

*(Ghi chú mở rộng nếu bổ sung quái bay cho Cụm 1 sau khi chốt nghệ thuật: có thể thêm 1 loài **Chim/Dơi Ngoại Ô** tầng thấp trên tán cây Bìa Rừng để người chơi tập bắn Ô 2 lên cao, không làm thay đổi số đếm MQ-02..06 hiện tại.)*

---

## CỤM 2 · THUNG LŨNG THÁC NƯỚC *(Map 7 – 12 · 15 – 200 triệu TL)*

*Bối cảnh: Trạm Bơm Chuông Thứ Sáu của Kỹ sư trưởng Trình Khải xả ngược nước độc nhiễm bùn đen từ mạch thành cổ xuống hạ lưu, khiến sinh vật thủy sinh và loài bay quanh thác biến dị dữ tợn.*

| Map | Tên Quái | Phân loại | Tầng | Hệ | Đặc trưng & Liên kết Cốt truyện | HP / Công tham khảo |
|---|---|---|---|---|---|---|
| **Map 8 · Hạ Lưu Suối Nguồn** | **Thủy Quái Đầm Lầy** | Thường | Mặt đất | Thủy | Xác cá/lưỡng cư sưng phồng vì uống nước xả đen từ trạm bơm Thác Bạc; đánh gần gây **Làm chậm**. | 12.000 – 16.000 HP<br>420 – 550 Công |
| **Map 8 · Hạ Lưu Suối Nguồn** | **Chuồn Chuồn Bùn Đen** | Thường | **Trên không** | Thủy | Bay là là trên mặt suối và bục đá giữa dòng; lao xuống chích độc nhẹ khi người chơi lội qua. | 11.000 – 14.000 HP<br>440 – 520 Công |
| **Map 9 · Rừng Trúc Sương Mù** | **Rắn Nước Độc Tố** | Thường | Mặt đất | Mộc | Ẩn trong sương trúc và vũng bùn đen; đòn đánh kèm **Trúng độc** rút HP/giây (giảm hồi phục). | 22.000 – 28.000 HP<br>750 – 900 Công |
| **Map 9 · Rừng Trúc Sương Mù** | **Muỗi Khí Độc Khổng Lồ** | Thường | **Trên không** | Mộc | Bay lơ lửng giữa tầng ngọn trúc; hút sinh khí gây vết thương nhiễm độc, buộc dùng Ô 2 hoặc bay lên hạ. | 19.000 – 24.000 HP<br>780 – 880 Công |
| **Map 10 · Vách Đá Cheo Leo** | **Ưng Nước Xanh** | Thường | **Trên không** | Thủy | Làm tổ trên vách thác nhiều tầng; sà xuống quắp/đẩy lùi người chơi đang nhảy trên bục hẹp. | 28.000 – 34.000 HP<br>920 – 1.050 Công |
| **Map 10 · Vách Đá Cheo Leo** | **Kỳ Nhông Bám Thác** | Thường | Mặt đất / Bục | Thổ | Bám trên các mỏm đá ướt dọc vách thác; giáp dày, biết phun bọt nước làm trượt chân. | 32.000 – 38.000 HP<br>880 – 1.000 Công |
| **Map 11 · Chân Thác Bạc** | **Ếch Sủi Bọt Đen** | Thường | Mặt đất | Thủy | Mật độ dày ở bãi luyện công lớn nhất Cụm 2; nhảy vồ và nổ bọt độc khi chết (báo trước 0,8s). | 35.000 – 42.000 HP<br>1.000 – 1.150 Công |
| **Map 11 · Chân Thác Bạc** | **Hải Âu Sương Mù** | Thường | **Trên không** | Thủy | Bay theo đàn trên mặt hồ chân thác, bắn lông thủy tinh tầm trung từ trên cao. | 30.000 – 37.000 HP<br>1.050 – 1.200 Công |
| **Map 12 · Động Sau Thác** | **Dơi Mù Hơi Nước** | Tinh Anh | **Trên không** | Ám/Thủy | Treo trần hang tối sau màn nước; lao xuống khi có ánh sáng chiêu thức. | 40.000 – 46.000 HP<br>1.100 – 1.250 Công |
| **Map 12 · Động Sau Thác** | **Cự Giải Tinh Anh** | **Tinh Anh** | Mặt đất | Thủy | Cua giáp sắt nhiễm cặn đen, kẹp gây **Chảy máu** và có lớp vỏ giảm sát thương nếu không phá giáp bằng Mộc/Kim. | 80.000 HP<br>1.300 Công |
| **Map 12 · Động Sau Thác** | **Thủ Lĩnh Động Sau Thác** | **Thủ Lĩnh** | Mặt đất | Thủy | [Săn đồ hiếm](MAP_AN.md) | 320.000 HP |
| **Một bãi công khai Cụm 1–4** | **Thủy Quái Chúa** | **Boss Trùm theo giờ** | Mặt đất / Bơi lơ lửng | Thủy | Thủ lĩnh hang chứa xác công nhân bị Hàn Mặc biến dị để chặn lối. Bộ chiêu: Quất đuôi sóng bùn (120 px), Phun luồng áp suất (báo 1s), Dưới 40% HP gọi 2 sóng độc đẩy lùi từ tâm hang. | **320.000 HP**<br>2.400 Công |

---

## CỤM 3 · BIÊN GIỚI CẦU ĐÁ *(Map 13 – 17 · 200 triệu – 1 tỷ TL)*

*Bối cảnh: Tuyến phòng ngự xây trên xương cốt tiểu đội đoạn hậu 100 năm trước. Sau khi Hàn Mặc đập vỡ trụ phong ấn bằng lõi chuông, thi thể hóa đá và oán hồn chiến trường sống dậy trên cầu.*

| Map | Tên Quái | Phân loại | Tầng | Hệ | Đặc trưng & Liên kết Cốt truyện | HP / Công tham khảo |
|---|---|---|---|---|---|---|
| **Map 14 · Hẻm Núi Gió Hú** | **Ưng Ma Cánh Thép** | Thường | **Trên không** | Kim | Chim săn mồi mọc lông thép từ bụi kim loại chiến trường; bay cao cắt đứt đường tiếp tế giữa pháo đài và cầu. | 95.000 – 115.000 HP<br>3.000 – 3.500 Công |
| **Map 14 · Hẻm Núi Gió Hú** | **Chó Săn Đá Vụn** | Thường | Mặt đất | Thổ | Thú hoang nuốt mảnh vỡ trụ kết giới, thân găm đầy đá nhọn; lao nhanh theo đường thẳng. | 85.000 – 105.000 HP<br>2.700 – 3.200 Công |
| **Map 15 · Đầu Cầu Cổ Đại** | **Kỵ Sĩ Đá Vỡ** | Thường | Mặt đất | Thổ | Xác đồng đội cũ của Tướng quân Mạnh Cương bị ma khí Thổ hóa đá; Giáp cực cao, đòn chùy nặng gây **Choáng**. | 65.000 – 85.000 HP<br>2.100 – 2.600 Công |
| **Map 15 · Đầu Cầu Cổ Đại** | **Hồn Cờ Rách** | Thường | **Trên không** | Hỏa/Ám | Oán khí bám trên những lá cờ quân đoàn rách nát treo dọc cột cầu; bay lơ lửng, bắn đạn tro lửa. | 75.000 – 95.000 HP<br>2.500 – 3.000 Công |
| **Map 16 · Nhịp Cầu Gãy** | **Kền Kền Giáp Rỉ** | Thường | **Trên không** | Kim | Bay quanh các nhịp cầu sụp đầy vực thẳm; hay tập kích người chơi đang bay qua khoảng trống. | 130.000 – 155.000 HP<br>3.400 – 3.900 Công |
| **Map 16 · Nhịp Cầu Gãy** | **Vệ Binh Cầu Đá** | **Tinh Anh** | Mặt đất | Thổ | Chiến binh tinh nhuệ hóa đá giữ trụ cầu cổ; chủ động lao ra khi người chơi bước vào tầm 250 px, có kỹ năng dựng khiên đá tạm thời. | 320.000 HP<br>4.800 Công |
| **Map 17 · Đài Canh Gác Trung Tâm** | **Pháo Thủ Tượng Cổ** | Thường | Bục cao | Kim/Thổ | Tượng canh tự động bắn đạn đá từ các đài phụ hai bên sân đấu. | 160.000 HP<br>3.800 Công |
| **Map 17 · Đài Canh Gác Trung Tâm** | **Thủ Vệ Cầu Đá** | **Thủ Lĩnh** | Mặt đất | Thổ | Cỗ máy hộ thành cổ kiểm tra tư cách bước vào Rừng Sâu (mốc 1 tỷ TL). Bộ chiêu: Nện chùy chấn động mặt cầu (140 px), Bắn chùm mảnh đá (báo 1,2s), Dưới 40% HP kích hoạt Giáp Cổ Giảm Sát Thương trong 4s rồi dậm toàn đài (nhảy/bay để né). | **1.200.000 HP**<br>6.500 Công |

---

## CỤM 4 · RỪNG SÂU CẤM ĐỊA *(Map 18 – 23 · 1 tỷ – 10 tỷ TL · Đột phá lần 1)*

*Bối cảnh: Rừng rậm sát tường thành bị ma khí rò rỉ biến dị hoàn toàn. Xác các đội trinh sát nằm treo trên tán cây, còn Hàn Mặc dẫn phe phản bội dựng tế đàn hiến tế.*

### 1. Quái trên tuyến chính Cụm 4 (Map 19 – 23)

| Map | Tên Quái | Phân loại | Tầng | Hệ | Đặc trưng & Liên kết Cốt truyện | HP / Công tham khảo |
|---|---|---|---|---|---|---|
| **Map 19 · Rừng Rậm U Ám** | **Mộc Yêu Biến Dị** | Thường | Mặt đất | Mộc | Thân cây mục mọc xúc tu, ngụy trang giữa rễ cổ thụ; chủ động trói chân kẻ đến gần. | 260.000 – 320.000 HP<br>8.500 – 10.000 Công |
| **Map 19 · Rừng Rậm U Ám** | **Bướm Phấn Tử Thi** | Thường | **Trên không** | Mộc | Bay quanh các kén xác trinh sát treo trên tán cây; rải phấn độc từ trên không gây giảm Giáp. | 240.000 – 290.000 HP<br>8.800 – 10.200 Công |
| **Map 20 · Đầm Lầy Độc Khí** | **Báo Đen Hư Không** | Thường | Mặt đất | Ám (Hỗn) | Thú săn mồi nuốt khí đầm lầy, biết dịch chuyển ngắn áp sát sau lưng người chơi. | 380.000 – 450.000 HP<br>11.500 – 13.500 Công |
| **Map 20 · Đầm Lầy Độc Khí** | **Quạ Mù Sương Độc** | Thường | **Trên không** | Phong/Mộc | Bay cao trên màn sương đầm lầy; hú báo vị trí và thả cánh gió cắt ngang. | 330.000 – 390.000 HP<br>11.000 – 12.800 Công |
| **Map 21 · Vùng Đất Chết** | **Chiến Binh Than Cháy** | Thường | Mặt đất | Hỏa/Kim | Hài cốt pháp sư bị thiêu rụi trong đợt càn quét cũ; tấn công mang hiệu ứng **Thiêu đốt + Chảy máu** kép. | 460.000 – 540.000 HP<br>13.500 – 15.500 Công |
| **Map 21 · Vùng Đất Chết** | **Tín Đồ Hiến Tế** | Thường | Mặt đất / Bục | Hỏa/Ám | Thuộc hạ cuồng tín của Hàn Mặc tự cấy ma khí vào thân; biết niệm chú tầm xa khi đứng trên bục đá. | 480.000 – 560.000 HP<br>14.000 – 16.000 Công |
| **Map 21 · Vùng Đất Chết** | **Dơi Tro Tàn** | Thường | **Trên không** | Hỏa | Dơi lửa đen bay lượn trên tro tàn, phát nổ vùng nhỏ nếu bị hạ sát mà không né (báo 0,6s). | 420.000 – 490.000 HP<br>13.800 – 15.200 Công |
| **Map 22 · Tàn Tích Đền Cổ** | **Cổ Thụ Tinh Anh** | **Tinh Anh** | Mặt đất | Mộc/Ám | Cây cổ đại hấp thụ tinh khí tế đàn; hồi phục nhẹ theo thời gian nếu không có hiệu ứng Trúng độc/Thiêu đốt kìm lại. | 1.300.000 HP<br>18.000 Công |
| **Map 23 · Lõi Rừng Cổ Thụ** | **Rễ Thần Ký Sinh** | Thường | Mặt đất & Treo cao | Mộc | Các nhánh rễ sống và kén treo trên cao vây quanh tế đàn hiến tế. | 600.000 HP<br>15.000 Công |
| **Map 23 · Lõi Rừng Cổ Thụ** | **Chúa Tể Rừng Sâu** | **Thủ Lĩnh** | Mặt đất | Mộc/Ám | Quái vật được Hàn Mặc hiến tế máu đoàn trinh sát để đánh thức. Bộ chiêu: Quật rễ toàn sân (180 px), Trói dây gai diện rộng, Dưới 40% HP hút sinh khí từ các kén xung quanh (cần tổ đội phá hoặc dồn sát thương ngắt). | **6.500.000 HP**<br>22.000 Công |

### 2. Quái 4 Tiểu Vùng Dị Thường *(Săn Tinh Thể Dị Biến cho Đột phá 1 · Map rẽ nhánh quanh Cụm 4)*

| Tiểu vùng dị thường | Tinh Thể rơi | Quái Mặt Đất | Quái Trên Không (Bay) | Boss Vùng *(Bảo đảm rơi Tinh Thể/Mảnh)* |
|---|---|---|---|---|
| **Lôi Trì** *(Sấm sét rò rỉ)* | **Tinh Thể Lôi** | **Bọ Cạp Tích Điện** *(lướt điện ngắn)* | **Sứa Sấm Bay** *(lơ lửng, giật sét dây chuyền)* | **Lôi Thú Giáp Đồng** *(gọi cột sét báo trước 1s)* |
| **Hẻm Phong Bạo** *(Gió cắt đá)* | **Tinh Thể Phong** | **Sói Bão Xám** *(tốc độ chạy cực cao)* | **Tinh Linh Gió Rách** *(bay luồn lách, tạo lốc đẩy)* | **Phong Ưng Vương** *(bay liên tục, lao chéo sân)* |
| **Khe Vực Ám Ảnh** *(Bóng tối đặc)* | **Tinh Thể Ám Ảnh** | **Kẻ Vô Diện Bóng Đen** *(tàng hình thoáng qua)* | **Đom Đóm Hư Vô** *(bay cao, giảm tầm nhìn/làm chậm)* | **Ám Ảnh Quán Quân** *(phân thân ảo ảnh ở 50% HP)* |
| **Tế Đàn Khế Ước Cổ** *(Mộ thú cổ)* | **Tinh Thể Triệu Hoán** | **Xương Thú Lắp Ghép** *(đông, gọi xương con)* | **Hồn Thú Lơ Lửng** *(hỗ trợ buff giáp cho xương thú)* | **Cổ Thú Tế Đàn** *(triệu hồi 2 đợt thú hộ vệ)* |

---

## CỤM 5 · THÀNH PHỐ BỊ PHONG TỎA *(Map 24 – 28 · Trên 10 tỷ TL · Đột phá lần 2)*

*Bối cảnh: Ngũ Hành Thành bị khóa kín 100 năm. Ga tàu ngầm gỉ sét, cao ốc đổ nát, nơi hậu duệ người sống sót co cụm dưới Tiểu Kết Giới của Cố Vân trong khi oán niệm trăm năm tụ lại tại Quảng Trường Tháp Trung Tâm.*

### 1. Quái trên tuyến chính Cụm 5 (Map 25 – 28)

| Map | Tên Quái | Phân loại | Tầng | Hệ | Đặc trưng & Liên kết Cốt truyện | HP / Công tham khảo |
|---|---|---|---|---|---|---|
| **Map 25 · Khu Ngoại Ô Đổ Nát** | **Ma Nhân Bóng Tối** | Thường | Mặt đất | Ám | Cư dân cổ bị ma khí nuốt trọn trong đêm đóng cửa thành; vẫn giữ dáng người mặc áo rách, ra đòn cận chiến nhanh. | 750.000 – 900.000 HP<br>24.000 – 28.000 Công |
| **Map 25 · Khu Ngoại Ô Đổ Nát** | **Thiên Sứ Gãy Cánh Đá** | Thường | **Trên không** | Thổ/Kim | Tượng đá trang trí trên các tòa cao ốc bị oán khí nhập hồn, bay lơ lửng ném mảnh đá vỡ từ tầng trên. | 720.000 – 860.000 HP<br>25.000 – 29.000 Công |
| **Map 26 · Ga Tàu Điện Ngầm Bỏ Hoang** | **Cỗ Máy Tàu Ngầm Điên** | Thường | Mặt đất | Kim | Rô-bốt bảo trì đường ray cổ chạy bằng lõi ma thạch nhiễm độc; lăn bánh lao thẳng dọc đường ray. | 950.000 – 1.150.000 HP<br>28.000 – 32.000 Công |
| **Map 26 · Ga Tàu Điện Ngầm Bỏ Hoang** | **Oán Linh Hành Khách** | Thường | **Trên không** | Tâm Linh/Ám | Bóng ma những người chờ chuyến tàu không bao giờ chạy 100 năm trước; bay xuyên bục, gây nhiễu giảm KI. | 880.000 – 1.050.000 HP<br>27.000 – 31.000 Công |
| **Map 26 · Ga Tàu Điện Ngầm Bỏ Hoang** | **Hắc Long Vệ Binh** | **Tinh Anh** | Mặt đất | Kim/Ám | Đội cận vệ thành cổ biến dị bảo vệ khu ga ngầm; mật độ cao, chuyên cày **Đá Khảm**. | 3.200.000 HP<br>45.000 Công |
| **Map 27 · Đại Lộ Thương Mại** | **Kỵ Sĩ Hắc Ám** | Thường | Mặt đất | Đủ 5 hệ (xoay tua) | Tàn quân bảo vệ đại lộ mang đủ 5 màu ấn Ngũ Hành nhiễm đen; buộc tổ đội phối hợp khắc hệ xử lý nhanh. | 1.100.000 – 1.300.000 HP<br>32.000 – 36.000 Công |
| **Map 27 · Đại Lộ Thương Mại** | **Đèn Lồng Hồn Đô Thị** | Thường | **Trên không** | Hỏa/Quang | Đèn ma pháp treo dọc đại lộ bị đảo ngược năng lượng, bay lơ lửng bắn tia sáng cháy xém xuống mặt đường. | 1.050.000 – 1.250.000 HP<br>33.000 – 37.000 Công |
| **Map 28 · Quảng Trường Tháp Trung Tâm** | **Quân Chủ Hắc Ám · Vực Chủ Vô Diện** | **Boss cốt truyện Cụm 5** | Bay / Chuyển pha | Vô hệ (không nhận sát thương phản) | Kết tinh oán niệm trăm năm từ Đêm Thành Đóng Cửa. Có 2 pha: Pha 1 đánh mặt đất triệu hồi bóng 5 trụ; dưới 50% HP bay lơ lửng mở **Hắc Vực** buộc người chơi dùng **Lĩnh Vực (Ô 8)** trên 5 trụ Ngũ Hành để chặn Hắc Vực lan rộng. Boss miễn hiệu ứng trực tiếp. | **45.000.000 HP**<br>65.000 Công |

### 2. Quái 3 Điểm Quy Tắc *(Săn Tinh Thể Quy Tắc cho Đột phá lần 2 · Ô 8 Lĩnh Vực)*

| Điểm Quy Tắc | Tinh Thể rơi | Quái Mặt Đất | Quái Trên Không (Bay) | Boss Canh Cửa |
|---|---|---|---|---|
| **Khoang Dịch Chuyển Ga Ngầm** | **Tinh Thể Không Gian** | **Kẻ Gác Cổng Vỡ** *(dịch chuyển chớp nhoáng)* | **Mảnh Vỡ Không Gian** *(khối lập phương bay, kéo nhẹ người chơi)* | **Thủ Hộ Khe Nứt** *(mở cổng thả đòn bất ngờ)* |
| **Tàn Tích Tháp Chuông Đô Thị** | **Tinh Thể Tâm Linh** | **Tu Sĩ Chuông Câm** *(gây choáng ngắn nếu không ngắt niệm)* | **Tiếng Vọng Chuông Đen** *(hình sóng âm bay, hút KI)* | **Ác Mộng Giữ Chuông** *(tạo ảo ảnh quấy nhiễu)* |
| **Đài Kính Mặt Trời Vỡ** | **Tinh Thể Quang** | **Tượng Kính Phản Chiếu** *(giáp phép cao)* | **Chim Ánh Sáng Chết** *(bay cao chiếu tia lửa chói)* | **Phán Quan Ánh Sáng Đen** *(quét tia laze ngang & dọc)* |

---

## Huyền Thú săn Pet

Thanh Long và Phượng Hoàng bay, Bạch Hổ và Huyền Quy đi trên mặt đất. Cả bốn có thể xuất hiện ở Cụm 2–4. Xem [chỉ số dạng non và thức tỉnh](BOSS_VA_HUYEN_THU.md), [ngoại hình và vai trò sau thu phục](LINH_THU.md).
