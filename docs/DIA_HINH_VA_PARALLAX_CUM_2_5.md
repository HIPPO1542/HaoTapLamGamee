# BỐ CỤC ĐỊA HÌNH, CỬA NỐI & PARALLAX CỤM 2 – CỤM 5 (MAP 7 – 28)
## Ma Pháp Huyễn Giới 2D — Quy chuẩn kỹ thuật cho dựng Scene sau Cụm 1

> **Kế thừa từ Cụm 1 ([DIA_HINH_VA_QUAI_CUM_1.md](DIA_HINH_VA_QUAI_CUM_1.md)):**
> - Đơn vị pixel art `32 px = 1 unit`. Độ dốc mặt đất đi bộ chính tối đa **1:2 (~26,6°)** để giữ nhân vật bước mượt; vách đứng và bục cao phục vụ nhảy/bay (`W/Space`) và tự bay vượt vách.
> - **8 lớp nền chuẩn (`Giai đoạn 3`):** `L1` (Bầu trời/Vòm hang, factor 1.0) → `L2` (Núi/Đô thị cực xa, 0.85) → `L2.5` (Công trình/Rừng mờ, 0.7) → `L3` (Cảnh trung, 0.5) → `L4` (Tán cây/Cột tiền cảnh xa, 0.3) → `L5` (Cảnh gần sau lưng đất, 0.15) → `L6` (Mặt đất & Vật gắn đất = `0`, KHÔNG gắn `ParallaxLayer`) → `FX` (Sương, bụi, tro, mưa, tia sáng).

---

## CỤM 2 · THUNG LŨNG THÁC NƯỚC *(Map 7 – 12 · Chủ đề: Đá rêu, Sương ẩm, Bùn đen ô nhiễm)*

- **Bảng màu & FX chung:** Xanh rêu tối pha xám ẩm, vũng bùn đen sủi bọt ở vùng thấp; `FX` sương mù thác nước & bụi hơi ẩm.

| Map | Mặt cắt địa hình & Tầng chơi | Cửa nối & Lối tắt | Vị trí Quái Đất / Quái Bay |
|---|---|---|---|
| **Map 7 · Thị Trấn Thác Bạc** *(An toàn)* | Thị trấn bậc thang ôm sườn núi; Trạm Bơm Chuông Thứ Sáu đặt ở gò giữa, chợ & lò rèn ở tầng dưới. | • Trái: Về Đường Mòn của tuyến vừa rời.<br>• Phải: Ra Map 8 (Hạ Lưu).<br>• Cổng phụ: **Triệu An** mở *Hầm Ngục Liên Tầng* & *Vườn Linh Thảo Cổ*. | Không có quái. |
| **Map 8 · Hạ Lưu Suối Nguồn** | Hai bờ suối thấp nối nhau qua 2 cầu gỗ gãy nhẹ; vùng giữa trũng ngập bùn đen (làm chậm nhẹ 10% nếu lội đáy). | • Trái: Về Map 7.<br>• Phải: Sang Map 9. | **Thủy Quái Đầm Lầy** tuần tra bờ suối; **Chuồn Chuồn Bùn Đen** bay dọc mặt nước & trên đầu cầu. |
| **Map 9 · Rừng Trúc Sương Mù** | 2 tầng chơi: đường đất sình lầy bên dưới + hệ thống **giàn trúc ngang trên cao** (bay/nhảy lên để né sương độc đáy rừng). | • Trái: Về Map 8.<br>• Phải: Sang Map 10.<br>• Lối bay cao: Đi thẳng lên đài trên Map 10. | **Rắn Nước Độc Tố** ở tầng đất; **Muỗi Khí Độc Khổng Lồ** lơ lửng giữa tầng giàn trúc. |
| **Map 10 · Vách Đá Cheo Leo** | Địa hình **leo tầng dọc 4 bậc vách** bên cạnh thác đổ trắng xóa; có bục đá trơn trượt hẹp & 2 van nước nhiệm vụ `TD-01` ở hai đầu cao nhất. | • Trái/Dưới: Về Map 9.<br>• Phải/Trên: Sang Map 11.<br>• Đường tắt bay: Xuống nhanh về Map 8. | **Kỳ Nhông Bám Thác** canh trên các bậc đá; **Ưng Nước Xanh** bay tuần tra khoảng không giữa các tầng nhảy. |
| **Map 11 · Chân Thác Bạc** | Bãi bằng rộng nhất Cụm 2 (3 đoạn đất phẳng + 2 gò đá thấp) để tổ đội đứng farm liên tục; phía sau màn thác là cửa ẩn. | • Trái: Về Map 10.<br>• Sau màn nước: Vào Map 12 theo [cửa TL và ngoại lệ MQ-12](MAP_AN.md).<br>• Phải (đủ `MQ-12`): Tới Map 13. | **Ếch Sủi Bọt Đen** đông ở bãi bằng; **Hải Âu Sương Mù** bay vòng trên mặt hồ. |
| **Map 12 · Động Sau Thác** *(Map ẩn)* | Hang đá trũng tối sau màn thác; hành lang dốc vào sảnh hồ ngầm rộng có 2 bệ đá hai bên để né sóng độc. | • Trái: Ra Map 11. | **Dơi Mù Hơi Nước** bay trần hang; **Cự Giải Tinh Anh** giữ hành lang; **Thủ Lĩnh Động Sau Thác** ở sảnh chính. |

