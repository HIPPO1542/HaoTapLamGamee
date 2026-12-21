# Tiếng chuông thứ sáu
## Năm làng khởi đầu và Cụm 1 của Ma Pháp Huyễn Giới 2D

**Cập nhật 18/12/2026.** Đọc cùng [quy tắc triển khai Cụm 1](CUM_1.md) về tiến trình, khu và các thông số thử.

**Cụm 1 có năm tuyến riêng, chưa mở tổ đội.** Người chơi ở cùng tuyến, cùng bản đồ và cùng khu có thể thấy nhau, trò chuyện, cùng đánh quái và boss. Ai tham gia thì tự nhận tiến độ. Từ Cụm 2 mới mở mời đội, chia sẻ mục tiêu theo đội và phối hợp kỹ năng trong đội. Các quy tắc nhiều người thuộc thiết kế online.

### 1. Năm tuyến khởi đầu và một trạm trung chuyển

Mỗi làng có trọn một Cụm 1 gồm Nhà cá nhân, làng và năm bản đồ dã ngoại. Tổng cộng **35 địa điểm theo tuyến**. **Trạm Vân Môn** là điểm trung chuyển thứ 36, mở sau khi trả MQ-02. Cổng bên phải Đường Mòn của cả năm tuyến chỉ mở sau khi trả MQ-06 tại quê nhà. Qua cổng là **Thị Trấn Thác Bạc**, điểm đến chung đầu Cụm 2.

```text
  Trạm Vân Môn ↔ bến của năm làng sau MQ-02

  Kim    · Kim Vân    ↔ 5 bản đồ Kim Vân    ─┐
  Mộc    · Thanh Diệp ↔ 5 bản đồ Thanh Diệp ─┤
  Thủy   · Bích Hải   ↔ 5 bản đồ Bích Hải   ─┼─ MQ-06 → Thác Bạc
  Hỏa    · Xích Viêm  ↔ 5 bản đồ Xích Viêm  ─┤
  Thổ    · Huyền Sơn  ↔ 5 bản đồ Huyền Sơn  ─┘

  Đường đi bên trong mỗi tuyến

 Nhà ───────────── Làng Tiền Tiêu
  ╰── vườn sau ──╮           │
                 Cánh Đồng Cỏ Hoang ══ đường bay ══╗
                             │                      ║
                          Bìa Rừng ───────── Đường Mòn Đá Cuội ── cổng MQ-06
                         ╱       ╲                ╱
                 gốc cây ẩn       Hang Sói Hoang ╯ khe nứt
                       ╲          ╱
                      Tàn Tích Rêu Phong
```

**Nhịp mở đầu.** Xuất hiện gần Trưởng làng, tìm vật chứng, gặp Đạo Sư, đánh mộc nhân rồi về Nhà hái Linh Thảo. Trong 3–5 phút đầu chỉ cần học cách đánh, chọn mục tiêu và hồi phục. Sau chuyến đi săn đầu tiên mới giới thiệu trạm. Khi chọn “Về nhà” sau khi chết, trở về Nhà ở quê mình, đầy HP/KI và giữ TL/TN.

**Tên trên HUD** ghép loại bản đồ với tên vùng, ví dụ Cánh Đồng Bích Hải. Hang mang tên boss địa phương, như Động Giao Long ở Bích Hải. Xem [địa hình, cửa ẩn, quái và boss của năm tuyến](DIA_HINH_VA_QUAI_CUM_1.md) để tra bố cục đang chơi và tên hiển thị cho từng nhiệm vụ. Sơ đồ và bảng dưới mô tả các điểm nối, tên mẫu cân bằng và nội dung nhiệm vụ dự kiến. Các làng không có rương vàng hay quái. Ở Cánh Đồng, Đường Mòn, hang và Tàn Tích, mỗi rương vàng đặt sẵn đã được thay bằng một quái thường của tuyến. Hồi sinh boss theo tuyến, map và khu. Tại Thác Bạc, cửa trái đưa người chơi về Đường Mòn của tuyến vừa rời.

