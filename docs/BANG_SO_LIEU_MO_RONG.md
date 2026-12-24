# BẢNG SỐ LIỆU CHI TIẾT CÁC HỆ THỐNG MỞ RỘNG & BOSS CỤM 2 – 5

> **Thiết kế đã chốt, chưa triển khai đầy đủ.** Ưu tiên [lịch Boss Trùm và săn Huyền Thú](BOSS_VA_HUYEN_THU.md) và [Linh Thú chiến đấu](LINH_THU.md). [Map ẩn](MAP_AN.md) ghi riêng trạng thái Unity hiện có.
## Ma Pháp Huyễn Giới 2D — Bản chuẩn cân bằng cho Server & Inspector

> **Đồng bộ chặt chẽ với:** [trang-bi.md](nguon-claude/trang-bi.md) (**Giữ nguyên trần cường hóa +5 suốt toàn game**, Set 25 viên Đá Khảm, Boss 0% phản sát thương), [kinh-te.md](nguon-claude/kinh-te.md) (Giá Shop, Búa Đục Lỗ, Ngọc Tinh Cầu Cấp 1–10) và [THUONG_BOSS_CUM_1.md](THUONG_BOSS_CUM_1.md) (Cấu trúc 3 nguồn thưởng Boss: *Last Hit đồ đất 30s + Top 1 Rương Chiến Công + ≥5% HP Gói Tham Gia*).

---

## I. Bảng tham khảo cũ về boss khu vực Cụm 2–5

> Các bãi cố định, giờ hồi, rương và ngưỡng dưới đây không áp cho trùm thế giới, Huyền Thú hay map ẩn. Động Sau Thác có Thủ Lĩnh. Thủy Quái Chúa là mẫu trùm sự kiện tại bãi thường Cụm 1–4. Cụm 5 dành cho boss riêng.

### 1. Tổng Quan 4 Boss Chính Cụm 2 – 5
| Boss | Vị trí | HP Gốc | Công Lực | Hồi sinh | Ngưỡng Tham Gia (5% HP) | Ngọc Tinh Cầu rơi | Trang Bị rơi |
|---|---|---:|---:|---|---:|---|---|
| **Thủy Quái Chúa** | Map 12 · Động Sau Thác | 320.000 | 2.400 | 45 phút | 16.000 sát thương | Cấp 2 (6%) / Cấp 3 (3%) | Đồ Cấp 2 (0–3 sao) |
| **Thủ Vệ Cầu Đá** | Map 17 · Đài Canh Gác | 1.200.000 | 6.500 | 60 phút | 60.000 sát thương | Cấp 4 (6%) / Cấp 5 (3%) | Đồ Cấp 3 (0–3 sao) |
| **Chúa Tể Rừng Sâu** | Map 23 · Lõi Rừng Cổ Thụ | 6.500.000 | 22.000 | 90 phút | 325.000 sát thương | Cấp 6 (6%) / Cấp 7 (3%) | Đồ Cấp 4 (0–3 sao, BoE) |
| **Quân Chủ Hắc Ám · Vực Chủ Vô Diện** | Map 28 · Quảng Trường Tháp | 45.000.000 | 65.000 | 120 phút *(Báo toàn kênh)* | 2.250.000 sát thương | Cấp 8 (6%) / Cấp 9 (3%) / Cấp 10 (1%) | Đồ Cấp 5 (0–3 sao, BoE) |

### 2. Bảng Đồ Rơi Trên Đất *(Last Hit độc quyền 30s, sau đó công cộng tới giây 60)*
*(Các nhóm chọn một: Trang bị dùng 1 lần xét 80% không rơi / 15% 1 món / 5% 2 món; Ngọc dùng 1 lần xét theo tỷ lệ trong bảng trên.)*

| Vật phẩm | Thủy Quái Chúa *(Cụm 2)* | Thủ Vệ Cầu Đá *(Cụm 3)* | Chúa Tể Rừng Sâu *(Cụm 4)* | Quân Chủ Hắc Ám *(Cụm 5)* |
|---|---|---|---|---|
| **Vàng** *(100%, chia 5 đống)* | 2.000 – 2.800 | 8.000 – 11.000 | 30.000 – 42.000 | 100.000 – 140.000 |
| **Dược Thủy đúng cấp** *(40%)* | 3–5 Cấp 2 | 3–5 Cấp 3 | 3–5 Cấp 4 | 4–6 Cấp 5 |
| **Đá Cường Hóa** *(50%)* | 4–6 viên | 5–8 viên | 6–10 viên | 8–12 viên |
| **Đá Khảm** *(25%)* | 2–4 viên | 3–5 viên | 4–6 viên | 5–8 viên |
| **Đá Bảo Vệ** *(8%)* | 1 viên | 1–2 viên | 2 viên | 2–3 viên |
| **Búa Đục Lỗ** *(4%)* | 1 cái | 1 cái | 1–2 cái | 2 cái |
| **Tinh Thạch** *(1% – 3%)* | 1–2 viên *(1,5%)* | 2–3 viên *(2%)* | 3–5 viên *(2,5%)* | 5–8 viên *(3%)* |
| **Vật phẩm Độc Quyền Boss** *(2%)* | *Vảy Thủy Chúa* *(trang trí Nhà)* | *Mảnh Khiên Đá Cổ* | *Nhựa Cổ Thụ* + **Mảnh Tinh Thể Dị Biến** *(100%)* | *Mảnh Chuông Vô Diện* + **Mảnh Quy Tắc** *(100%)* |