---

## CỤM 3 · BIÊN GIỚI CẦU ĐÁ *(Map 13 – 17 · Chủ đề: Đá xám chiến trường, Gió hú, Xác giáp hóa thạch)*

- **Bảng màu & FX chung:** Xám đá sa thạch, bầu trời chiều tím u ám, cờ rách bay ngược chiều gió; `FX` bụi đá & gió quét ngang.

| Map | Mặt cắt địa hình & Tầng chơi | Cửa nối & Lối tắt | Vị trí Quái Đất / Quái Bay |
|---|---|---|---|
| **Map 13 · Pháo Đài Cầu Đá** *(An toàn)* | Thành lũy đá cao 2 tầng có tháp canh của Mạnh Cương, sân **Kết Giới Luyện Ngục (Võ Đài)** ở phía tây và Trại Chiến Đoàn của Lục Chấn. | • Trái: Về Map 11.<br>• Phải: Ra Map 14.<br>• Cổng phụ: Sảnh Võ Đài & Cửa Phó Bản Bang Riêng. | Không có quái. |
| **Map 14 · Hẻm Núi Gió Hú** | Hẻm núi hẹp kéo dài, có **luồng gió ngược** theo nhịp thổi đẩy nhẹ về sau khi đang bay nếu không giữ phím. | • Trái: Về Map 13.<br>• Phải: Sang Map 15. | **Chó Săn Đá Vụn** chạy ở đáy hẻm; **Ưng Ma Cánh Thép** bay dọc hai vách núi cao. |
| **Map 15 · Đầu Cầu Cổ Đại** | Bến đầu cây cầu khổng lồ với 2 cột trụ đồ sộ và đống giáp đá vỡ xếp tầng. | • Trái: Về Map 14.<br>• Phải: Sang Map 16. | **Kỵ Sĩ Đá Vỡ** đứng dày trên mặt cầu; **Hồn Cờ Rách** bay quanh đỉnh 2 cột trụ. |
| **Map 16 · Nhịp Cầu Gãy** | Cầu đứt đoạn thành **5 nhịp đá tách rời qua vực thẳm** (rơi xuống vực tự kéo về đầu nhịp mất 5% HP hiện tại, không chết oan); bắt buộc dùng nhảy + bay hoặc Ô 3 lướt qua. | • Trái: Về Map 15.<br>• Phải: Lên Map 17. | **Vệ Binh Cầu Đá (Tinh Anh)** trấn giữ các nhịp cầu lớn; **Kền Kền Giáp Rỉ** bay rình ngay trên khoảng trống giữa các nhịp cầu. |
| **Map 17 · Đài Canh Gác Trung Tâm** *(Boss)* | Sân tròn bằng phẳng trên đỉnh tháp cầu, có 2 đài phụ hai bên trái/phải đặt tượng pháo thủ và cổng phong ấn lớn dẫn vào Rừng Sâu. | • Trái: Về Map 16.<br>• Phải (hạ Boss + 1 tỷ TL): Mở Map 18. | **Pháo Thủ Tượng Cổ** trên 2 bục cao; **Thủ Vệ Cầu Đá** trấn giữa sân. |

