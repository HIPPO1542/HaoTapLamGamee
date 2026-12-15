# TÀI LIỆU THIẾT KẾ HỆ THỐNG TRANG BỊ, CƯỜNG HÓA & ĐÁ KHẢM (CHUẨN CODE)

**Dự án:** Ma Pháp Huyễn Giới 2D

**Quy chuẩn phân biệt TL và TN:**
* **TL (Tinh Lực – Sức Mạnh):** Chỉ số tích lũy tổng (không bao giờ bị trừ), dùng làm điều kiện mở khóa bản đồ, mặc trang bị Cấp 1–5 và thực hiện Đột Phá.
* **TN (Tinh Năng – Tiềm Năng):** Điểm tài nguyên tiêu hao nhận được song song với TL khi đánh quái/làm nhiệm vụ, dùng để cộng vào chỉ số gốc (HP, KI, Công Lực, Giáp, Chí Mạng) hoặc nâng cấp kỹ năng.

**Quy chuẩn chỉ số gốc:** Tân thủ (HP 200, KI 100, Công 10, Giáp 0) $\rightarrow$ Khởi đầu (60.000 / 60.000 / 2.500 / 50 / CM 2%) $\rightarrow$ Đột phá lần 1 – 1 tỷ TL (200.000 / 200.000 / 9.000 / 150 / CM 3%) $\rightarrow$ Đột phá lần 2 – 10 tỷ TL (500.000 / 500.000 / 25.000 / 300 / CM 4%).

---

## I. LUẬT HỆ THỐNG & CÔNG THỨC CỐT LÕI

* **Công thức Giáp trừ thẳng sát thương:**
  $$\text{Sát thương thực nhận} = \max\Big(1,\ (\text{Sát thương kỹ năng} - \text{Giáp thực tế}) \times \text{Hệ số Khắc Hệ}\Big)$$
  *(Lưu ý: Nếu mục tiêu trúng độc Mộc giảm 25% Giáp thì tính $\text{Giáp thực tế} = \text{Giáp} \times 0.75$ trước khi trừ thẳng; sát thương chuẩn như Thiêu đốt Hỏa hoặc Lĩnh Vực Quang bỏ qua bước trừ Giáp).*
* **Luật Hồi HP & KI:**
  * Nhân vật không tự hồi HP/KI khi ở trần.
  * **Hồi phục từ Trang bị:** Mỗi **10 giây**, nhân vật tự động nhận lượng HP/KI bằng **50% chỉ số hồi phục ghi trên Quần và Giày** (áp dụng đồng nhất cả trong và ngoài giao tranh).
  * **Hồi phục chủ động:** Dùng vật phẩm tiêu hao (**Linh Đan / Dược Thủy**) để hồi tức thì hoặc duy trì.
* **Danh sách 5 ô trang bị (110 món):** **Áo** (Giáp), **Quần** (HP + Dòng hồi HP), **Găng** (Công Lực), **Giày** (KI + Dòng hồi KI), **Ngọc Tinh Cầu** (Chí Mạng %).

---

## II. BẢNG CHỈ SỐ TRANG BỊ (110 MÓN – CHUẨN MỖI MÓN 1 CHỈ SỐ CHÍNH)

### 1. Quy Tắc Bù Trừ Thiên Hướng 5 Hệ ($\pm 6\%$ – Cân Bằng 1 Cộng / 1 Trừ)

Mỗi hệ đều có đúng **1 chỉ số vượt trội (+6%)** và **1 chỉ số giảm nhẹ (-6%)**:
* **Hệ Kim:** Găng **+6%** Công Lực | Áo **-6%** Giáp
* **Hệ Mộc:** Quần **+6%** HP & Hồi HP | Găng **-6%** Công Lực
* **Hệ Thủy:** Giày **+6%** KI & Hồi KI | Áo **-6%** Giáp
* **Hệ Hỏa:** Găng **+6%** Công Lực | Quần **-6%** HP & Hồi HP
* **Hệ Thổ:** Áo **+6%** Giáp | Giày **-6%** KI & Hồi KI

### 2. Bảng 1: Áo (Giáp) & Quần (HP + Dòng Hồi HP) – 5 Cấp Độ Theo Mốc TL

*Ghi chú: Số trong ngoặc ở dòng hồi HP là lượng máu thực tế nhân vật nhận được mỗi **10 giây** (bằng **50%** chỉ số ghi trên Quần).*

