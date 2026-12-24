# NỘI DUNG CHI TIẾT TỪNG NHIỆM VỤ & LỜI THOẠI

> **Thiết kế đã chốt, chưa triển khai đầy đủ.** Ưu tiên [lịch Boss Trùm và săn Huyền Thú](BOSS_VA_HUYEN_THU.md) và [Linh Thú chiến đấu](LINH_THU.md). [Map ẩn](MAP_AN.md) ghi riêng trạng thái Unity hiện có.
## Ma Pháp Huyễn Giới 2D — Bản chuẩn đưa vào hệ thống `NpcDialogue` & Nhật ký

> **Quy chuẩn trình bày lời thoại:**
> - Thiết kế theo đúng khung hộp thoại thực tế trong [NpcDialogue.cs](../Assets/_Project/Scripts/UI/NpcDialogue.cs) (khung rộng 698px, chữ cỡ 19): **mỗi lượt thoại dài 1–2 câu súc tích**, không viết đoạn văn quá dài để tránh tràn khung.
> - **Tông giọng đồng bộ 100% Dark Fantasy:** Hào đã chốt chuyển toàn bộ lời thoại **Cụm 1 (`MQ-01` → `MQ-06`)** sang tông **Dark Fantasy** đồng bộ với **Cụm 2–5** *(mục 0 bên dưới là kịch bản thoại chuẩn hóa sẵn sàng đưa vào [NpcDialogue.cs](../Assets/_Project/Scripts/UI/NpcDialogue.cs) & `VillageLore.cs` khi cập nhật code Cụm 1)*.

---

## 0. CHÍNH TUYẾN CỤM 1 (CHUẨN DARK FANTASY) & NGOẠI TRUYỆN TÀN TÍCH

### A. Lời thoại đồng bộ cho Cụm 1 (`MQ-01` → `MQ-06` & `L01–L05`)
- **Trưởng Làng (Mở đầu):** *"Hồi chuông thứ sáu vừa vọng lên từ dưới mộ đất. Mu bàn tay con đã bốc cháy — chạy lên gặp Đạo Sư trước khi đêm tràn qua kết giới."*
- **`MQ-01` · Dấu Ấn Thức Tỉnh *(Đạo Sư quê)*:** *"Dấu ấn phản hồi tinh phách đang hút ma khí. Về Nhà buộc sợi chỉ hồn vào Cây Linh Thảo — không có nó, chết ngoài kia là thành tro thật đấy."* → Trả: *"Rễ cây chảy nhựa đen hệt bùn dưới đáy chuông... Có kẻ đã chạm vào cơ quan trăm năm rồi."*
- **`MQ-02` · Chuyến Tuần Tra Đầu:** *"Cánh Đồng sát vách làng đã nhuốm mùi máu lạ. Dọn sạch bầy thú điên rồi cầm vé máu này lên Trạm Vân Môn xem bốn làng kia ra sao."* → Trả: *"Vé thông hành có cả năm dấu ấn... Vậy mà suốt trăm năm không một trưởng làng nào chịu mở lời trước."*
- **`MQ-03` · Bóng Đêm Bìa Rừng:** *"Đêm qua sói rừng hú như bị thiêu sống. Lên Bìa Rừng xé xác 50 con và nhổ 10 cái nanh dính độc mang về cho ta xem chúng vừa cắn thứ gì."* → Trả: *"Nọc độc bám từ bên ngoài nanh... Có thứ gì đó rỉ mủ đen dưới đất khiến chúng phát điên."*
- **`MQ-04` · Rèn Đúc Khí Giới *(Thợ Rèn & Đạo Sư)*:** *"Trong kẽ nanh dính mạt đồng gỉ trộn cặn cháy. Cầm phiếu này sang lò rèn bộ giáp +1 đi — tay không bước lên Đường Mòn là tự nộp xác."* → Trả: *"Lò đã đỏ lửa, nhưng sắt thường chỉ giữ được xác chứ không giữ được hồn."*
- **`MQ-05` · Đường Mòn Nguy Hiểm:** *"Đoàn xe tiếp tế đứt liên lạc từ chập tối. Quét sạch 80 con thú độc giáp trên Đường Mòn và tìm bằng được dấu mạch đen chạy về đâu."* → Trả: *"Cả năm bức thư ở Trạm đều chỉ đúng một khắc chuông thứ sáu... Có kẻ đang hút mạch năm làng từ phía hang."*
- **`MQ-06` · Săn Lùng Đầu Đàn *(Hang Sói / Hang Boss)*:** *"Thú vương trong hang không tự nhiên hóa điên. Hạ nó, nhưng giữ mắt nhìn kỹ xem thứ gì kẹt giữa hàm răng nó."* → Trả *(cảnh cuối Hồi I)*: *"Vết răng nằm ở mặt trong ống đồng... Con thú ấy đã tự cắn nát hàm mình để chặn dòng độc cho đàn con. Kẻ nối lại đường ống đang ở bên kia Thác Bạc!"*
- **`L01–L05` · Ngũ Thôn Thú Tội *(Quả Cầu Trạm Vân Môn)*:** *"Đủ năm dấu rồi. Nghe cho rõ đây — năm làng ta không giữ bí mật vì kiêu hãnh, mà vì cùng mang tội khóa cửa Ngũ Hành Thành năm xưa. Nay đến lúc gửi đồ lên Thác Bạc chuộc lại một phần."*

### B. Ngoại truyện Cụm 1 — Khoảng Trống Trên Bệ Đá *(Tàn Tích Rêu Phong)*

- **Người giao / Trả:** Trạm trưởng Vân Chi *(Trạm Vân Môn, mở sau `MQ-03`)*
- **Nhật ký:** `Cầm giấy than của Vân Chi vào Tàn Tích Rêu Phong, chà bản khắc trên hầm mộ cổ và mang về Trạm.`
  - [Ngoại lệ cửa Tàn Tích](MAP_AN.md) chỉ miễn trần TL trong lúc còn phải chà bản khắc.
