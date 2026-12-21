# TÀI LIỆU THIẾT KẾ THẾ GIỚI MỞ, BẢN ĐỒ (28 MAPS) & QUÁI VẬT (CHUẨN CODE)

**Dự án:** Ma Pháp Huyễn Giới 2D
**Bối cảnh:** Huyền huyễn hiện đại – Ma Pháp Sư & Yêu Ma (cảm hứng *Toàn Chức Pháp Sư* kết hợp cấu trúc bản đồ thế giới mở của *Ngọc Rồng Online*).
**Quy chuẩn liên kết:** Đồng bộ với hệ thống 5 cấp trang bị, mốc **Tinh Lực (TL)**, cơ chế rơi Vàng chống lạm phát và phân chia quyền nhặt đồ Boss.

---

## I. CỐT TRUYỆN & CẤU TRÚC THẾ GIỚI MỞ

### 1. Bối Cảnh Thế Giới (World Lore)
* **Đại Thức Tỉnh:** 100 năm trước, các **Khe Nứt Dị Giới** xuất hiện giữa thế giới hiện đại, giải phóng ma khí và hàng vạn loài **Yêu Ma**. Nhân loại buộc phải thức tỉnh năng lực **Ma Pháp Ngũ Hành (Kim – Mộc – Thủy – Hỏa – Thổ)** và dựng lên các **Tháp Kết Giới** để tạo thành các Khu An Toàn (Safe Zones).
* **Lộ trình tu luyện của Ma Pháp Sư:** Hấp thụ **Tinh Lực (TL)** và **Tinh Năng (TN)** từ Tinh Phách Yêu Ma để phát triển qua 3 cảnh giới: **Tinh Trần** *(Khởi đầu: 0 – 1 tỷ TL)* $\rightarrow$ **Tinh Vân** *(Đột phá lần 1: 1 – 10 tỷ TL)* $\rightarrow$ **Tinh Hà** *(Đột phá lần 2: Trên 10 tỷ TL)*.

### 2. Cơ Chế Di Chuyển 3 Lớp & Viên Nang Không Gian
1. **Đi bộ qua Cổng Chuyển Cảnh (Chuẩn 2D ngang NRO):**
   * Các bản đồ nối tiếp nhau qua cổng chuyển cảnh. Muốn sang cụm vùng đất tiếp theo, nhân vật bắt buộc phải hoàn thành **Nhiệm vụ Chính tuyến chốt chặn** và đạt đủ **mốc TL** yêu cầu.
2. **Trạm Dịch Chuyển Cố Định (5 Trạm):**
   * Đặt tại **Làng Tiền Tiêu**, **Thị Trấn Thác Bạc**, **Pháo Đài Cầu Đá**, **Trạm Gác Rừng Sâu**, và **Cổng Thành Phố Trung Tâm**.
   * Cho phép dịch chuyển qua lại giữa các khu an toàn đã mở khóa với chi phí **1.000 – 5.000 Vàng / lượt**.
3. **Viên Nang Không Gian (Dịch chuyển tức thì):**
   * **Hiệu ứng (VFX):** Khi kích hoạt, dưới chân nhân vật mở ra **hố đen không gian xoáy tròn**, hút nhân vật tụt xuống và mở cổng thả nhân vật xuống đầu bản đồ đã chọn (Cooldown **30 giây**, không dùng được khi đang dính hiệu ứng khống chế cứng).
   * **Viên Nang Không Gian Thường (1 lần dùng):** Bán tại Shop NPC giá **10.000 Vàng / viên** (xếp chồng tối đa 99 viên/ô).
   * **Viên Nang Không Gian Vĩnh Viễn (Dùng vô hạn):** Bán tại Shop NPC giá **50 Tinh Thạch** (khóa vĩnh viễn theo nhân vật).

---

## II. BẢN ĐỒ THẾ GIỚI CHI TIẾT (28 MAPS CHIA THÀNH 5 CỤM VÙNG)

* **Quy tắc cấu trúc:** 22 bản đồ tuyến chính nối tiếp + 6 bản đồ rẽ nhánh/bí mật (mật độ Quái Tinh Anh cao và nơi xuất hiện Boss Khu Vực).
* **Quy tắc tính mở rộng:** Tại Map 28 (*Quảng Trường Tháp Trung Tâm*) có đặt **Cổng Không Gian Viễn Chinh** để mở thêm các vùng đất mới trong các bản cập nhật sau mà không ảnh hưởng cốt truyện hiện tại.

