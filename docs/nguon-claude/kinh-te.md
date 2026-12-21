# TÀI LIỆU THIẾT KẾ HỆ THỐNG NGUỒN ĐỒ, KINH TẾ & VẬT PHẨM (CHUẨN CODE)
**Dự án:** Ma Pháp Huyễn Giới 2D
**Quy chuẩn liên kết:** Đồng bộ với bộ chỉ số gốc ($200 \rightarrow 60.000 \rightarrow 200.000 \rightarrow 500.000\text{ HP/KI}$), thuật ngữ **Tinh Lực (TL – sức mạnh, mốc tiến trình)**, **Tinh Năng (TN – điểm cộng chỉ số)**, **Đá Khảm**, **Linh Đan / Dược Thủy**, **Vàng** và **Tinh Thạch**.

---

## I. HỆ THỐNG LINH ĐAN, DƯỢC THỦY & CÂY LINH THẢO

### 1. Cây Linh Thảo (Nguồn cung cấp Linh Đan – Hồi tức thì)
* **Cơ chế hoạt động:** Mỗi nhân vật sở hữu một **Cây Linh Thảo** tại khu vực riêng, tự động kết trái theo thời gian (không tốn Vàng mua trái, chỉ tốn Vàng và thời gian để nâng cấp cây). Khi đạt sức chứa tối đa, cây ngừng kết trái cho đến khi người chơi thu hoạch.
* **Quy tắc sử dụng Linh Đan:** Bấm dùng hồi ngay lập tức lượng **HP và KI** tương ứng; thời gian hồi sử dụng (Cooldown) giữa 2 viên Linh Đan là **10 giây**. Linh Đan thu hoạch từ cây ở trạng thái **Khóa vĩnh viễn** theo nhân vật.

| Cấp Cây | Giai đoạn tương ứng | Hồi phục mỗi viên *(HP & KI)* | Thời gian kết 1 trái | Sức chứa tối đa | Chi phí nâng cấp *(Vàng)* | Phí Tinh Thạch *(Hoàn thành ngay)* |
| :---: | :--- | :---: | :---: | :---: | :---: | :---: |
| **Cấp 1** | Tân thủ (0 TL) | **+500 HP & +500 KI** | 2 phút | 5 trái | Mặc định (Miễn phí) | — |
| **Cấp 2** | Tân thủ | **+1.500 HP & +1.500 KI** | 3 phút | 6 trái | 5.000 Vàng | 5 Tinh Thạch |
| **Cấp 3** | Khởi đầu (15 triệu TL) | **+6.000 HP & +6.000 KI** | 4 phút | 7 trái | 25.000 Vàng | 10 Tinh Thạch |
| **Cấp 4** | Khởi đầu | **+15.000 HP & +15.000 KI** | 5 phút | 8 trái | 100.000 Vàng | 15 Tinh Thạch |
| **Cấp 5** | Khởi đầu (200 triệu TL) | **+35.000 HP & +35.000 KI** | 6 phút | 10 trái | 350.000 Vàng | 25 Tinh Thạch |
| **Cấp 6** | Đột phá 1 (1 tỷ TL) | **+75.000 HP & +75.000 KI** | 8 phút | 12 trái | 1.200.000 Vàng | 35 Tinh Thạch |
| **Cấp 7** | Đột phá 1 | **+130.000 HP & +130.000 KI** | 10 phút | 14 trái | 3.500.000 Vàng | 50 Tinh Thạch |
| **Cấp 8** | Đột phá 2 (10 tỷ TL) | **+220.000 HP & +220.000 KI** | 12 phút | 16 trái | 10.000.000 Vàng | 65 Tinh Thạch |
| **Cấp 9** | Đột phá 2 | **+350.000 HP & +350.000 KI** | 15 phút | 18 trái | 25.000.000 Vàng | 80 Tinh Thạch |
| **Cấp 10** *(Max)* | Đột phá 2 tối thượng | **+500.000 HP & +500.000 KI** | 15 phút | 20 trái | 60.000.000 Vàng | 100 Tinh Thạch |