| Địa điểm hiện có | Bố trí và công dụng | Điều người chơi làm tại đây |
|---|---|---|
| 01 · Nhà · Map_Nha | Giữ cây Linh Thảo bên trái, nhà giữa gò, rương và giếng bên phải. Treo cờ quê cạnh cửa. | Thu hoạch lần đầu, cất đồ. Đi phải tới Tiền Tiêu hoặc lối vườn sau tới Cánh Đồng. |
| 02 · Làng Tiền Tiêu · Map_Lang | Năm mặt cắt địa hình riêng. Xem bảng đường đi ở mục 3. | Sân mộc nhân cạnh Đạo Sư, manh mối tại công trình đặc trưng của từng làng. Cổng phải ra Cánh Đồng của làng đó. Cửa Nhà ở làng khách có biển chỉ trạm về quê. |
| 03 · Cánh Đồng Cỏ Hoang · Map_CanhDong | Đặt cọc khảo sát cạnh ao, xe cứu thương trước hang đất. Bọ Cạp Đất ở đường thấp, Sói Non trên gò và bệ. | Tự chọn mục tiêu và thử đánh ở hai độ cao. Lối vườn về Nhà riêng, lối làng về làng vừa đi ra (mặc định quê nhà), đường phải đi Bìa Rừng, đường bay lên Đường Mòn. |
| 04 · Bìa Rừng · Map_BiaRung | Giữ cây cổ thụ, cửa hang và thềm đá. Bố trí trạm kiểm lâm trước cây, ngoài tầm quái. | Lấy nanh Sói Xám Mắt Đỏ, quan sát Gấu Rừng Độc Giáp. Rẽ vào Hang Sói, đi phải lên Đường Mòn hoặc khám phá lối ẩn ở gốc cây. |
| 05 · Đường Mòn Đá Cuội · Map_DuongMon | Đỉnh núi đặt cọc dẫn chuông, dưới hầm đặt van nước. Giữ hai tuyến trên và dưới. | Sửa đường tiếp tế, ghép chứng cứ. Đường bay về Cánh Đồng, khe nứt xuống Hang Sói, cổng phải dẫn sang Thị Trấn Thác Bạc khi đủ điều kiện. |
| 06 · Hang Sói Hoang · Map_HangSoi | Từ cửa cao xuống sảnh Hắc Lang Vương. Trước sảnh có bia đọc dấu chân. | Sói Đầu Đàn giữ lối. Trận cuối chương diễn ra tại đây. Có đường về Bìa Rừng, lối sang Đường Mòn và đường bí mật sau tảng đá sang Tàn Tích. |
| Ẩn · Tàn Tích Rêu Phong · Map_TanTich | Giữ sân trũng của Gấu Cổ Thụ, bệ cao và hầm mộ. Bia ký nằm ngoài tầm đánh của boss. | Giải bí mật người dựng phong ấn, mở ngoại truyện và trang trí Nhà. Có thể bỏ qua mà vẫn sang Cụm 2. |

Đường tắt giúp di chuyển và khám phá. Qua lối bay hoặc khe nứt sớm vẫn phải hoàn thành điều kiện mở Thác Bạc. Không đưa điểm giao nhiệm vụ bắt buộc lên vị trí chỉ bay tới được khi người mới đã cạn KI.

### 2. Cốt truyện cập nhật

**Lời mở đầu**

> Mỗi chiều, năm làng cùng đánh chuông. Người ở xa nghe năm tiếng nối nhau, biết rằng đêm nay đường về nhà vẫn còn sáng.
>
> Chiều nay, sau tiếng chuông cuối cùng, dưới lòng đất vang lên một tiếng thứ sáu.
>
> Ngoài đồng, bầy sói quay đầu về phía làng. Trên tay con, dấu ấn vừa thức tỉnh nóng ran.

**Sự thật người viết cần biết.** Hàng trăm năm trước, năm làng cùng phong ấn Quân Chủ Hắc Ám dưới nền Ngũ Hành Thành. Họ dựng năm tháp để thay phiên đưa sức mạnh từ làng này sang làng kế tiếp. Kim làm chuông, Thủy truyền âm theo nước, Mộc lọc ma khí, Hỏa nung sạch cặn, Thổ giữ đường dẫn trong lòng núi. Mỗi làng giữ một phần bản vẽ để có thể sửa cho hàng xóm khi thiên tai chia cắt đường về.

Sau nhiều thế hệ, các làng chỉ còn nhớ phần việc của mình. Một đội khai quật đã mang một quả chuông bị niêm kín khỏi Tàn Tích. Khi họ gắn nó lên đường nước dẫn về Thác Bạc, nó bắt đầu hút sức mạnh của cả năm tháp. Hắc Lang Vương bị nhiễm ma khí khi cắn đứt đường dẫn để bảo vệ đàn con. Chi tiết đầu tiên tố giác điều này là vết răng trên ống đồng nằm **ở phía trong** cửa hang.

