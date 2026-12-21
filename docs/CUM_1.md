# Cụm 1 · Bản điều phối triển khai

Ngày 17/12/2026 · Phạm vi từ tạo nhân vật đến cổng Thị Trấn Thác Bạc. Đây là tài liệu thiết kế. Trạng thái thực hiện theo [PLAN](../PLAN.md) và kiểm thử Unity.

**Đã duyệt** gồm bản [Ngũ Thôn](NGU_THON_CUM_1.md), [hai boss](THUONG_BOSS_CUM_1.md), [buff ô 5](BUFF_O_5.md), [trang bị](nguon-claude/trang-bi.md) và các hướng xử lý đã trình trong rà soát. **[ĐỀ XUẤT]** đánh dấu thông số và luật mới được chọn làm mặc định cho bản thử lần này. Chúng cần đo trước khi khóa cân bằng. Nếu bảng tổng quát cũ khác bản này, ưu tiên quy định riêng Cụm 1. Không áp ngoại lệ Cụm 1 sang các cụm sau.

Tham khảo [hướng dẫn tân thủ chính thức của NRO](https://ngocrongonline.com/trang-chu) về học kỹ năng bằng điểm tích lũy, dùng vật phẩm hồi HP/KI và giới hạn hành động khi cạn KI. Các nhân vật, nhiệm vụ, bản đồ và con số dưới đây thuộc thiết kế Ma Pháp Huyễn Giới.

## 1. Nhân vật và đường đi

- **Chốt 18/12/2026.** Mỗi làng có một tuyến Cụm 1 gồm Nhà, Làng, Cánh Đồng, Bìa Rừng, Đường Mòn, hang boss và Tàn Tích. Có 35 địa điểm theo tuyến và một Trạm Vân Môn trung chuyển. Xem [sơ đồ và 25 NPC](NGU_THON_CUM_1.md). Lưu riêng hệ gốc, tuyến đang ghé, bản đồ và khu. Mỗi tuyến có [địa hình và bảy loài quái riêng](DIA_HINH_VA_QUAI_CUM_1.md). Tên quái cũ trong các bảng nhiệm vụ và phần thưởng chỉ bậc tương ứng. Chỉ số và bảng thưởng cùng bậc áp dụng như nhau cho cả năm tuyến. Rương, quái và giờ hồi boss phân biệt theo địa điểm.
- Hoàn thành hai bài quê trước MQ-01. Trạm mở hai chiều miễn phí sau MQ-02. Không buộc làm bài 03–05 hay chuyến liên làng để qua chương. Làng khách cho nhận và trả chuyến liên làng. Chỉ mua hàng NPC ở quê mình. Đạo Sư quê giữ chính tuyến và nâng chiêu. Chỉ bài luyện có thể chọn NPC hỗ trợ làm đồng minh tạm.
- Cổng phải của mỗi làng mở ra Cánh Đồng của chính làng đó. Ra ngoài khi đang thăm làng sẽ đi tiếp trên tuyến khách. Cửa về làng đưa về làng vừa rời, vườn sau và hồi sinh về Nhà mình rồi đặt lại tuyến quê. Mọi lối tắt giữ nguyên tuyến. Phải trả MQ-06 mới mở Thác Bạc ở mép phải Đường Mòn, kể cả khi đã vượt 15 triệu TL. Năm tuyến gặp nhau tại Thác Bạc, điểm chung đầu Cụm 2. Quay ra theo đúng tuyến vừa vào.
- Mọi người nhìn thấy nhau, chat và cùng đánh, không lập đội hay chia tiến độ từ xa. Hiệu ứng lên quái có lợi cho mọi người. Tự hồi và buff cá nhân vẫn hoạt động. Không tự nhận thêm cột buff đồng đội. Không chọn người lạ làm đồng minh. Nhóm từ Cụm 2 quay về tạm mất quyền lợi đội tại Cụm 1.
- **[ĐỀ XUẤT]** Mỗi map dã ngoại có 15 khu, tối đa 30 người/khu. Làng và trạm là nơi chung, Nhà riêng. Chọn khu tại Chức năng, xem số người và giờ hồi boss. Đổi giữ vị trí hợp lệ hoặc về cửa gần nhất. Đổi khu hiển thị thời gian còn lại của boss theo khu. Không đổi khi chết, đang giao chiến hoặc trong 30 giây sau lần đổi. Giao chiến kết thúc sau 10 giây không gây hay nhận sát thương thù địch. Trong giao chiến khóa thay đồ, đổi khu, giao dịch và dịch chuyển bằng trạm. Không khóa chạy ra cổng thường. Chọn khu còn chỗ khi khu đích đầy.
- **[ĐỀ XUẤT]** Đăng nhập lại ở vị trí an toàn gần nhất của map đã lưu. Nếu mất kết nối khi chuyển, dùng điểm đến cuối đã lưu thành công, dự phòng bến quê. Không dựng lại một trận boss mới theo nhân vật. Chết chọn Về nhà miễn phí, đầy HP/KI, giữ TL/TN. Hồi sinh tại chỗ để sau.

## 2. Chính tuyến, mốc học và bảo đảm không kẹt

Giữ thưởng MQ-01 đến MQ-06 trong [bảng nhiệm vụ](nguon-claude/nhiem-vu.md) với sửa đổi dưới đây. Vật chứng lưu trong sổ riêng. Cùng đánh một quái, mỗi người có sát thương thực trong trận và còn cùng khu lúc quái chết được tính một lần cho từng nhiệm vụ thích hợp. Không cần Last Hit. TL/TN chỉ tính phần HP thực từng người gây mất. Cọc và đối tượng luyện không cho tài nguyên.

| Bước | Điều kiện và kết quả |
|---|---|
| Bài quê 01–02 | Ô 1 luôn là đấm/đá bọc nguyên tố. Hoàn thành bài 02 học ô 2 miễn phí. Cọc có bộ đếm riêng. Có bình KI dùng tại sân. |
| MQ-01 | Nhà có sẵn một trái trên cây cấp 1. Lần hái đầu được lưu kể cả trước khi nhận nhiệm vụ. Không cấp lại khi đăng nhập. |
| MQ-02 | 30 Bọ Cạp Đất và 20 Sói Non ở Cánh Đồng. Mở ô 3, trạm, rèn luyện và việc liên làng. |
| MQ-03 | 50 Sói Xám Mắt Đỏ ở Bìa Rừng. Mỗi 5 con hợp lệ nhận 1 nanh riêng, đủ 10 nanh ở con thứ 50. Mở ô 4 và nhận 2 Đá Chiến Thần khóa thay cho 1 viên cũ. |
| MQ-04 | Mặc đủ áo, quần, găng, giày đúng hệ cấp 1 trở lên, ít nhất một trong bốn món đạt +1 trở lên, kể cả có sẵn. Không tính Ngọc. Học ô 5. |
| MQ-05 | 80 Gấu Rừng Độc Giáp tại Đường Mòn. Mở ba chặng nối tiếp bên dưới. |
| MQ-06 | Hoàn thành MQ-05 và đủ 15 triệu TL. Hạ 5 Sói Đầu Đàn và tham chiến hạ Hắc Lang Vương sau khi nhận, thứ tự tự do. Trả tại Đạo Sư quê để mở cổng. Không bắt buộc hạ Gấu Cổ Thụ. |

**[ĐỀ XUẤT] Bài thực hành ở lò.** MQ-03 cấp thêm phiếu học nghề tối đa 9.000 Vàng tiền đồ. Chỉ bù từng ô cấp 1 đúng hệ còn thiếu, tối đa một lần/ô theo giá chuẩn. Đồ nhận bằng phiếu khóa theo nhân vật, không bán, giá trị còn dư không đổi ra tiền. Nếu mất đồ trước khi trả MQ-04, kiểm tra cả kho và thư trước khi cấp lại đúng món khóa +0. Không xử lý đè lên món khác. Hai đá nhiệm vụ chỉ dùng cho găng/giày cấp 1 của bài. Phiếu chỉ dùng ở lò quê, không thể đổi ra Vàng. Nếu đang mặc găng và giày cao hơn cấp 1, có thể dùng một món cấp 1 đúng hệ ở lò để làm bài rồi mặc món đó. Lò tài trợ 2.000 Vàng phí thử trên món đó, vẫn tính tỷ lệ 90%. Thất bại thì hạ 10 Sói Xám để nhận lại đúng hai đá và một lượt tài trợ. Không nhận thêm khi còn đủ bộ nguyên liệu. Thu hồi quyền lợi nhiệm vụ dư khi trả MQ-04. Các lượt tự nâng ngoài bài vẫn dùng bảng giá chung.

**[ĐỀ XUẤT] Ba chặng bắc cầu.** Mỗi chặng là nhiệm vụ một lần, nhận tự động sau MQ-05, tuần tự, xét TL đã tích lũy khi nhận. Không ép tổ đội, PK, chờ boss hoặc làm đủ năm chuyến. Không chặn MQ-06 nếu người chơi đã đủ TL. Khi qua cụm vẫn được trả những chặng còn thiếu ở quê.

| Mã | Mốc trước trả | Việc làm tại Cụm 1 | Thưởng từng loại TL và TN |
|---|---:|---|---:|
| MQ-05A · Lần dấu mạch đen | 1.000.000 TL | Đo ba cọc ở ao Cánh Đồng, gốc cây Bìa Rừng và van Đường Mòn. Mang mẫu về Đạo Sư. | 900.000 |
| MQ-05B · Đoàn xe qua dốc | 4.000.000 TL | Giữ xe tại 3 chốt Đường Mòn. Mỗi chốt hạ 10 Gấu Độc Giáp trong lúc chốt đang hoạt động. Xác nhận tại bến quê. | 1.500.000 |
| MQ-05C · Dấu răng trong đá | 9.000.000 TL | Kiểm tra hai đầu ống ở khe Đường Mòn và cửa Hang Sói. Đối chiếu với bản vẽ tại trạm. | 2.500.000 |

Tổng thưởng trực tiếp trước MQ-06 khi làm đủ là 95.500 + 4.900.000 = **4.995.500 TL và từng ấy TN**, bằng 33,30% mốc. Không nhân thưởng nhiệm vụ bằng bùa/đá. Còn 10.004.500 TL từ sát thương và nguồn khác. Nếu tính 139.900 TL trung bình từ quái bắt buộc MQ-02, 03, 05 thì còn tương đương 8.221 gấu 1.200 HP, gồm cả gấu ở chặng B. Với 20 con/phút, khoảng 6,85 giờ đánh thêm trước thưởng khác. Đây là phép thử độ nhạy. Mục tiêu thử 6–10 giờ chơi chủ động đến cổng, chia được nhiều buổi. Đo riêng người không treo máy và không có chợ.

## 3. Kỹ năng và chỉ số

- [Phí KI](KI_CHIEU.md) quyết định số KI phải trả. [Buff ô 5](BUFF_O_5.md) quyết định hiệu ứng, thời gian và lượng hồi. [Kỹ năng](KY_NANG.md) quyết định chọn mục tiêu. Ô 3 đứng bắn, giữ hướng để lướt. Ô 4 chốt danh sách lúc tung, không đánh người đến muộn. Mục tiêu chết không chuyển phần sát thương còn lại sang quái mới. Khi khóa, ưu tiên mục tiêu khóa và các mục tiêu hợp lệ gần nó. Không đổi khóa vì sát thương phụ.
- Cụm 1 nâng ô 1–5 tối đa cấp 4. Hỏa ô 5 cấp 4 hồi 2,25% KI tối đa, cấp 7 mới là 3%. Trả 10% HP hiện tại, giữ ít nhất 1 HP. Giá 800 KI ở cấp 4. Với 60.000 KI tối đa và đủ khoảng trống, hồi 1.350, ròng +550. Không nhân thêm hệ số cấp vào khiên/hồi của ô 5, không cộng thêm giây từ bảng đột biến cũ.
- **[ĐỀ XUẤT]** Đạo Sư quê dạy bằng TN, không phí Vàng hay sách bắt buộc ở Cụm 1. Mỗi ô đã mở học tuần tự, giá là chi phí từng lần. Cấp 1 miễn phí theo nhiệm vụ. Trước khi học, hiện KI mỗi lần dùng sau hệ số, cảnh báo khi vượt KI tối đa. Cho chọn dùng cấp thấp hơn đã học, áp đúng chỉ số và chi phí của cấp chọn, không đặt lại hồi chiêu.

| Nâng một ô | TL tích lũy tối thiểu | TN tiêu hao | Tổng TN nếu nâng đủ 5 ô ở bước đó |
|---|---:|---:|---:|
| 1 → 2 | 50.000 | 10.000 | 50.000 |
| 2 → 3 | 500.000 | 200.000 | 1.000.000 |
| 3 → 4 | 5.000.000 | 3.000.000 | 15.000.000 |

**[ĐỀ XUẤT]** Tổng nâng đủ năm ô đến cấp 4 là 16.050.000 TN. Bảng gốc [mục 5](nguon-claude/so-lieu-ky-nang.md) đòi 305 triệu TN cho cả giai đoạn trước đột phá. Dùng bảng thử này thay ba hàng cấp 2–4 khi thử tiến trình, kể cả sau khi sang Thác Bạc để tránh tăng giá khi qua cổng. Không bắt buộc nâng đủ chiêu. Nâng cả năm ô lên cấp 3 rồi chọn một ô cấp 4 tốn 4.050.000 TN. Dùng hệ số cấp đã có trừ ngoại lệ ô 5. Tạm hoãn đột biến phụ cấp 4/7 ở bản thử đầu. Làm tròn phí KI cuối lên, tối thiểu 1 nếu có phí. Hết KI vẫn đi bộ, dùng vật phẩm và tương tác. Các bài quê không đòi năng lượng ngoài sân.

**Hồi phục.** Tự hồi cơ bản bằng 0. Quần, giày hồi mỗi 10 giây theo dòng thực nhận trong bảng, không chia đôi lần nữa. Linh Đan hồi ngay, hồi dùng 10 giây. Dược Thủy duy trì 10 giây, hồi dùng 3 giây, bình mới thay bình cũ. Hai loại dùng song song. Hồi từ Mộc, Hỏa, Thổ và khảm đá có điều kiện riêng. Cây ngừng ra trái khi đầy, tính thời gian kể cả ngoại tuyến.

## 4. Boss, khu và chiến lợi phẩm

Mỗi khu dã ngoại có quái độc lập. Mỗi khu Hang Sói có 1 Lang, mỗi khu Tàn Tích có 1 Gấu. Hồi tính từ lúc chết. Không sinh boss mới khi người chơi vào khu trống. Dùng [hai bảng thưởng](THUONG_BOSS_CUM_1.md), đã tính số lượng cuối. Gấu 8.000 HP, 90 Công, 5 phút. Lang 18.000 HP, 140 Công, 30 phút. Cả hai đều là boss cho DQ-05. [ĐỀ XUẤT] Báo tại khu khi boss xuất hiện, không lộ tên người chơi đang tranh boss. Không khắc hệ, không nhận sát thương phản kể cả từ đá lẻ và ô 5 Thổ. Giữ giới hạn hiệu lực Lĩnh Vực trên boss theo thiết kế kỹ năng khi người chơi giai đoạn sau quay lại.

**[ĐỀ XUẤT] Mẫu chiến đấu cho bản thử.** Thử thời gian hạ boss với 1, 5 và 10 người cùng mốc. Giữ HP cố định để kiểm tra tranh Last Hit, không tăng theo số người. Tỷ lệ sau tính trên Công boss, qua phòng thủ bình thường. Có báo đòn bằng hình trước khi gây sát thương, không rung màn hình.

| Boss | Đòn thường | Đòn đặc trưng | Khi HP còn 40% trở xuống |
|---|---|---|---|
| Gấu Cổ Thụ | Vả trước mặt 100% mỗi 2,5 giây | Mỗi 8 giây báo 1,2 giây rồi giậm đất hai bên 96 px, 140%. Nhảy hoặc chạy ra ngoài để né. | Giậm lần hai sau 1,5 giây ở vị trí cũ, 70%. |
| Hắc Lang Vương | Cắn 100% mỗi 2 giây | Mỗi 7 giây khóa hướng, báo 1 giây rồi lao thẳng 160 px, 150%, mỗi người trúng tối đa một lần. | Sau mỗi cú lao, báo 1,2 giây rồi hú 112 px, 80% và làm chậm 20% trong 2 giây. |

**[ĐỀ XUẤT]** Không xen đòn thường khi báo và thực hiện chiêu. Bị khiêu khích đổi mục tiêu đòn thường, không đổi hướng chiêu đã báo. Boss không bị kéo. Khống chế cứng còn 25% thời lượng, miễn lặp 6 giây tính từ khi hết, không ngắt chiêu đặc trưng. Chậm giảm một nửa hiệu lực. Không nhân hai lần với quy tắc riêng Lĩnh Vực. Boss về điểm xuất hiện nếu ra ngoài sân hoặc hết mục tiêu sống trong sân 10 giây. Khi về đầy HP, xóa đóng góp, hiệu ứng và đòn chờ của trận cũ, không phát thưởng. Từng trận có mã riêng.

**Quyền nhận.** Mỗi HP chỉ được ghi một lần theo người gây mất thực. Sát thương theo thời gian tính cho chủ hiệu ứng. Người xử lý đòn hợp lệ làm HP về 0 nhận Last Hit. Hòa tổng sát thương thì người chạm tổng đó trước thắng. Mỗi quyền chỉ trao một lần mỗi trận.

| Điều kiện | Kết quả |
|---|---|
| Last Hit, kể cả dưới 5% | Độc quyền nhặt đồ đất 30 giây, sau đó công khai. |
| Top 1 sát thương | Một Rương Chiến Công riêng. Có thể kiêm Last Hit. |
| Đạt 5% HP gốc, còn tại đúng map và khu lúc boss chết | Gói tham gia và tiến độ DQ-05 nếu đang nhận. Ngưỡng Gấu 400, Lang 900. |
| Gây sát thương thực và còn tại trận | Tiến độ MQ-06 nếu đúng boss, kể cả dưới 5%. |
| Rèn luyện khó | Hạ Lang bằng Last Hit hoặc đạt 5% tại trận. |

**[ĐỀ XUẤT] Xử lý ngoại lệ.** Người chết còn nằm tại khu vẫn hiện diện. Rời khu hoặc mất kết nối trước khi boss chết không nhận gói tham gia và tiến độ tại trận. Duy trì tổng sát thương để không ghi trùng khi quay lại. Sát thương của hiệu ứng trùng tên thuộc người đặt hiệu ứng đang gây sát thương. Khi chỉ làm mới thời gian, giữ chủ cũ. Nếu thay bằng hiệu ứng mạnh hơn, đổi chủ từ nhịp tiếp theo. Quyền Top 1 vẫn theo người dẫn đầu kể cả đã rời, gửi thư nếu vắng. Đồ đất giữ quyền Last Hit theo đồng hồ gốc dù người đó chết. Hết hạn thì mọi người được nhặt phần còn lại. Mọi đồ đất biến mất ở giây 60 tính từ lúc rơi. Đồ thường và tinh anh dành riêng Top 1 trong 15 giây đầu. Nếu túi đầy, đồ đất vẫn nằm tại chỗ, quà tự cấp chuyển thư 7 ngày. Không được mở rương mất đồ nếu chưa đủ chỗ và không thể gửi thư. Xác nhận cùng mã phát thưởng không được nhận lại.

## 5. Chợ, tiền và trang bị

- NPC chỉ bán cho nhân vật cùng hệ với làng, kể cả vật phẩm dùng chung và cả hai loại tiền. Bốn món phải đúng hệ người mặc. Ngọc Tinh Cầu mọi hệ đều đeo được. Mỗi làng có đủ thuốc, đá nâng, đá bảo vệ và búa theo [giá NPC](nguon-claude/kinh-te.md). Cụm 1 chỉ bán bộ cấp 1 và Ngọc cấp 1, không bán bộ ngoại làng khi mua lại của khách. Chợ người chơi tách riêng. Từ Thác Bạc mới bán bộ cấp 2.
- Ngọc rơi ở Cụm 1 theo nguồn. Quái thường và Gấu chỉ cấp 1. Sói Đầu Đàn có thể rơi cấp 1–2. Lang cấp 1 hoặc 2 theo bảng riêng. **[ĐỀ XUẤT]** Nếu tinh anh trúng ngọc thì 80% cấp 1 và 20% cấp 2. Giữ yêu cầu 5 triệu TL mới đeo Ngọc cấp 2.
- [Trang bị](nguon-claude/trang-bi.md) quyết định phí cường hóa, đục, tỷ lệ sao và bộ 25 viên. Không có Bùa Bảo Vệ Sao. Dùng bảng từng hệ đã làm tròn làm gốc, không cộng lại ±6%. **[ĐỀ XUẤT]** Với bốn món, chỉ số chính bằng chỉ số gốc theo hệ × (1 + phẩm chất) × (1 + 8% × cấp cường hóa), làm tròn lên một lần. Ví dụ găng 15 Công, phẩm chất +10%, cường hóa +5 thành 24 Công. Dòng hồi phục của quần, giày theo bảng riêng. Ngọc dùng bước +0,2 điểm phần trăm chí mạng mỗi cấp nâng.
- **[ĐỀ XUẤT]** Giữ giá bán lại vật tư đã duyệt khi thử. Đá Khảm chưa có giá NPC chỉ giao dịch với người chơi. Theo dõi cả tiền bán vật tư. Với xác suất cơ bản quái thường, nếu bán hết đá nâng, đá bảo vệ và búa, riêng ba loại tạo kỳ vọng 36 + 9 + 6 = 51 Vàng/quái, trước Vàng rơi. Không vừa tính bán vừa tính tiêu dùng cùng một viên. Kiểm tra nguồn cung toàn bộ 15 khu trước khi phát hành.
- **[ĐỀ XUẤT]** Mở giao dịch trực tiếp và Chợ Ký Gửi tại Thương Hội sau MQ-04. Giữ thuế và giới hạn khóa hiện có. Món chuyển chủ giữ nguyên hệ, phẩm chất, sao, đá và cường hóa. Không trộn vật phẩm khóa với tự do trong cùng chồng. Rương thưởng khóa, đồ mở ra theo luật từng loại, chứng từ nhiệm vụ không bán được. Vàng và Tinh Thạch vào ví riêng. Viên Nang Không Gian Thường của MQ-05 mở miễn phí một bước +5 ô theo bậc tiếp theo, tối đa 80. Nếu đã đầy 80 ô, đổi thành 1 Đá Cường Hóa tự chọn khóa. Dùng một lần.
- **[ĐỀ XUẤT]** Lỗ khảm trên món đã giao dịch giữ nguyên, áp trần hút trên tổng nhân vật dù chưa đủ bộ. Chỉ hiệu ứng đặc biệt yêu cầu 25 viên cùng loại. Trần hút xét trong 1 giây gần nhất. Nếu hai khiên chồng, giữ khiên còn nhiều điểm hơn cùng nguồn và thời hạn của nó. Hòa thì giữ khiên cũ. Khi thay đồ, giới hạn HP/KI hiện tại theo trần mới, không tự bù phần tăng trần.
- Tinh Thạch gồm nguồn một lần (MQ-01, 04, 06 và đột phá), hằng ngày (quái đầu ngày, rèn luyện và DQ), boss khu vực, boss thế giới, sự kiện và nạp. Quái hợp lệ thuộc cụm cao nhất đã mở. Không dùng khoảng ±20% TL rời rạc. **[ĐỀ XUẤT]** Xét riêng mỗi nhân vật có tiến độ hạ quái thường hoặc tinh anh hợp lệ, phát vào ví một lần/ngày. Không cần giành quyền nhặt. Quái đầu ngày trung bình 1,45 viên. Tổng tối đa 3 + 5 + 12 = 20 viên/ngày từ ba nguồn ngày, chưa tính nguồn khác. Tinh Thạch rơi boss không vào gói tham gia.

## 6. Sinh hoạt ngày và thiết kế chơi đơn

**[ĐỀ XUẤT]** Reset 00:00 giờ Việt Nam. Chốt bậc lúc nhận theo cụm cao nhất đã mở, không theo TL đơn thuần. Phần trăm thưởng DQ Cụm 1 lấy 15 triệu làm nền, đủ 6 việc mỗi ngày được 150.000 TL, 150.000 TN và 12 Tinh Thạch. Mở DQ sau MQ-02. Việc chăm cây ghi nhận hai lần thu hoạch thực cùng ngày, kể cả trước lúc mở bảng. Rèn luyện tối đa 20 lượt, chỉ 5 lượt trung bình/khó đầu cho Tinh Thạch, các lượt sau nhận đá. Không lẫn với bài quê một lần.

- DQ-03 chấp nhận nâng thành công, khảm thật hoặc làm bài Thợ Rèn phân loại 10 mảnh quặng từ 10 lần hạ Bọ Cạp Đất có nhiệm vụ. Mảnh nhiệm vụ không tạo nguyên liệu bán.
- DQ-06 chọn hạ 3 đối thủ khác nhau trong đấu tự nguyện hoặc hoàn thành thử thách né 3 đợt cọc máy rồi hạ 30 Gấu Đường Mòn. Dùng chung lượt và thưởng cơ bản. Chỉ nhánh PK nhận danh vọng. Khi PK chưa mở, hiển thị nhánh PvE ngay.
- PK sau MQ-04, chỉ khi cả hai đồng ý tại Cánh Đồng, Bìa Rừng hoặc Đường Mòn. Cấm tại nơi an toàn, Hang Sói và Tàn Tích. Cùng mốc đột phá, TL người mạnh không quá 1,25 lần bên yếu. Xử thua khi đòn quyết định đưa về 1 HP, kết thúc đấu, không mất đồ/TL/TN, không sinh vật phẩm. Rời map hủy trận, không tính thắng nhiệm vụ. Mỗi đối thủ chỉ tính một lần/ngày.
- Tự đánh sau MQ-02 ở bãi thường. Không tự khóa người chơi, boss, tinh anh hoặc cọc. Chọn quái gần nhất trong 6 ô quanh điểm bật. Ưu tiên ô đã bật theo thứ tự người chơi, bỏ ô chưa hồi hoặc thiếu KI, không tự lướt qua cổng. Mặc định chỉ bật 1–2. Tự uống nếu người chơi bật và HP hoặc KI dưới 30%, dùng Dược Thủy khi không còn hiệu lực, không tự tiêu Tinh Thạch. Tự nhặt chỉ khi có quyền và bật tiện ích. Hết mục tiêu quay về điểm ban đầu. Dừng nếu chết, bị mời đấu và đồng ý, không còn KI dùng đòn nào và không thể hồi, đổi map hoặc mất kết nối.
- Treo đúng cụm, có sát thương hợp lệ trong mỗi 60 giây mới tính thời gian. +10% mỗi 30 phút, tối đa +30%. Đổi khu, chết, dừng hoặc thoát xóa chuỗi. TL/TN thực nhận bằng sát thương thực × hệ số vùng × treo máy × hệ số đá tương ứng × bùa tương ứng, làm tròn xuống cuối lần tính, giữ phần lẻ cho lần sau. Về cụm thấp hơn nhận 20% gốc. Không nhân quà nhiệm vụ. Không có thưởng đội tại Cụm 1.
- Giữ 5 tab Nhiệm vụ, Hành trang, Kỹ năng, Bang hội, Chức năng. Bang hội và tổ đội hiển thị trạng thái khóa nếu chưa có tính năng. Không thêm tab riêng cho Bản thân hay Tinh Năng. Tại Chức năng hiển thị điều kiện còn thiếu thay cho nút bấm không phản hồi.

## 7. Lưu tiến độ và nghiệm thu

- Lưu theo nhân vật các cờ mở, quê, vị trí, khu, TL/TN, chiêu, trang bị, vật phẩm khóa, ví, thư, cây, hiệu ứng còn hồi và sổ nhận thưởng. Mỗi giao dịch phải cùng thành công hoặc hoàn tác cả tài nguyên lẫn kết quả. Không phát hai lần khi ngắt kết nối lúc trả nhiệm vụ, rèn, mở rương hoặc nhặt đồ.
- Thử 5 hệ từ tạo mới tới cổng, gồm 1 lượt không chợ và 1 lượt thất bại +1. Thử nhân vật đã đủ đồ, biết đường tắt, mất kết nối và quay lại. Không cho nhận phiếu, đá hoặc thưởng thêm lần thứ hai.
- Kiểm tra 5 làng và 5 chuyến theo thứ tự bất kỳ, không làm chuyến nào vẫn qua cổng. Người chơi ở cùng bãi thấy nhau nhưng không buff nhầm, không nhận tiến độ từ xa. Kiểm tra bài hỗ trợ có NPC riêng.
- Thử 399/400 HP Gấu và 899/900 HP Lang, Last Hit dưới 5%, hòa Top 1, độc kết liễu, túi đầy, chủ quyền tại 15/30/60 giây và 10 bộ phản. Thử boss bỏ đuổi, thoát và đổi khu khi sắp chết.
- Đo thời gian mở ô 5, thời gian đến 15 triệu, thu chi Vàng sau bán đồ, mức hao KI và khả năng sống trước quái đầu Thác Bạc. Đo một khu và toàn máy chủ. Dùng dữ liệu chơi để quyết định chỉnh thông số thử.
- Để sau Cụm 1 các luật chia đồ theo đội, hồi sinh trả Vàng tại chỗ, kỹ năng đột phá, phí Ngọc cấp 6–10 và cải trang boss.