### 2. Dược Thủy (Bán tại Shop NPC – Hồi duy trì trong 10 giây)
* **Cơ chế hoạt động:** Hồi phục từ từ mỗi giây trong **10 giây**, thời gian hồi sử dụng (Cooldown) là **3 giây**, dùng để treo máy đánh quái. **Không cộng dồn:** dùng bình mới thì hiệu lực bình cũ mất ngay, bình mới chạy lại 10 giây. Giao dịch tự do.

| Cấp Dược Thủy | Tên gọi | Giai đoạn sử dụng | Lượng hồi mỗi giây *(x 10 giây)* | Tổng hồi phục | Giá mua Shop *(Vàng)* |
| :---: | :--- | :--- | :---: | :---: | :---: |
| **Cấp 1** | Dược Thủy Sơ Cấp | Tân thủ (0 – 15 triệu TL) | **+60 HP/s & +60 KI/s** | 600 HP & 600 KI | **100 Vàng** |
| **Cấp 2** | Dược Thủy Trung Cấp | Khởi đầu (15 – 200 triệu TL) | **+1.000 HP/s & +1.000 KI/s** | 10.000 HP & 10.000 KI | **1.000 Vàng** |
| **Cấp 3** | Dược Thủy Thượng Cấp | Cận Đột phá 1 (200 triệu – 1 tỷ TL) | **+4.500 HP/s & +4.500 KI/s** | 45.000 HP & 45.000 KI | **5.000 Vàng** |
| **Cấp 4** | Địa Thủy | Đột phá lần 1 (1 – 10 tỷ TL) | **+15.000 HP/s & +15.000 KI/s** | 150.000 HP & 150.000 KI | **25.000 Vàng** |
| **Cấp 5** | Thiên Thủy | Đột phá lần 2 (Trên 10 tỷ TL) | **+45.000 HP/s & +45.000 KI/s** | 450.000 HP & 450.000 KI | **100.000 Vàng** |

---

**Ưu tiên cho Cụm 1** — Dùng [quy tắc theo nguồn tại mục 4–5](../CUM_1.md) và [hai bảng boss](../THUONG_BOSS_CUM_1.md) trước khung chung. Ngọc từ quái thường và Gấu chỉ cấp 1, từ tinh anh và Lang cấp 1–2. Vàng theo từng loài, không nhân hệ số lần nữa. Lò và tiệm chỉ bán cho người cùng hệ với làng. Quy tắc này áp dụng cả với Ngọc, thuốc và vật tư dùng chung.

## II. CƠ CHẾ RƠI ĐỒ (DROP TABLE) & DAO ĐỘNG CHỈ SỐ

### 1. Quy Tắc Dao Động Chỉ Số Trang Bị Rơi (0% – +10%)
* **Phạm vi áp dụng:** Chỉ áp dụng cho **4 món trang bị (Áo, Quần, Găng, Giày)** rơi từ quái và Boss (trang bị mua tại Shop NPC cố định ở mức **0% chuẩn**).
* **Biên độ dao động:** Cộng ngẫu nhiên từ **0% đến +10%** vào chỉ số gốc của món đồ (làm tròn lên):
  * **60%** rơi ra đồ **0% – +3%** (Phổ thông).
  * **30%** rơi ra đồ **+4% – +7%** (Tốt).
  * **10%** rơi ra đồ **+8% – +10%** (Cực phẩm).
* **Số sao đã chốt ngày 17/12/2026** — Xét từng món theo [bảng sao và cơ chế đục lỗ](trang-bi.md). Đồ NPC có 0 sao. Đồ quái, boss và Rương Chiến Công có 0–3 sao. Một sao là một lỗ đã mở. Búa Đục Lỗ mở lần lượt lỗ 1–5, riêng lỗ 4–5 bắt buộc dùng búa. Mỗi lần đục tốn 1 búa và phí Vàng theo [mục IV của thiết kế trang bị](trang-bi.md). Thất bại tụt 1 sao, tối thiểu 0, mất đá ở lỗ bị đóng nếu có. Giá mua búa và giới hạn mua giữ nguyên.

### 2. Bảng Tỷ Lệ Rơi Vật Phẩm (Drop Rate)