### Cụm 1: Vùng Ngoại Ô Khởi Nguyên *(Đồ Cấp 1 | 0 – 15 triệu TL | 6 Maps)*
Áp dụng [Ngũ Thôn](../NGU_THON_CUM_1.md) cho Cụm 1. Mỗi làng có riêng các map 1–6 và map ẩn Tàn Tích Rêu Phong. Vân Môn nối năm tuyến sau khi trả MQ-02. Thác Bạc vẫn là map 7, bắt đầu Cụm 2 dùng chung sau khi trả MQ-06. [Quy tắc triển khai](../CUM_1.md) thay khung chung về cổng, khu, boss và ngọc. Dùng thông số quái từng loài, không nhân thêm hệ số tăng tiến khi loài đã có số riêng.

* **1. Khu Cư Trú Cá Nhân (Nhà):** Đặt **Cây Linh Thảo** và **Rương Đồ Cá Nhân** (40 – 120 ô).
* **2. Làng Tiền Tiêu *(Safe Zone – Trạm Dịch Chuyển 1)*:** Đặt **Đạo Sư**, **Shop NPC**, **Thợ Rèn**, **Thương Hội (Chợ Ký Gửi)**.
* **3. Cánh Đồng Cỏ Hoang:** Quái cấp 1 yếu nhất (*Bọ Cạp Đất*, *Sói Non*), dùng làm quen di chuyển và kỹ năng Ô 1.
* **4. Bìa Rừng Ngoại Ô:** Xuất hiện *Sói Xám Mắt Đỏ* và *Gấu Rừng Độc Giáp*.
* **5. Đường Mòn Đá Cuội:** Tuyến đường dốc lên vùng núi, quái đông hơn để bắt đầu treo máy.
* **6. Hang Sói Hoang *(Map rẽ nhánh)*:** Khu vực trú ngụ của **Sói Đầu Đàn (Tinh Anh)** và **Hắc Lang Vương (Boss Cấp 1)**.

### Cụm 2: Vùng Thung Lũng Thác Nước *(Đồ Cấp 2 | 15 – 200 triệu TL | 6 Maps)*
* **7. Thị Trấn Thác Bạc *(Safe Zone – Trạm Dịch Chuyển 2)*:** Điểm dừng chân thứ 2, có Shop NPC, Thợ Rèn, Đạo Sư / Chỉ huy Trạm (không có NPC hồi phục).
* **8. Hạ Lưu Suối Nguồn:** Bắt đầu gặp *Thủy Quái Đầm Lầy* (hệ Thủy).
* **9. Rừng Trúc Sương Mù:** Quái *Rắn Nước Độc Tố* có kỹ năng gây trúng độc rút máu theo giây.
* **10. Vách Đá Cheo Leo:** Bản đồ nhiều tầng bục nhảy 2D dọc thác nước, xuất hiện *Ưng Nước Xanh*.
* **11. Chân Thác Bạc:** Bãi luyện công rộng nhất vùng 2, mật độ quái dày đặc.
* **12. Động Sau Thác *(Map rẽ nhánh)*:** Khu vực ẩn phía sau màn nước, nơi xuất hiện **Cự Giải Tinh Anh** và **Thủy Quái Chúa (Boss Cấp 2)**.

### Cụm 3: Vùng Biên Giới Cầu Đá *(Đồ Cấp 3 | 200 triệu – 1 tỷ TL | 5 Maps)*
* **13. Pháo Đài Cầu Đá *(Safe Zone – Trạm Dịch Chuyển 3)*:** Tiền đồn quân sự chặn giữ ranh giới vùng cấm.
* **14. Hẻm Núi Gió Hú:** Map dài nối pháo đài với cây cầu cổ, quái *Ưng Ma Cánh Thép* bay lượn trên các bục cao.
* **15. Đầu Cầu Cổ Đại:** Xuất hiện *Kỵ Sĩ Đá Vỡ* (giáp cao, thiên hệ Thổ).
* **16. Nhịp Cầu Gãy:** Map huyết mạch hẹp ngang, tập trung nhiều Quái Tinh Anh.
* **17. Đài Canh Gác Trung Tâm *(Map Boss)*:** Nơi trấn giữ của **Thủ Vệ Cầu Đá (Boss Cấp 3)** — bắt buộc đánh bại để mở phong ấn sang Rừng Sâu.