- **Thoại Vân Chi (giao):** *"Bản vẽ năm làng thiếu mất một vòng tròn ở chính giữa. Cầm giấy than vào Tàn Tích Rêu Phong chà lại bia mộ cổ — nhưng cẩn thận con thú giữ mộ ở đó."*
- **Nội dung Bia Ký Tàn Tích *(hiện khi chạm vào bệ đá)*:** *"Chuông thứ sáu là Van Xả Câm của ngôi mộ Ngũ Hành Thành. Kẻ nào nhấc nó lên nối vào dòng nước, nước sẽ chảy ngược về thành cổ, dẫn thứ dưới tháp trung tâm trồi lên mặt đất."*
- **Thoại Vân Chi (trả):** *"Quả chuông bị bẩy mất rồi... Ta gửi con bức Tranh Phong Ấn cổ này treo ở Nhà. Khi sang tới Thác Bạc, nhớ tìm bằng được kẻ đã kéo nó lên."*
- **Thưởng:** `Tranh Phong Ấn cổ` *(trang trí Nhà)*, mở toàn bộ chân tướng trước khi qua Thác Bạc.

---

## I. CHÍNH TUYẾN HỒI II — THUNG LŨNG THÁC NƯỚC (`MQ-07` → `MQ-12`)

### `MQ-07` · Trạm Dừng Thác Bạc & Ấn Đồng Hành
- **Người giao / Trả:** Trình Khải *(Map 7)* → Triệu An *(Map 7)*
- **Nhật ký:** `Gặp Trình Khải, nâng Cây Linh Thảo lên Cấp 3 và nhận Ấn Đồng Hành từ Triệu An.`
- **Thoại Trình Khải (giao):** *"Ngươi từ năm làng tới? Đừng vội giảng đạo lý — đi nâng Cây Linh Thảo lên Cấp 3 rồi gặp Triệu An lấy Ấn Đồng Hành đi, ở đây đi một mình chỉ có chết."*
- **Thoại Triệu An (trả):** *"Đây là Ấn Đồng Hành. Từ nay ngươi có thể lập Tổ Đội và mở Chợ Giao Dịch. Nhớ kỹ, trong Thác Bạc này không có kẻ nào sống nổi khi quay lưng với đồng đội."*
- **Mở khóa & Thưởng:** Mở **Tổ Đội (Party)**, **Chợ Ký Gửi / Giao Dịch**, **Danh Vọng 5 Làng** | `2.500 Vàng`, `+500.000 TL/TN`, `3 Dược Thủy Cấp 2`.

### `MQ-08` · Dòng Nước Ô Nhiễm *(Tương tác Thanh Diệp)*
- **Người giao / Trả:** Trình Khải *(Map 7)* → Diệp Bà / Thanh Y *(Làng Thanh Diệp)* → Trình Khải *(Map 7)*
- **Nhật ký:** `Hạ 100 Thủy Quái Đầm Lầy (Đất) và 40 Chuồn Chuồn Bùn Đen (Bay) ở Map 8, lấy 15 Mẫu Nước Đen mang về Thanh Y.`
- **Thoại Trình Khải (giao):** *"Hạ lưu đã thối rữa từ tuần trước. Xuống Hạ Lưu Suối Nguồn thu 15 Mẫu Nước Đen mang về Thanh Diệp xem rễ cây có lọc được thứ bùn này không."*
- **Thoại Thanh Y (kiểm tra mẫu):** *"Thứ này không phải bùn suối... nó có mùi máu khô và mạt đồng trăm năm. Ta đã ghi công thức giải độc, mang gấp về cho Trình Khải."*
- **Thoại Trình Khải (trả):** *"Ta biết nó rút từ lòng đất lên, nhưng nửa thị trấn đang đợi nước. Đừng nhìn ta bằng ánh mắt đó — tiếp tục đi sâu vào rừng trúc đi."*
- **Thưởng:** `3.500 Vàng`, `+1.200.000 TL/TN`, `1 Đá Hộ Thể`, `1 Tinh Thạch`, `+100 Danh Vọng Thanh Diệp`.

### `MQ-09` · Màn Sương Độc Tố
- **Người giao / Trả:** Bạch Liên *(Map 7)* → Thanh Y *(Thanh Diệp)* → Bạch Liên *(Map 7)*
- **Nhật ký:** `Diệt 120 Rắn Nước Độc Tố (Đất) và 50 Muỗi Khí Độc Khổng Lồ (Bay) tại Map 9, thu 10 Túi Nọc Độc.`
- **Thoại Bạch Liên (giao):** *"Ba thợ mỏ vừa uống phải nước đọng ngoài Rừng Trúc đã hóa điên. Hãy lấy 10 Túi Nọc Độc về để ta nấu thuốc cầm cự cho họ."*
- **Thoại Bạch Liên (trả):** *"Thuốc này chỉ giữ họ khỏi cắn xé đồng loại trong vài ngày thôi. Muốn cứu hẳn, ngươi phải tắt được cái máy bơm chết tiệt trên kia."*
- **Thưởng:** `5.000 Vàng`, `+2.500.000 TL/TN`, `1 Đá Khảm ngẫu nhiên`.

### `MQ-10` · Chinh Phục Vách Đá
- **Người giao / Trả:** Trình Khải *(Map 7)*
- **Nhật ký:** `Leo lên Vách Đá Cheo Leo (Map 10), tiêu diệt 150 Ưng Nước Xanh (Bay) và 60 Kỳ Nhông Bám Thác (Bục).`
- **Thoại giao:** *"Muốn thay thế Chuông Thứ Sáu, ta phải dẫn dòng nước sạch từ thượng nguồn thác về. Chiếm lại đài quan sát trên Vách Đá trước khi lũ ưng xé xác đội thợ."*
- **Thoại trả:** *"Đài quan sát đã sạch. Giờ thì chuẩn bị chạy một chuyến về cả năm ngôi làng cũ đi."*
- **Thưởng:** `7.000 Vàng`, `+4.000.000 TL/TN`, `2 Đá Chiến Thần`, `1 Tinh Thạch`.

