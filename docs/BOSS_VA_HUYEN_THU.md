# Boss Trùm và săn Huyền Thú

**Thiết kế đã chốt, chưa triển khai đầy đủ trong Unity.** Đây là nguồn chuẩn về phân khu, lịch, biến hình và quyền nhận Pet. [Linh Thú](LINH_THU.md) quy định chỉ số, chiến đấu và Nhập Thể sau khi nhận. [Map ẩn](MAP_AN.md) mô tả luật cửa TL và phần mô phỏng cũ đang chạy.

## 1. Phạm vi trên một máy chủ

| Đối tượng | Địa bàn | Số lượng và chu kỳ |
|---|---|---|
| Boss Trùm thế giới | Bãi chiến đấu công khai Cụm 1–4, gồm cả năm tuyến Cụm 1 | 1 con toàn máy chủ mỗi đợt, tối đa 60 phút |
| Huyền Thú non và Thức Tỉnh | Bãi chiến đấu công khai Cụm 2–4 | 50 vị trí dùng chung, hoạt động cả ngày |
| Thủ Lĩnh cố định | Bãi nhiệm vụ, gồm hang MQ-06 từng làng | Hồi sau 5 phút, độc lập với lịch thế giới |
| Tinh Anh và Thủ Lĩnh ẩn | Tàn Tích, Động Sau Thác | Hồi sau 45 giây và 5 phút theo [bảng đồ hiếm](MAP_AN.md) |

- Cả hai dòng sự kiện loại Nhà, Làng, trạm, vùng an toàn, map ẩn, phó bản riêng, Cụm 5 và các cụm sau. Các boss nhiệm vụ, phó bản và dòng boss tương lai có quy tắc riêng. Quân Chủ Hắc Ám ở Map 28 thuộc MQ-30, không tham gia ba đợt trùm thế giới. [Ngoại lệ cửa TL](MAP_AN.md) chỉ cho nhân vật vào làm nhiệm vụ, không mở bãi sự kiện trong map ẩn.
- Mỗi map công cộng có 10 khu, tối đa 12 người/khu, tổng sức chứa 120 người/map. Mỗi địa điểm được chọn kèm đúng một khu. Đổi khu chỉ thấy sinh vật của khu đích. Giới hạn người của phó bản riêng tính theo phó bản.
- Máy chủ giữ giờ Việt Nam (UTC+7), lịch sinh, định danh từng mạng, HP, tiến độ, khu, người kết liễu và trạng thái phát thưởng. Không tạo lại quái khi khu vắng, tải map, đổi nhân vật hoặc kết nối lại. Đồng hồ tiếp tục chạy cả khi khu trống.

## 2. Boss Trùm thế giới

| Đợt | Mở | Rời đi nếu chưa bị hạ |
|---|---|---|
| Sáng | 04:00 | 05:00 |
| Trưa | 12:00 | 13:00 |
| Tối | 20:00 | 21:00 |

Mỗi đợt chọn ngẫu nhiên một bãi và một khu hợp lệ, thông báo tên địa điểm. Có thể lặp bãi ở đợt khác. Thủy Quái Chúa là mẫu hiện có. Hạ xong đóng đợt ngay, không sinh bù. Hết giờ chưa hạ thì rời đi, không có thưởng kết liễu. Đợt này độc lập với 50 vị trí Huyền Thú.

- Theo [hệ chiến đấu](HE_CHIEN_DAU.md), boss đánh bằng 135% Công Lực, miễn Lĩnh Vực. Mốc 65% và 30% HP mỗi mốc gồng một lần trong 2,5 giây. Mất ít nhất 6,5% HP tối đa trong lúc gồng thì hủy hồi. Gồng thành công hồi 8%, giảm còn 6% nếu trúng ô 3 Thủy khi gồng. Nhiều Thủy không cộng dồn.
- [Thưởng trùm](THUONG_BOSS_CUM_1.md) xét từng mốc mất 10% HP tối đa một lần, hồi máu không phát lại. Người kết liễu có quyền nhặt. Không áp rương Top 1 của Huyền Thú cho trùm thế giới. Giá trị quà từng mốc còn chờ chốt.