### Cụm 4: Vùng Rừng Sâu Cấm Địa *(Đồ Cấp 4 | 1 – 10 tỷ TL – Đột phá 1 | 6 Maps)*
* **18. Trạm Gác Rừng Sâu *(Safe Zone – Trạm Dịch Chuyển 4)*:** Trại dã chiến dựng trên các tán cây cổ thụ khổng lồ.
* **19. Rừng Rậm U Ám:** Quái *Mộc Yêu Biến Dị* ẩn mình trong tán cây, chủ động tấn công khi đến gần.
* **20. Đầm Lầy Độc Khí:** Mặt đất có các vũng độc làm chậm tốc độ chạy, xuất hiện *Báo Đen Hư Không*.
* **21. Vùng Đất Chết:** Khu vực ma khí dày đặc, quái mang thuộc tính Hỏa và Kim hỗn hợp.
* **22. Tàn Tích Đền Cổ *(Map rẽ nhánh)*:** Khu vực săn **Tinh Chất Dị Biến** để hoàn thành nghi thức Đột phá lần 1.
* **23. Lõi Rừng Cổ Thụ *(Map Boss)*:** Hang ổ của **Chúa Tể Rừng Sâu (Boss Cấp 4)**.

### Cụm 5: Thành Phố Bị Phong Tỏa *(Đồ Cấp 5 | Trên 10 tỷ TL – Đột phá 2 | 5 Maps)*
* **24. Cổng Thành Phố Trung Tâm *(Safe Zone – Trạm Dịch Chuyển 5)*:** Căn cứ cuối cùng trước khi tiến vào đô thị hoang tàn.
* **25. Khu Ngoại Ô Đổ Nát:** Các tòa nhà sập đổ, xuất hiện *Ma Nhân Bóng Tối*.
* **26. Ga Tàu Điện Ngầm Bỏ Hoang *(Map rẽ nhánh tối)*:** Không gian ngầm rộng lớn, mật độ *Hắc Long Vệ Binh (Tinh Anh)* cực cao, chuyên cày Đá Khảm.
* **27. Đại Lộ Thương Mại:** Tuyến đường rộng dẫn thẳng tới trung tâm thành phố, quái hỗn hợp đủ 5 hệ Ngũ Hành.
* **28. Quảng Trường Tháp Trung Tâm *(Map Boss Thế Giới)*:** Nơi xuất hiện **Quân Chủ Hắc Ám (Boss Thế Giới)** và chứa **Cổng Không Gian Viễn Chinh** để mở rộng bản đồ ở các bản cập nhật sau.

---

## III. CƠ CHẾ HOẠT ĐỘNG & BẢNG CHỈ SỐ QUÁI VẬT (MONSTER TABLE)

### 1. Cơ Chế AI, Hồi Sinh & Siêu Quái (Chuẩn NRO)
* **Thời gian hồi sinh (Respawn):** Quái thường **5 giây** | Quái Tinh Anh **20 giây** | Boss Khu Vực **30 phút** | Boss Thế Giới **2 giờ** (thông báo toàn kênh).
* **Tập tính (Aggro):**
  * *Quái thường:* Bị động, chỉ đánh trả khi bị tấn công.
  * *Quái Tinh Anh (To gấp 1.4x, có hào quang):* Chủ động tấn công trong tầm 250 px; HP gấp **3.5x**, Công gấp **1.5x** quái thường.
  * *Siêu Quái (Tỷ lệ 2% khi hồi sinh):* HP gấp **5x**, miễn nhiễm khống chế cứng, HP gấp 5 nên quỹ TL & TN cũng gấp 5.
* **Quy tắc tăng tiến trong cùng một cụm vùng:** Qua mỗi bản đồ con nối tiếp trong cùng cụm (ví dụ Map 3 $\rightarrow$ Map 4 $\rightarrow$ Map 5), chỉ số quái tăng **+20% đến +25%**, đồng thời Vàng và TL rơi ra tăng **+15%**.
* **Giảm TL khi vượt cấp (Level Gap Penalty):** Nhân vật quay về đánh quái ở cụm vùng thấp hơn cảnh giới hiện tại của mình sẽ bị **giảm 80% TL & TN** nhận được.

