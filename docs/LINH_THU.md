# Linh Thú chiến đấu và Nhập Thể

**Thiết kế đã chốt, chưa triển khai đầy đủ trong Unity.** Đây là nguồn chuẩn thay cho bảng Pet cũ. Xem [săn Huyền Thú và Boss Trùm](BOSS_VA_HUYEN_THU.md) để biết nơi xuất hiện và quyền thưởng. Các hệ số chiến đấu là mốc khởi đầu để giả lập, chưa phải kết quả cân bằng thực tế.

## 1. Khế ước và thay Pet

- Mỗi nhân vật sở hữu một Pet chính khóa nhân vật, không bán hoặc giao dịch. Khế ước vĩnh viễn có ô riêng, không tốn chỗ túi thường, không chiếm ô 6–7. Người đã sở hữu khế ước chung của bản cũ được chọn một trong bốn loài miễn phí đúng một lần.
- Người kết liễu Huyền Thú Thức Tỉnh nhận đúng loài đã săn. Quay hệ và chỉ số **một lần** cho Pet mới. Trước khi thay, hiển thị loài, hệ, HP, KI, Công Lực, Giáp và chí mạng ban đầu cạnh Pet hiện có. Đóng mở bảng không quay lại. Không tiết lộ kỹ năng 2–3 đang khóa.
- Giữ Pet cũ thì nhận Rương Linh Thú thay thế. Thay Pet cần xác nhận hai lần, báo rõ mất Pet cũ, TL, TN, kỹ năng và thông thạo cũ. Trả toàn bộ trang bị về túi trước khi thay. Không làm mất đồ nếu túi đầy. Pet mới bắt đầu từ 0 TL, 0 TN. Chỉ giải quyết một lựa chọn cho mỗi lần săn.
- Không có tư chất, phẩm chất tăng trưởng hay hệ số TN bẩm sinh. Không tẩy, đổi, chọn lại hoặc dùng vật phẩm quay kỹ năng. Muốn bộ khác phải săn và nuôi Pet mới.
- Dã Lang ở Cầu Đá, Map 13, mở chuỗi từ MQ-13. KT-01 học khế ước. KT-02 thu phục một Pet, có sẵn được ghi nhận. KT-03 cùng Pet Đồng Hành hạ 50 quái rồi thử Nhập Thể trong chiến đấu. Cho phép lần thử trước khi trả nhiệm vụ, sau đó mở vĩnh viễn chức năng Nhập Thể cho nhân vật.

## 2. Chỉ số ban đầu và Ngũ Hành

Quay riêng từng chỉ số trong khoảng gồm cả hai đầu, trước khi áp hệ và trang bị. Loài quyết định vai trò, dáng và ô 1, 4.

| Loài | Vai trò | HP | KI | Công Lực | Giáp | Chí mạng |
|---|---|---:|---:|---:|---:|---:|
| Thanh Long | Đánh xa, sát thương duy trì | 960–1.440 | 960–1.440 | 80–120 | 28–42 | 1–3% |
| Bạch Hổ | Áp sát, dồn đòn kết liễu | 720–1.080 | 640–960 | 92–138 | 20–30 | 2–5% |
| Huyền Quy | Chống chịu, bảo vệ chủ | 1.440–2.160 | 720–1.080 | 60–90 | 52–78 | 0–2% |
| Phượng Hoàng | Hồi phục, giải hiệu ứng | 800–1.200 | 1.280–1.920 | 68–102 | 24–36 | 1–3% |

Mỗi loài có 20% cơ hội cho từng hệ, độc lập với hệ chủ. Nguyên tố chi phối màu đòn đánh, ô 2 và tương khắc khi Pet trực tiếp đánh. Không thưởng trùng hệ với chủ.

| Hệ | Hiệu quả khi Đồng Hành |
|---|---|
| Kim | +8% Công Pet |
| Mộc | +12% hồi phục do Pet tạo ra |
| Thủy | Giảm 10% KI tiêu hao kỹ năng Pet |
| Hỏa | +10% sát thương kỹ năng tấn công Pet ngoài đánh thường |
| Thổ | +10% HP và Giáp Pet |

## 3. Điều khiển và sinh tồn

| Lệnh | Hành vi |
|---|---|
| Đi theo | Theo chủ, không chủ động đánh |
| Bảo vệ | Đánh mục tiêu đang tấn công chủ hoặc Pet |
| Tấn công | Ưu tiên tuyệt đối mục tiêu chủ khóa, nếu trống thì tìm quái |
| Luyện tập | Chủ đứng hỗ trợ, Pet tự tìm và đánh quái |
| Về nhà | Thu Pet, nghỉ và hồi phục |
| Nhập Thể | Ẩn Pet, chuyển chỉ số, ngừng AI và nhặt đồ |

