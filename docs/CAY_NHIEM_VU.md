# CÂY NHIỆM VỤ TOÀN GAME, TƯƠNG TÁC LIÊN LÀNG & PHÓ BẢN TỔ ĐỘI / BANG HỘI
## Ma Pháp Huyễn Giới 2D — Bản thiết kế chi tiết (Cụm 1 – Cụm 5)

> **Nguyên tắc thiết kế:**
> - **Lời thoại, nhật ký và nội dung chi tiết từng nhiệm vụ** xem trọn bộ tại [NOI_DUNG_NHIEM_VU.md](NOI_DUNG_NHIEM_VU.md).
> - **Cụm 1 (`MQ-01` → `MQ-06`, `K/M/T/H/D 01–05`, `L01–05`)** giữ nguyên theo [NGU_THON_CUM_1.md](NGU_THON_CUM_1.md) và [CUM_1.md](CUM_1.md).
> - **Chính tuyến cốt lõi (`MQ-07` → `MQ-30`)** luôn mở đường qua map ngay cả khi đi một mình (nhưng đi cùng Tổ Đội hoặc 5 hệ tương tác sẽ nhanh hơn và nhận thưởng cộng thêm), tránh kẹt tiến độ khi server ít người.
> - **Nhánh Tổ Đội, Bang Hội & Phó Bản** cho phép **bắt buộc đi chung (2–5 người / 2+ thành viên cùng Bang)** theo phong cách tổ đội – băng nhóm của *Hải Tặc Tí Hon*, tách thành bản sắc Dark Fantasy riêng của Ma Pháp Huyễn Giới 2D.

---

## PHẦN I — SƠ ĐỒ CÂY NHIỆM VỤ & MỐC MỞ KHÓA TÍNH NĂNG

```text
[Cụm 1 · Làng Tiền Tiêu] (0 – 15M TL · Đơn tuyến)
  ├─ Bài quê 01–02 & MQ-01..06 ──► Mở Ô 1–5, Trạm Vân Môn (MQ-02), Cổng Thác Bạc (MQ-06)
  ├─ Nhánh hệ quê (01–05) & Liên làng L01–L05 ──► Danh hiệu Sứ Giả Ngũ Thôn, mở khóa Thác Bạc
  └─ Ngoại truyện Tàn Tích ──► Bí mật Chuông Thứ Sáu & Tranh Phong Ấn
         │
         ▼
[Cụm 2 · Thung Lũng Thác Nước] (15M – 200M TL · Map 7–12)
  ├─ MQ-07 ──► Mở TỔ ĐỘI (Ấn Đồng Hành) + Danh Vọng 5 Làng + Chợ & Giao Dịch
  ├─ MQ-07..12 (Hợp tác 5 Thợ Rèn Làng dựng đường nước) ──► Mở Cầu Đá
  ├─ Nhánh 5 Hệ tại Thác Bạc (TB-K/M/T/H/D) ──► Dạy vai trò phối hợp Tổ Đội
  └─ Mở PHÓ BẢN TỔ ĐỘI: [Bảo Vệ Vườn Linh Thảo Cổ] & [Hầm Ngục Liên Tầng - Sơ]
         │
         ▼
[Cụm 3 · Biên Giới Cầu Đá] (200M – 1B TL · Map 13–17)
  ├─ MQ-13 ──► Mở BANG HỘI (Huyết Ước Chiến Đoàn) + VÕ ĐÀI (3 Chế độ) + PHÓ BẢN BANG RIÊNG
  ├─ MQ-13..18 ──► Mở Rừng Sâu (1 tỷ TL)
  └─ Mở Khế Ước Thú (nhánh săn Boss Huyền Thú Thức Tỉnh đầu tiên)
         │
         ▼
[Cụm 4 · Rừng Sâu Cấm Địa] (1B – 10B TL · Map 18–23 · Đột phá 1)
  ├─ Đạt 1 tỷ TL ──► Mở NỘI TẠI (Thiên Phú Ấn) + 4 Cây Nhiệm Vụ DỊ BIẾN (Lôi / Phong / Ám / Triệu Hoán)
  ├─ Đột phá 1: Vào Vùng Dị Thường săn Tinh Thể ──► Về gặp Đạo Sư chuyên hệ học Ô 6–7 ──► Cày Thông Thạo
  └─ MQ-19..24 ──► Phá kết giới Thành Phố Trung Tâm (10 tỷ TL)
         │
         ▼
[Cụm 5 · Thành Phố Bị Phong Tỏa] (Trên 10B TL · Map 24–28 · Đột phá 2)
  ├─ Đạt 10 tỷ TL ──► 3 Cây Nhiệm Vụ LĨNH VỰC (Không Gian / Tâm Linh / Quang)
  ├─ Đột phá 2: Săn Tinh Thể Quy Tắc ──► Gặp Cố Vân / Đạo Sư Tối Cao học Ô 8 (Lĩnh Vực)
  └─ MQ-25..30 ──► Trận Hợp Minh 5 Làng & Bang Hội hạ Quân Chủ Hắc Ám ──► Mở Cổng Viễn Chinh
```

---

## PHẦN II — DANH SÁCH NPC MỞ RỘNG (CỤM 2 – CỤM 5)