* **Cơ chế nhận TL & TN (Hào chốt 15/12):** 1 HP sát thương gây ra = 1 TL + 1 TN (chưa nhân bùa/đá). Mỗi người chỉ nhận theo phần máu quái mình đánh mất; không có thưởng cố định khi quái chết.

### 2. Quy Tắc Rơi Vàng & Phân Chia Quyền Nhặt Đồ Boss
* **Vàng rơi theo Cụm Vùng (Tỷ lệ 75% – Chống lạm phát):**
  * **Cụm 1 (Ngoại Ô):** **15 – 25 Vàng**
  * **Cụm 2 (Thác Nước):** **80 – 120 Vàng**
  * **Cụm 3 (Cầu Đá):** **350 – 500 Vàng**
  * **Cụm 4 (Rừng Sâu):** **1.400 – 2.000 Vàng**
  * **Cụm 5 (Thành Phố):** **4.500 – 6.500 Vàng**
  *(Chỉ dùng khi không có lượng riêng. Quái Tinh Anh nhân **×3** lượng Vàng; Boss nhân **×20** lượng Vàng).*
* **Phân bổ cấp Ngọc Tinh Cầu rơi theo Boss từng Cụm:**
  * Boss Cụm 1 theo bảng riêng (Gấu cấp 1, Lang cấp 1–2) | Boss Cụm 2: **Cấp 2 – 3** | Boss Cụm 3: **Cấp 4 – 5** | Boss Cụm 4: **Cấp 6 – 7** | Boss Cụm 5: **Cấp 8 – 10**.
* **Quyền nhặt đồ & Chống KS:**
  * *Quái thường / Tinh Anh:* Người gây nhiều sát thương nhất (Top 1 Damage) giữ quyền nhặt trong **15 giây**, sau đó công cộng trong **45 giây**.
  * *Boss Khu Vực / Thế Giới:* Theo [quy định chốt ngày 17/12/2026](../NGU_THON_CUM_1.md), Last Hit độc quyền nhặt toàn bộ đồ boss rơi trong 30 giây, kể cả khi gây dưới 5% HP boss. Sau đó ai cũng nhặt được. Top 1 tổng sát thương nhận riêng Rương Chiến Công vào hành trang. Người gây ít nhất 5% HP gốc và còn ở map khi boss chết nhận thưởng tham gia. Các quyền lợi cộng dồn.

### 3. Bảng Thông Số Quái Vật Tiêu Biểu Theo 5 Cụm Vùng