- Theo sau 1–2 m, tìm trong 8 m, đuổi tối đa 12 m tính từ chủ rồi trở về. Tự nhảy, bay vượt vách, tiếp cận mục tiêu trên cao và đi cùng khi chuyển map. Chủ chết thì ngừng đánh. Đồng Hành nhặt đồ thuộc quyền chủ trong 5 ô.
- Không tự mở PK, chỉ đánh đối thủ hợp lệ. Không tự chọn Huyền Thú non. Cấm đánh từ trong hoặc vào vùng an toàn. Đòn nhiều mục tiêu chốt lúc tung, ưu tiên mục tiêu khóa và các mục tiêu gần nó, không tạo vùng kéo dài.
- Quái, boss và đối thủ PK có thể đánh Pet. Pet chết không làm chủ chết, không mất đồ hoặc TL/TN. Sau 60 giây hồi sinh với 30% HP và KI. Trong Võ Đài nghỉ hết hiệp. Pet chết không thể Nhập Thể.
- Pet và thú Triệu Hoán 6–7 có thể cùng tồn tại. Buff riêng của Triệu Hoán không áp cho Pet. Sát thương do Pet tạo dùng chỉ số Pet, ghi công và kết liễu về chủ. Không tạo thêm suất thưởng, lượt rơi hay lượt xét mốc boss.
- Chọn tự dùng tuyệt kỹ hoặc giữ lại để ra lệnh. AI không canh chính xác HP để cướp đòn kết liễu.

### Thức ăn

Linh Thảo, Linh Quả, Linh Đan hồi lần lượt 20%, 50%, 100% HP và KI tối đa Pet. Hồi dùng chung 15 giây. Cho đặt ngưỡng tự ăn theo HP hoặc KI, tắt tự ăn trong PK và Võ Đài. Linh Thực tăng 50% TL/TN Pet nhận trong 30 phút. Không có thanh đói hoặc trung thành.

## 4. Tăng trưởng

Tính riêng TL và TN trên phần thưởng hợp lệ của chủ sau giới hạn chống farm, đúng một lần. Chủ không mất phần thưởng khi mang Pet. Không cho điểm từ PK, mộc nhân hay Huyền Thú non.

| Trạng thái | Phần Pet nhận |
|---|---:|
| Đồng Hành gần chủ | 30% + 70% × tỷ trọng đóng góp Pet trong phần của chủ và Pet |
| Pet tự đánh toàn bộ | 100% |
| Nhập Thể | 20% |
| Thu về hoặc bị hạ | 0% |

Tỷ trọng tối đa 100%. Tính sát thương thực, hồi hữu ích của Phượng Hoàng và lượng đỡ đòn thực của Huyền Quy. Không tính hồi thừa hay khiên chưa hấp thụ. Hệ số quy đổi hỗ trợ cần thử cân bằng. Ví dụ phần thưởng 10.000 TL và 10.000 TN, Pet góp 20% thì nhận 4.400 mỗi loại trước Linh Thực.

| Thuộc tính | Mỗi lần cộng | Trần gốc trước trang bị |
|---|---:|---:|
| HP | 20 | 250.000 |
| KI | 20 | 250.000 |
| Công Lực | 1 | 20.000 |
| Giáp | 1 | 2.000 |
| Chí mạng | 1 điểm % | 15% |

Chi phí TN tăng theo chỉ số như nhân vật. Nút +1, +10, +100, tối đa. Có thể tự phân bổ theo ngân sách TN đã tiêu.

| Hướng | HP | KI | Công | Giáp | Chí mạng |
|---|---:|---:|---:|---:|---:|
| Tấn công | 20% | 15% | 45% | 10% | 10% |
| Phòng thủ | 40% | 10% | 15% | 30% | 5% |
| Hỗ trợ | 30% | 35% | 20% | 10% | 5% |
| Cân bằng | 25% | 20% | 30% | 20% | 5% |

## 5. Đúng bốn kỹ năng, mỗi ô bảy cấp