### `MQ-11` · Công Trình Ngũ Thôn & Khảm Ngọc Tinh Hoa *(Tương tác 5 Làng)*
- **Người giao / Trả:** Thiết Cương *(Map 7)* → 5 Thợ Rèn quê → Thiết Cương *(Map 7)*
- **Nhật ký:** `Ghé 5 Thợ Rèn quê (Thiết An, Trúc Sinh, Sa Vũ, Xích Đào, Nham Công) lấy Bản Vẽ Phụ Kiện, rồi đục lỗ và khảm 1 viên Đá Khảm tại Thác Bạc.`
- **Thoại Thiết Cương (giao):** *"Đường ống mới chịu áp suất cực lớn, một làng không rèn nổi đâu. Về gặp đủ 5 Thợ Rèn quê lấy bản vẽ ghép nối, xong thì quay lại đây ta chỉ cách đục lỗ khảm đá."*
- **Thoại 5 Thợ Rèn quê (rút gọn theo làng):** *"Cuối cùng bọn họ cũng chịu dùng bản vẽ chung... Cầm lấy phần của làng ta đi, đừng để Thác Bạc lặp lại vết xe của thành cổ."*
- **Thoại Thiết Cương (trả):** *"Đủ năm mảnh rồi! Guồng nước mới đã chạy, nhưng nhớ lấy: sức mạnh từ lỗ khảm cũng giống ống dẫn vậy — quá tải là vỡ."*
- **Thưởng:** `9.000 Vàng`, `+6.000.000 TL/TN`, `1 Búa Đục Lỗ`, `+150 Danh Vọng cả 5 Làng` *(cộng thêm nếu đi cùng Tổ Đội 3+ hệ)*.

### `MQ-12` · Bí Mật Sau Màn Thác *(Mốc 200 triệu TL)*
- **Người giao / Trả:** Trình Khải *(Map 7)*
- **Nhật ký:** `Đạt 200 triệu TL. Vào Động Sau Thác (Map 12), hạ 10 Cự Giải Tinh Anh, 40 Dơi Mù Hơi Nước (Bay) và Thủ Lĩnh Động Sau Thác.`
  - Ở mốc 200 triệu TL, nhận MQ-12 từ Trình Khải trước khi vào động. [Cửa Map 12](MAP_AN.md) miễn trần 150 triệu TL khi còn mục tiêu MQ-12 trong động. Đủ cả ba mục tiêu thì về Map 7 trả nhiệm vụ, không cần vào lại. Không phụ thuộc lịch Boss Trùm.
- **Thoại giao:** *"Đường nước thay thế sắp xong, nhưng sáng nay phó đoàn Hàn Mặc dẫn đội thợ xuống Động Sau Thác rồi bặt vô âm tín. Xuống đó kiểm tra ngay!"*
- **Thoại trả:** *"Lõi điều áp của Chuông Thứ Sáu bị hắn cắt mang đi rồi, còn mấy tên thợ lại bị biến thành xác sống chặn hang... Ta đã mở một con quái vật ra khỏi lồng."*
- **Mở khóa & Thưởng:** Mở **Cụm 3 (Biên Giới Cầu Đá)** | `12.000 Vàng`, `+8.000.000 TL/TN`, `3 Tinh Thạch`.

---

## II. CHÍNH TUYẾN HỒI II (CUỐI) — BIÊN GIỚI CẦU ĐÁ (`MQ-13` → `MQ-18`)

### `MQ-13` · Tiền Đồn Cầu Đá & Huyết Ước Chiến Đoàn
- **Người giao / Trả:** Tướng quân Mạnh Cương *(Map 13)* → Lục Chấn *(Map 13)*
- **Nhật ký:** `Trình diện Tướng quân Mạnh Cương tại Pháo Đài Cầu Đá và nhận Huyết Ước Chiến Đoàn từ Lục Chấn.`
- **Thoại Mạnh Cương (giao):** *"Bỏ cái vẻ mặt ngây thơ của mấy đứa nhóc làng quê đi. Qua cổng này là xương cốt tiểu đội cũ của ta — một nhóm lẻ tẻ không giữ nổi cầu đâu, sang gặp Lục Chấn lập Chiến Đoàn đi."*
- **Thoại Lục Chấn (trả):** *"Từ hôm nay Bang Hội và Kết Giới Luyện Ngục (Võ Đài) chính thức mở. Muốn sống sót qua Cầu Đá, hãy chọn đồng đội không bán đứng sau lưng mình."*
- **Mở khóa & Thưởng:** Mở **Bang Hội (Chiến Đoàn)**, **Võ Đài 3 Chế độ**, **Phó Bản Bang Riêng**, **Nhánh Khế Ước Thú** | `18.000 Vàng`, `+15.000.000 TL/TN`, `3 Dược Thủy Cấp 3`.

### `MQ-14` · Cơn Lốc Hẻm Núi
- **Người giao / Trả:** Mạnh Cương *(Map 13)*
- **Nhật ký:** `Ra Hẻm Núi Gió Hú (Map 14), diệt 180 Ưng Ma Cánh Thép (Bay) và 100 Chó Săn Đá Vụn (Đất).`
- **Thoại giao:** *"Hàn Mặc vừa đập nát trụ phong ấn đầu cầu. Lũ ưng cánh thép đang xé xác lính đưa tin trên hẻm núi — lên không trung dọn sạch chúng cho ta."*
- **Thoại trả:** *"Tạm thông đường liên lạc rồi. Nhưng nhìn ra Đầu Cầu đi... gió Thổ vừa dựng xác người chết dậy rồi."*
- **Thưởng:** `25.000 Vàng`, `+25.000.000 TL/TN`, `2 Đá Hộ Thể`, `2 Tinh Thạch`.

### `MQ-15` · Chiến Tuyến Đầu Cầu
- **Người giao / Trả:** Mạnh Cương *(Map 13)*
- **Nhật ký:** `Lên Đầu Cầu Cổ Đại (Map 15), hạ gục 200 Kỵ Sĩ Đá Vỡ (Đất) và 80 Hồn Cờ Rách (Bay).`
- **Thoại giao:** *"Lũ Kỵ Sĩ Đá Vỡ kia từng là anh em vào sinh ra tử với ta trăm năm trước. Đừng nương tay — đánh vỡ lớp đá đó để cho họ được yên nghỉ."*
- **Thoại trả:** *"Ta đã nhắm mắt khi nghe tiếng giáp đá vỡ... Cảm ơn ngươi. Nhưng ở nhịp cầu gãy bên kia, đội cận vệ tinh nhuệ vẫn còn đứng chắn."*
- **Thưởng:** `32.000 Vàng`, `+35.000.000 TL/TN`, `1 Đá Bảo Vệ`.

