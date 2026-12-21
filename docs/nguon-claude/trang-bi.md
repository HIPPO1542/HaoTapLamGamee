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
  * Hồi tự nhiên gốc bằng 0. Hồi từ trang bị, đá, kỹ năng và vật phẩm xét riêng, không vượt HP/KI tối đa.
  * **Hồi phục từ Trang bị:** Mỗi **10 giây**, nhân vật tự động nhận lượng HP/KI bằng **50% chỉ số hồi phục ghi trên Quần và Giày** (áp dụng đồng nhất cả trong và ngoài giao tranh).
  * **Hồi phục chủ động:** Dùng vật phẩm tiêu hao (**Linh Đan / Dược Thủy**) để hồi tức thì hoặc duy trì.
* **Danh sách 5 ô trang bị (110 món):** **Áo** (Giáp), **Quần** (HP + Dòng hồi HP), **Găng** (Công Lực), **Giày** (KI + Dòng hồi KI), **Ngọc Tinh Cầu** (Chí Mạng %).

---

## II. BẢNG CHỈ SỐ TRANG BỊ (110 MÓN – CHUẨN MỖI MÓN 1 CHỈ SỐ CHÍNH)

**Cụm 1** — Áo, quần, găng, giày chỉ mặc đúng hệ. Chỉ mua tại NPC quê mình. Trao đổi giữa người chơi theo điều kiện khóa. Ngọc Tinh Cầu dùng chung. Dùng bảng chỉ số theo hệ một lần. Xem [thứ tự tính thử tại mục 5](../CUM_1.md).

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

### 2. Bảng 4 — Cường hóa từ +1 đến +5 · ĐÃ CHỐT 17/12/2026

Chọn dòng theo mức cường hóa muốn đạt và cột chi phí theo cấp trang bị. Tỷ lệ thành công giống nhau cho mọi cấp trang bị. Chỉ số trong bảng là tổng mức tăng so với chỉ số gốc, không cộng dồn các dòng.

| Lần nâng | Thành công | Áo, Quần, Găng, Giày | Chí mạng của Ngọc Tinh Cầu | Thất bại không bảo vệ | Thất bại có bảo vệ |
|---|---:|---:|---:|---|---|
| +0 → +1 | 90% | +8% | +0,2% | Giữ +0 | Không áp dụng |
| +1 → +2 | 75% | +16% | +0,4% | Giữ +1 | Không áp dụng |
| +2 → +3 | 55% | +24% | +0,6% | Giữ +2 | Không áp dụng |
| +3 → +4 | 35% | +32% | +0,8% | Tụt xuống +2 | Giữ +3 |
| +4 → +5 | 20% | +40% | +1,0% | Tụt xuống +3 | Giữ +4 |

### 3. Số viên Đá Cường Hóa mỗi lần

Lấy số đá của đồ cấp 1 nhân với **1 + 0,5 × (cấp trang bị − 1)** rồi **làm tròn lên** một lần ở kết quả cuối. Khi nâng lên +5, đồ cấp 2 cần 22,5 → 23 viên và đồ cấp 4 cần 37,5 → 38 viên. Bảng chưa tính Đá Bảo Vệ tùy chọn.

| Mức đích | Cấp 1 | Cấp 2 | Cấp 3 | Cấp 4 | Cấp 5 |
|---|---:|---:|---:|---:|---:|
| +1 | 2 | 3 | 4 | 5 | 6 |
| +2 | 4 | 6 | 8 | 10 | 12 |
| +3 | 6 | 9 | 12 | 15 | 18 |
| +4 | 10 | 15 | 20 | 25 | 30 |
| +5 | 15 | 23 | 30 | 38 | 45 |

### 4. Phí Vàng mỗi lần tại Thợ Rèn

Nhân phí cơ bản với hệ số cấp trang bị. Phí này tách riêng với [giá mua đá tại NPC](kinh-te.md).