| Ô | TL Pet | Cách học | Điểm thông thạo |
|---|---:|---|---:|
| 1 · Đánh thường | 0 | Cố định theo loài | 1/đòn hợp lệ |
| 2 · Kỹ năng chiến đấu | 150 triệu | Ngẫu nhiên theo nhóm, mang nguyên tố Pet | 6/lần |
| 3 · Nội tại | 1 tỷ | Ngẫu nhiên, mỗi loại 10% | 1/quái hạ hợp lệ |
| 4 · Tuyệt kỹ | 10 tỷ | Cố định theo loài | 15/lần |

Ô 2 và 3 chỉ tiết lộ khi đạt mốc, lưu vĩnh viễn theo Pet. Không có ô nguyên tố riêng ở 15 triệu TL. Mốc đó chỉ liên quan Nhập Thể. Hệ số thông thạo đi theo loại chiêu khi rút từ năm xuống bốn ô.

| Cấp | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---:|---:|---:|---:|---:|---:|---:|
| Điểm tích lũy | 0 | 100 | 300 | 700 | 1.500 | 3.000 | 6.000 |
| Hiệu quả so với cấp 7 | 55% | 62% | 70% | 77% | 85% | 92% | 100% |

Áp dụng tiến trình cho sát thương, hồi phục, khiên và chỉ số nội tại tăng cấp. Ô 1 dùng khoảng riêng. Không nhân số mục tiêu, số nhịp, thời gian và phí KI. Không tính mộc nhân, đánh hụt, hồi khi đầy hoặc dùng trong vùng an toàn. Hiệu ứng đổi rõ ở cấp 3, 5, 7.

### Ô 1 · Không tốn KI, mỗi 2 giây

| Loài | Đòn | % Công Pet cấp 1 → 7 |
|---|---|---:|
| Thanh Long | Long Tức, phun linh khí | 35 → 65 |
| Bạch Hổ | Hổ Trảo, lao vồ | 40 → 70 |
| Huyền Quy | Thiết Kích, húc bằng mai | 30 → 50 |
| Phượng Hoàng | Hỏa Vũ, bắn lông vũ | 30 → 55 |

### Ô 2 · Mỗi lần tốn 4% KI tối đa Pet

| Kỹ năng | Nhóm | Hiệu quả cấp 7 | Hồi |
|---|---|---|---:|
| Liên Kích | Tấn công | 3 × 65% Công Pet | 10 giây |
| Xuyên Phá | Tấn công | 170% Công, bỏ qua 20% Giáp | 10 giây |
| Linh Bạo | Tấn công | 180% Công, tối đa 3 mục tiêu | 12 giây |
| Cuồng Nộ | Tấn công | +25% Công Pet trong 5 giây | 16 giây |
| Hộ Chủ | Phòng thủ | Khiên cho chủ bằng 8% HP tối đa Pet trong 4 giây | 15 giây |
| Trị Liệu | Hỗ trợ | Hồi cho chủ hoặc Pet 10% HP tối đa Pet | 15 giây |
| Linh Hấp | Hỗ trợ | 140% Công, hồi 5% KI tối đa Pet | 12 giây |
| Trói Hồn | Khống chế | 100% Công, trói 1,2 giây | 14 giây |

| Loài | Tấn công | Phòng thủ | Hỗ trợ | Khống chế |
|---|---:|---:|---:|---:|
| Thanh Long | 45% | 10% | 20% | 25% |
| Bạch Hổ | 60% | 10% | 15% | 15% |
| Huyền Quy | 15% | 50% | 20% | 15% |
| Phượng Hoàng | 15% | 15% | 55% | 15% |

### Ô 3 · Nội tại khi Đồng Hành, cấp 7

| Nội tại | Hiệu quả |
|---|---|
| Cuồng Thú | +12% Công Pet |
| Sát Ý | +5 điểm % chí mạng Pet |
| Thiết Giáp | Giảm 10% sát thương Pet nhận |
| Sinh Mệnh | +15% HP Pet |
| Linh Hải | +20% KI Pet |
| Hấp Huyết | Hút 5% sát thương trực tiếp thành HP Pet |
| Hấp Linh | Hồi 2% KI Pet mỗi 6 giây giao chiến |
| Thủ Hộ | Chủ dưới 30% HP giảm 8% sát thương nhận trong 4 giây, hồi 30 giây |
| Trường Sinh | +15% hồi máu Pet nhận |
| Tinh Thông | Giảm 8% hồi chiêu ô 2 |

### Ô 4 · Tuyệt kỹ cấp 7