### 3. Rương Chiến Công (Top 1 Sát Thương) & Gói Tham Gia (≥ 5% HP)
- **Rương Chiến Công Top 1:**
  - *Chắc chắn:* Vàng theo Cụm (×1,2 lượng Vàng đất) + 2 Đá Cường Hóa.
  - *Mở thêm 1 dòng:* 35% Đá Cường Hóa (3–5v) · 30% Đá Khảm (2–4v) · 20% Trang bị cùng cấp Boss loại Tốt (+4%..+7%) · 12% Đá Bảo Vệ (1–2v) · 3% Tinh Thạch (2–5v tùy Cụm).
- **Gói Tham Gia (≥ 5% HP):**
  - *Chắc chắn:* 20% lượng Vàng gốc của Boss + 1 Dược Thủy đúng cấp.
  - *Nhận thêm 1 dòng:* 80% 1–2 Dược Thủy · 12% 1 Đá Cường Hóa · 6% 1 Đá Khảm · 2% 1 Đá Bảo Vệ.

---

## II. BẢNG PHÓ BẢN TỔ ĐỘI, PHÓ BẢN BANG & CHỈ SỐ BANG HỘI

### 1. Bảng Thưởng Phó Bản Tổ Đội *(Dùng `4+2` Chìa Khóa Kết Giới / Ngày)*

| Hoạt động | Bậc (Theo Cụm) | Điều kiện & Mốc thưởng | Phần thưởng chuẩn mỗi lượt hoàn thành |
|---|---|---|---|
| **Hầm Ngục Liên Tầng**<br>*(10 tầng / 12 phút)* | • Sơ cấp (Cụm 2)<br>• Trung cấp (Cụm 3–4)<br>• Cao cấp (Cụm 5) | • Tầng 1–3: Thưởng cơ bản<br>• Tầng 4–7: Thưởng Khá<br>• Tầng 8–10: Thưởng Đỉnh + BXH Tuần | • **Vàng:** 2k→60k (tùy Cụm & tầng).<br>• **Xu Tổ Đội:** 5–25 Xu/lượt (đổi **Chìa Khóa / Đá Khảm / Búa**).<br>• **Tầng 6–10:** Rơi **Đá Cường Hóa (1–3v)**, **Đá Khảm (15–35%)**, **Đá Bảo Vệ (5–12%)**, **Linh Cốt Thú (2–4)**, **Trang bị Linh Thú (8%)**, **Mảnh Tinh Thể** (từ Cụm 4). |
| **Bảo Vệ Vườn Linh Thảo Cổ**<br>*(8 đợt / ~7 phút)* | Đồng bộ theo cấp người mở / tổ đội | • Cây còn `1–39% HP`: Đạt<br>• Cây còn `40–79% HP`: Tốt<br>• Cây còn `80–100% HP`: Hoàn Hảo | • **Linh Đan Tinh Khiết** (khóa, hồi mạnh gấp 1,5× Linh Đan thường cùng cấp, 2–5 viên).<br>• **Đá Hộ Thể / Đá Bảo Vệ** (5–15% ở mức Hoàn Hảo) + Vàng + **+80–150 Danh Vọng Ngũ Thôn**. |

### 2. Bảng Thưởng Phó Bản Bang Hội Riêng *(Kiếm **Tinh Thạch Bang** & Đồ Kho Bang)*