## 3. Phân bố Huyền Thú

Mỗi vị trí trong 50 vị trí ở đúng một trạng thái **non → thức tỉnh → chờ sinh lại**, hoặc **non → chờ sinh lại** khi bị giết sớm. Vị trí chưa có bãi hợp lệ để trống. Không tạo thêm thú non để bù ngay khi một con biến hình.

1. Chọn ngẫu nhiên map còn chỗ rồi chọn khu còn trống trong 10 khu. Toàn map có 0–2 con, mỗi khu tối đa 1 con, tính cả hai dạng. Một số map có thể không có con nào. Không đặt sát cổng, trên dốc hay trong vùng an toàn.
2. Mỗi lần sinh mới quay độc lập 25% mỗi loài. Chỉ đổi dạng khi thức tỉnh, giữ nguyên loài, bãi và khu. Bạch Hổ săn Pet có định danh riêng với mục tiêu nhiệm vụ.
3. Khi chết ở bất kỳ dạng nào hoặc hết hạn thức tỉnh, giải phóng bãi và chờ đủ 5 phút. Chọn địa điểm khác ngẫu nhiên, ưu tiên map khác nếu còn hợp lệ. Xóa tiến độ cũ. Nếu hết bãi thì chờ chỗ, không vượt giới hạn.
4. Với N map hợp lệ, số con đang sống tối đa là min(50, 2 × N) khi đủ khu và bãi. Cần ít nhất 25 map để có thể đạt 50. Không bắt buộc lấp đầy từng map.

### Chỉ số nền dự kiến để thử cân bằng

| Loài | HP non | Công non | Giáp non | HP thức tỉnh | Công thức tỉnh | Giáp thức tỉnh |
|---|---:|---:|---:|---:|---:|---:|
| Thanh Long | 1.000.000 | 800 | 300 | 12.000.000 | 12.000 | 1.500 |
| Bạch Hổ | 900.000 | 1.000 | 250 | 10.000.000 | 15.000 | 1.200 |
| Huyền Quy | 1.500.000 | 600 | 500 | 18.000.000 | 9.000 | 2.500 |
| Phượng Hoàng | 950.000 | 750 | 280 | 11.000.000 | 11.000 | 1.400 |

## 4. Thức tỉnh thủ công, cả ngày

- Thú non sinh đầy máu, sẵn sàng tính lượt. Mỗi con có bộ đếm chung cho mọi người. Hiện HP, tiến độ 0/10 đến 10/10 và trạng thái đang hồi. Tự đánh và Pet không tự chọn thú non nếu chủ chưa khóa nó.
- **Xét chết trước.** Nếu đòn đánh làm HP về 0, kể cả đòn thứ mười, thú chết, mất tiến độ, không có Pet, đồ, vàng, TL hay TN. Đánh hoặc nuôi hồi dạng non cũng không cho TL/TN.
- Chỉ ghi một lượt khi HP từ ít nhất 20% xuống **dưới 20% và còn sống**, trong lúc sẵn sàng. Khóa lượt cho tới khi HP đã hồi **từ 90% trở lên**. Tính trên HP thật trước làm tròn hiển thị. Đánh nhiều lần dưới ngưỡng không tăng bộ đếm.
- Lượt 1–9, sau 1 giây thú ngừng đánh, thu mình và hồi 10% HP tối đa mỗi giây tới đầy. Vẫn nhận sát thương, bị đánh không ngắt hồi và không khởi động thêm luồng hồi song song. Đạt 90% mở lại điều kiện ngay cả khi chưa đầy.
- Lượt 10 hợp lệ lập tức dừng hồi dạng non và biến hình tại chỗ, đầy HP theo bảng dạng mới, dẫn theo linh thú nhỏ cùng loài, chủ động tấn công và dùng kỹ năng đặc trưng. Không chờ 5 phút để biến hình. Từ đây áp dụng quy tắc gồng của boss trong [hệ chiến đấu](HE_CHIEN_DAU.md).