| Hồi | Mạch truyện | Điều người chơi trực tiếp chứng kiến |
|---|---|---|
| I · Tiếng chuông thứ sáu | Năm làng lần lượt đổ lỗi cho nhau. Người chơi nhận ra các sự cố đều xảy ra vào cùng một khắc. | Ghép ghi chép của quê với bốn thư gửi tới trạm, cứu đường tiếp tế, đánh Hắc Lang Vương. Trên cổ nó mắc một thẻ đồng mang dấu đoàn khảo sát Thác Bạc. |
| II · Dòng nước chảy ngược | Tại Thác Bạc, đoàn khảo sát dùng quả chuông để cấp nước cho dân sau một mùa hạn. Tháo ngay sẽ khiến cả thị trấn khát. | Người chơi dựng đường nước thay thế, rồi lần theo những chuyến Tinh Chất bị chuyển qua vùng Cầu. |
| III · Người mang hai dấu ấn | Trong Rừng Sâu, các pháp sư tranh nhau dùng Tinh Chất biến đổi. Đội khai quật đã chia rẽ. | Đột phá lần 1 theo điều kiện cũ. Dị Biến giúp truy dấu kẻ đang dùng chuông để gọi thứ bên dưới thành. |
| IV · Đêm thành mở cửa | Trở lại Ngũ Hành Thành đã hoang tàn, phát hiện người giữ chuông cuối cùng vẫn duy trì kết giới quanh khu dân cư còn sống. | Sau đột phá lần 2, dùng Lĩnh Vực bảo vệ các điểm nối, đối đầu Quân Chủ Hắc Ám tại tháp trung tâm. Năm làng cùng gióng chuông lần cuối. |

**Đoạn kết Cụm 1.** Sau khi hạ Hắc Lang Vương, âm thanh tắt. Một Sói Non lôi mẩu ống đồng tới chân người chơi. Đạo Sư mở bản đồ, đặt mẩu ống lên dấu khuyết rồi nói “Nó đã cắn đứt đường dẫn. Vậy ai vừa nối nó lại?” Nước trong khe đá lập tức chảy ngược lên núi. Máy quay hướng về cổng Thác Bạc.

### 3. Trạm Vân Môn và luật chơi chung

**Từ làng lên trạm.** Vị trí ngang theo từng bản đồ trong [VillageLayout](../Assets/_Project/Scripts/World/VillageLayout.cs). Độ cao được tính theo mặt đường. Đi về bên trái để về Nhà và bên phải để ra đồng. Riêng ở Xích Viêm, người mới lần theo lò gốm về phía tây để gặp Đạo Sư.

| Làng | Thợ rèn | Tiệm | Bến | Người coi bến | Trưởng làng | Đạo Sư | Đường đi |
|---|---:|---:|---:|---:|---:|---:|---|
| Kim Vân | −4,4 | 3,4 | 9 | 13 | 19 | 33,6 | Leo đường lát đá lên lầu chuông, qua cầu dây tới võ đường. |
| Thanh Diệp | 4 | −5 | 26 | 22 | 11 | 33,6 | Từ tiệm thuốc trên đồi xuống suối, qua cổ thụ, bến và vườn ươm. |
| Bích Hải | 13 | 4 | −5 | −1 | 18 | 33 | Thuyền ở đầu tây, cầu cảng chạy qua chợ cá tới guồng nước. |
| Xích Viêm | 7 | 35 | 25 | 29 | 20 | 0 | Sân võ phía tây, lò gốm trong lòng chảo, bến trên vành núi phía đông. |
| Huyền Sơn | 22 | 0 | −6 | −2,6 | 7 | 32,8 | Qua cổng thành, cầu vòm và lò rèn rồi lên tháp canh. |

Ở mỗi làng, người của Thương Hội kiêm coi bến. Trước MQ-02 họ cho xem đường đi và giải thích vì sao tàu đang nằm bến. Sau MQ-02 mở cả năm tuyến miễn phí, vĩnh viễn.

**Trên trạm.** Bước khỏi thuyền mây bên trái, gặp trạm trưởng **Vân Chi** bên bàn thư. Chính giữa là quả cầu nổi phản chiếu năm cảnh quê, bên phải là một bến xuất phát với hoa tiêu **Lâm Phong**. Chọn làng trên bảng, xem hệ, mặt hàng đặc hữu, nhiệm vụ đang chờ, chọn “Lên thuyền”. Tuyến quê có hình ngôi nhà. Chuyến đi khởi hành ngay, không cần gom khách. Có thể bỏ qua cảnh chuyển. Người chơi khác vẫn đứng, chạy và trò chuyện trên cùng sân ga.

Người hệ Kim đi thăm Thanh Diệp qua Vân Môn và xuống cạnh bến. Đi ra đồng sẽ vào Cánh Đồng Thanh Diệp, tiếp tục qua rừng, đường bay, khe nứt hoặc cửa ẩn đều ở tuyến Thanh Diệp. Muốn đi săn cùng bạn, hẹn đúng tuyến, bản đồ và khu. Muốn mua hàng phải về Kim Vân. Chọn “Về quê” tại bến khách để về bằng một lần bấm. Lối vườn sau luôn dẫn tới Nhà cá nhân và đặt lại tuyến quê. Trạm không bán trang bị, không mở đường vòng sang Thác Bạc.