| Cấp Đồ *(Điều kiện TL)* | Món Đồ | Chỉ số Chuẩn (+0) | Khi lên +5 *(+40%)* | Kim *(Áo -6%)* | Mộc *(Quần +6%)* | Thủy *(Áo -6%)* | Hỏa *(Quần -6%)* | Thổ *(Áo +6%)* |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **Cấp 1** *(0 TL)* | **Áo** (Giáp) | **5** | *7* | **5** | 5 | **5** | 5 | **5** |
| | **Quần** (HP) | **300** | *420* | 300 | **318** | 300 | **282** | 300 |
| | *Dòng Hồi HP (Thực nhận/10s)* | **30** *(15)* | *42 (21)* | 30 *(15)* | **32** *(16)* | 30 *(15)* | **28** *(14)* | 30 *(15)* |
| **Cấp 2** *(15 triệu TL)* | **Áo** (Giáp) | **25** | *35* | **24** | 25 | **24** | 25 | **27** |
| | **Quần** (HP) | **8.000** | *11.200* | 8.000 | **8.480** | 8.000 | **7.520** | 8.000 |
| | *Dòng Hồi HP (Thực nhận/10s)* | **800** *(400)* | *1.120 (560)* | 800 *(400)* | **848** *(424)* | 800 *(400)* | **752** *(376)* | 800 *(400)* |
| **Cấp 3** *(200 triệu TL)* | **Áo** (Giáp) | **120** | *168* | **113** | 120 | **113** | 120 | **127** |
| | **Quần** (HP) | **32.000** | *44.800* | 32.000 | **33.920** | 32.000 | **30.080** | 32.000 |
| | *Dòng Hồi HP (Thực nhận/10s)* | **3.200** *(1.600)* | *4.480 (2.240)* | 3.200 *(1.600)* | **3.392** *(1.696)* | 3.200 *(1.600)* | **3.008** *(1.504)* | 3.200 *(1.600)* |
| **Cấp 4** *(1 tỷ TL)* | **Áo** (Giáp) | **450** | *630* | **423** | 450 | **423** | 450 | **477** |
| | **Quần** (HP) | **115.000** | *161.000* | 115.000 | **121.900** | 115.000 | **108.100** | 115.000 |
| | *Dòng Hồi HP (Thực nhận/10s)* | **11.500** *(5.750)* | *16.100 (8.050)* | 11.500 *(5.750)* | **12.190** *(6.095)* | 11.500 *(5.750)* | **10.810** *(5.405)* | 11.500 *(5.750)* |
| **Cấp 5** *(10 tỷ TL)* | **Áo** (Giáp) | **1.200** | *1.680* | **1.128** | 1.200 | **1.128** | 1.200 | **1.272** |
| | **Quần** (HP) | **300.000** | *420.000* | 300.000 | **318.000** | 300.000 | **282.000** | 300.000 |
| | *Dòng Hồi HP (Thực nhận/10s)* | **30.000** *(15.000)* | *42.000 (21.000)* | 30.000 *(15.000)* | **31.800** *(15.900)* | 30.000 *(15.000)* | **28.200** *(14.100)* | 30.000 *(15.000)* |

### 3. Bảng 2: Găng (Công Lực) & Giày (KI + Dòng Hồi KI) – 5 Cấp Độ Theo Mốc TL

*Ghi chú: Số trong ngoặc ở dòng hồi KI là lượng nội năng thực tế nhân vật nhận được mỗi **10 giây** (bằng **50%** chỉ số ghi trên Giày).*