## 5. Thức tỉnh tự nhiên và thời hạn săn

- Từ **23:00 đến trước 01:00** hôm sau, mỗi đợt chọn ngẫu nhiên tối đa 2 thú non khác nhau đang sống trên toàn máy chủ. Các đợt là 23:00, 23:15, 23:30, 23:45, 00:00, 00:15, 00:30, 00:45. Tối đa 16 lượt tự nhiên mỗi đêm. Thiếu thú thì chỉ chuyển số đang có.
- Có thể chọn cả con đang tích lượt. Bỏ qua điều kiện 10 lượt, giữ loài và vị trí, chuyển sang cùng trạng thái thức tỉnh như cách thủ công. Không sinh con mới. Nếu hai cách cùng kích hoạt, chỉ chuyển một lần. Thủ công vẫn hoạt động trong khung đêm.
- Thông báo chung “Linh khí thiên địa biến động, một số Huyền Thú đã thức tỉnh tại nhân gian!” Không chỉ map hay khu.
- **Cả hai cách đều có hạn 30 phút kể từ lúc biến hình**, kể cả khi đang giao chiến. Qua 01:00 chỉ dừng chọn mới. Hết hạn thì biến mất, không thưởng, chờ 5 phút sinh thú non mới ở chỗ khác. Ví dụ biến hình 00:45, hết hạn 01:15, sớm nhất 01:20 mới sinh lại. Nếu bị giết lúc 00:50 thì hồi từ 00:55, không còn lượt hồi lúc 01:20.

## 6. Quyền thưởng

- Chỉ người kết liễu dạng Thức Tỉnh nhận quyền nhận Pet cùng loài, bảo đảm 100%, không yêu cầu 1% sát thương, không chuyển cho người đánh trước, không chia cho đội. Người nuôi 10 lượt không giữ quyền ưu tiên. Đòn Pet tính cho chủ. Xem [xem trước và thay Pet](LINH_THU.md).
- Giữ thưởng phụ của bảng mở rộng cho riêng cuộc săn Thức Tỉnh. Chỉ xét sát thương dạng này. Top 1 nhận Rương Huyết Thú gồm vàng, Đá Khảm, Đá Bảo Vệ, thức ăn, 3–5 Linh Cốt Thú và 20% cơ hội có trang bị Pet. Người góp ít nhất 5% HP tối đa và còn tại bãi lúc hạ nhận Gói Chiến Công gồm vàng, Đá Cường Hóa, thức ăn, 1–2 Linh Cốt và 5% cơ hội có trang bị Pet. Không gói nào cho Pet hay mảnh ghép Pet.
- Phân biệt Rương Linh Thú khi từ chối thay Pet với Rương Huyết Thú của Top 1. Thành phần rương từ chối chưa chốt.

## 7. Nghiệm thu khi triển khai

| Tình huống | Kết quả cần đạt |
|---|---|
| 100% → 20% → 19% → 5% | Lần lượt 0, 1, 1 lượt |
| Đã có 1 lượt, hồi 89% rồi xuống 19%, sau đó hồi 90% rồi xuống 19% | Vẫn 1 rồi lên 2 |
| 9/10, đủ điều kiện rồi trúng đòn xuống 0 hoặc còn 1 HP | Chết trắng hoặc biến hình ngay, chỉ một kết quả |
| Hai người đổi khu, cùng đánh, Pet kết liễu | Tiến độ theo con, đúng một chủ nhận quyền, không phát trùng |
| 24 map hợp lệ, 50 vị trí | Tối đa 48 con, không khu nào có hai con |
| Khu trống qua nửa đêm, hết hạn trùng lúc tải lại map | Đúng 8 đợt, mỗi con chỉ có một đồng hồ hồi sinh |
| Trùm chết 04:01, người khác vào 04:02 | Không sinh lại tới đợt 12:00, không ảnh hưởng Huyền Thú |