| Phó Bản Bang | Phí Mở Cổng (Bang chủ/Phó bang) | Thưởng Cá Nhân Tham Gia | Rơi Vào **Kho Bang** *(Chia / Đấu giá Cống Hiến)* |
|---|---|---|---|
| **Công Phá Đồn Trú Cổ** *(1 lượt/ngày)* | **500 Điểm Năng Động Bang** *(hoặc 1 Huyết Ấn Chiến Đoàn)* | • **15–30 Tinh Thạch Bang**<br>• **100–200 Điểm Cống Hiến**<br>• Vàng + +20% TN Cộng Hưởng | • **2–4 Trang bị Cấp 2–5** (tùy bậc Bang, 1–3 sao) + **Trang bị Linh Thú (15%)**<br>• **4–8 Đá Khảm**, **1–2 Đá Bảo Vệ**, **1 Búa Đục Lỗ (25%)**<br>• **Thức Ăn Linh Thú** + **1 Huyết Ấn Chiến Đoàn (15%)**. |
| **Thủ Thành Trại Kết Giới Bang** *(2 lượt/tuần)* | **1.000 Điểm Năng Động Bang** *(qua ≥ 5 đợt mới tính thưởng)* | • **40–80 Tinh Thạch Bang**<br>• **300–500 Điểm Cống Hiến**<br>• Rương Chiến Lợi Phẩm Bang | • **1 Rương Ngọc Tinh Cầu Bang** (Cấp 3–8 theo bậc Bang)<br>• **2–3 Đá Bảo Vệ**, **1–2 Búa Đục Lỗ**, **1–2 Huyết Ấn Chiến Đoàn**. |

### 3. Bảng Cấp Độ Bang Hội & Nâng Cấp Chỉ Số Thành Viên (`_guildBonus`)
*(Toàn bộ thành viên Bang từ Cụm 2 trở đi nhận chỉ số cộng thêm ở bảng dưới; rời Bang mất ngay lập tức. Nâng cấp tiêu tốn đồng thời 3 tài nguyên: **Điểm Năng Động Bang + Vàng Quỹ Bang + Tinh Thạch Bang**.)*

| Cấp Bang | Thành viên tối đa | Chi phí lên cấp *(Năng Động / Vàng Quỹ / Tinh Thạch Bang)* | Chỉ số cộng thêm toàn Bang (`_guildBonus`) | Đặc quyền mở khóa thêm |
|:---:|:---:|---|---|---|
| **Cấp 1** | 15 | Phí lập Bang: `500.000 Vàng` tại Lục Chấn | `+1% HP`, `+1% KI` | Mở **Kho Bang (20 ô)** & **Công Phá Đồn Trú Cổ** |
| **Cấp 2** | 20 | `2.000 NĐ` / `2.000.000 Vàng` / `150 Tinh Thạch Bang` | `+2% HP`, `+2% KI`, `+1% Công Lực` | Mở **Thủ Thành Trại Kết Giới Bang** |
| **Cấp 3** | 25 | `5.000 NĐ` / `6.000.000 Vàng` / `400 Tinh Thạch Bang` | `+3% HP`, `+3% KI`, `+2% Công Lực`, `+2% Giáp` | Kho Bang **40 ô** + Đấu giá nội bộ |
| **Cấp 4** | 30 | `12.000 NĐ` / `15.000.000 Vàng` / `900 Tinh Thạch Bang` | `+4% HP`, `+4% KI`, `+3% Công Lực`, `+3% Giáp`, `+1% Chí Mạng` | Mở **Buff Chiến Đoàn** (tăng +5% TN khi đánh chung bãi) |
| **Cấp 5** *(Max)* | 40 | `25.000 NĐ` / `40.000.000 Vàng` / `2.000 Tinh Thạch Bang` | `+6% HP`, `+6% KI`, `+5% Công Lực`, `+5% Giáp`, `+2% Chí Mạng` | Kho Bang **60 ô** + Tham gia **Bang Chiến Đoạt Tháp** cấp cao |

*(Ngoài cấp Bang cố định trên, Bang chủ có thể mở khóa thêm các **Mốc Tu Luyện Kỹ Năng Bang** tiêu lẻ `Tinh Thạch Bang + Vàng` để tăng tối đa thêm +2% chỉ số phụ theo từng nhánh, giữ tổng trần `_guildBonus` ở mức cân bằng `≤ +8%`.)*

---

## III. Khế Ước Thú và săn Huyền Thú

- [Chỉ số hai dạng và bảng thưởng săn](BOSS_VA_HUYEN_THU.md) áp dụng cho Thanh Long, Bạch Hổ, Huyền Quy, Phượng Hoàng ở Cụm 2–4.
- [Bảng chỉ số Pet, kỹ năng, trang bị và Nhập Thể](LINH_THU.md) quy định bốn ô kỹ năng mở ở 0, 150 triệu, 1 tỷ và 10 tỷ TL. Không có tư chất, không tẩy chiêu.

---

## IV. BẢNG SỐ LIỆU VÕ ĐÀI — KẾT GIỚI LUYỆN NGỤC (3 CHẾ ĐỘ & ĐẶT CƯỢC NRO)