| Khu vực | NPC | Vai trò & Nhiệm vụ phụ trách |
|---|---|---|
| **Map 7 · Thị Trấn Thác Bạc** | **Kỹ sư trưởng Trình Khải** | Chỉ huy trạm bơm, giữ chính tuyến `MQ-07 → MQ-12` và tiếp nhận vật tư từ 5 làng. |
| | **Quản lý Tổ Đội · Triệu An** | Phát **Ấn Đồng Hành**, mở Phó Bản Tổ Đội (*Vườn Linh Thảo Cổ*, *Liên Tầng*) và đổi Xu Phó Bản. |
| | **Thợ rèn lưu động · Thiết Cương** | Dạy khảm lỗ (`MQ-11`), bán/sửa trang bị Cấp 2 (mở cho cả 5 hệ, kiểm tra đúng hệ khi mặc). |
| | **Dược sĩ · Bạch Liên** | Bán Dược Thủy Cấp 2, Đá Cường Hóa; phụ trách chuỗi nhiệm vụ Danh Vọng 5 Làng. |
| **Map 13 · Pháo Đài Cầu Đá** | **Tướng quân Mạnh Cương** | Chỉ huy mặt trận, giữ chính tuyến `MQ-13 → MQ-18`, mở **Bang Hội** & **Võ Đài 3 Chế độ**. |
| | **Sĩ quan Chiến Đoàn · Lục Chấn** | Thành lập Bang Hội, quản lý Kho Bang, giao nhiệm vụ Bang bắt buộc & mở cổng **Phó Bản Bang Riêng**. |
| | **Thợ luyện thú · Dã Lang** | Giao chuỗi nhiệm vụ mở khóa **Khế Ước Thú**, hướng dẫn săn *Huyền Thú Thức Tỉnh* và *Nhập Thể*. |
| **Map 18 · Trạm Gác Rừng Sâu** | **Đội trưởng Trinh Sát · Lăng Vũ** | Giữ chính tuyến `MQ-19 → MQ-24`, phát nhiệm vụ cứu viện kén trinh sát và chỉ đường vào 4 Vùng Dị Thường. |
| | **4 Đạo Sư Ẩn Cư (Dị Biến)** | **Lôi Tôn** *(Lôi)*, **Phong Hành Giả** *(Phong)*, **Ảnh Sư Vô Thanh** *(Ám Ảnh)*, **Thú Chủ Cổ Mộ** *(Triệu Hoán)* — dạy chiêu cấp 1 (`ô 6–7`) sau khi thức tỉnh. |
| **Map 24–26 · Thành Phố Trung Tâm** | **Trưởng lão Cố Vân** | Người giữ chuông cuối cùng dưới Ga Ngầm (`MQ-25 → MQ-30`), dạy **Ô 8 — Lĩnh Vực** (cùng 3 truyền nhân Quy Tắc: *Không Gian, Tâm Linh, Quang*). |
| | **Thợ máy Ga Ngầm · A Thất** | Giao nhiệm vụ Bang Hội gia cố Tiểu Kết Giới và mở Phó Bản *Chuyến Tàu Ngầm Cuối Cùng*. |

---

## PHẦN III — CHÍNH TUYẾN MỞ RỘNG & TƯƠNG TÁC LIÊN LÀNG (`MQ-07` → `MQ-30`)

*(Giữ bảng số liệu TL/TN/Vàng gốc tại [nhiem-vu.md](nguon-claude/nhiem-vu.md); dưới đây bổ sung mạch tương tác 5 làng, quái đất/bay mới và nút mở khóa tính năng.)*

### 1. Hồi II · Thác Bạc & Cầu Đá (`MQ-07` → `MQ-18`)
- **`MQ-07` · Trạm Dừng Thác Bạc & Ấn Đồng Hành:** Gặp **Trình Khải**, nâng Cây Linh Thảo lên Cấp 3 và nhận **Ấn Đồng Hành** từ Triệu An → **Mở khóa Tổ Đội & Chợ Giao Dịch**.
- **`MQ-08` · Dòng Nước Ô Nhiễm *(Có Tương tác Liên Làng)*:** Hạ **100 Thủy Quái Đầm Lầy *(Đất)* + 40 Chuồn Chuồn Bùn Đen *(Bay)*** ở Map 8, lấy 15 Mẫu Nước Đen mang về **Diệp Bà / Thanh Y (Thanh Diệp)** phân tích độc tính.
- **`MQ-09` · Màn Sương Độc Tố:** Diệt **120 Rắn Nước Độc Tố *(Đất)* + 50 Muỗi Khí Độc Khổng Lồ *(Bay)*** ở Map 9, lấy 10 Túi Nọc Độc về **Thanh Y** điều chế thuốc giải cho dân Thác Bạc.
- **`MQ-10` · Chinh Phục Vách Đá:** Leo tầng bục Map 10, diệt **150 Ưng Nước Xanh *(Bay)* + 60 Kỳ Nhông Bám Thác *(Bục)*** để lấy lại đài quan sát.
- **`MQ-11` · Công Trình Ngũ Thôn & Khảm Ngọc *(Tương tác 5 Làng cốt lõi)*:** Để dựng đường nước thay Chuông Thứ Sáu, người chơi lần lượt ghé **5 Thợ Rèn quê** (*Thiết An, Trúc Sinh, Sa Vũ, Xích Đào, Nham Công*) lấy bản thiết kế phụ kiện đồng bộ (không tốn tiền, nhận qua sổ nhiệm vụ), rồi dùng Búa Đục Lỗ khảm 1 Đá Khảm tại Thác Bạc. *(Nếu đi cùng Tổ Đội có đủ 3+ hệ khác nhau tới nhận vật tư, được thưởng thêm gói Danh Vọng Ngũ Thôn.)*
- **`MQ-12` · Bí Mật Sau Màn Thác:** Vào Map 12, diệt **10 Cự Giải Tinh Anh + 40 Dơi Mù Hơi Nước *(Bay)*** và **Thủ Lĩnh Động Sau Thác** (200M TL) → phát hiện dấu tích phản bội của Hàn Mặc, mở Cầu Đá.
  - Ở mốc 200 triệu TL, nhận MQ-12 từ Trình Khải trước khi vào động. [Cửa Map 12](MAP_AN.md) miễn trần 150 triệu TL khi còn mục tiêu MQ-12 trong động. Đủ cả ba mục tiêu thì về Map 7 trả nhiệm vụ, không cần vào lại. Không phụ thuộc lịch Boss Trùm.