| Nhóm Vật Phẩm | Quái Thường | Quái Tinh Anh | Boss Khu Vực / Boss Thế Giới | Ghi chú cơ chế rơi |
| :--- | :---: | :---: | :---: | :--- |
| **Vàng (Rơi trực tiếp)** | **75.0%** | **100%** *(x3 lượng)* | **100%** *(x20 lượng)* | Rơi trực tiếp ra đất theo cấp bản đồ. |
| **Dược Thủy** | **5.0%** | **15.0%** | **40.0%** | Rơi đúng cấp độ của bản đồ hiện tại. |
| **Trang bị (Áo, Quần, Găng, Giày)** | **0.25%** *(1/400)* | **1.5%** *(1/66)* | **20.0%** *(1–2 món)* | Dao động chỉ số 0% – +10%; cấp đồ theo cấp quái/Boss. |
| **Ngọc Tinh Cầu** | **0.05%** *(Cấp 1–4)* | **0.4%** *(Cấp 3–6)* | **8.0%** *(theo cụm: C1 Cấp 1–2, C2 Cấp 2–3, C3 Cấp 4–5, C4 Cấp 6–7, C5 Cấp 8–10)* | Chỉ số cố định theo cấp nhưng số sao từ 0–3 theo nguồn rơi. |
| **Đá Cường Hóa** *(3 loại)* | **1.2%** | **5.0%** | **50.0%** *(3–6 viên)* | Đá Hộ Thể, Đá Chiến Thần, Đá Tinh Tú. |
| **Đá Khảm** *(9 loại)* | **0.2%** *(1/500)* | **1.0%** *(1/100)* | **25.0%** *(2–4 viên)* | Rơi ngẫu nhiên 1 trong 9 loại Đá Khảm. |
| **Đá Bảo Vệ** | **0.03%** | **0.2%** | **8.0%** | Chống rớt cấp khi cường hóa +4, +5. |
| **Búa Đục Lỗ** | **0.01%** | **0.1%** | **4.0%** | Mở lần lượt lỗ 1–5. |

---

## III. HỆ THỐNG TIỀN TỆ & CỬA HÀNG (SHOP NPC)

### 1. Luật Tách Biệt 2 Đơn Vị Tiền Tệ (Vàng & Tinh Thạch)
* **Cấm quy đổi hai chiều:** Hệ thống **không cho phép quy đổi qua lại** giữa **Vàng** và **Tinh Thạch** dưới mọi hình thức.
* **Nguồn cung cấp Tinh Thạch:**
  1. **Con quái hợp lệ đầu tiên trong ngày (First-Kill Drop):** **100% rơi Tinh Thạch** (reset lúc `00:00`, quái thường hoặc tinh anh tại cụm cao nhất đã mở, theo [Cụm 1](../CUM_1.md))
     * **65%** rơi **1 Tinh Thạch**
     * **25%** rơi **2 Tinh Thạch**
     * **10%** rơi **3 Tinh Thạch**
  2. **Nhiệm vụ hằng ngày & Cột mốc Đột phá:** Chuỗi 6 nhiệm vụ ngày thưởng **2 Tinh Thạch/nhiệm vụ** (12 viên/ngày, xem file nhiệm vụ); các mốc đột phá thưởng **20 – 100 Tinh Thạch** (nhận 1 lần).
  3. **Cày Sự kiện & Boss Thế Giới:** Rơi rương sự kiện mở ra **2 – 5 Tinh Thạch**; thưởng đua Top sự kiện **50 – 300 Tinh Thạch**.
  4. **Quy đổi Nạp** cộng trực tiếp vào tài khoản.
  5. **Chính tuyến và rèn luyện** theo [bảng nhiệm vụ](nhiem-vu.md). MQ-01, 04, 06 nhận một lần. Rèn luyện tối đa 5 lượt có Tinh Thạch mỗi ngày.
  6. **Boss khu vực Cụm 1** theo [bảng riêng](../THUONG_BOSS_CUM_1.md). Chỉ đồ đất và Rương Chiến Công có Tinh Thạch.

### 2. Bảng Giá Mua Tại Shop NPC & Giá Bán Lại

**Phí cường hóa đã chốt ngày 17/12/2026** — Xem [mục III của thiết kế trang bị](trang-bi.md). Phí nâng lần lượt lên +1 đến +5 cho đồ cấp 1 là 2.000, 5.000, 10.000, 30.000 và 50.000 Vàng. Hệ số phí theo cấp trang bị 1–5 lần lượt là ×1, ×2, ×5, ×10 và ×20. Phí và đá đã dùng đều tiêu hao khi thất bại. Giá mua đá dưới đây tách riêng với phí cường hóa.