| Cụm Vùng & Map | Phân Loại & Tên Quái | HP Quái | Công Lực Quái | Quỹ TL & TN / con *(= HP quái, chia theo sát thương)* | Vàng Rơi *(75%)* |
| :--- | :--- | :---: | :---: | :---: | :---: |
| **Cụm 1: Ngoại Ô**<br>*(Maps 3 – 6)* | • **Bọ Cạp Đất / Sói Xám** *(Thường)*<br>• **Gấu Rừng Độc Giáp** *(Thường)*<br>• **Sói Đầu Đàn** *(Tinh Anh)*<br>• **Hắc Lang Vương** *(Boss Cấp 1)* | 350 – 600<br>900 – 1.100<br>3.200<br>18.000 | 15 – 25<br>35 – 42<br>65<br>140 | 350 – 600 TL & TN<br>900 – 1.100 TL & TN<br>3.200 TL & TN<br>18.000 TL & TN | 15 – 25 Vàng<br>20 – 30 Vàng<br>60 – 90 Vàng<br>400 – 600 Vàng |
| **Cụm 2: Thác Nước**<br>*(Maps 8 – 12)* | • **Thủy Quái Đầm Lầy** *(Thường)*<br>• **Rắn Nước Độc Tố** *(Thường)*<br>• **Cự Giải Tinh Anh** *(Tinh Anh)*<br>• **Thủy Quái Chúa** *(Boss Cấp 2)* | 12.000 – 16.000<br>22.000 – 28.000<br>80.000<br>320.000 | 420 – 550<br>750 – 900<br>1.300<br>2.400 | 12.000 – 16.000 TL & TN<br>22.000 – 28.000 TL & TN<br>80.000 TL & TN<br>320.000 TL & TN | 80 – 120 Vàng<br>100 – 140 Vàng<br>300 – 420 Vàng<br>2.000 – 2.800 Vàng |
| **Cụm 3: Cầu Đá**<br>*(Maps 14 – 17)* | • **Kỵ Sĩ Đá Vỡ** *(Thường)*<br>• **Ưng Ma Cánh Thép** *(Thường)*<br>• **Vệ Binh Cầu Đá** *(Tinh Anh)*<br>• **Thủ Vệ Cầu Đá** *(Boss Cấp 3)* | 65.000 – 80.000<br>95.000 – 115.000<br>320.000<br>1.200.000 | 2.100 – 2.500<br>3.000 – 3.500<br>4.800<br>6.500 | 65.000 – 80.000 TL & TN<br>95.000 – 115.000 TL & TN<br>320.000 TL & TN<br>1.200.000 TL & TN | 350 – 500 Vàng<br>420 – 580 Vàng<br>1.200 – 1.600 Vàng<br>8.000 – 11.000 Vàng |
| **Cụm 4: Rừng Sâu**<br>*(Maps 19 – 23)* | • **Mộc Yêu Biến Dị** *(Thường)*<br>• **Báo Đen Hư Không** *(Thường)*<br>• **Cổ Thụ Tinh Anh** *(Tinh Anh)*<br>• **Chúa Tể Rừng Sâu** *(Boss Cấp 4)* | 260.000 – 320.000<br>380.000 – 450.000<br>1.300.000<br>6.500.000 | 8.500 – 10.000<br>11.500 – 13.500<br>18.000<br>22.000 | 260.000 – 320.000 TL & TN<br>380.000 – 450.000 TL & TN<br>1.300.000 TL & TN<br>6.500.000 TL & TN | 1.400 – 2.000 Vàng<br>1.700 – 2.300 Vàng<br>4.500 – 6.000 Vàng<br>30.000 – 42.000 Vàng |
| **Cụm 5: Thành Phố**<br>*(Maps 25 – 28)* | • **Ma Nhân Bóng Tối** *(Thường)*<br>• **Kỵ Sĩ Hắc Ám** *(Thường)*<br>• **Hắc Long Vệ Binh** *(Tinh Anh)*<br>• **Quân Chủ Hắc Ám** *(Boss Thế Giới)* | 750.000 – 900.000<br>1.100.000 – 1.300.000<br>3.200.000<br>45.000.000 | 24.000 – 28.000<br>32.000 – 36.000<br>45.000<br>65.000 | 750.000 – 900.000 TL & TN<br>1.100.000 – 1.300.000 TL & TN<br>3.200.000 TL & TN<br>45.000.000 TL & TN | 4.500 – 6.500 Vàng<br>5.500 – 7.500 Vàng<br>15.000 – 20.000 Vàng<br>100.000 – 140.000 Vàng |

---

## IV. QUY TẮC TÚI ĐỒ & RƯƠNG ĐỒ CÁ NHÂN

* **Túi Đồ Cá Nhân (Mặc định: 30 ô $\rightarrow$ Tối đa: 80 ô, mở mỗi lần +5 ô):**
  * *5 lần đầu (30 $\rightarrow$ 55 ô):* Mở bằng **Vàng** (`500k` $\rightarrow$ `1M` $\rightarrow$ `2M` $\rightarrow$ `4M` $\rightarrow$ `8M Vàng`).
  * *5 lần sau (55 $\rightarrow$ 80 ô):* Mở bằng **Tinh Thạch** (`10` $\rightarrow$ `15` $\rightarrow$ `20` $\rightarrow$ `30` $\rightarrow$ `50 Tinh Thạch`).
* **Rương Đồ Tại Nhà (Mặc định: 40 ô $\rightarrow$ Tối đa: 120 ô, mở mỗi lần +10 ô):**
  * *4 lần đầu (40 $\rightarrow$ 80 ô):* Mở bằng **Vàng** (`1M` $\rightarrow$ `3M` $\rightarrow$ `7M` $\rightarrow$ `15M Vàng`).
  * *4 lần sau (80 $\rightarrow$ 120 ô):* Mở bằng **Tinh Thạch** (`15` $\rightarrow$ `25` $\rightarrow$ `40` $\rightarrow$ `60 Tinh Thạch`).
* **Quy tắc xếp chồng (Item Stacking):** Vàng không chiếm ô túi; vật phẩm tiêu hao và nguyên liệu cùng loại xếp chồng tối đa **99 cái / 1 ô**; Trang bị (5 ô đồ) và Cải Trang chiếm **1 ô / 1 món**.