### `MQ-16` · Vượt Nhịp Cầu Gãy
- **Người giao / Trả:** Lục Chấn *(Map 13)*
- **Nhật ký:** `Băng qua Nhịp Cầu Gãy (Map 16), diệt 25 Vệ Binh Cầu Đá (Tinh Anh) và 100 Kền Kền Giáp Rỉ (Bay).`
- **Thoại giao:** *"Giữa các nhịp cầu toàn vực sâu, lũ kền kền chuyên sà xuống đánh người đang bay. Phải hạ đủ 25 Vệ Binh giữ trụ mới nối được đường sang đài gác."*
- **Thoại trả:** *"Trụ cầu đã thông. Trước khi bước vào Đài Canh Gác, tướng quân bắt ngươi phải tự rèn lại bộ giáp của mình."*
- **Thưởng:** `40.000 Vàng`, `+40.000.000 TL/TN`, `2 Đá Khảm`, `3 Tinh Thạch`.

### `MQ-17` · Tôi Luyện Cực Hạn
- **Người giao / Trả:** Mạnh Cương *(Map 13)*
- **Nhật ký:** `Cường hóa ít nhất 1 món trang bị Cấp 3 lên mức +3 trở lên.`
- **Thoại giao:** *"Đằng sau Thủ Vệ Cầu Đá là Rừng Sâu — nơi không có chỗ cho bộ giáp rách. Đem đồ lên +3 đi rồi mới có tư cách đứng trước cỗ máy canh gác."*
- **Thoại trả:** *"Tạm được rồi. Lần này ta không giữ ngươi lại nữa. Tiến lên Đài Canh Gác Trung Tâm đi."*
- **Thưởng:** `45.000 Vàng`, `+50.000.000 TL/TN`, `1 Đá Bảo Vệ`.

### `MQ-18` · Khảo Nghiệm Thủ Vệ *(Mốc 1 tỷ TL)*
- **Người giao / Trả:** Mạnh Cương *(Map 13)*
- **Nhật ký:** `Đạt 1 tỷ TL. Lên Đài Canh Gác Trung Tâm (Map 17), hạ 50 Pháo Thủ Tượng Cổ (Bục) và Boss Thủ Vệ Cầu Đá.`
- **Thoại giao:** *"Thủ Vệ Cầu Đá không phân biệt thiện ác — nó chỉ giết kẻ yếu. Đủ 1 tỷ Tinh Lực thì bước lên đánh gục nó, chứng minh ngươi đủ cứng để không hóa điên trong Rừng Sâu."*
- **Thoại trả:** *"Cỗ máy trăm năm đã cúi đầu. Bước qua cổng đi — nhưng nhớ kỹ, khi đạt mốc 1 tỷ TL này, Dấu Ấn trên tay ngươi sắp rạn nứt thành thứ khác rồi."*
- **Mở khóa & Thưởng:** Mở **Cụm 4 (Rừng Sâu Cấm Địa)**, **Nội Tại (Thiên Phú Ấn)**, **4 Cây Nhiệm Vụ Dị Biến (Đột Phá 1)** | `70.000 Vàng`, `+80.000.000 TL/TN`, `5 Tinh Thạch`.

---

## III. CHÍNH TUYẾN HỒI III — RỪNG SÂU CẤM ĐỊA (`MQ-19` → `MQ-24`)

### `MQ-19` · Doanh Trại Trên Cao *(Tương tác 5 Đạo Sư)*
- **Người giao / Trả:** Đội trưởng Lăng Vũ *(Map 18)*
- **Nhật ký:** `Báo danh tại Trạm Gác Rừng Sâu (Map 18), nâng Cây Linh Thảo lên Cấp 6 và nhận Ấn Trinh Sát từ đội ngũ 5 Đạo Sư tiền phương.`
- **Thoại giao:** *"Đừng bước chân xuống đất dưới màn sương kia nếu chưa muốn thối rữa. Nâng Cây Linh Thảo lên Cấp 6 để hút thay độc khí, rồi nhận Ấn Trinh Sát đi."*
- **Thoại trả:** *"Năm vị Đạo Sư quê đã lên tiền tuyến cả rồi. Họ mang theo bí thuật kìm chế Dị Biến — nhưng trước hết hãy nhìn xem rừng sâu đã nuốt đồng đội ta thế nào."*
- **Thưởng:** `100.000 Vàng`, `+120.000.000 TL/TN`, `3 Dược Thủy Cấp 4`.

### `MQ-20` · Bóng Ma Tán Cây
- **Người giao / Trả:** Lăng Vũ *(Map 18)*
- **Nhật ký:** `Vào Rừng Rậm U Ám (Map 19), tiêu diệt 250 Mộc Yêu Biến Dị (Đất) và 120 Bướm Phấn Tử Thi (Bay).`
- **Thoại giao:** *"Đội trinh sát tuần trước không mất tích — xác họ đang bị treo làm kén trên tán cổ thụ kia kìa. Cắt đứt lũ Mộc Yêu và bầy bướm rải độc đi!"*
- **Thoại trả:** *"Tìm thấy ba tấm thẻ bài, còn thi thể thì bị rễ cây hút khô rồi. Ma khí ở đây đang ép cả lũ quái tiến hóa."*
- **Thưởng:** `150.000 Vàng`, `+200.000.000 TL/TN`, `3 Đá Chiến Thần`, `3 Tinh Thạch`.

### `MQ-21` · Đầm Lầy Tử Thần
- **Người giao / Trả:** Lăng Vũ *(Map 18)*
- **Nhật ký:** `Vào Đầm Lầy Độc Khí (Map 20), hạ 250 Báo Đen Hư Không (Đất) và 120 Quạ Mù Sương Độc (Bay), thu 20 Tinh Thể Hư Không.`
- **Thoại giao:** *"Hàn Mặc đã rút sâu vào sau đầm lầy. Lũ báo đen ở đây biết xé không gian sau lưng mà cắn — đừng bao giờ đứng lẻ một mình giữa sương mù."*
- **Thoại trả:** *"Thứ tinh thể hư không này chứng minh bức tường Ngũ Hành Thành đang nứt thật rồi. Hệ Ngũ Hành thuần túy của ngươi sắp chạm trần ở đây đấy."*
- **Thưởng:** `200.000 Vàng`, `+280.000.000 TL/TN`, `2 Đá Bảo Vệ`.