* **Quy tắc chất lượng đồ Shop:** Toàn bộ trang bị bán tại Shop đều là đồ **+0 (chưa cường hóa)**, **0 lỗ khảm**, và có **chỉ số cố định ở mức chuẩn 0%** (không bao giờ có dòng +1% đến +10%). Người chơi phải đạt đủ mốc **Tinh Lực (TL)** mới được mặc.
* **Giá bán lại cho NPC:** Mọi vật phẩm không khóa bán lại cho Shop NPC đều thu về **20% giá niêm yết gốc** bằng Vàng.

| Nhóm Vật Phẩm | Cấp / Phân loại | Giá Mua *(Vàng)* | Giá Mua *(Tinh Thạch)* | Giá Bán Lại NPC *(20%)* |
| :--- | :--- | :---: | :---: | :---: |
| **Áo / Quần / Giày** *(Mỗi món)* | Cấp 1 / 2 / 3 / 4 / 5 | **2k / 30k / 300k / 3M / 25M** | — | 400 / 6k / 60k / 600k / 5M Vàng |
| **Găng** *(Đắt hơn 1.5x)* | Cấp 1 / 2 / 3 / 4 / 5 | **3k / 45k / 450k / 4.5M / 40M** | — | 600 / 9k / 90k / 900k / 8M Vàng |
| **Ngọc Tinh Cầu (Cấp 1 – 5)** | Cấp 1 / 2 / 3 / 4 / 5 | **5k / 25k / 100k / 400k / 1.5M** | — | 1k / 5k / 20k / 80k / 300k Vàng |
| **Ngọc Tinh Cầu (Cấp 6 – 10)** | Cấp 6 / 7 / 8 / 9 / 10 | **5M / 15M / 40M / 100M / 250M** | — | 1M / 3M / 8M / 20M / 50M Vàng |
| **Dược Thủy** | Cấp 1 / 2 / 3 / 4 / 5 | **100 / 1k / 5k / 25k / 100k** | — | 20 / 200 / 1k / 5k / 20k Vàng |
| **Đá Cường Hóa** *(3 loại)* | Hộ Thể / Chiến Thần / Tinh Tú | **15.000 Vàng / viên** | — | 3.000 Vàng / viên |
| **Đá Bảo Vệ** | Chống rớt cấp cường hóa | **150.000 Vàng** *(Tối đa 5/ngày)* | **2 Tinh Thạch** *(Không giới hạn)* | 30.000 Vàng / viên |
| **Búa Đục Lỗ** | Mở lần lượt lỗ 1–5 | **300.000 Vàng** *(Tối đa 2/ngày)* | **15 Tinh Thạch** *(Khóa)* | 60.000 Vàng / cái (bản mua bằng Vàng/rơi) |
| **Bùa Giải Khóa** | Mở khóa trang bị Cấp 4–5 đã mặc | — | **10 Tinh Thạch / cái** | *(Không bán lại Shop)* |
| **Cải Trang (4 Bậc)** | Thường / Hiếm / Sử Thi / Thần Thoại | **Bậc Thường:** 500k – 2M Vàng | **Hiếm / Sử Thi / Thần Thoại:** 30 / 80 / 200 Tinh Thạch | *(Khóa theo nhân vật)* |
| **Bùa Tiện Ích & Dịch Vụ** | Tự nhặt, x2 TN 1h / Tẩy điểm | — | **5 – 50 Tinh Thạch** | *(Khóa theo nhân vật)* |

---

## IV. GIAO DỊCH TRỰC TIẾP & CHỢ KÝ GỬI

### 1. Thuế Giao Dịch & Ký Gửi (Chỉ Giao Dịch Bằng Vàng)
* **Chợ Ký Gửi (Auction House):**
  * Chỉ niêm yết và thanh toán bằng **Vàng** (không dùng Tinh Thạch trên Chợ).
  * **Phí niêm yết (trả trước, không hoàn lại):** **1%** giá treo bán (tối thiểu 500 Vàng).
  * **Thuế bán thành công:** **8%** tổng số Vàng thu về.
  * **Thời hạn treo bán:** Tối đa **24 giờ** (hết hạn tự động trả vật phẩm về hòm thư).