| Cấp Đồ *(Điều kiện TL)* | Món Đồ | Chỉ số Chuẩn (+0) | Khi lên +5 *(+40%)* | Kim *(Găng +6%)* | Mộc *(Găng -6%)* | Thủy *(Giày +6%)* | Hỏa *(Găng +6%)* | Thổ *(Giày -6%)* |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **Cấp 1** *(0 TL)* | **Găng** (Công) | **15** | *21* | **16** | **14** | 15 | **16** | 15 |
| | **Giày** (KI) | **250** | *350* | 250 | 250 | **265** | 250 | **235** |
| | *Dòng Hồi KI (Thực nhận/10s)* | **30** *(15)* | *42 (21)* | 30 *(15)* | 30 *(15)* | **32** *(16)* | 30 *(15)* | **28** *(14)* |
| **Cấp 2** *(15 triệu TL)* | **Găng** (Công) | **350** | *490* | **371** | **329** | 350 | **371** | 350 |
| | **Giày** (KI) | **8.000** | *11.200* | 8.000 | 8.000 | **8.480** | 8.000 | **7.520** |
| | *Dòng Hồi KI (Thực nhận/10s)* | **800** *(400)* | *1.120 (560)* | 800 *(400)* | 800 *(400)* | **848** *(424)* | 800 *(400)* | **752** *(376)* |
| **Cấp 3** *(200 triệu TL)* | **Găng** (Công) | **1.300** | *1.820* | **1.378** | **1.222** | 1.300 | **1.378** | 1.300 |
| | **Giày** (KI) | **32.000** | *44.800* | 32.000 | 32.000 | **33.920** | 32.000 | **30.080** |
| | *Dòng Hồi KI (Thực nhận/10s)* | **3.200** *(1.600)* | *4.480 (2.240)* | 3.200 *(1.600)* | 3.200 *(1.600)* | **3.392** *(1.696)* | 3.200 *(1.600)* | **3.008** *(1.504)* |
| **Cấp 4** *(1 tỷ TL)* | **Găng** (Công) | **5.000** | *7.000* | **5.300** | **4.700** | 5.000 | **5.300** | 5.000 |
| | **Giày** (KI) | **115.000** | *161.000* | 115.000 | 115.000 | **121.900** | 115.000 | **108.100** |
| | *Dòng Hồi KI (Thực nhận/10s)* | **11.500** *(5.750)* | *16.100 (8.050)* | 11.500 *(5.750)* | 11.500 *(5.750)* | **12.190** *(6.095)* | 11.500 *(5.750)* | **10.810** *(5.405)* |
| **Cấp 5** *(10 tỷ TL)* | **Găng** (Công) | **14.000** | *19.600* | **14.840** | **13.160** | 14.000 | **14.840** | 14.000 |
| | **Giày** (KI) | **300.000** | *420.000* | 300.000 | 300.000 | **318.000** | 300.000 | **282.000** |
| | *Dòng Hồi KI (Thực nhận/10s)* | **30.000** *(15.000)* | *42.000 (21.000)* | 30.000 *(15.000)* | 30.000 *(15.000)* | **31.800** *(15.900)* | 30.000 *(15.000)* | **28.200** *(14.100)* |

### 4. Bảng 3: Ngọc Tinh Cầu (10 Cấp Độ – Dùng Chung 5 Hệ – Chỉ Cộng Chí Mạng %)

| Cấp Ngọc | Điều kiện TL & Giai đoạn sử dụng | Chí Mạng (+0) | Khi lên +5 *(+1%)* |
| :---: | :--- | :---: | :---: |
| **Cấp 1** | Tân thủ (0 TL) | **+1.0%** | *+2.0%* |
| **Cấp 2** | Khởi đầu (5 triệu TL) | **+2.0%** | *+3.0%* |
| **Cấp 3** | Khởi đầu (15 triệu TL) | **+3.0%** | *+4.0%* |
| **Cấp 4** | Khởi đầu (80 triệu TL) | **+4.0%** | *+5.0%* |
| **Cấp 5** | Khởi đầu (200 triệu TL) | **+5.0%** | *+6.0%* |
| **Cấp 6** | Đột phá lần 1 (1 tỷ TL) | **+7.0%** | *+8.0%* |
| **Cấp 7** | Đột phá lần 1 (4 tỷ TL) | **+9.0%** | *+10.0%* |
| **Cấp 8** | Đột phá lần 2 (10 tỷ TL) | **+11.0%** | *+12.0%* |
| **Cấp 9** | Đột phá lần 2 (25 tỷ TL) | **+13.0%** | *+14.0%* |
| **Cấp 10** | Đột phá lần 2 (50 tỷ TL – Max cấp) | **+15.0%** | *+16.0%* |

---

## III. BẢNG HỆ THỐNG ĐÁ CƯỜNG HÓA (TỐI ĐA +5)

### 1. Phân Loại 3 Nhóm Đá Cường Hóa
* **Đá Hộ Thể (Dùng chung cho Áo & Quần):** Tinh thể màu xanh lục bảo, chuyên cường hóa trang bị phòng ngự và sinh lực.
* **Đá Chiến Thần (Dùng chung cho Găng & Giày):** Tinh thể màu đỏ rực, chuyên cường hóa trang bị tấn công và nội lực.
* **Đá Tinh Tú (Dùng riêng cho Ngọc Tinh Cầu):** Tinh thể màu tím huyền bí, chuyên cường hóa chỉ số chí mạng của Ngọc Tinh Cầu.

### 2. Bảng 4: Thông Số Cường Hóa Từ +1 Đến +5