| Tình huống | Cách xử lý trong Cụm 1 |
|---|---|
| Cùng đánh mộc nhân | Mọi người thấy chung hình nộm. Từng người có bộ đếm đòn riêng, cọc không chết, không cho TL/TN. |
| Hai người đánh một quái | Mỗi người có đòn hợp lệ gây sát thương trong trận được tính một lần khi quái chết nếu còn ở map và có nhiệm vụ. Người đứng xem không được tính. Nanh nhiệm vụ xét riêng. TL/TN theo sát thương thực, không nhân đôi. |
| Nhiều người đánh boss | Tính nhiệm vụ cho người trực tiếp tham chiến như trên, độc lập với điều kiện nhận chiến lợi phẩm boss. Giữ quy tắc rơi đồ riêng. Người đến muộn thấy thời gian hồi sinh. |
| Hồi máu, tăng sức mạnh | Trong Cụm 1 chỉ dùng cột cá nhân, không cộng thêm cột đồng đội. Hiệu ứng trên quái như phá giáp vẫn giúp người cùng đánh. Bài tập hỗ trợ dùng NPC đồng hành tạm thời. |
| Nhiệm vụ và đi lại | Không mời đội, không theo đội, không chia tiến độ từ xa. Vật tương tác dùng độc lập. Người khác bấm trước không làm mất vật của mình. Khi quay về Cụm 1 từ Cụm 2, tạm ngưng quyền lợi đội tại đây. |

### 4. Năm Làng Tiền Tiêu

Mỗi làng có năm NPC cố định. Danh sách dưới đây theo thứ tự Trưởng làng, Đạo Sư, Thợ Rèn kiêm bán trang bị, chủ tiệm đồ chung và người coi bến. Mỗi quê có hai bài nhập môn bắt buộc và ba bài rèn luyện tự chọn. Chỉ Đạo Sư quê mình dạy chiêu. Nhận và trả bài ở người ghi trong bảng nếu không có chỉ dẫn khác.

Ô 1 luôn là đấm, đá bọc nguyên tố. Xong bài 02 nhận ô 2. Sau MQ-02, MQ-03 và MQ-04 lần lượt học ô 3, 4 và 5, đồng thời mở bài quê tương ứng. Bài tập có bình hồi KI chỉ dùng trong sân. Bài 03 thưởng huy hiệu quê, 04 thưởng họa tiết cờ Nhà, 05 thưởng danh hiệu riêng. Đây là đồ trang trí, tránh tạo chênh lệch chỉ số. Học ô 6–8 vẫn theo hai lần đột phá.

#### Kim · Kim Vân Thôn — người giữ nhịp

Mái ngói xám, dây chuông đồng trên cầu và lò đúc nhìn xuống biển mây. Khi đánh đúng nhịp, các vòng đồng trên cọc lần lượt sáng. Trưởng làng **Kim Kha** giữ khuôn chuông, **Bạch Tâm** dạy duy trì sát thương, **Thiết An** đúc bộ Vân Đồng, **bà Lan** bán thuốc, **Đồng Tử** trông bến và giữ sổ cân hàng.

> “Cả làng nghe tiếng chuông. Nhưng con nhìn xem, búa vẫn còn buộc dây.” — Kim Kha

| Mã và tên | Người giao | Việc phải làm |
|---|---|---|
| K01 · Búa chưa rơi | Kim Kha | Kiểm tra dây buộc trên cầu, nhặt vòng đồng rơi và đưa Bạch Tâm. |
| K02 · Sáu nhịp chắc tay | Bạch Tâm | Khóa cọc giữa, đánh trúng 6 lần bằng ô 1. Đổi mục tiêu chỉ tạm dừng bộ đếm. |
| K03 · Khe giáp | Bạch Tâm | Đứng yên dùng ô 3 phá giáp cọc bọc đồng rồi đánh thường khi dấu nứt còn sáng. Làm hai lần. |
| K04 · Hàng cọc thẳng | Thiết An | Đứng ngang ba cọc, khóa cọc giữa và dùng ô 4 trúng cả ba trong một lần. |
| K05 · Ca đúc cuối | Bạch Tâm | Bật ô 5 cạnh hai thợ phụ rồi đánh đủ 4 đòn ô 1 trong các lượt tăng tốc. Nhận danh hiệu Người Giữ Nhịp. |

#### Mộc · Thanh Diệp Thôn — người cứu thương