* **Giao dịch trực tiếp (Trade 1-1):**
  * **Thuế giao dịch Vàng:** **5%** tổng số Vàng chuyển giao (trừ vào người nhận).
  * **Phí giao dịch vật phẩm thuần (không kèm Vàng):** Cố định **500 Vàng / lần**.

### 2. Quy Tắc Khóa Vật Phẩm (Bound Items)
1. **Khóa vĩnh viễn (Không thể giao dịch, không thể treo Chợ):**
   * **Tinh Thạch** và toàn bộ vật phẩm mua bằng **Tinh Thạch** (Búa Đục Lỗ mua bằng Tinh Thạch, Bùa Giải Khóa, Cải Trang VIP, Bùa Tiện Ích).
   * **Linh Đan** thu hoạch từ Cây Linh Thảo.
   * **Cải Trang** nhận từ sự kiện đua Top và vật phẩm nhiệm vụ đột phá (**Tinh Chất Dị Biến, Đá Quy Tắc, Bí Kíp Thất Truyền**).
2. **Khóa khi trang bị (Bind on Equip – BoE):**
   * Áp dụng cho **Trang bị Cấp 4, Cấp 5** và **Ngọc Tinh Cầu Cấp 6 – 10**: Khi mới nhặt từ Boss hoặc mua ở Shop vẫn ở trạng thái **Tự do giao dịch**. Ngay khi nhân vật mặc lên người lần đầu tiên sẽ chuyển sang **Đã Khóa** (muốn giao dịch lại phải dùng **Bùa Giải Khóa** giá 10 Tinh Thạch).
3. **Tự do giao dịch hoàn toàn:**
   * Vàng, Dược Thủy, Đá Cường Hóa, Đá Khảm, Đá Bảo Vệ (mua bằng Vàng/rơi quái), Búa Đục Lỗ (mua bằng Vàng/rơi quái) và Trang bị Cấp 1–3, Ngọc Tinh Cầu Cấp 1–5.

---

## V. Khảm và tháo Đá Khảm tại Thợ Rèn

### 1. Phí khảm mỗi viên — ĐÃ CHỐT 17/12/2026

Chọn một lỗ trống và một viên đá. Khảm thành công 100%, tiêu hao một viên đá và phí Vàng theo cấp trang bị. Số sao, cấp cường hóa và loại đá không làm thay đổi phí. Nếu không có lỗ trống hoặc thiếu tài nguyên, không thực hiện và không trừ phí.

| Cấp trang bị | Phí khảm mỗi viên |
|---|---:|
| 1 | 2.000 Vàng |
| 2 | 5.000 Vàng |
| 3 | 10.000 Vàng |
| 4 | 25.000 Vàng |
| 5 | 50.000 Vàng |

Khi thay đá, tháo viên cũ miễn phí rồi trả phí khảm viên mới. Ví dụ thay đá trên găng cấp 3 tốn 10.000 Vàng và mất viên cũ. Bảng phí đã chốt cho cấp 1–5. Ngọc Tinh Cầu cấp 6–10 chưa có mức phí riêng. Giữ điều kiện bộ 25 viên cùng loại trong [mục IV của thiết kế trang bị](trang-bi.md).

### 2. Tháo đá và phá hủy viên cũ

* **Quy tắc cốt lõi:** Tháo Đá Khảm ra khỏi lỗ trang bị sẽ **làm mất vĩnh viễn viên đá đó** (không thu hồi lại được viên đá vào túi đồ), nhằm duy trì nhu cầu cày cuốc và giá trị giao dịch của Đá Khảm.
* **Chi phí thao tác:** **0 Vàng** (miễn phí thao tác gỡ bỏ tại NPC Thợ Rèn). Sau khi tháo, lỗ khảm trở về trạng thái trống để khảm viên mới.
* **Yêu cầu giao diện (UI/UX):** Bắt buộc hiển thị hộp thoại xác nhận 2 bước trước khi thực thi: *"Viên Đá Khảm sẽ bị phá hủy vĩnh viễn sau khi tháo và không thể hoàn lại. Bạn có chắc chắn muốn tháo?"*