| Loài và chiêu | Hiệu quả | KI tối đa Pet | Hồi |
|---|---|---:|---:|
| Thanh Long · Long Thần Nộ | 5 nhịp × 85% Công trong 2 giây lên mục tiêu khóa, bỏ qua 15% Giáp. Ưu tiên lúc boss gồng | 10% | 30 giây |
| Bạch Hổ · Bạch Hổ Đoạt Mệnh | 320% Công, tăng thành 400% khi địch dưới 25% HP, +10 điểm % chí mạng | 10% | 30 giây |
| Huyền Quy · Huyền Vũ Kết Giới | Khiên bằng 20% HP tối đa Pet, trần 12% HP tối đa chủ, giảm 12% sát thương trong 5 giây. Ưu tiên chủ dưới 40% HP hoặc boss báo đòn mạnh | 10% | 35 giây |
| Phượng Hoàng · Niết Bàn Linh Hỏa | Hồi cho chủ 15% HP tối đa Pet, trần 10% HP tối đa chủ, hồi 3% KI tối đa chủ, hồi bản thân 20% HP, giải một bất lợi thường. Ưu tiên chủ dưới 45% HP, không hồi sinh | 12% | 35 giây |

## 6. Trang bị Linh Thú

Bốn ô độc lập với đồ người. Cùng ô dùng chung giữa các loài, thay tên theo hình thái.

| Ô | Chỉ số | Thanh Long | Bạch Hổ | Huyền Quy | Phượng Hoàng |
|---|---|---|---|---|---|
| Tấn công | Công Lực | Long Trảo | Hổ Nanh | Quy Nha | Phượng Mỏ |
| Hộ thân | Giáp | Long Lân | Hổ Giáp | Quy Giáp | Phượng Vũ |
| Đầu | HP, hồi HP/10 giây | Long Giác | Hổ Quan | Quy Quan | Phượng Mào |
| Linh Hạch | KI, chí mạng | Long Châu | Hổ Phách | Quy Tâm | Phượng Tâm |

| Bậc | TL Pet tối thiểu | Công | Giáp | HP và KI mỗi loại | Chí mạng | Linh Cốt Thú/món |
|---|---:|---:|---:|---:|---:|---:|
| Thú Sơ | 0 | 250–900 | 20–90 | 6.000–24.000 | 2–3% | 20 |
| Thú Trung | 1 tỷ | 3.500 | 320 | 80.000 | 5% | 40 |
| Thú Thượng | 10 tỷ | 10.000 | 850 | 210.000 | 8% | 80 |

Cường hóa tối đa +5 bằng đá hiện có, dùng được Đá Bảo Vệ, không kích hoạt bộ 25 viên lần hai. Giao dịch trang bị được, bậc 2–3 khóa khi mặc. Dã Lang đúc chắc chắn đúng món bằng Linh Cốt Thú và vàng. Giữ nguồn [thưởng săn](BOSS_VA_HUYEN_THU.md), Kho Bang Công Phá Đồn Trú Cổ 15%, Hầm Ngục Liên Tầng tầng 7–10 có 8% cơ hội ra trang bị. Phó bản tổ đội cũng cho nguyên liệu.

## 7. Nhập Thể

Sau KT-03, Pet còn sống và đủ KI có thể nhập với chủ. Tốn 10% KI tối đa Pet, kéo dài tối đa 60 giây, hồi 120 giây tính từ lúc kích hoạt. Tách sớm không hoàn hồi chiêu. Chủ chết tự tách. Giữ thời gian còn lại khi đổi giữa các map cho phép. Giữ 8 ô của chủ. Pet ngừng đánh, nhặt và tự hồi, giữ HP và KI sau trả phí.

| Cấp | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| TL Pet tối thiểu (triệu) | 0 | 15 | 50 | 150 | 300 | 500 | 1.000 | 3.000 | 5.000 | 10.000 |
| Tỷ lệ chuyển | 40% | 42% | 44% | 46% | 48% | 50% | 52% | 55% | 58% | 60% |

Tự xét theo TL của Pet hiện tại. Phần cộng riêng từng chỉ số bằng (gốc đã luyện + trang bị Pet) × tỷ lệ chuyển, áp hệ số chế độ rồi giới hạn theo chỉ số thường trực của chủ trước nhập. Loại buff tạm, nội tại ngẫu nhiên, buff bang và hiệu ứng từ chủ. Tách riêng lớp `_petBonus`, xóa đúng một lần khi tách hoặc chết.

| Trần cộng HP | KI | Công | Giáp | Chí mạng |
|---:|---:|---:|---:|---:|
| 30% | 30% | 20% | 25% | 8 điểm % |