- **`MQ-13` · Tiền Đồn Cầu Đá:** Trình diện **Tướng quân Mạnh Cương** (Map 13) → **Mở khóa Bang Hội (Chiến Đoàn), Võ Đài 3 chế độ & Phó Bản Bang Riêng**.
- **`MQ-14` – `MQ-18`:** Quét sạch **Ưng Ma Cánh Thép *(Bay)*** & **Chó Săn Đá Vụn *(Đất)*** (`MQ-14`), **Kỵ Sĩ Đá Vỡ *(Đất)* & Hồn Cờ Rách *(Bay)*** (`MQ-15`), **Kền Kền Giáp Rỉ *(Bay)* & Vệ Binh Cầu Đá** (`MQ-16`), cường hóa trang bị Cấp 3 lên +3 (`MQ-17`), và hạ **Thủ Vệ Cầu Đá** tại mốc **1 tỷ TL** (`MQ-18`).

### 2. Hồi III & IV · Rừng Sâu & Thành Phố (`MQ-19` → `MQ-30`)
- **`MQ-19` – `MQ-24` (Rừng Sâu):**
  - Mời 5 Đạo Sư quê gửi trinh sát phối hợp lên Trạm Gác (`MQ-19`), đánh **Mộc Yêu Biến Dị / Bướm Phấn Tử Thi *(Bay)*** (`MQ-20`), **Báo Đen Hư Không / Quạ Mù Sương Độc *(Bay)*** (`MQ-21`), **Chiến Binh Than Cháy / Tín Đồ Hiến Tế / Dơi Tro Tàn *(Bay)*** (`MQ-22`).
  - **`MQ-23` · Nghi Thức Dị Biến:** Hoàn thành ít nhất 1 nhánh **Cây Nhiệm Vụ Dị Biến** (mục V bên dưới) để thức tỉnh hệ thứ 2.
  - **`MQ-24`:** Hạ **Chúa Tể Rừng Sâu** ở mốc **10 tỷ TL**, phá kết giới thành cổ.
- **`MQ-25` – `MQ-30` (Thành Phố):**
  - Tìm gặp **Cố Vân** dưới Ga Ngầm (`MQ-25`), dọn **Ma Nhân Bóng Tối / Thiên Sứ Gãy Cánh Đá *(Bay)*** (`MQ-26`), **Cỗ Máy Tàu Ngầm Điên / Oán Linh Hành Khách *(Bay)* / Hắc Long Vệ Binh** (`MQ-27`), **Kỵ Sĩ Hắc Ám / Đèn Lồng Hồn Đô Thị *(Bay)*** (`MQ-28`).
  - **`MQ-29`:** Hoàn thành 1 nhánh **Cây Nhiệm Vụ Lĩnh Vực** học chiêu Ô 8.
  - **`MQ-30`:** Hạ **Quân Chủ Hắc Ám · Vực Chủ Vô Diện** (hỗ trợ đếm tiến độ cho cả Tổ Đội / Bang Hội cùng đứng trong sân Quảng Trường Tháp Trung Tâm lúc boss gục).

---

## PHẦN IV — NHÁNH NHIỆM VỤ RIÊNG 5 HỆ & TƯƠNG TÁC LIÊN LÀNG (CỤM 2 – 3)

*Tiếp nối 5 bài quê `K/M/T/H/D` của Cụm 1. Nhận tại Thác Bạc (sau `MQ-07`) và Cầu Đá (sau `MQ-13`) để rèn kỹ năng phối hợp Tổ Đội. Thưởng: Vàng, Đá Khảm, Danh Vọng Ngũ Thôn và danh hiệu phụ.*