Nhà sàn ôm thân cổ thụ, rễ bắc qua suối, sân tập sát vườn thuốc. **Diệp Bà** giữ hạt giống, **Thanh Y** dạy cứu người, **Trúc Sinh** ép bộ Diệp Bì, **chị Mầm** coi tiệm, **Lá Nhỏ** chuyển thư trong ống tre.

> “Cây đầu nguồn còn xanh. Chỉ những cây uống nước từ dưới giếng mới héo.” — Diệp Bà

| Mã và tên | Người giao | Việc phải làm |
|---|---|---|
| M01 · Lá đen | Diệp Bà | So lá ở bờ suối với lá cạnh giếng. Mang chiếc lá có gân đen tới Thanh Y. |
| M02 · Cứu vườn ươm | Thanh Y | Đánh mỗi cọc quấn dây độc 2 lần bằng ô 1, sau đó mở van tưới. |
| M03 · Ai cần cứu trước | Thanh Y | Đứng gần hai NPC có tỷ lệ HP khác nhau, bắn ô 3 vào cọc. Quan sát người ít phần trăm máu hơn được hồi. |
| M04 · Dưới tán cây | Trúc Sinh | Chờ hai thợ phụ vào tầm rồi dùng ô 4 lên cọc để cả hai nhận hồi máu. Người thứ ba đến sau giúp minh họa cách chốt mục tiêu. |
| M05 · Vết độc còn sót | Thanh Y | Tiến sát người hái thuốc bị độc, dùng ô 5 giải độc và theo dõi hết lượt hồi máu. Nhận danh hiệu Bàn Tay Xanh. |

#### Thủy · Bích Hải Thôn — người giữ dòng

Cọc neo, guồng nước và cầu gỗ trên cửa sông. **Hải Ông** ghi thủy triều, **Lam Khê** dạy khống chế, **Sa Vũ** làm bộ Triều Lam, **dì San** bán vật tư, **Hà Lưu** lái thuyền.

> “Nước có thể dâng. Nhưng chưa bao giờ con cá phải bơi xuôi dòng để lên núi.” — Hải Ông

| Mã và tên | Người giao | Việc phải làm |
|---|---|---|
| T01 · Phao ngược dòng | Hải Ông | Thả phao ở chân cầu, đi theo tới guồng nước và báo hướng trôi cho Lam Khê. |
| T02 · Cọc trượt | Lam Khê | Đánh ô 1 trúng cọc chạy trên ray 4 lần. Cọc dừng ở hai đầu để người mới có thể đón đánh. |
| T03 · Trước vạch đỏ | Lam Khê | Dùng ô 3 làm chậm cọc trước vạch rồi giữ hướng dùng lại khi hồi chiêu để lướt tới đầu kia. |
| T04 · Hai giây quyết định | Hà Lưu | Chờ hai cọc đi sát nhau, dùng ô 4 và giữ chúng trong tầm quan sát tới khi cả hai đóng băng. |
| T05 · Mở đường qua bùn | Lam Khê | Dùng ô 5 gỡ chậm cho người đưa thư rồi đi cùng qua cầu. Nhận danh hiệu Người Dẫn Dòng. |

#### Hỏa · Xích Viêm Thôn — người chớp thời cơ

Làng lò gốm dưới chân núi đỏ. Lò nung có cửa quan sát đổi màu, cọc tập có lớp men nứt theo nhịp. **Hồng Nương** giữ lửa làng, **Liệt Phong** dạy dồn sát thương, **Xích Đào** nung bộ Hồng Nham, **chú Tro** bán vật tư, **Đốm** quản hàng chuyển lò.

> “Lò đã tắt từ trưa. Đến hồi chuông thứ sáu, tro dưới đáy tự đỏ lên.” — Hồng Nương

| Mã và tên | Người giao | Việc phải làm |
|---|---|---|
| H01 · Tro biết cháy | Hồng Nương | Đóng cửa gió, soi đáy hai lò rồi mang mẫu tro vẫn đỏ tới Liệt Phong. |
| H02 · Đúng lúc mở lò | Liệt Phong | Đánh ô 1 trúng ba lần khi cửa che cọc mở. Đánh hụt vẫn giữ tiến độ. |
| H03 · Men nứt | Liệt Phong | Bắn ô 3 một lần lúc cọc bình thường và một lần khi thợ phụ phá giáp. So hai số sát thương. |
| H04 · Một mồi lửa | Xích Đào | Khóa cọc giữa, dùng ô 4 trúng ít nhất hai cọc và xem sát thương cháy tiếp sau vụ nổ. |
| H05 · Cái giá của lửa | Liệt Phong | Tiêu KI trên cọc, dùng ô 5 chuyển HP thành KI rồi tung ô 3 khi đang được tăng sát thương. Nhận danh hiệu Đốm Lửa Đầu Tiên. |