### `MQ-22` · Vùng Đất Cháy Xém
- **Người giao / Trả:** Lăng Vũ *(Map 18)*
- **Nhật ký:** `Tiến vào Vùng Đất Chết (Map 21), hạ 150 Chiến Binh Than Cháy (Đất), 150 Tín Đồ Hiến Tế (Bục) và 100 Dơi Tro Tàn (Bay).`
- **Thoại giao:** *"Gã điên Hàn Mặc đã biến bọn phản bội thành tín đồ hiến tế. Quét sạch tuyến phòng thủ ngoài của chúng tại Vùng Đất Chết!"*
- **Thoại trả:** *"Trên người mấy tên tín đồ toàn vết cấy Tinh Thể thô bạo... Chúng tự hủy hoại kinh mạch để đổi lấy sức mạnh Dị Biến trước mặt ta."*
- **Thưởng:** `250.000 Vàng`, `+350.000.000 TL/TN`, `4 Tinh Thạch`.

### `MQ-23` · Nghi Thức Dị Biến *(Bắt buộc Thức tỉnh & Học chiêu ở Đạo Sư)*
- **Người giao / Trả:** Lăng Vũ *(Map 18)* → Đạo Sư Ẩn Cư hệ đã chọn *(Mục V.1)*
- **Nhật ký:** `Vào Tàn Tích Đền Cổ (Map 22) hạ 30 Cổ Thụ Tinh Anh, đồng thời hoàn thành ít nhất 1 nhánh Cây Nhiệm Vụ Dị Biến để thức tỉnh hệ thứ 2 và học Ô 6–7 tại Đạo Sư.`
- **Thoại giao:** *"Không mang theo một mảnh dị thường trong máu thì ngươi không bước nổi vào Lõi Rừng đâu. Chọn lấy một Vùng Dị Thường, cướp Tinh Thể rồi về nhờ Đạo Sư khóa nó thành chiêu thức."*
- **Thoại trả:** *"Ánh sáng trên mu bàn tay ngươi tối lại rồi... Chúc mừng hay chia buồn đây? Dù sao thì giờ ngươi cũng đủ sức chém thẳng vào tế đàn của Hàn Mặc."*
- **Mở khóa & Thưởng:** Đột phá lần 1 (**Cảnh giới Tinh Vân**, **Ô 6–7**) | `300.000 Vàng`, `+450.000.000 TL/TN`, `1 Tinh Chất Dị Biến`, `5 Tinh Thạch`.

### `MQ-24` · Chúa Tể Cổ Thụ *(Mốc 10 tỷ TL)*
- **Người giao / Trả:** Lăng Vũ *(Map 18)*
- **Nhật ký:** `Đạt 10 tỷ TL. Vào Lõi Rừng Cổ Thụ (Map 23), hạ 80 Rễ Thần Ký Sinh và Boss Chúa Tể Rừng Sâu.`
- **Thoại giao:** *"Hàn Mặc đã tự cắt máu mình nuôi Chúa Tể Rừng Sâu để nổ tung cổng thành cổ. Chặn hắn lại trước khi mọi thứ quá muộn!"*
- **Thoại trả:** *"Hắn chết rồi, nhưng lời cuối cùng của hắn... 'nhìn xem tổ tiên các ngươi xây thiên đường bằng xác ai'. Bước vào Cổng Thành Phố đi, tự mắt xem sự thật."*
- **Mở khóa & Thưởng:** Mở **Cụm 5 (Thành Phố Bị Phong Tỏa)** | `400.000 Vàng`, `+600.000.000 TL/TN`, `8 Tinh Thạch`.

---

## IV. CHÍNH TUYẾN HỒI IV — THÀNH PHỐ BỊ PHONG TỎA (`MQ-25` → `MQ-30`)

### `MQ-25` · Phòng Tuyến Cuối Cùng
- **Người giao / Trả:** A Thất *(Map 24)* → Trưởng lão Cố Vân *(Map 24/26)*
- **Nhật ký:** `Tới Cổng Thành Phố Trung Tâm (Map 24), gặp A Thất và lần xuống Tiểu Kết Giới nghe lời kể của Trưởng lão Cố Vân.`
- **Thoại A Thất (giao):** *"Ngươi từ bên ngoài tới? Cẩn thận đấy, Trưởng lão Cố Vân không ưa người mang dấu ấn 5 làng đâu... nhưng ngọn đèn kết giới sắp tắt thật rồi."*
- **Thoại Cố Vân (trả):** *"Một trăm năm bỏ mặc đồng bào mình chết ngạt trong bóng tối, giờ mới có kẻ dám mở cửa nhìn vào? Nếu muốn chuộc tội thay năm trưởng lão kia, thì dọn sạch đường ngầm đi."*
- **Thưởng:** `600.000 Vàng`, `+800.000.000 TL/TN`, `3 Dược Thủy Cấp 5`.

### `MQ-26` · Phế Tích Ngoại Ô
- **Người giao / Trả:** A Thất *(Map 24)*
- **Nhật ký:** `Ra Khu Ngoại Ô Đổ Nát (Map 25), hạ 350 Ma Nhân Bóng Tối (Đất) và 150 Thiên Sứ Gãy Cánh Đá (Bay).`
- **Thoại giao:** *"Lũ Ma Nhân kia từng là hàng xóm của ông bà bọn ta, còn tượng đá trên nóc nhà cũng bị oán khí nhập hồn. Phá vỡ chúng để đường dẫn vào ga ngầm không bị cắt."*
- **Thoại trả:** *"Mỗi nhát đánh xuống đều như đánh vào quá khứ của chính thành phố này... Nhưng không còn đường lùi nữa rồi."*
- **Thưởng:** `900.000 Vàng`, `+1.200.000.000 TL/TN`, `5 Đá Hộ Thể`, `5 Tinh Thạch`.

### `MQ-27` · Bóng Tối Đường Ngầm
- **Người giao / Trả:** Cố Vân *(Map 26)*
- **Nhật ký:** `Xuống Ga Tàu Điện Ngầm Bỏ Hoang (Map 26), hạ 150 Cỗ Máy Tàu Ngầm Điên (Đất), 150 Oán Linh Hành Khách (Bay) và 40 Hắc Long Vệ Binh (Tinh Anh).`
- **Thoại giao:** *"Dưới đường ray là nơi trăm năm trước dân thường chen chúc chờ chuyến tàu cuối cùng không bao giờ chạy. Chém đứt đoàn hộ vệ đen để tắt nguồn ma khí nuôi Tháp Trung Tâm."*
- **Thoại trả:** *"Tiếng gào dưới hầm ngầm dịu bớt rồi. Chỉ còn Đại Lộ Thương Mại ngăn giữa chúng ta và Quân Chủ Hắc Ám."*
- **Thưởng:** `1.200.000 Vàng`, `+1.600.000.000 TL/TN`, `3 Đá Bảo Vệ`, `8 Tinh Thạch`.