| Hệ | Chuỗi nhánh tại Thác Bạc & Cầu Đá | Bài tập & Tương tác Liên Làng / Tổ Đội |
|---|---|---|
| **Kim** *(Kim Vân)* | `TB-K01 · Lưỡi Cưa Thép` → `TB-K02 · Phá Giáp Đồng Minh` | Dùng Ô 3/Ô 4 phá giáp **30 Kỳ Nhông Bám Thác** rồi kết liễu chúng; ở Cầu Đá, đánh dấu nứt trên **Kỵ Sĩ Đá Vỡ** để đồng đội kết liễu (hoặc tự kết liễu 20 con). |
| **Mộc** *(Thanh Diệp)* | `TB-M01 · Giải Độc Suối Đen` → `TB-M02 · Rễ Cứu Mạng` | Mang thuốc của Thanh Y lên Thác Bạc; dùng Ô 5 **giải độc & hồi máu cho đồng đội (hoặc NPC công nhân)** khi đang giao chiến với Rắn Nước Độc Tố / Vệ Binh Cầu Đá. |
| **Thủy** *(Bích Hải)* | `TB-T01 · Đóng Băng Ngọn Thác` → `TB-T02 · Cắt Cánh Gió` | Dùng Ô 2/Ô 4 **đóng băng và làm chậm quái bay** (*Ưng Nước Xanh, Ưng Ma Cánh Thép*) rơi/dừng lại trên không để giữ nhịp đội hình. |
| **Hỏa** *(Xích Viêm)* | `TB-H01 · Đốt Sạch Sương Mù` → `TB-H02 · Tro Tàn Trên Cầu` | Dùng Ô 4 thiêu đốt bầy **Muỗi Khí Độc / Ếch Sủi Bọt Đen**; học cách giữ lượng HP an toàn khi dùng Ô 5 đổi HP lấy KI trong lúc có Mộc hoặc Dược Thủy hỗ trợ. |
| **Thổ** *(Huyền Sơn)* | `TB-D01 · Bức Tường Trên Vách Hẹp` → `TB-D02 · Đứng Thay Đồng Đội` | Dùng Ô 3/Ô 4 khiêu khích kéo **Thủy Quái Đầm Lầy / Kỵ Sĩ Đá Vỡ** khỏi mục tiêu cần bảo vệ và đỡ đủ lượng sát thương vào khiên Ô 5. |

### Hệ thống Danh Vọng 5 Làng *(Mở sau `MQ-07`)*
- Mỗi người chơi có 5 thanh Danh Vọng riêng (**Kim Vân, Thanh Diệp, Bích Hải, Xích Viêm, Huyền Sơn**): *Xa Lạ → Quen Biết → Tin Cậy → Kết Nghĩa → Hộ Vệ Danh Dự*.
- **Cách cày:** Làm nhiệm vụ tiếp tế liên làng hằng ngày, nộp đặc sản làng bạn (từ giao dịch hoặc rơi ở phó bản), hoặc đi Tổ Đội cùng người mang hệ làng đó.
- **Lợi ích khi đạt mốc cao (không phân biệt hệ):** Giảm 5%–15% phí sửa/rèn/khảm khi ghé lò làng đó, mở mua **Cải Trang / Cờ Nhà / Công thức chế tạo phụ kiện** mang bản sắc làng bạn.

---

## PHẦN V — CÂY NHIỆM VỤ ĐỘT PHÁ, DỊ BIẾN, LĨNH VỰC & KHẾ ƯỚC THÚ

### 1. Cây nhiệm vụ Đột Phá Lần 1 — Thức Tỉnh 4 Hệ Dị Biến *(Mở từ 1 tỷ TL)*
*Quy trình chuẩn 3 bước bắt buộc: **Đủ 1 tỷ TL → Săn Tinh Thể ở Vùng Dị Thường → Về Đạo Sư học chiêu Ô 6–7 → Cày Thông Thạo**.*

| Nhánh Dị Biến | Bước 1 · Điều tra & Vào vùng | Bước 2 · Thu thập Tinh Thể *(Chống xui)* | Bước 3 · Học chiêu tại Đạo Sư |
|---|---|---|---|
| **Lôi** *(Tấn công tốc độ, tê liệt)* | Nhận mật thư từ **Lôi Tôn** tại Trạm Gác Rừng Sâu → mở lối vào **Lôi Trì**. | Hạ **Bọ Cạp Tích Điện *(Đất)* & Sứa Sấm Bay *(Bay)*** tích đủ **50 Mảnh Tinh Thể Lôi** (hoặc hạ **Lôi Thú Giáp Đồng** chắc chắn rơi nguyên viên **Tinh Thể Lôi**). | Uống/cấy Tinh Thể Lôi tại tế đàn (chịu 1 đợt sát thương thử thách) → quay lại gặp **Lôi Tôn** học chiêu **Ô 6 & Ô 7 hệ Lôi** cấp 1. |
| **Phong** *(Tốc độ, đẩy/kéo, dồn nhịp)* | Nhận nhiệm vụ của **Phong Hành Giả** → vào **Hẻm Phong Bạo**. | Hạ **Sói Bão Xám & Tinh Linh Gió Rách *(Bay)*** gom **50 Mảnh** hoặc hạ **Phong Ưng Vương** lấy **Tinh Thể Phong**. | Chống chịu bão gió 30 giây trong sân thử thách → về gặp **Phong Hành Giả** học chiêu **Ô 6 & Ô 7 hệ Phong** cấp 1. |
| **Ám Ảnh** *(Ẩn thân, ám sát, giảm tầm)* | Nhận nhiệm vụ của **Ảnh Sư Vô Thanh** → vào **Khe Vực Ám Ảnh**. | Hạ **Kẻ Vô Diện Bóng Đen & Đom Đóm Hư Vô *(Bay)*** gom **50 Mảnh** hoặc hạ **Ám Ảnh Quán Quân** lấy **Tinh Thể Ám Ảnh**. | Vượt bài thử né đòn trong bóng tối → về gặp **Ảnh Sư Vô Thanh** học chiêu **Ô 6 & Ô 7 hệ Ám Ảnh** cấp 1. |
| **Triệu Hoán** *(Gọi đệ/vật triệu hồi)* | Nhận nhiệm vụ của **Thú Chủ Cổ Mộ** → vào **Tế Đàn Khế Ước Cổ**. | Hạ **Xương Thú Lắp Ghép & Hồn Thú Lơ Lửng *(Bay)*** gom **50 Mảnh** hoặc hạ **Cổ Thú Tế Đàn** lấy **Tinh Thể Triệu Hoán**. | Khống chế 1 linh hồn thú cổ → về gặp **Thú Chủ Cổ Mộ** học chiêu **Ô 6 & Ô 7 hệ Triệu Hoán** cấp 1. |