#### Thổ · Huyền Sơn Thôn — người đứng chắn

Nhà đá bám sườn núi, cổng chống sạt và giếng nghe địa chấn. **Sơn Bá** coi mạch núi, **Thạch Bình** dạy bảo vệ, **Nham Công** ghép bộ Sơn Giáp, **cô Sỏi** bán thuốc, **A Lĩnh** giữ các tuyến vận tải.

> “Đá vỡ từ mặt trong. Thứ làm núi rung ở ngay dưới chân chúng ta.” — Sơn Bá

| Mã và tên | Người giao | Việc phải làm |
|---|---|---|
| D01 · Đá vỡ ngược | Sơn Bá | Gõ hai trụ cầu, tìm trụ có tiếng rỗng và mang mảnh đá có vân đen tới Thạch Bình. |
| D02 · Giữ cửa | Thạch Bình | Đứng giữa cọc và xe hàng, dùng ô 1 đánh lần lượt hai cọc bật dậy, mỗi cọc 3 lần. |
| D03 · Nhìn ta đây | Thạch Bình | Dùng ô 3 kéo sự chú ý của cọc máy khỏi thợ mỏ trong một lượt khiêu khích. |
| D04 · Chặn đường hẹp | A Lĩnh | Đợi ba cọc máy tiến tới xe, dùng ô 4 khiêu khích cả ba rồi chịu một lượt đánh trong thời gian giảm sát thương. |
| D05 · Mái che cuối cùng | Thạch Bình | Dùng ô 5 cho người khuân đá trước lúc đá rơi, bảo vệ họ qua một đợt. Nhận danh hiệu Thành Lũy Sống. |

### 5. Chợ làng

**Chỉ mua hàng tại quê mình.** Nhân vật Hỏa ghé Bích Hải không mua được bất kỳ món nào ở cả Sa Vũ lẫn dì San. Cả hai chỉ đường về Xích Viêm. Vật phẩm chung có cùng công dụng và giá ở cả năm làng, nhưng mỗi NPC chỉ bán cho người cùng hệ với làng. Áp dụng cho Vàng và Tinh Thạch. Khách vẫn dùng bến và làm nhiệm vụ liên làng.

| Làng | Quầy trang bị duy nhất | Bộ áo, quần, găng, giày | Quầy dùng chung |
|---|---|---|---|
| Kim Vân | Thiết An | Vân Đồng · Kim | bà Lan |
| Thanh Diệp | Trúc Sinh | Diệp Bì · Mộc | chị Mầm |
| Bích Hải | Sa Vũ | Triều Lam · Thủy | dì San |
| Xích Viêm | Xích Đào | Hồng Nham · Hỏa | chú Tro |
| Huyền Sơn | Nham Công | Sơn Giáp · Thổ | cô Sỏi |

Bốn món cấp 1 mua tại lò đều +0, không lỗ khảm, chỉ số cố định. Áo, quần, giày mỗi món 2.000 Vàng, găng 3.000 Vàng. Tổng 9.000 Vàng, chưa gồm cường hóa. Tên bộ chỉ biểu thị xuất xứ. Xếp Ngọc Tinh Cầu cấp 1 giá 5.000 Vàng và Dược Thủy Sơ Cấp giá 100 Vàng vào quầy chung. Khi không đủ tiền, hiển thị món còn thiếu và số Vàng cần kiếm. Cho dùng đồ nhặt được để hoàn thành MQ-04.

### 6. Chính tuyến và nhịp quay về làng

Đạo Sư quê giao và xác nhận từng bước. Giữ tuyến MQ-01 đến 06. Xem [mục 2 của bản điều phối](CUM_1.md) về 2 đá khóa từ MQ-03, hỗ trợ MQ-04 và các chặng nối. Mọi nhân vật đều có thể xem toàn bộ câu chuyện ngay cả khi không làm ngoại truyện.