| Mức đích | Cấp 1 ×1 | Cấp 2 ×2 | Cấp 3 ×5 | Cấp 4 ×10 | Cấp 5 ×20 |
|---|---:|---:|---:|---:|---:|
| +1 | 2.000 | 4.000 | 10.000 | 20.000 | 40.000 |
| +2 | 5.000 | 10.000 | 25.000 | 50.000 | 100.000 |
| +3 | 10.000 | 20.000 | 50.000 | 100.000 | 200.000 |
| +4 | 30.000 | 60.000 | 150.000 | 300.000 | 600.000 |
| +5 | 50.000 | 100.000 | 250.000 | 500.000 | 1.000.000 |

### 5. Tiêu hao và bảo vệ

- Thợ Rèn hiển thị chi phí, tỷ lệ và mức cường hóa nếu thất bại trước khi xác nhận. Không trừ tài nguyên nếu hủy, thiếu nguyên liệu, thiếu Vàng hoặc trang bị đã đạt +5.
- Mỗi lần thực hiện tiêu hao đủ phí Vàng và số Đá Cường Hóa trong bảng dù thành công hay thất bại. Thành công tăng một cấp. Thất bại áp dụng mức ghi trong Bảng 4, không mất trang bị, phẩm chất, sao hay đá đã khảm.
- Chỉ khi nâng lên +4 hoặc +5 mới được chọn dùng 1 Đá Bảo Vệ. Đá ngăn tụt cấp, không tăng tỷ lệ thành công. Nếu đã chọn dùng thì tiêu hao cả khi thành công. Đá này không áp dụng cho đục lỗ.

**Ví dụ kiểm tra** — Nâng Găng cấp 4 từ +4 lên +5 cần 38 Đá Chiến Thần và 500.000 Vàng, tỷ lệ thành công 20%. Nếu thất bại, Găng về +3. Nếu chọn dùng thêm 1 Đá Bảo Vệ, Găng giữ +4 khi thất bại. Cả hai trường hợp đều tiêu hao toàn bộ nguyên liệu đã chọn và phí Vàng.

---

## IV. BẢNG HỆ THỐNG ĐÁ KHẢM (SET 25 VIÊN)

### Số sao và đục lỗ — ĐÃ CHỐT 17/12/2026

**Một sao tương ứng với một lỗ khảm đã mở**, kể cả lỗ trống. Áo, Quần, Găng, Giày và Ngọc Tinh Cầu có tối đa 5 sao mỗi món, tổng cộng 25 lỗ. Số sao độc lập với phẩm chất và cấp cường hóa +0 đến +5. Ngọc Tinh Cầu giữ chỉ số cố định theo cấp.

| Nguồn trang bị | 0 sao | 1 sao | 2 sao | 3 sao |
|---|---:|---:|---:|---:|
| Mua NPC | 100% | 0% | 0% | 0% |
| Quái thường | 94,5% | 5% | 0,45% | 0,05% |
| Quái tinh anh | 89% | 8% | 2,5% | 0,5% |
| Rương Chiến Công Top 1 | 84% | 10% | 5% | 1% |
| Boss rơi trực tiếp | 78% | 15% | 6% | 1% |

Xét vật phẩm trước. Khi nhận được trang bị, chọn đúng một mức sao theo nguồn cho từng món, độc lập giữa các món. Người nhặt sau khi hết quyền ưu tiên vẫn nhận món đã xác định. Bảng này không thay đổi tỷ lệ ra trang bị, phẩm chất hay loại trang bị. Rương Top 1 dùng dòng riêng kể cả khi người mở cũng là người kết liễu.

### Đục lỗ tại Thợ Rèn — ĐÃ CHỐT 17/12/2026

Áp dụng cho cả năm loại trang bị, kể cả đồ mua NPC. Chọn hàng theo số sao hiện tại. Mỗi lần đục đã xác nhận tiêu hao **1 Búa Đục Lỗ và toàn bộ phí Vàng** dù thành công hay thất bại. Phí dưới đây tính riêng với giá mua búa.

