# Map ẩn công cộng và hoạt động săn trùm

> **Bản chơi đơn.** Xem [lịch và luật săn](BOSS_VA_HUYEN_THU.md), [Pet chiến đấu](LINH_THU.md) và [phạm vi đã nối với Unity](TRANG_THAI_SAN_THU.md).

Quy tắc này thay thế phòng riêng, phạt chênh cấp và boss gồng trên map ẩn. Chỉnh [HiddenMaps.json](../Assets/_Project/Data/Resources/HiddenMaps.json) trước khi vào Play.

## Điều kiện vào

**Đã áp dụng cho cổng, đổi khu và tải lưu.** Bảng dưới ghi giới hạn thông thường. Mức tối thiểu luôn có hiệu lực. Riêng trần TL có ngoại lệ theo tiến độ của từng nhân vật.

| Khu | Mã | TL thấp nhất | TL cao nhất | Tầm phát hiện | Giới hạn đuổi |
|---|---|---:|---:|---:|---:|
| Tàn Tích của mỗi làng | Map_TanTich | 1.000.000 | 20.000.000 | 4 | 7 |
| Động Sau Thác | Map_W12 | 15.000.000 | 150.000.000 | 5 | 8 |

- Xét TL hiện tại, gồm cả hai đầu mút. Dưới mức tối thiểu vẫn từ chối. Trong khoảng thì vào bình thường dù chưa nhận hay đã trả nhiệm vụ. MQ-06 vẫn mở đường tới Cụm 2. Không thu vé.
- **Vượt trần TL** chỉ được vào khi đang nhận nhiệm vụ một lần có mục tiêu chưa xong tại đúng map đó. Được ra vào nhiều lần tới khi xong phần việc trong map. Chưa nhận, đã bỏ, đã đủ mục tiêu trong map, đang chờ trả hoặc đã trả đều không được miễn. Nhiệm vụ ngày, rèn luyện và nhiệm vụ ở map khác không mở cửa. Xét riêng từng người trong đội.
- **Động Sau Thác.** Sau MQ-11, người đạt 200 triệu TL nhận MQ-12 tại Trình Khải ở Thác Bạc trước khi qua cửa Map 11 → 12. Còn thiếu bất kỳ mục tiêu nào trong 10 Cự Giải Tinh Anh, 40 Dơi Mù Hơi Nước và 1 Thủ Lĩnh Động Sau Thác thì được vượt trần 150 triệu TL. Đủ cả ba thì về Trình Khải trả nhiệm vụ và mở đường 11 → 13.
- **Tàn Tích Rêu Phong.** Sau MQ-03, nhận giấy than của Vân Chi trong ngoại truyện Khoảng Trống Trên Bệ Đá. Được vượt trần 20 triệu TL tại Tàn Tích của tuyến nhiệm vụ đến khi chà xong bản khắc. Trả tại Trạm Vân Môn.
- Xét cùng điều kiện khi qua cổng, đổi khu hoặc tiếp tục từ điểm lưu. Tải lại khi không đủ điều kiện thì về làng và giữ tiến độ. Nếu đang ở trong bãi khi vượt trần hoặc làm xong mục tiêu, vẫn được ở lại đến khi rời khu, nhận thưởng bình thường. Không đổi quyền nhặt, tỷ lệ rơi hay TL/TN.
- Khi từ chối, báo khoảng TL và lý do. Ví dụ “Bạn đã hoàn tất phần việc trong động. Hãy về gặp Trình Khải.” Nếu đủ điều kiện nhận MQ-12 nhưng chưa nhận, chỉ đường tới Trình Khải.
- Vùng an toàn 2,5 unit ở đầu map và cửa đáp, tính theo trục ngang ở mọi độ cao. Cấm đánh từ trong vùng. Quái không đứng hoặc đuổi vào vùng này.
- Một khu dùng chung lịch hồi theo tuyến, địa điểm và vị trí quái. Đổi nhân vật không đặt lại giờ hồi. Không nhân bản theo tên nhân vật. Thiết kế online có 10 khu/map, tối đa 12 người/khu. Bản chơi đơn chỉ có một người thật. Khi nối máy chủ cần cấp khu theo số người thực, quản lý đồng hồ, HP và chiến lợi phẩm trên máy chủ.

## Săn đồ hiếm

| Mỗi lần hạ | Tinh Anh | Thủ Lĩnh |
|---|---:|---:|
| Hồi sau khi hạ | 45 giây | 5 phút |
| Vàng | 100% | 100% |
| Đá cường hóa | 8% | 35% |
| Đá khảm | 3% | 15% |
| Trang bị | 1% | 8% |
| Búa Đục Lỗ | 0,3% | 3% |
| Đá Bảo Vệ | 0,05% | 0,5% |