| Bước | Mục tiêu | Diễn biến |
|---|---|---|
| MQ-01 · Dấu Ấn Thức Tỉnh | Sau hai bài quê, gặp Đạo Sư, về Nhà nhận hạt và thu hoạch Linh Thảo lần đầu. | Dấu đen trên rễ trùng với vết dưới chuông làng. |
| MQ-02 · Chuyến Tuần Tra Đầu | Hạ 30 Bọ Cạp Đất và 20 Sói Non tại Cánh Đồng. | Thông đường tới bến, nhận ô 3. Trên vé đầu tiên có dấu năm làng. |
| MQ-03 · Bóng Đêm Bìa Rừng | Hạ 50 Sói Xám Mắt Đỏ và thu 10 Nanh Sói Nhiễm Độc, mỗi 5 con ở Bìa Rừng nhận 1 nanh. | Độc nằm bên ngoài nanh. Có thứ gì đó bị sói cắn đã truyền độc cho chúng. Học ô 4. |
| MQ-04 · Rèn Đúc Khí Giới | Mặc đủ bốn món đúng hệ từ cấp 1 trở lên, cường hóa một món lên ít nhất +1 tại lò. Ghi nhận cả món đã nâng trước. | Thợ Rèn nhận ra mạt đồng dính trên nanh. Học ô 5. |
| MQ-05 · Đường Mòn Nguy Hiểm | Hạ 80 Gấu Rừng Độc Giáp trên Đường Mòn. | Vân Chi gửi bốn báo cáo đến Đạo Sư. Đặt cạnh ghi chép quê, cả năm đều chỉ cùng thời khắc. Tua lại tiếng chuông, lộ tiếng nước dưới hang. |
| MQ-05A–C · [ĐỀ XUẤT] | Lần dấu mạch đen, Đoàn xe qua dốc, Dấu răng trong đá tại 1, 4 và 9 triệu TL. | Tổng 4.900.000 TL và 4.900.000 TN, mỗi chặng nhận một lần. Không khóa MQ-06. |
| MQ-06 · Săn Lùng Đầu Đàn | Xong MQ-05 và đạt 15 triệu TL. Hạ 5 Sói Đầu Đàn và tham chiến hạ Hắc Lang Vương. | Xem cảnh cuối hồi, về báo Đạo Sư rồi qua cổng Đường Mòn đến Thác Bạc. Tại đó mới giới thiệu tổ đội. |

**Ngoại truyện · Khoảng trống trên bệ đá.** Sau MQ-03, Vân Chi đưa giấy than. Vào Tàn Tích từ gốc cây hoặc sau tảng đá, chà bản khắc ở hầm mộ rồi đem về trạm. Dấu đáy chuông vừa khít khoảng trống trên bản vẽ. Nhận tranh treo Nhà. Hạ Gấu Cổ Thụ là thử thách săn thưởng riêng.

### 7. Năm chuyến liên làng

Sau MQ-02, Vân Chi cho chọn bất kỳ chuyến nào, mọi hệ đều nhận được. Mỗi chuyến làm một lần, độc lập với bốn chuyến còn lại. Nhận hàng tại làng gửi, trực tiếp giải quyết sự cố ở làng nhận rồi nhận dấu tại chỗ. Đồ nhiệm vụ đi trong sổ, không chiếm ô, không cần mua đồ hay chờ người hệ khác. Cảnh thay đổi theo tiến độ người xem, NPC vẫn phục vụ người chưa làm.

| Tuyến và người giao | Công việc ở điểm đến | Kết quả và dấu nhận được |
|---|---|---|
| L01 · Kim sinh Thủy · Thiết An → Hà Lưu | Mang ba vòng đồng đến Bích Hải. Gõ từng phao và gắn vòng vào chiếc phát tiếng lệch so với hai chiếc kia. Có ký hiệu sóng cho người tắt âm. | Phao chỉ đúng dòng chảy. Nhận dấu Chuông. |
| L02 · Thủy sinh Mộc · Hải Ông → Thanh Y | Chở nước đầu nguồn tới Thanh Diệp. Tưới hai luống bằng nước giếng và nước mang tới, đánh dấu luống hồi xanh. | Mở vườn ươm sạch. Nhận dấu Nước. |
| L03 · Mộc sinh Hỏa · Trúc Sinh → Xích Đào | Mang than tre tới Xích Viêm. Chọn đúng lúc vạch nhiệt vào khoảng sáng để đóng cửa lò, thử lại miễn phí. | Nung ra cặn đen hình vảy. Nhận dấu Lá. |
| L04 · Hỏa sinh Thổ · Hồng Nương → Nham Công | Đưa ba đoạn ống nung tới Huyền Sơn, xoay lần lượt cho khớp đường vân trên sơ đồ. | Nước chảy qua cầu, lộ một nhánh ống dẫn lên núi. Nhận dấu Lửa. |
| L05 · Thổ sinh Kim · Sơn Bá → Kim Kha | Mang đá cách âm tới Kim Vân, kê vào chân tháp đang rung dù búa bị buộc. Kiểm tra lại bằng cách gõ cọc. | Chuông trên cầu im, tiếng dưới đất vẫn vang. Nhận dấu Đá. |