| Nâng sao | Thành công | Búa mỗi lần | Phí Vàng mỗi lần | Số sao sau thất bại |
|---|---:|---:|---:|---:|
| 0 → 1 | 85% | 1 | 5.000 | 0 |
| 1 → 2 | 65% | 1 | 10.000 | 0 |
| 2 → 3 | 45% | 1 | 20.000 | 1 |
| 3 → 4 | 30% | 1 | 50.000 | 2 |
| 4 → 5 | 10% | 1 | 100.000 | 3 |

1. **Trước khi đục**, Thợ Rèn hiển thị tỷ lệ thành công, phí, số sao nếu thất bại và cảnh báo đích danh viên đá có nguy cơ mất ở lỗ cuối. Hủy, thiếu búa, thiếu Vàng hoặc món đã đủ 5 sao thì không thực hiện và không trừ tài nguyên.
2. **Thành công** mở thêm một lỗ trống, giữ các đá đang khảm. Lỗ 1–3 có thể có sẵn hoặc mở bằng búa. Lỗ 4–5 chỉ mở bằng búa.
3. **Thất bại** giảm một sao, thấp nhất là 0. Đóng lỗ có số thứ tự cao nhất đang mở, kể cả lỗ có sẵn khi nhặt đồ. Nếu lỗ đó có đá, viên đá mất vĩnh viễn. Nếu lỗ trống, không lấy đá từ lỗ khác. Ở 0 sao không đóng lỗ nào.
4. Trang bị, phẩm chất, cấp cường hóa và đá trong các lỗ còn lại luôn được giữ. Khảm hay tháo đá không đổi số sao. Tháo đá thủ công vẫn mất viên đá theo [quy định kinh tế](kinh-te.md).
5. **Chưa áp dụng Bùa Bảo Vệ Sao.** Đá Bảo Vệ chỉ dùng cho cường hóa, không ngăn tụt sao hay mất đá khi đục lỗ.

**Ví dụ kiểm tra** — Đục găng 4 sao, cường hóa +3, có Đá Sức Đánh ở lỗ 4. Thợ Rèn cảnh báo trước khi xác nhận. Nếu thất bại, mất 1 búa, 100.000 Vàng và viên Đá Sức Đánh. Găng còn 3 sao, vẫn +3. Lần đục kế tiếp dùng dòng 3 → 4. Nếu mở lại thành công thì lỗ 4 trống.

**Ước tính cân bằng** — Từ 0 lên 5 sao, tính cả các lần tụt sao và thử lại, trung bình mất 165,35 búa và 4.324.334 Vàng phí đục. Với giá NPC 300.000 Vàng mỗi búa, tổng trung bình khoảng 53,93 triệu Vàng, chưa gồm giá trị đá bị mất. Đây là kỳ vọng thống kê, không bảo đảm thành công sau một số lần cố định.

### Kích hoạt bộ đá khảm

**ĐÃ CHỐT 17/12/2026 · Chỉ kích hoạt khi đủ 25/25 viên cùng loại.** Đếm đá đã khảm trên Áo, Quần, Găng, Giày và Ngọc Tinh Cầu đang mặc, mỗi món đủ 5 viên. Không tính Cải Trang, đồ trong túi, lỗ trống hoặc đá chưa khảm.

- Mỗi viên luôn cho chỉ số cơ bản. Khảm hỗn hợp vẫn cộng từng chỉ số, không có hiệu ứng bộ. Không có mốc phụ ở 5, 10, 15 hoặc 20 viên. Mọi hệ đều dùng được cả 9 loại.
- Đủ bộ mở quyền kích hoạt hiệu ứng. Các hiệu ứng có điều kiện vẫn phải đạt ngưỡng HP hoặc gây chí mạng như mô tả bên dưới.
- Thiếu một viên cùng loại hoặc tháo một món thì hiệu ứng bộ ngừng ngay. Tháo rồi mặc lại không đặt lại thời gian hồi. Không cho đổi trang bị trong lúc giao chiến.

### Bảng 5 — Chỉ số cơ bản và hiệu ứng của 9 bộ