*(Lưu ý: Người chơi có thể học thêm hoặc chuyển hướng bằng cách hoàn thành nhánh hệ khác theo thiết kế mở rộng về sau, nhưng ở mốc Đột phá 1 tập trung hoàn thành ít nhất 1 nhánh để mở trần Tinh Vân & Nội Tại.)*

### 2. Cây nhiệm vụ Đột Phá Lần 2 — Lĩnh Ngộ 3 Lĩnh Vực *(Mở từ 10 tỷ TL)*
- **Lĩnh Vực Không Gian:** Vào **Khoang Dịch Chuyển Ga Ngầm** → hạ *Kẻ Gác Cổng Vỡ* & *Mảnh Vỡ Không Gian* → đánh bại Boss **Thủ Hộ Khe Nứt** lấy **Tinh Thể Không Gian** → về gặp Truyền nhân Không Gian / Cố Vân học **Ô 8 — Không Gian**.
- **Lĩnh Vực Tâm Linh:** Vào **Tàn Tích Tháp Chuông Đô Thị** → hạ *Tu Sĩ Chuông Câm* & *Tiếng Vọng Chuông Đen* → đánh bại **Ác Mộng Giữ Chuông** lấy **Tinh Thể Tâm Linh** → về học **Ô 8 — Tâm Linh**.
- **Lĩnh Vực Quang:** Vào **Đài Kính Mặt Trời Vỡ** → hạ *Tượng Kính Phản Chiếu* & *Chim Ánh Sáng Chết* → đánh bại **Phán Quan Ánh Sáng Đen** lấy **Tinh Thể Quang** → về học **Ô 8 — Quang**.

### 3. Cây nhiệm vụ Khế Ước Thú *(Pet · Mở tại Cầu Đá từ `MQ-13`)*
- **`KT-01` · Tiếng Hú Ngoài Kết Giới:** Gặp **Thợ luyện thú Dã Lang** tại Cầu Đá, tìm hiểu cách dùng **Huyết Khế**.
- **KT-02 · Săn Huyền Thú Thức Tỉnh.** Kết liễu dạng thức tỉnh để nhận Pet. Đã có Pet thì ghi nhận ngay. Xem [điều kiện thức tỉnh](BOSS_VA_HUYEN_THU.md).
- **`KT-03` · Đồng Hành & Nhập Thể:** Kích hoạt Linh Thú ở trạng thái **Đồng Hành** đánh 50 quái, sau đó thử kích hoạt **Nhập Thể** trong 1 trận chiến để hoàn tất thuần hóa.

---

## PHẦN VI — NHIỆM VỤ BẮT BUỘC TỔ ĐỘI, BANG HỘI & CỘNG HƯỞNG TN BANG

### 1. Nhiệm vụ Bắt Buộc Tổ Đội *(2–5 người)* & Bắt Buộc Bang Hội *(2+ thành viên cùng Bang)*
*(Các nhiệm vụ Tổ Đội và mở Phó Bản đều làm **1 lần duy nhất** để giới thiệu cơ chế và mở cổng. Sau khi hoàn thành lần đầu, **Phó Bản không còn là nhiệm vụ nữa** mà trở thành **hoạt động cày tài nguyên độc lập** — cứ đủ Lượt hoặc Chìa Khóa là vào đi tiếp thoải mái giống bên Hải Tặc Tí Hon.)*