### `MQ-28` · Quét Sạch Đại Lộ
- **Người giao / Trả:** A Thất *(Map 24)*
- **Nhật ký:** `Tiến vào Đại Lộ Thương Mại (Map 27), hạ 400 Kỵ Sĩ Hắc Ám (Đất - 5 hệ) và 160 Đèn Lồng Hồn Đô Thị (Bay).`
- **Thoại giao:** *"Kỵ Sĩ Hắc Ám mang đủ năm ấn Ngũ Hành nhiễm độc — đi lẻ rất dễ chết vì bị khắc hệ. Kêu gọi Tổ Đội và Chiến Đoàn cùng mở đường máu!"*
- **Thoại trả:** *"Cánh cổng Quảng Trường Tháp Trung Tâm đã lộ ra. Nhưng không có Lĩnh Vực, bước vào đó chỉ thành tro bụi trong một nhịp thở."*
- **Thưởng:** `1.500.000 Vàng`, `+2.000.000.000 TL/TN`, `1 Búa Đục Lỗ`.

### `MQ-29` · Lĩnh Ngộ Quy Tắc *(Học Ô 8 tại Cố Vân)*
- **Người giao / Trả:** Cố Vân *(Map 26)*
- **Nhật ký:** `Hoàn thành 1 nhánh Cây Nhiệm Vụ Lĩnh Vực (Không Gian / Tâm Linh / Quang), sở hữu ít nhất 1 trang bị Cấp 5 và nhận truyền thụ Ô 8 từ Trưởng lão Cố Vân.`
- **Thoại giao:** *"Mảnh Quy Tắc nằm ở ba góc chết của thành cổ. Đạt 10 tỷ Tinh Lực và lấy nó về đây — ta sẽ giao lại bí mật dựng Tháp Kết Giới năm xưa cho ngươi."*
- **Thoại trả:** *"Thế giới bên ngoài có thể mục nát, nhưng trong Lĩnh Vực của ngươi, quy luật là do ngươi quyết định. Đừng để ánh sáng này tắt lần nữa."*
- **Mở khóa & Thưởng:** Đột phá lần 2 (**Cảnh giới Tinh Hà**, **Ô 8 — Lĩnh Vực**) | `1.800.000 Vàng`, `+2.200.000.000 TL/TN`, `1 Ấn Ký Quy Tắc`, `12 Tinh Thạch`.

### `MQ-30` · Trận Chiến Tháp Trung Tâm *(Hợp Lực 5 Làng & Bang Hội)*
- **Người giao / Trả:** Cố Vân & 5 Trưởng Làng *(Map 24/28)*
- **Nhật ký:** `Vào Quảng Trường Tháp Trung Tâm (Map 28), cùng Tổ Đội/Bang Hội tham chiến tiêu diệt Boss cốt truyện Cụm 5 Quân Chủ Hắc Ám · Vực Chủ Vô Diện.`
- **Thoại giao:** *"Năm Trưởng Làng của ngươi cuối cùng cũng chịu bước qua Cầu Đá để đứng trước tấm bia này rồi. Hãy lên giữ 5 trụ Ngũ Hành và kết liễu cơn ác mộng trăm năm!"*
- **Thoại trả:** *"Tiếng chuông thứ sáu đã tắt, nhường chỗ cho hồi chuông hòa âm đầu tiên sau một thế kỷ. Nhưng nhìn khe nứt giữa quảng trường kìa... cuộc viễn chinh thật sự bây giờ mới bắt đầu."*
- **Mở khóa & Thưởng:** Mở **Cổng Không Gian Viễn Chinh** | `2.500.000 Vàng`, `+3.000.000.000 TL/TN`, `25 Tinh Thạch`, `1 Rương Ngọc Tinh Cầu Cấp 8`.

---

## V. NỘI DUNG NHÁNH 5 HỆ NGŨ HÀNH (CỤM 2 – CỤM 3)

*(Nhận tại Triệu An – Map 7 hoặc Mạnh Cương – Map 13 sau khi mở Tổ Đội/Bang Hội. Thưởng mỗi bước: `15.000–50.000 Vàng`, `1–2 Đá Khảm`, `+120 Danh Vọng Ngũ Thôn`.)*

- **`TB-K01` · Lưỡi Cưa Thép *(Kim)*:** *"Giáp của lũ Kỳ Nhông Thác dày hơn đá. Phá giáp 30 con bằng Ô 3/Ô 4 rồi kết liễu chúng cho ta."* → Trả: *"Vết nứt sắc lắm. Nhưng nhớ chừa nhịp cho đồng đội đánh ké nữa."*
- **`TB-K02` · Phá Giáp Đồng Minh *(Kim)*:** *"Lên Cầu Đá, đánh nứt giáp 20 Kỵ Sĩ Đá Vỡ khi có đồng đội trong Tổ Đội cùng đánh để cả nhóm dồn sát thương."* → Trả: *"Kim không phải kẻ đánh một mình — Kim là mũi khoan mở đường cho cả đội."*
- **`TB-M01` · Giải Độc Suối Đen *(Mộc)*:** *"Dùng Ô 5 giải độc và hồi máu 15 lần cho đồng đội (hoặc công nhân Thác Bạc) khi họ dính nọc của Rắn Nước."* → Trả: *"Giữ được mạng người khác trong màn sương này khó hơn giết quái nhiều."*
- **`TB-M02` · Rễ Cứu Mạng *(Mộc)*:** *"Khi Tổ Đội đánh Vệ Binh Cầu Đá, giữ không để thành viên nào gục ngã trong 10 trận giao chiến."* → Trả: *"Nhờ có ngươi đứng sau, tuyến đầu mới dám lao lên."*
- **`TB-T01` · Đóng Băng Ngọn Thác *(Thủy)*:** *"Lũ Ưng Nước Xanh sà xuống rất nhanh. Dùng Ô 2/Ô 4 đóng băng 30 con ngay giữa không trung."* → Trả: *"Khoảnh khắc cánh chúng đông cứng lại là lúc cả đội dễ thở nhất."*
- **`TB-T02` · Cắt Cánh Gió *(Thủy)*:** *"Kìm chân 40 Ưng Ma Cánh Thép trên Hẻm Núi để đồng đội hạ chúng trước khi chúng kịp bay thoát."* → Trả: *"Thủy không cần sát thương cao nhất — chỉ cần không kẻ địch nào chạy nổi."*
- **`TB-H01` · Đốt Sạch Sương Mù *(Hỏa)*:** *"Mỗi lần dùng Ô 5 đổi HP lấy KI, ngươi tự cắt máu mình giữa bầy quái. Hãy tiêu diệt 50 Muỗi Khí Độc mà không để HP rơi xuống dưới 30%."* → Trả: *"Ngọn lửa mạnh nhất là ngọn lửa không tự thiêu chết chủ nhân."*
- **`TB-H02` · Tro Tàn Trên Cầu *(Hỏa)*:** *"Dùng Ô 4 thiêu đốt 3 mục tiêu cùng lúc 20 lần tại Cầu Đá trong khi đứng sau khiên đồng đội."* → Trả: *"Đứng sau bức tường Thổ mà xả lửa mới là cách đánh khôn ngoan."*
- **`TB-D01` · Bức Tường Trên Vách Hẹp *(Thổ)*:** *"Dùng Ô 3/Ô 4 khiêu khích 25 lần kéo Thủy Quái khỏi thợ sửa ống trên Vách Đá."* → Trả: *"Lưng ngươi chắn hết đòn rồi, bọn thợ mới rảnh tay nối ống."*
- **`TB-D02` · Đứng Thay Đồng Đội *(Thổ)*:** *"Kích hoạt khiên Ô 5 đỡ ít nhất 500.000 tổng sát thương từ Kỵ Sĩ Đá Vỡ trong lúc đi cùng Tổ Đội."* → Trả: *"Ngươi chính là bức tường đá sống của Pháo Đài này."*