Mỗi nhóm quay độc lập một lần. Vàng rơi trên đất dành cho người kết liễu theo thời hạn nhặt hiện có. Nếu bảng vàng gốc không cho vàng, dùng 30 cho Tinh Anh, 150 cho Thủ Lĩnh. Vật phẩm khác vào túi người kết liễu. Túi đầy sẽ báo và bỏ qua món không còn chỗ. Đá cường hóa chọn giữa ba loại, đá khảm chọn trong chín loại, trang bị chọn một trong bốn món theo hệ người nhận. Đá khảm lưu riêng và xếp chồng 99 viên trong hành trang. Không cộng chỉ số khi chỉ mang trong túi.

Cả hai hạng không gồng, không phát thưởng mốc HP. TL/TN tính đầy đủ theo sát thương thực. Đòn kết liễu xác định quyền nhặt, không xét người đứng đầu sát thương.

## Săn Boss Trùm thế giới

Áp dụng [phạm vi Cụm 1–4](BOSS_VA_HUYEN_THU.md), loại Cụm 5.

| Đợt | Giờ Việt Nam | Số trùm trên toàn thế giới |
|---|---|---:|
| Sáng | 04h00 đến trước 05h00 | 1 |
| Trưa | 12h00 đến trước 13h00 | 1 |
| Tối | 20h00 đến trước 21h00 | 1 |

- Đầu đợt, chọn đúng một địa điểm bằng giờ mở và seed cấu hình. Danh sách gồm bốn bãi chiến đấu mỗi tuyến Cụm 1 và các map chiến đấu công khai của Cụm 2–4. Loại Nhà, Làng, trạm, map an toàn và map ẩn. Tên địa điểm và khu được báo cho người chơi. Địa điểm có thể lặp lại ở đợt khác.
- Bản hiện tại dùng Thủy Quái Chúa làm trùm sự kiện. Hạ xong kết thúc lượt ngay. Trạng thái đã hạ ghi theo đợt trên máy, dùng chung cho các nhân vật. Hết giờ mà chưa hạ thì trùm rời đi, không phát thưởng. Không sinh bù khi vào map hay đổi nhân vật.
- Giữ gồng hồi ở 65% và 30% HP, miễn lĩnh vực và xét đóng góp mỗi 10% HP mất theo [hệ chiến đấu](HE_CHIEN_DAU.md). Người kết liễu nhận quyền nhặt. Các giá trị quà từng mốc chưa được chốt.
- Các mục tiêu cố định trước đây là Thủ Lĩnh, hồi sau 5 phút. Mục tiêu MQ-06 vẫn ở hang từng làng, không phụ thuộc lịch trùm. Tên và liên kết nhiệm vụ giữ nguyên.
- Mô phỏng trên máy dùng UTC+7 và lưu giờ kết liễu ở PlayerPrefs. Khi nối mạng, máy chủ cần lưu HP, đợt, khu duy nhất, người kết liễu và giờ thế giới. Chưa đồng bộ giữa các máy.

## Săn pet riêng

Áp dụng [10 chu kỳ dưới 20% ở Cụm 2–4](BOSS_VA_HUYEN_THU.md) và [chuyển khế ước cũ](LINH_THU.md). Mở Chức năng → Linh Thú để nhận, gọi, huấn luyện và Nhập Thể.

## Kiểm tra

Chạy BeastTests, PetFusionAndZoneSwitch, PetTrainingCreditsOwnerAndLearns, OriginTests, OriginPlayTests.HiddenRoomProtectsEntryAndSharesLeaderTimer, WorldHourOnlyOneAndNoSecondKill, PetHuntGrowthAwakeningAndSavedContract, MapTravelTests và AtlasPlayTests. Thử TL ngay dưới, đúng và ngay trên mỗi ngưỡng. Kiểm tra nhân vật vượt trần khi đang đánh, quyền nhận đồ, đổi nhân vật trong cùng khu và qua giờ kết thúc đợt.

### Ca kiểm tra ngoại lệ nhiệm vụ khi triển khai

| Khu và TL | Trạng thái | Kết quả |
|---|---|---|
| Động, 14.999.999 | Có cờ nhiệm vụ | Từ chối |
| Động, 15 triệu hoặc 150 triệu | Không có nhiệm vụ | Cho vào |
| Động, 150.000.001 | Không có mục tiêu hợp lệ | Từ chối |
| Động, 200 triệu hoặc cao hơn | MQ-12 còn thiếu một Dơi, đã hạ Thủ Lĩnh | Cho vào lại, kể cả tải lưu |
| Động, 200 triệu | Đã đủ 10/40/1, chưa trả | Ở lại được, rời rồi không vào lại |
| Động, 200 triệu | Đã trả hoặc bỏ MQ-12 | Từ chối |
| Tàn Tích, trên 20 triệu | Còn giấy than cần chà, sau đó đã chà | Cho vào trước khi chà, từ chối lần vào tiếp theo |
| Tàn Tích, trên 20 triệu | Chỉ đang làm MQ-12 | Từ chối |