| Loại nhiệm vụ | Chu kỳ & Điều kiện | Cơ chế bắt buộc phối hợp *(1 người không thể làm)* | Kết quả / Phần thưởng |
|---|---|---|---|
| **`TD-01` · Giữ Hai Van Nước** *(Thác Bạc)* | **Làm 1 lần** · Tổ đội **2+ người** cùng map | Hai van nằm ở hai đầu Vách Đá; phải đứng giữ cùng lúc 10 giây trong khi quái bay tấn công cả hai. | Xu Tổ Đội, Đá Cường Hóa, Danh Vọng Ngũ Thôn |
| **`TD-02` · Khóa Ấn Hai Đầu Cầu** *(Cầu Đá)* | **Làm 1 lần** · Tổ đội **2+ người** | Một người đứng trong vòng ánh sáng cầu dẫn năng lượng (bị giảm tốc), đồng đội chặn Kỵ Sĩ Đá Vỡ không cho chạm vòng. | Mảnh Tinh Thể, Đá Khảm, Vàng |
| **`TD-03` · Lần Đầu Vào Liên Tầng** *(Mở Phó Bản)* | **Làm 1 lần** · Tổ đội **2–5 người** | Theo Triệu An vào **Hầm Ngục Liên Tầng** vượt ít nhất tầng 3. Sau nhiệm vụ này, **tự do đi lại hằng ngày để cày Đá & Tinh Thể**. | Mở khóa vĩnh viễn *Hầm Ngục Liên Tầng*, **1 Chìa Khóa Kết Giới** |
| **`TD-04` · Lời Khẩn Cầu Vườn Tổ Mẫu** *(Mở Phó Bản)* | **Làm 1 lần** · Tổ đội **2–5 người** | Vào **Bảo Vệ Vườn Linh Thảo Cổ** giữ Cây Tổ Mẫu sống sót lần đầu. Sau nhiệm vụ này, **tự do vào cày Linh Đan & Đá Bảo Vệ mỗi ngày**. | Mở khóa vĩnh viễn *Vườn Linh Thảo Cổ*, Linh Đan Tinh Khiết |
| **`BH-01` · Hộ Tống Xe Chiến Đoàn** *(NV Bang Ngày)* | **Hằng ngày** · **2+ người cùng Bang** | Xe đi chậm qua Đường Mòn / Cầu Đá; phải có người mở đường trước và người bọc hậu sau qua 3 đợt tinh anh phục kích. | **Điểm Năng Động Bang** (để mở Phó Bản Bang), Cống Hiến |
| **`BH-02` · Thanh Tẩy Mạch Đen** *(NV Bang Ngày)* | **Hằng ngày** · **2+ người cùng Bang** cùng khu | Đứng trong tầm Cộng Hưởng Bang cùng hạ 200 quái (hoặc 15 Tinh Anh); cả hai cùng tính tiến độ và nhận +20% TN. | **Điểm Năng Động Bang**, Cống Hiến Bang, Tinh Thạch (giới hạn ngày) |
| **`BH-03` · Nâng Cấp Chiến Đoàn** | Theo cấp Bang · **3–5 người cùng Bang** | Đóng góp đặc sản từ ít nhất 3 làng khác nhau + cả Bang phá xong 1 lượt **Phó Bản Bang Riêng**. | Mở khóa cấp Kho Bang, tăng giới hạn thành viên & Buff Bang |
| **`BH-04` · Khai Mở Đồn Trú Chiến Đoàn** *(Mở PB Bang)* | **Làm 1 lần (khi vào Bang)** · **5+ người cùng Bang** | Lần đầu cùng anh em Bang vào **Công Phá Đồn Trú Cổ** hạ Boss Bang. Từ những lần sau, cứ có Điểm Năng Động / Huyết Ấn là Bang tự mở đi kiếm đồ Kho Bang. | Làm quen Kho Bang & Đấu giá Cống Hiến, **1 Huyết Ấn Chiến Đoàn** |

### 2. Cơ chế Cộng Hưởng Tinh Năng (TN) & Chỉ Số Bang Hội *(Giống Băng bên Hải Tặc Tí Hon)*
- **Cộng Hưởng +20% TN Bang *(Chống AFK / Kéo Acc Phụ)*:**
  - Khuyến khích anh em cùng Bang đi chung một bãi đánh quái, đồng thời bù TN cho hệ hỗ trợ (**Mộc** cứu thương, **Thổ** chống chịu).
  - **Điều kiện kích hoạt (kiểm tra mỗi đòn):** Cùng **Bang Hội**, cùng khu, khoảng cách hợp lệ (≤ 12 ô) **VÀ phải có hành động thực chiến trong 10 giây gần nhất** (tự đánh trúng quái, khống chế quái, hoặc dùng Ô 5 hồi máu/tạo khiên cho đồng đội Bang đang giao chiến). Đứng im AFK góc map nhận **0 TN**.
  - **Công thức:** Người đánh trực tiếp giữ đủ **100% TL + 100% TN**; đồng đội Bang đủ điều kiện xung quanh nhận thêm **+20% TN cộng hưởng** (tối đa cộng hưởng từ 4 đồng đội Bang trong bãi thường, không cộng thêm TL).