### 1. Quy Định Chung, Ghép Cặp & Đặt Cược Kiểu NRO
- **Cô lập hoàn toàn:** Khóa nhận TL/TN/Thông Thạo; giới hạn tối đa **3 bình Linh Đan/Dược Thủy mỗi trận**; thoát Võ Đài tự động khôi phục HP/KI/Cooldown/Hiệu ứng về nguyên trạng trước khi vào.
- **Chia bảng Cảnh Giới:** (1) *Tinh Trần* (`< 1 tỷ TL`), (2) *Tinh Vân* (`1 – 10 tỷ TL`), (3) *Tinh Hà* (`> 10 tỷ TL`).
- **Thách Đấu Đặt Cược Kiểu NRO *(Vàng / Tinh Thạch)*:** Hai người chơi ở sảnh Võ Đài có thể chọn chế độ Thách Đấu đặt cược **cùng một mức Vàng hoặc Tinh Thạch**. Áp **thuế thắng 5% (đối với Vàng)** để chống lách thuế giao dịch trực tiếp; thoát trận giữa chừng xử thua mất tiền cược.

### 2. Bảng Thưởng & Xếp Hạng

| Chế độ | Nhịp thưởng mỗi trận *(Giới hạn 10 trận tính thưởng/ngày)* | Thưởng Xếp Hạng Tuần *(Chốt Chủ Nhật 23:59)* |
|---|---|---|
| **1. Võ Đài Đồng Hệ** *(Cùng hệ, bỏ khắc hệ)* | • **Thắng:** `20 Xu Võ Đài`, `+15 điểm Rank`, `5.000–50.000 Vàng` *(theo Cảnh Giới)*.<br>• **Thua:** `8 Xu Võ Đài`, `-10 điểm Rank`. | **Tách riêng 5 bảng Kim/Mộc/Thủy/Hỏa/Thổ:**<br>• **Top 1 mỗi hệ:** Danh hiệu **Đệ Nhất [Hệ]** (hào quang 7 ngày) + **80 Tinh Thạch** + 2 Đá Bảo Vệ.<br>• **Top 2–3:** **40 / 25 Tinh Thạch**.<br>• **Top 4–10:** **10 Tinh Thạch** + Xu Võ Đài. |
| **2. Võ Đài Hỗn Hệ** *(Đấu Đơn / Đấu Đội 3v3)* | • **Thắng:** `25 Xu Võ Đài`, `+18 điểm Rank`, Vàng.<br>• **Thua:** `10 Xu Võ Đài`, `-12 điểm Rank`. | • **Top 1 Bảng Cảnh Giới:** Danh hiệu **Chí Tôn Hỗn Chiến** + **150–300 Tinh Thạch** + Rương Đá Khảm.<br>• **Top 2–3:** **80–120 Tinh Thạch**.<br>• **Top 4–10:** **20–40 Tinh Thạch**. |
| **3. Võ Đài Thử Thách** *(Đấu Quái / Leo Ải PvE — 15 ải)* | • Vượt mỗi ải nhận **Vàng + Xu Võ Đài**.<br>• Mốc **Ải 5 / 10 / 15** *(1 lần/tuần)* thưởng lần lượt: **Đá Cường Hóa + Mảnh Tinh Thể / 1 Đá Bảo Vệ / 5 Tinh Thạch + 1 Búa Đục Lỗ**. | • **Top 3 Đội vượt 15 ải nhanh nhất tuần:** Danh hiệu **Phá Trận Luyện Ngục** + **50 Tinh Thạch/người**. |

*(**Shop Xu Võ Đài:** Cho đổi **Đá Cường Hóa** [30 Xu], **Đá Khảm ngẫu nhiên** [120 Xu], **Mảnh Tinh Thể** [150 Xu], **Đá Bảo Vệ** [250 Xu, tối đa 2/tuần], **Thức Ăn Linh Thú** [80 Xu, dùng nâng cấp Pet].)*

---

## V. THÚ CƯỠI *(Giai đoạn sau · Cụm 3 – Cụm 5)*
- **Vai trò thiết kế:** Khác với Pet (đánh phụ + Nhập Thể), **Thú Cưỡi** là ô trang bị/linh thú di chuyển dành riêng cho **bản đồ dài và di chuyển liên vùng ở Cụm 3–5**.
- **Hiệu ứng cốt lõi:**
  - **Miễn (hoặc giảm 80%) lượng KI tiêu hao khi bay**, không bị rơi tự do sau 1 giây ngừng thao tác.
  - **Tăng `+25% – +35%` tốc độ chạy/bay** khi di chuyển đường dài; cộng nhẹ `+2% – +5%` HP/Giáp thụ động.
  - **Tự ẩn khi vào giao chiến:** Ngay khi nhân vật tung kỹ năng tấn công, Thú Cưỡi tự thu lại để giữ màn hình chiến đấu gọn gàng, hết giao tranh bấm nút hoặc chạy/bay lại tự hiện.
- **Nguồn nhận:** Phần thưởng đua Top Bang Chiến, Giải Võ Đài Mùa hoặc Sự Kiện Lễ Hội lớn.