**Đủ năm dấu** mở cuộc gặp tại trạm. Năm trưởng làng hiện qua quả cầu, mỗi người thú nhận đã giấu một sự cố vì sợ bị quy trách nhiệm. Người chơi ráp năm dấu theo chiều tương sinh, mở bản vẽ hoàn chỉnh và nhận danh hiệu **Sứ Giả Ngũ Thôn**. Nếu đã qua MQ-06, thoại chuyển sang truy tìm người nối đường ống. Ở Thác Bạc, năm NPC gửi vật tư dựng trại đầu tiên. Người chơi đã hiểu vì sao từng làng cần nhau trước khi được mời bạn vào đội.

### 8. Quyền nhặt đồ và thưởng boss — ĐÃ CHỐT 17/12/2026

Xem [bảng đã duyệt cho từng boss Cụm 1](THUONG_BOSS_CUM_1.md) để tra vật phẩm, số lượng và tỷ lệ của từng nguồn thưởng.

Áp dụng cho boss khu vực và boss thế giới. Mục này thay thế quy định chia thưởng boss ngày 15/12. Quái thường và tinh anh vẫn dành quyền nhặt cho Top 1 sát thương trong 15 giây.

| Điều kiện | Quyền lợi |
|---|---|
| Last Hit · Đòn hợp lệ đưa HP boss về 0 | Độc quyền nhặt toàn bộ đồ boss rơi trên đất trong 30 giây kể từ khi boss chết, kể cả khi gây dưới 5% HP boss. Sau 30 giây, ai cũng có thể nhặt đồ còn lại. |
| Top 1 · Tổng sát thương cao nhất | Nhận riêng một **Rương Chiến Công** vào hành trang. |
| Gây ít nhất 5% HP gốc của boss và còn ở map khi boss chết | Nhận thưởng tham gia. |
| Trực tiếp tham chiến, còn tại map và đang làm nhiệm vụ săn boss Cụm 1 | Được tính tiến độ dù chưa đạt 5% hoặc không kết liễu. |

Các quyền lợi cộng dồn. Người vừa Top 1 vừa Last Hit được cả rương riêng và quyền nhặt đồ. Nếu đủ điều kiện tham gia thì nhận thêm thưởng tham gia. Bỏ gói thưởng phụ và lượt quay đồ riêng cho Last Hit.

| Vật phẩm có thể nhận | Đồ rơi trên đất | Rương Chiến Công |
|---|:---:|:---:|
| Vàng, Đá Cường Hóa, Tinh Thạch | Có | Có |
| Trang bị hiếm | Có | Có |
| Trang bị cực phẩm | Có | Không |
| Vật phẩm độc quyền boss | Có | Không |

**Ví dụ** — Hắc Lang Vương có 18.000 HP. Kim gây 12.000 sát thương, Thổ gây 5.700, Mộc đánh 300 HP cuối. Mộc độc quyền nhặt đồ trong 30 giây. Kim nhận Rương Chiến Công. Kim và Thổ vượt ngưỡng 900 HP nên nhận thêm thưởng tham gia. Cả ba được tính MQ-06 nếu đang ở bước đó và còn tại map.

Áp dụng [bảng thưởng](THUONG_BOSS_CUM_1.md) và [quy tắc trận boss tại mục 4](CUM_1.md) cho hòa sát thương, người rời khu, túi đầy và thời hạn đồ.

### 9. Kiểm tra khi dựng bản chơi thử

- Tạo năm nhân vật. Mỗi người xuất hiện đúng quê, tự xong hai bài đầu và đi ra đúng Cánh Đồng của mình. Sau MQ-02 thử qua bến, đổi tuyến và vào lại game. Rương và boss của hai tuyến phải độc lập.
- Hai người đánh cùng cọc, cùng quái, cùng boss. So số đòn, tiến độ, sát thương và ba phần thưởng. Thử thêm người đứng xem, người rời map và hai đòn đến cùng lúc.
- Đi đủ năm bến bằng một nhân vật. Kiểm tra cả hai quầy từ chối người khác hệ, số dư và túi không đổi, đường về quê, lối vườn và hồi sinh. Không thể sang Thác Bạc bằng trạm.
- Làm năm chuyến theo thứ tự ngược, kiểm tra cả trường hợp bỏ hết ngoại truyện. Thử hai đường vào Tàn Tích và cổng trước, sau mốc 15 triệu TL.
- Kiểm tra thời gian mặc đủ bốn món và nâng +1, thời gian lên 15 triệu TL và thời gian chờ boss. Đây là ba điểm có thể làm đứt mạch truyện. Đo riêng phần hỗ trợ của lò.

Đối chiếu [bố cục map](../Assets/_Project/Scripts/Editor/Cum1Maps.cs), [kỹ năng](KY_NANG.md), [nhiệm vụ](nguon-claude/nhiem-vu.md), [kinh tế](nguon-claude/kinh-te.md) và [quyền nhặt đồ](nguon-claude/vang-map-tui-do.md).