---

## VI. NỘI DUNG CÂY NHIỆM VỤ ĐỘT PHÁ (4 DỊ BIẾN + 3 LĨNH VỰC) & KHẾ ƯỚC THÚ

### 1. Bốn nhánh Dị Biến *(Đột Phá 1 · Mốc 1 tỷ TL)*
- **`DB-LOI` · Tiếng Sét Rạch Máu *(Lôi Tôn)*:**
  - *Giao:* *"Lôi Trì không chứa kẻ nhát gan. Hạ Bọ Cạp Tích Điện & Sứa Sấm Bay lấy 50 Mảnh (hoặc đánh Lôi Thú Giáp Đồng lấy Tinh Thể Lôi) rồi nuốt sống nó!"*
  - *Trả:* *"Tia sét tím đã chạy dọc xương sống ngươi rồi. Đưa tay ra — ta dạy ngươi chiêu Ô 6–7 hệ Lôi để khỏi tự thiêu."*
- **`DB-PHONG` · Gió Cắt Xương *(Phong Hành Giả)*:**
  - *Giao:* *"Gió trong Hẻm Phong Bạo xé rách cả giáp thép. Gom 50 Mảnh từ Sói Bão Xám & Tinh Linh Gió Rách (hoặc hạ Phong Ưng Vương)."*
  - *Trả:* *"Ngươi đã trụ vững trước cơn lốc. Giờ hãy học cách biến chính mình thành lưỡi dao gió."*
- **`DB-AM` · Giao Ước Bóng Tối *(Ảnh Sư Vô Thanh)*:**
  - *Giao:* *"Trong Khe Vực Ám Ảnh, ánh sáng sẽ giết ngươi. Gom 50 Mảnh từ Kẻ Vô Diện & Đom Đóm Hư Vô (hoặc hạ Ám Ảnh Quán Quân)."*
  - *Trả:* *"Cái bóng dưới chân ngươi vừa tách ra rồi... Lại đây học cách đâm từ nơi không ai nhìn thấy."*
- **`DB-TRIEU` · Tiếng Gọi Mộ Cổ *(Thú Chủ Cổ Mộ)*:**
  - *Giao:* *"Tế Đàn Khế Ước Cổ đầy xương thú chưa siêu thoát. Gom 50 Mảnh từ Xương Thú & Hồn Thú (hoặc hạ Cổ Thú Tế Đàn)."*
  - *Trả:* *"Chúng đã chịu quỳ trước dấu ấn của ngươi. Đây là bí thuật triệu hồi đệ tử từ nghĩa địa."*

### 2. Ba nhánh Lĩnh Vực *(Đột Phá 2 · Mốc 10 tỷ TL · Trả tại Cố Vân & Truyền Nhân)*
- **`LV-KG` · Quy Tắc Không Gian:** *"Hạ Thủ Hộ Khe Nứt tại Khoang Dịch Chuyển Ga Ngầm lấy Tinh Thể Không Gian."* → Trả: *"Không gian quanh ngươi đã chịu bẻ cong. Dùng Ô 8 giam cầm mọi kẻ địch bước vào!"*
- **`LV-TL` · Quy Tắc Tâm Linh:** *"Hạ Ác Mộng Giữ Chuông dưới Tháp Chuông Đô Thị lấy Tinh Thể Tâm Linh."* → Trả: *"Tiếng gào trăm năm đã im bặt trước ý chí của ngươi. Hãy triển khai Lĩnh Vực Tâm Linh đi."*
- **`LV-QUANG` · Quy Tắc Quang:** *"Hạ Phán Quan Ánh Sáng Đen trên Đài Kính Vỡ lấy Tinh Thể Quang."* → Trả: *"Đây không phải ánh sáng dịu dàng — đây là thứ ánh sáng thiêu rụi mọi ma khí trên mặt đất."*

### 3. Chuỗi Khế Ước Thú *(Pet · Mở tại Dã Lang – Map 13)*
- **KT-01 · Tiếng Hú Ngoài Kết Giới.** “Giữ cho thú non sống sót qua mười lần xuống dưới hai phần mười máu. Mỗi lần phải đợi nó hồi ít nhất chín phần mười rồi mới tính tiếp. Đánh chết sớm là tay trắng!”
- **KT-02 · Săn Huyền Thú Thức Tỉnh.** Kết liễu dạng thức tỉnh để nhận Pet. Đã có Pet thì ghi nhận ngay. Xem [điều kiện thức tỉnh](BOSS_VA_HUYEN_THU.md).
  - Dã Lang nói “Từ mười một giờ đêm tới một giờ sáng, có những con tự thức tỉnh. Ngươi chỉ có nửa giờ từ lúc nó biến hình. Ai đánh đòn cuối sẽ được lập khế ước.”