Cột tổng chỉ cộng chỉ số của 25 viên. Cột cuối là hiệu ứng riêng khi đủ bộ.

| Loại đá | Mỗi viên | Tổng 25 viên | Tên bộ | Hiệu ứng khi đủ bộ |
|---|---:|---:|---|---|
| Đá Vàng | +3% Vàng | +75% Vàng | Tụ Tài | Tăng tương đối 20% tỷ lệ rơi Đá Khảm và Đá Cường Hóa, 15% cho Đá Bảo Vệ và Búa Đục Lỗ. |
| Đá Tinh Năng | +3% TN | +75% TN | Ngưng Tụ Linh Khí | +20% Tinh Lực từ sát thương thực lên quái. |
| Đá Hút HP | 0,6% hút HP | 15% hút HP | Huyết Chiến | Khi HP dưới 30%, nâng tổng hút HP lên 25% trong 5 giây. Hồi 30 giây. |
| Đá Hút KI | 0,6% hút KI | 15% hút KI | Linh Khí Tuần Hoàn | Đòn chí mạng hồi thêm 1% KI tối đa. Hồi 5 giây. |
| Đá Phản Đòn | 0,6% phản sát thương | 15% phản sát thương | Kinh Cức | Thêm 5 điểm phần trăm phản sát thương, tổng tối đa 20%. Mọi boss miễn sát thương phản (0%). |
| Đá Sức Đánh | +1,6% Công Lực | +40% Công Lực | Phá Quân | Cộng 0,12 vào hệ số sát thương chí mạng. |
| Đá Sinh Lực | +2% HP tối đa | +50% HP tối đa | Bất Khuất | Khi HP xuống dưới 25%, nhận khiên bằng 10% HP tối đa trong 5 giây. Hồi 45 giây. |
| Đá Nội Lực | +2% KI tối đa | +50% KI tối đa | Linh Khí Hộ Thể | Khi HP xuống dưới 40%, chuyển 20% sát thương nhận sang KI trong 5 giây. Hồi 35 giây. |
| Đá Phòng Thủ | +1,6% Giáp | +40% Giáp | Thiết Bích | Giảm 8% sát thương thường hoặc 12% sát thương chuẩn theo loại sát thương. |

### Phạm vi, giới hạn và tương tác

**1. Tụ Tài.** Áp dụng khi đánh quái thường và tinh anh. Nhân tỷ lệ gốc với 1,20 hoặc 1,15 theo nhóm vật phẩm. Ví dụ Đá Khảm có tỷ lệ gốc 0,2% sẽ thành 0,24%. Không tăng tỷ lệ rơi đồ boss, Tinh Thạch, thưởng nhiệm vụ hay vật phẩm mở rương.

**2. Ngưng Tụ Linh Khí.** Tính cả TN và TL trên sát thương thực lên quái. Không tính nhiệm vụ, PK, mộc nhân hoặc sát thương phản. Không bỏ qua điều kiện đột phá. Ví dụ 100.000 sát thương hợp lệ cho 175.000 TN và 120.000 TL khi không có nguồn tăng khác.

**3. Huyết Chiến.** Hút theo sát thương thực, loại trừ sát thương phản. Cộng lượng hút từ mọi mục tiêu, tối đa 5% HP tối đa mỗi giây, tăng lên 8% mỗi giây khi hiệu ứng đang hoạt động. Khi PK, giảm một nửa cả tỷ lệ hút và trần hồi. Trần lần lượt là 2,5% và 4% HP tối đa mỗi giây.

**4. Linh Khí Tuần Hoàn.** Hút theo sát thương thực, loại trừ sát thương phản. Tổng KI hút từ mọi mục tiêu tối đa 0,6% KI tối đa mỗi giây. Khoản hồi thêm do chí mạng tính riêng, chỉ kích hoạt một lần trong 5 giây cho mỗi nhân vật dù đánh trúng nhiều mục tiêu. Khi PK, giảm 50% hiệu quả hút KI. Hồi KI từ kỹ năng được tính riêng theo [bảng buff ô 5](../BUFF_O_5.md).