- **Chỉ Số Bang Hội (Cộng thêm cho thành viên) & Tài Nguyên Nâng Cấp:**
  - Khi gia nhập Bang (từ Cụm 2–3 trở đi, ngoài phạm vi Cụm 1), toàn bộ thành viên được **cộng thêm một phần chỉ số** từ kỹ năng/huy hiệu của Bang (ví dụ: tăng nhẹ `% HP`, `% KI`, `% Công Lực`, `% Giáp`, `% Chí Mạng` ở mức cân bằng vừa phải, không thay thế trang bị/đá khảm).
  - **Kiến trúc Code (`CharacterStats`):** Tách riêng lớp `_guildBonus`; tự động xóa ngay khi rời Bang hoặc bị kích khỏi Bang.
  - **Chi phí nâng cấp Bang & Chỉ số Bang:** Cần đủ **3 nguồn tài nguyên**: **Điểm Năng Động Bang** (từ `BH-01/02`) + **Vàng (Quỹ Bang)** + **Tinh Thạch Bang** *(nguyên liệu riêng chỉ kiếm được trong **Phó Bản Bang Riêng**)*.

---

## PHẦN VII — HỆ THỐNG PHÓ BẢN TỔ ĐỘI & PHÓ BẢN BANG HỘI RIÊNG
*(Hoạt động cày tài nguyên độc lập — **KHÔNG phải nhiệm vụ lặp lại**. Xong nhiệm vụ mở cổng lần đầu là tự do vào đi kiếm tài nguyên hằng ngày/tuần bằng **Lượt miễn phí** và **Chìa Khóa**, theo đúng phong cách Hải Tặc Tí Hon.)*

### 0. Cơ Chế Chìa Khóa & Giới Hạn Lượt Phó Bản *(Chống Farm Vô Hạn & Nhảy Bang)*

| Nhóm Phó Bản | Lượt / Chìa Khóa Mỗi Ngày & Tuần | Nguồn Kiếm Chìa & Tài Nguyên | Quy tắc Chống Lạm Dụng (Bắt buộc) |
|---|---|---|---|
| **Phó Bản Tổ Đội**<br>*(Liên Tầng, Vườn Linh Thảo Cổ)* | • Mỗi ngày (`00:00` reset, không cộng dồn) được **cấp sẵn 4 Chìa Khóa Kết Giới** (tương ứng **4 lượt/ngày**).<br>• Kiếm thêm tối đa **2 chìa/ngày** từ làm **Nhiệm vụ Hằng ngày (`DQ`)** → tổng tối đa **6 lượt/ngày**. | **Chìa Khóa Kết Giới:**<br>• **4 chìa** cấp hằng ngày.<br>• **+1 chìa** khi xong mốc 3/6 `DQ`, **+1 chìa** khi xong mốc 6/6 `DQ`. *(Cơ chế cốt lõi kiểm soát lượt đi cày tài nguyên.)* | **Khóa theo từng người:** Khi cả Tổ Đội bấm vào cửa, **mọi thành viên** trong đội đều phải tự tiêu **1 Chìa Khóa Kết Giới** (cấm 1 acc phụ mở cửa kéo acc chính đã hết chìa). |
| **Phó Bản Bang Riêng**<br>*(Công Phá Đồn Trú, Thủ Thành Trại)* | • **Công Phá Đồn Trú Cổ:** Tối đa **1 lượt/ngày** (hoặc 2 nếu Bang dùng Huyết Ấn).<br>• **Thủ Thành Trại Bang:** **2 lượt/tuần** (reset thứ Hai). | **Điểm Năng Động Bang** (Bang chủ/Phó bang tiêu để mở cổng) + **Huyết Ấn Chiến Đoàn** *(Chìa Bang hiếm)*.<br>• **Tinh Thạch Bang** *(chỉ rơi trong Phó Bản Bang)* để nâng cấp Bang & chỉ số Bang. | **2 lớp khóa chống nhảy Bang:**<br>1. Mỗi nhân vật có **bộ đếm nhận thưởng cá nhân/ngày-tuần**; rời Bang cũ qua Bang mới vẫn giữ nguyên trạng thái *đã nhận thưởng hôm nay*.<br>2. Thành viên mới vào Bang phải qua **24 giờ** mới được nhận/đấu giá đồ hiếm từ Kho Bang. |

### A. Phó Bản Tổ Đội *(2–5 người, mở từ Thác Bạc `MQ-07`, tạo phòng riêng theo Tổ Đội)*

#### 1. Hầm Ngục Liên Tầng *(Kiểu Liên Tầng — Leo tháp tính giờ)*
- **Bối cảnh:** Hệ thống hầm giam ngầm cổ bên dưới Cầu Đá & Thành Phố nơi nhốt Yêu Ma thử nghiệm 100 năm trước.
- **Luật chơi:**
  - Tổ đội **2–5 người** (chia theo bậc: Sơ cấp Cụm 2, Trung cấp Cụm 3–4, Cao cấp Cụm 5). **Tự do vào đi kiếm tài nguyên hằng ngày** bằng **Chìa Khóa Kết Giới** (4 chìa cấp sẵn + 2 chìa từ nhiệm vụ ngày).
  - Gồm **10 tầng liên tiếp**, tổng thời gian **12 phút** (hoặc mỗi tầng có bộ đếm riêng). Dọn sạch toàn bộ quái đất + quái bay và **Boss Tầng** (ở tầng 3, 6, 9, 10) mới mở cửa lên tầng tiếp theo.
  - Không được hồi sinh vô hạn bằng điểm về nhà giữa trận: chết phải chờ đồng đội dùng chiêu/thuốc cứu hoặc hết thời gian chờ 15s (càng lên cao thời gian chờ càng tăng; nếu cả đội chết hết thì kết thúc tại tầng hiện tại).