- **`KT-03` · Đồng Hành & Nhập Thể:** *"Triệu hồi Linh Thú cùng đánh 50 quái, rồi thử kích hoạt Nhập Thể để cảm nhận sát khí của nó chảy trong máu ngươi."* → Trả: *"Tốt lắm! Nhưng nhớ giữ đầu óc tỉnh táo mỗi lần Nhập Thể đấy."*

---

## VII. NHIỆM VỤ MỞ ĐƯỜNG TỔ ĐỘI, BANG HỘI & CỬA PHÓ BẢN CÀY TÀI NGUYÊN

### 1. Nhiệm vụ Bắt Buộc Tổ Đội *(Làm 1 lần)* & Nhiệm vụ Bang Hội
*(Các nhiệm vụ Tổ Đội & mở Phó Bản chỉ làm **1 lần duy nhất** để dẫn người chơi tới cổng. Sau đó không còn trong sổ nhiệm vụ — muốn cày tài nguyên thì cứ đủ Lượt/Chìa là vào Phó Bản đánh thoải mái.)*

- **`TD-01` · Giữ Hai Van Nước *(Làm 1 lần · Tổ đội 2+ người · Triệu An – Map 7)*:** *"Hai van nước ở hai đầu Vách Đá phải xoay cùng lúc mới đẩy được bùn đen. Rủ thêm đồng đội đứng giữ cùng lúc 10 giây cho ta."*
- **`TD-02` · Khóa Ấn Hai Đầu Cầu *(Làm 1 lần · Tổ đội 2+ người · Mạnh Cương – Map 13)*:** *"Kẻ dẫn năng lượng vào vòng ấn sẽ không cử động được. Tìm một đồng đội đứng chắn Kỵ Sĩ Đá Vỡ giúp ngươi hoàn thành nghi thức."*
- **`TD-03` · Lần Đầu Vào Liên Tầng *(Làm 1 lần · Tổ đội 2–5 người · Triệu An / Mạnh Cương)*:** *"Để ta dẫn ngươi đi thử một lượt Hầm Ngục Liên Tầng. Xong lần này, ngày nào rủ được đội là cứ mang Chìa Khóa Kết Giới tới thẳng đây mà leo kiếm Đá và Tinh Thể!"*
- **`TD-04` · Lời Khẩn Cầu Vườn Tổ Mẫu *(Làm 1 lần · Tổ đội 2–5 người · Triệu An / Thanh Y)*:** *"Vườn Linh Thảo Cổ là nơi giữ giống sạch cuối cùng. Vào bảo vệ nó một lần cho biết đường — từ mai cứ rảnh là rủ đội tới giữ vườn kiếm Linh Đan Tinh Khiết và Đá Bảo Vệ nhé!"*
- **`BH-01` · Hộ Tống Xe Chiến Đoàn *(NV Bang hằng ngày · 2+ người cùng Bang · Lục Chấn – Map 13)*:** *"Gọi ít nhất một anh em cùng Bang hộ tống xe tiếp tế qua 3 đợt phục kích để tích Điểm Năng Động Bang cho Bang chủ mở Phó Bản Bang."*
- **`BH-02` · Thanh Tẩy Mạch Đen *(NV Bang hằng ngày · 2+ người cùng Bang · Lục Chấn – Map 13)*:** *"Lập đội cùng thành viên Bang đứng chung một bãi hạ 200 quái (hoặc 15 Tinh Anh) — cả hai cùng tính tiến độ và nhận +20% Tinh Năng Cộng Hưởng."*
- **`BH-03` · Nâng Cấp Chiến Đoàn *(Theo cấp Bang · 3–5 người cùng Bang · Lục Chấn)*:** *"Muốn tăng cấp Bang và nâng chỉ số cộng thêm cho cả anh em, hãy góp Điểm Năng Động, Vàng và gom Tinh Thạch Bang từ Công Phá Đồn Trú Cổ về đây!"*
- **`BH-04` · Khai Mở Đồn Trú Chiến Đoàn *(Làm 1 lần · 5+ người cùng Bang · Lục Chấn)*:** *"Cổng Đồn Trú của Bang đã sẵn sàng. Vào cùng anh em hạ Boss Đồn Trú một lần cho quen — từ sau cứ đủ Điểm Năng Động hoặc Huyết Ấn là Bang tự mở đi kiếm Tinh Thạch Bang và đồ Kho Bang!"*

### 2. Lời Dẫn Cửa Phó Bản & Hệ Thống Chìa Khóa *(Hoạt động cày tài nguyên tự do, KHÔNG phải nhiệm vụ)*
- **Phó Bản Tổ Đội 1 · *Hầm Ngục Liên Tầng* (`Triệu An` / `Mạnh Cương`):** *"Hầm ngục cày Đá và Mảnh Tinh Thể mở tự do hằng ngày! Mỗi ngày ngươi được cấp 4 Chìa Khóa Kết Giới, làm xong Nhiệm vụ Ngày lấy thêm 2 chìa nữa — cả đội đủ chìa là vào leo thẳng!"*
- **Phó Bản Tổ Đội 2 · *Bảo Vệ Vườn Linh Thảo Cổ* (`Triệu An` / `Thanh Y`):** *"Vườn Tổ Mẫu luôn mở cho Tổ Đội vào kiếm Linh Đan và Đá Bảo Vệ (dùng chung nguồn 4+2 Chìa Khóa Kết Giới/ngày). Giữ cây còn càng nhiều máu, thưởng càng lớn!"*
- **Phó Bản Bang Riêng · *Công Phá Đồn Trú Cổ* (`Lục Chấn`, chỉ Bang chủ/Phó bang mở):** *"Chỉ thành viên chung huyết ước Chiến Đoàn mới vào được cổng này để săn Tinh Thạch Bang, đồ Kho Bang và Huyết Khế (1 lượt/ngày, mở thêm bằng Huyết Ấn Chiến Đoàn). Ai nhảy Bang trong ngày sẽ bị khóa lượt nhận thưởng!"*
- **Phó Bản Bang Riêng · *Thủ Thành Trại Kết Giới Bang* (`Lục Chấn`):** *"Cả Bang tập hợp săn Tinh Thạch Bang và Rương Chiến Lợi Phẩm (tối đa 2 lần/tuần)! Giữ vững Trụ Kết Giới qua 10 đợt Cuồng Thú và Yêu Ma để rinh tài nguyên về nâng cấp Bang!"*