Giữ tỷ lệ HP và KI hiện tại của chủ cả khi nhập và tách. Ví dụ chủ 100.000/500.000 HP nhập với Pet 200.000 HP cấp nhập 10 ở PvE thì thành 124.000/620.000 HP, cùng 20%. Không tạo hồi máu miễn phí.

| Loài | Hiệu ứng riêng cấp 1 → 10 | Dấu hiệu hình thái |
|---|---|---|
| Thanh Long | +3% → +8% sát thương lên boss sau 5 giây đánh cùng mục tiêu. Đổi mục tiêu hoặc ngừng quá 3 giây mất tích lũy. Ngoài boss trần 4% trước hệ số PK | Sừng, vảy tay, bóng rồng thoáng qua khi ra chiêu lớn |
| Bạch Hổ | +5% → +15% sát thương chí mạng | Vằn mặt và tay, viền tóc bạc, linh trảo |
| Huyền Quy | Giảm 3% → 8% sát thương nhận | Giáp vai, mảnh mai lục giác khi trúng đòn |
| Phượng Hoàng | Hồi 0,5% → 1,5% HP và KI tối đa mỗi 5 giây | Lông vũ vai, cánh khi bay, lông vũ tan khi hồi |

### Hệ số hoạt động

| Hiệu quả | Quái | Boss | PK |
|---|---:|---:|---:|
| Sát thương trực tiếp Pet | 100% | 100% | 60% |
| Hồi máu cho chủ | 100% | 100% | 50% |
| Khiên cho chủ | 100% | 100% | 60% |
| Thời gian khống chế | 100% | 0% | 50% |
| Tỷ lệ chuyển chỉ số | 100% | 100% | 75% |
| Hiệu ứng riêng Nhập Thể | 100% | 100% | 50% |

PK dùng chung kháng khống chế liên tiếp với chủ. Ví dụ cấp 10 chuyển 60% × 75% = 45% trước trần, Trói Hồn còn 0,6 giây trước kháng. Chuẩn hóa Pet từng thể thức Võ Đài còn chờ quyết định.

## 8. Ngoại hình, giao diện và kiểm tra

| Loài | Ấu Thú từ 0 | Linh Thú từ 150 triệu | Huyền Thú từ 1 tỷ | Thần Thú từ 10 tỷ |
|---|---|---|---|---|
| Thanh Long | Sừng non, bay bên vai | Thân dài, râu và vảy ngọc | Sừng nhánh, móng và linh văn | Bờm dài, viền vàng, uốn lượn |
| Bạch Hổ | Hổ trắng chân ngắn | Vằn đen, răng nanh | Giáp vai, móng sắc | Linh văn trên trán |
| Huyền Quy | Mai xanh đen | Mai có vân | Mai đá nhiều tầng, sừng ngắn | Mai kết giới chuyển động khi đỡ |
| Phượng Hoàng | Chim nhỏ đuôi lửa | Cánh dài, có mào | Ba dải đuôi, lửa viền cánh | Cánh đỏ vàng, đuôi lửa mềm |

- Giữ năm tab. Vào Chức năng → Linh Thú hoặc bấm avatar Pet cạnh HP. Hiện hình động, loài, hệ, giai đoạn, TL/TN, HP/KI, ba trang Thông tin, Kỹ năng, Trang bị. Hiện lệnh, cấp nhập, hồi chiêu, thông thạo, mốc mở, tự ăn và tự dùng tuyệt kỹ. Ô chưa mở chỉ hiện mốc và loại.
- Dùng sprite theo từng khung, kích thước trưởng thành xấp xỉ chủ trở xuống, hiệu ứng gọn. Dùng chung sprite, tái sử dụng hiệu ứng, AI xét mục tiêu 5 lần/giây, nội suy chuyển động. Cho ẩn Pet và hiệu ứng người khác. Không vẽ thanh máu lớn trên tất cả Pet.
- Nghiệm thu sau triển khai gồm lưu và tải lại trước khi chọn, sau khi học và sau khi thay, túi đầy, chủ chết, Pet chết, tách sớm, đổi map, kiểm tra không cộng chỉ số hay phát đồ hai lần. Thử đủ bốn loài, năm hệ, các mốc TL ngay dưới và đúng ngưỡng. Kiểm tra riêng Kim + Lôi + Thanh Long, Hỏa + Bạch Hổ, Mộc + Phượng Hoàng, Thổ + Triệu Hoán + Huyền Quy. Đo lại ở 10 và 12 người cùng Pet đánh boss trên cấu hình yếu.