---

## CỤM 4 · RỪNG SÂU CẤM ĐỊA & 4 VÙNG DỊ THƯỜNG *(Map 18 – 23 · Chủ đề: Cổ thụ khổng lồ, Sương độc tím xanh, Kén trinh sát)*

- **Bảng màu & FX chung:** Xanh đen mục nát, ánh sáng tím ma khí xuyên qua tán cây; `FX` phấn độc rơi từ trên cao & đom đóm dị thường.

| Map | Mặt cắt địa hình & Tầng chơi | Cửa nối & Lối tắt | Vị trí Quái Đất / Quái Bay |
|---|---|---|---|
| **Map 18 · Trạm Gác Rừng Sâu** *(An toàn)* | Làng chòi gỗ treo trên **tán cổ thụ tầng cao**, nối với nhau bằng cầu treo; bên dưới là biển sương độc. | • Trái: Về Map 17.<br>• Xuống dưới/Phải: Ra Map 19.<br>• Lối phụ: Gặp **4 Đạo Sư Ẩn Cư** mở đường sang 4 Tiểu Vùng Dị Thường. | Không có quái. |
| **Map 19 · Rừng Rậm U Ám** | 2 tầng: đất rừng nhiều rễ cây ngoằn ngoèo + tầng cành cây cao treo đầy kén trinh sát. | • Trái/Trên: Về Map 18.<br>• Phải: Sang Map 20. | **Mộc Yêu Biến Dị** ẩn giữa rễ tầng đất; **Bướm Phấn Tử Thi** bay quanh tầng kén trên cao. |
| **Map 20 · Đầm Lầy Độc Khí** | Đất sình lầy có các vũng độc xanh sẫm xen kẽ mô đất khô cao để đứng tránh độc. | • Trái: Về Map 19.<br>• Phải: Sang Map 21. | **Báo Đen Hư Không** rình trên các mô đất; **Quạ Mù Sương Độc** bay trên tầng sương. |
| **Map 21 · Vùng Đất Chết** | Bãi đất cháy đen, đá nham thạch nứt đỏ và các bậc tế đàn đổ nát của phe Hàn Mặc. | • Trái: Về Map 20.<br>• Phải: Sang Map 22.<br>• Khe nứt: Đường tắt sang Map 23 (chỉ mở sau khi hạ Boss Map 23 lần đầu). | **Chiến Binh Than Cháy** ở tầng thấp; **Tín Đồ Hiến Tế** trên bậc tế đàn; **Dơi Tro Tàn** bay khắp bầu trời. |
| **Map 22 · Tàn Tích Đền Cổ** | Sân đền đổ nát nhiều cột gãy, mật độ **Cổ Thụ Tinh Anh** cao; chứa 4 cổng phụ vào **4 Tiểu Vùng Dị Thường**. | • Trái: Về Map 21.<br>• Phải: Vào Map 23.<br>• 4 Cổng rẽ: **Lôi Trì / Hẻm Phong Bạo / Khe Vực Ám Ảnh / Tế Đàn Khế Ước Cổ**. | **Cổ Thụ Tinh Anh** + quái vùng Đất/Bay bảo vệ từng cổng dị thường. |
| **Map 23 · Lõi Rừng Cổ Thụ** *(Boss)* | Khoang rỗng khổng lồ bên trong gốc cây mẹ ngàn năm; 2 bên vách có 4 kén sinh khí cần đánh phá trong trận Boss. | • Trái: Về Map 22.<br>• Phải (hạ Boss + 10 tỷ TL): Mở Map 24. | **Rễ Thần Ký Sinh** hai bên; **Chúa Tể Rừng Sâu** ở giữa lõi. |
| **4 Tiểu Vùng Dị Thường** *(Bản đồ con 1 màn hình rộng)* | • *Lôi Trì:* Ao nước dẫn điện có trụ đồng thu sét.<br>• *Hẻm Phong Bạo:* Bục đá lơ lửng trong gió xoáy.<br>• *Khe Vực Ám Ảnh:* Hầm tối có 3 ngọn đuốc dẫn sáng.<br>• *Tế Đàn Khế Ước Cổ:* Bậc thang xương thú. | Vào từ Map 18 hoặc Map 22 theo nhánh nhiệm vụ Dị Biến. | Đủ bộ quái Đất + quái Bay + **Boss Vùng** tương ứng trong [QUAI_VAT_TOAN_GAME.md](QUAI_VAT_TOAN_GAME.md). |