| Cấp Cường Hóa | Chỉ số tăng thêm *(Áo, Quần, Găng, Giày)* | Chỉ số tăng thêm *(Ngọc Tinh Cầu)* | Tỷ lệ thành công cơ bản | Số lượng đá tiêu hao *(Đồ Cấp 1)* | Quy tắc khi thất bại |
| :---: | :---: | :---: | :---: | :---: | :--- |
| **+1** | **+8%** chỉ số gốc | **+0.2%** Chí mạng | **90%** | 2 viên | Giữ nguyên cấp (+0). |
| **+2** | **+16%** chỉ số gốc | **+0.4%** Chí mạng | **75%** | 4 viên | Giữ nguyên cấp (+1). |
| **+3** | **+24%** chỉ số gốc | **+0.6%** Chí mạng | **55%** | 6 viên | Giữ nguyên cấp (+2). |
| **+4** | **+32%** chỉ số gốc | **+0.8%** Chí mạng | **35%** | 10 viên | Rớt xuống **+3** *(nếu không dùng Đá Bảo Vệ)*. |
| **+5** *(Max)* | **+40%** chỉ số gốc | **+1.0%** | **20%** | 15 viên | Rớt xuống **+4** *(nếu không dùng Đá Bảo Vệ)*. |

*(Lưu ý: Mỗi cấp trang bị cao hơn nhân thêm **+50% số lượng đá** yêu cầu, ví dụ đồ Cấp 5 đập +5 cần $15 \times 3 = 45$ viên/lần).*

---

## IV. BẢNG HỆ THỐNG ĐÁ KHẢM (SET 25 VIÊN)

* **Quy tắc lỗ khảm:** Mỗi món trang bị (Áo, Quần, Găng, Giày, Ngọc Tinh Cầu) có tối đa **5 lỗ** $\rightarrow$ Tổng **25 lỗ** trên toàn nhân vật. Trang bị rơi ra có sẵn ngẫu nhiên **1–3 lỗ** tùy độ hiếm quái/Boss, dùng **Búa Đục Lỗ** để mở lỗ thứ 4 và 5.
* **Kích hoạt bộ (Set Bonus):** Khi người chơi khảm đủ **25 viên cùng một loại đá** lên 5 món trang bị sẽ mở khóa thêm dòng thuộc tính đặc biệt.

### Bảng 5: Chi Tiết 9 Loại Đá Khảm & Hiệu Ứng Kích Hoạt Bộ 25 Viên

| Tên Đá Khảm | Chỉ số mỗi viên *(1 viên)* | Tổng khi khảm đủ 25 viên | Hiệu ứng "Kích Hoạt Bộ (Full 25 Viên)" |
| :--- | :---: | :---: | :--- |
| **Đá Vàng** | **+3.0% Vàng** khi đánh quái | **+75.0% Vàng** | Tăng thêm **+15% tỷ lệ rơi Đá Khảm / Đá Cường Hóa** khi đánh quái. |
| **Đá Tinh Năng** | **+3.0% điểm TN** *(Tiềm Năng)* | **+75.0% điểm TN** | Tăng thêm **+15% điểm TL** *(Sức Mạnh)* nhận được khi đánh quái. |
| **Đá Hút HP** | **+0.6% Hút HP** theo sát thương | **15.0% Hút HP** | Khi HP dưới 30%, hiệu quả hút máu tăng lên **25%** trong 5s *(hồi 30s)*. |
| **Đá Hút KI** | **+0.6% Hút KI** theo sát thương | **15.0% Hút KI** | Đòn đánh chí mạng hồi thêm **2% KI tối đa**. |
| **Đá Phản Đòn** | **+0.6% Phản sát thương** | **15.0% Phản sát thương** | Cộng thêm **+5% Phản sát thương** *(Tổng tối đa **20%** — cân bằng PvP)*. |
| **Đá Sức Đánh** | **+1.6% Công Lực** | **+40.0% Công Lực** | Tăng thêm **+12% Sát thương chí mạng**. |
| **Đá Sinh Lực** | **+2.0% HP** | **+50.0% HP** | Tăng **+20% hiệu quả hồi HP** từ Quần và **Linh Đan / Dược Thủy**. |
| **Đá Nội Lực** | **+2.0% KI** | **+50.0% KI** | Tăng **+25% hiệu quả hồi KI** từ Giày và **Linh Đan / Dược Thủy**. |
| **Đá Phòng Thủ** | **+1.6% Giáp** | **+40.0% Giáp** | Giảm **12% sát thương chuẩn** nhận vào. |