- **Phần thưởng:** Tính theo tầng cao nhất đội vượt qua — Đá Cường Hóa, Đá Khảm, Mảnh Tinh Thể Dị Biến (tầng cao), Vàng và **Bảng Xếp Hạng Tốc Độ Leo Tầng** hằng tuần.

#### 2. Bảo Vệ Vườn Linh Thảo Cổ *(Kiểu Vườn Cam — Thủ mục tiêu 2 phía)*
- **Bối cảnh:** Vườn Linh Thảo Tổ Mẫu ẩn sâu phía sau Thanh Diệp / Thác Bạc — nguồn sinh khí duy nhất không bị bùn đen làm mục rữa.
- **Luật chơi:**
  - Tổ đội **2–5 người** đứng bảo vệ **Cây Linh Thảo Tổ Mẫu** đặt ở giữa sân (có thanh HP riêng).
  - Kéo dài **8 đợt tấn công (waves)** trong ~7 phút: quái mặt đất và quái bay tràn vào liên tục từ **cả hai cổng Trái và Phải** nhắm thẳng vào gốc cây; các đợt 4 và 8 có **Tinh Anh Phá Hoại** biết lao thẳng bỏ qua người nếu không bị **Thổ khiêu khích** hoặc **Thủy đóng băng**.
  - **Phối hợp 5 hệ phát huy tối đa:** Thủy giữ chân hai cổng, Thổ kéo mục tiêu, Kim/Hỏa dọn lính bằng Ô 4, Mộc giữ máu đội (kỹ năng hồi máu của Mộc có thể hồi một phần nhỏ giới hạn cho Cây Tổ Mẫu hoặc giải độc cho cây).
- **Phần thưởng:** Quy đổi theo **% HP còn lại của Cây Tổ Mẫu** lúc kết thúc: Linh Đan Tinh Khiết (hồi mạnh), Đá Bảo Vệ, Vàng, và điểm Danh Vọng Thanh Diệp / Ngũ Thôn.

---

### B. Phó Bản Bang Hội Riêng *(CHỈ thành viên cùng Bang vào được — 5 đến 20 người/Bang)*
*(Thiết kế theo kiểu Băng riêng của Hải Tặc Tí Hon: Bang chủ hoặc Phó bang dùng **Điểm Năng Động Bang** để mở cổng, toàn bộ thành viên cùng Bang vào chung một phụ bản lớn.)*

| Tên Phó Bản Bang | Điều kiện mở & Số người | Cách chơi chi tiết | Phần thưởng & Phân chia Kho Bang |
|---|---|---|---|
| **1. Công Phá Đồn Trú Cổ** *(Phó bản Bang hằng ngày)* | Bang Cấp 1+; Bang chủ/Phó bang mở (tốn Điểm Năng Động Bang). Tối đa **15 thành viên cùng Bang**. | Bản đồ dài chia **3 khu chốt chặn**:<br>• *Khu 1:* Phá 2 Trụ Khí Độc ở tầng đất và tầng bục cao (có quái bay quấy phá).<br>• *Khu 2:* Đánh 2 Tinh Anh Canh Cửa ở hai phòng song song (bắt buộc chia 2 nhóm hạ gần như cùng lúc trong 20s kẻo hồi sinh).<br>• *Khu 3:* Hợp lực hạ **Boss Đồn Trú Bang** trong 10 phút. | • **Tinh Thạch Bang** *(nguyên liệu nâng cấp Bang & chỉ số thành viên)* + **Rương Kho Bang** (Trang bị Cấp 2–5, Đá Khảm, Búa Đục Lỗ, **Thức Ăn Linh Thú**).<br>• Thành viên tham gia: nhận ngay Vàng, Điểm Cống Hiến và **+20% TN Cộng Hưởng**. |
| **2. Thủ Thành Trại Kết Giới Bang** *(Phó bản Bang 2 lần/tuần)* | Bang Cấp 2+; **5–20 thành viên cùng Bang**. | Cả Bang bảo vệ **Trụ Kết Giới Bang** ở trung tâm Trại trước **10 đợt vây hãm** từ hai hướng và từ trên trời xuống; đợt 5 và 10 có **Cuồng Thú Công Thành** xuất hiện. | Giữ trụ sống qua 10 đợt nhận **Tinh Thạch Bang** số lượng lớn + **Rương Chiến Lợi Phẩm Bang** (Đá Bảo Vệ, Mảnh Tinh Thể). |
| **3. Chiến Trường Đoạt Tháp *(Bang Chiến)*** | Giải đấu tuần/mùa giữa các Bang; mỗi Bang cử **5–15 thành viên**. | Hai Bang đối đầu trên bản đồ 3 Trụ Ngũ Hành (hoặc tranh **Tháp Kết Giới vệ tinh**). Giữ trụ tính điểm theo giây; có cả PvP tổ đội lẫn phá/sửa trụ. | Bang thắng chiếm quyền quản lý Tháp trong 1 tuần: hưởng **% thuế Chợ Ký Gửi** tại cụm đó, mở **bãi săn riêng của Bang** và tượng/cờ vinh danh tại quảng trường. |