---

## CỤM 5 · THÀNH PHỐ BỊ PHONG TỎA & 3 ĐIỂM QUY TẮC *(Map 24 – 28 · Chủ đề: Đô thị ma pháp hoang tàn trăm năm)*

- **Bảng màu & FX chung:** Xám bê tông phủ rêu đen, đèn đường ma thạch nhấp nháy xanh/đỏ, đường ray rỉ sét; `FX` tro bụi & tia nứt không gian tím.

| Map | Mặt cắt địa hình & Tầng chơi | Cửa nối & Lối tắt | Vị trí Quái Đất / Quái Bay |
|---|---|---|---|
| **Map 24 · Cổng Thành Phố Trung Tâm** *(An toàn)* | Cửa thành thép khổng lồ đã nứt đôi, bên trong là tiền đồn dã chiến của A Thất và đường dẫn xuống hầm ga. | • Trái: Về Map 23.<br>• Phải: Ra Map 25.<br>• Cầu thang xuống: Tới lối an toàn dẫn Map 26. | Không có quái. |
| **Map 25 · Khu Ngoại Ô Đổ Nát** | Tòa nhà gãy đôi tạo thành **các tầng sàn bê tông nghiêng (2–3 tầng)** cho phép leo từ mặt đường lên nóc nhà. | • Trái: Về Map 24.<br>• Phải: Sang Map 27.<br>• Hầm cầu thang: Xuống Map 26. | **Ma Nhân Bóng Tối** tuần tra mặt đường & tầng 1; **Thiên Sứ Gãy Cánh Đá** bay quanh tầng nóc. |
| **Map 26 · Ga Tàu Điện Ngầm Bỏ Hoang** *(Nhánh tối)* | Không gian ngầm rộng 2 tầng: đường ray dưới (nhiều toa tàu bỏ hoang làm bục nhảy) và sảnh chờ trên; góc trái có **Tiểu Kết Giới** của Cố Vân (vùng an toàn nhỏ). | • Lên trên: Về Map 24 / Map 25.<br>• Cửa ẩn phải: Tới **Khoang Dịch Chuyển Ga Ngầm** *(Điểm Quy Tắc Không Gian)*. | **Cỗ Máy Tàu Ngầm Điên** chạy dọc đường ray; **Oán Linh Hành Khách** bay xuyên toa tàu; **Hắc Long Vệ Binh (Tinh Anh)** gác sảnh chính. |
| **Map 27 · Đại Lộ Thương Mại** | Đường phố rộng dài 3 đoạn bằng phẳng xen kẽ ô tô/xe kéo ma thạch hỏng, hai bên có bảng hiệu ma pháp treo cao. | • Trái: Về Map 25.<br>• Phải: Vào Map 28.<br>• Rẽ lên tháp/đài: Tới **Tháp Chuông Đô Thị** *(Tâm Linh)* & **Đài Kính Vỡ** *(Quang)*. | **Kỵ Sĩ Hắc Ám** (đủ 5 hệ) đông ở mặt đại lộ; **Đèn Lồng Hồn Đô Thị** bay dọc hàng đèn cao. |
| **Map 28 · Quảng Trường Tháp Trung Tâm** *(Boss cốt truyện Cụm 5)* | Quảng trường cực rộng hình đối xứng: **5 Trụ Ngũ Hành** dựng quanh rìa, chính giữa là nền Tháp đổ và **Cổng Không Gian Viễn Chinh** lơ lửng phía sau. | • Trái: Về Map 27.<br>• Giữa sân (sau `MQ-30`): **Cổng Không Gian Viễn Chinh** (mở rộng tương lai). | **Quân Chủ Hắc Ám · Vực Chủ Vô Diện** (Pha 1 mặt đất, Pha 2 bay lên trung tâm sân mở Hắc Vực). |