**5. Kinh Cức.** Tính trên sát thương thực mà HP và khiên cùng chịu, không tính hai lần và không giảm sát thương gốc. Tổng phản từ mọi nguồn, kể cả ô 5 Thổ, tối đa 20%. Sát thương phản không chí mạng, không phản tiếp, không kích hoạt hút HP, hút KI hay hiệu ứng đánh trúng. **Mọi boss miễn sát thương phản (0%)** từ từng viên Đá Phản Đòn, bộ Kinh Cức, ô 5 Thổ và mọi nguồn khác. Nếu đòn đánh đến từ boss, bỏ qua phản đòn kể cả khi khiên hấp thụ sát thương. Giữ trần 20% khi phản lên quái thường, tinh anh và người chơi trong PK.

**6. Phá Quân.** Hệ số chí mạng ×2,00 thành ×2,12. Khi Kim dùng ô 5 cấp 7, ×2,20 thành ×2,32. Không khuếch đại sát thương phản, sát thương tính trực tiếp theo phần trăm HP mục tiêu, lượng hồi HP/KI hay khiên.

**7. Bất Khuất.** Người mặc phải sống sót sau đòn đánh làm HP xuống dưới ngưỡng. Không hồi sinh và không kích hoạt khi Hỏa tự trả HP. Khiên bằng 7% HP tối đa khi PK. Nếu có cả khiên bộ và khiên kỹ năng thì chỉ giữ lượng khiên lớn hơn.

**8. Linh Khí Hộ Thể.** Chỉ chuyển phần sát thương còn lại sau khiên. Mỗi 1 KI thay cho 1 HP, tổng mỗi lần kích hoạt không quá 10% KI tối đa. Hết KI thì hiệu ứng kết thúc. Phần sát thương không chuyển được vẫn trừ vào HP. Khi PK, tỷ lệ chuyển là 15%. Không áp dụng cho sát thương tự gây hoặc trừ HP theo phần trăm của Lĩnh Vực.

**9. Thiết Bích.** Mỗi phần sát thương chỉ nhận một mức giảm của bộ. Không giảm HP tự tiêu hao hoặc HP bị trừ trực tiếp do Lĩnh Vực. Kết hợp với nguồn giảm sát thương khác bằng cách nhân các phần sát thương còn lại. Ví dụ giảm 20% từ ô 4 Thổ và 8% từ bộ cho mức giảm tổng cộng 26,4% sát thương thường.

### Tình huống kiểm tra khi triển khai

- Boss đánh diện rộng trúng 10 người cùng mặc Kinh Cức, trong đó có Thổ đang bật ô 5. Tổng sát thương phản về boss phải bằng 0, kể cả đòn do khiên đỡ. Không ghi điểm sát thương, Last Hit hay thưởng tham gia từ phản đòn. Thử lại với quái tinh anh để kiểm tra trần 20%.
- Khảm 24 Đá Sức Đánh và 1 Đá Sinh Lực. Nhận +38,4% Công Lực và +2% HP, chưa có hiệu ứng bộ. Thay viên cuối bằng Đá Sức Đánh thì nhận +40% Công Lực và cộng 0,12 vào hệ số chí mạng.
- Thử đủ 25 viên, tháo một viên rồi khảm lại khi hiệu ứng còn hồi. Kiểm tra mất hiệu ứng ngay và giữ thời gian hồi còn lại. Thử đổi đồ trong giao chiến.
- Dùng đòn chí mạng trúng nhiều mục tiêu cùng lúc với bộ Hút KI. Chỉ nhận một lần hồi thêm. Khi có 500.000 KI tối đa, trần hút là 3.000 KI/giây và khoản chí mạng là 5.000 KI mỗi 5 giây ngoài PK.
- Kiểm tra riêng các ngưỡng HP đúng bằng và dưới 30%, 25%, 40%. Thử cả PK, khiên đang có, sát thương phản và trường hợp KI không đủ để chuyển toàn bộ sát thương.
