# Kiểm tra cân bằng 45 tổ hợp

Đối chiếu [hệ chiến đấu ngày 23/12](HE_CHIEN_DAU.md), [ô 5](BUFF_O_5.md) và [thưởng boss](THUONG_BOSS_CUM_1.md). Kết quả dưới đây từ mô hình ngoài Unity. Chưa có dữ liệu PK từ máy chủ thật.

## Phương án B đã chọn ngày 23/12/2026

[Quy tắc hiện hành](HE_CHIEN_DAU.md) giữ 45 hệ số bên dưới và cộng hệ số theo mốc mở chiêu. Thử nghiệm giảm tự hồi Mộc cuối tài liệu đã loại. Các cột trước và sau ở bảng cũ thuộc lượt hiệu chỉnh ban đầu.

Lượt mô phỏng cuối tính cả đối chứng có 178.200 trận đơn, 50.400 trận đội và 20.088 lượt boss. Khi mở đủ 8 ô cấp 7 có 41/45 tổ hợp đạt 45–55% điểm đấu đơn. Với 10 người đánh boss di chuyển, tỷ lệ hạ boss tăng từ 79,69% lên 85,62%, tỷ lệ phá gồng đạt 48,92%. Đây là mô hình tự đánh, không phải kết quả PlayMode.

## Kiểm thử bản chính ngày 23/12/2026

Đối chiếu với bảng bên dưới cho kết quả khớp 15/15 hệ số Lôi, 15/15 Ám Ảnh và 15/15 Triệu Hoán. Phong đã bị loại khỏi danh sách chọn. Ô 6–7 dùng hệ gốc để tính hệ số vai trò và vẫn giữ quy tắc không gieo hiệu ứng ngũ hành.

Unity Editor trên dự án chính chạy đạt 182/182 bài EditMode và 94/94 bài PlayMode thuộc bảy nhóm chiến đấu trong [hướng dẫn kiểm thử](HE_CHIEN_DAU.md#kiểm-tra-trên-unity). Các bài kiểm tra bao gồm hai mốc gồng, phá gồng, giảm hồi bằng Thủy, sát thương Hỏa khi boss gồng và miễn lĩnh vực. Kết quả cục bộ lưu tại `Logs/CombatBEdit.xml` và `Logs/CombatBPlay.xml`. Các tỷ lệ thắng ở trên vẫn là số liệu mô phỏng.

## Mốc xuất phát của Hào

Kịch bản HoaHP2 dùng 5% KI tối đa cho ô 5 và 2% HP hiện tại cho Hỏa. Khi mở đủ tám ô, trung bình năm hệ thắng 48,71–51,06% trong đấu đơn ở lượt 719421. Khi tách theo cả ba nhánh và ghép hai lượt 719421, 312881, tỷ lệ từng tổ hợp trải từ 32,7% đến 66,0%. Tỷ lệ theo hệ trong báo cáo gốc bỏ các cặp cùng hệ. Bảng 45 tổ hợp bên dưới giữ cả cặp cùng hệ nhưng khác nhánh.

## Cách kiểm tra

- Nguồn gốc trên máy Hào nằm trong `H:/BaoCaoNguHanh45/ThieuDot30/Phi5/NamHe/HoaHP2`, dùng hp.cjs và common.json. Giữ nguyên bản gốc. Dùng giai đoạn 3 của mô hình, 400.000 HP cơ sở, 19.000 Công Lực và kỹ năng cấp 7.
- Thử hệ số nhân cho sát thương đòn trực tiếp ở hàm strike, trước khi trừ Giáp. Khởi tạo toàn bộ bằng 1. Mỗi vòng nhân hệ số hiện có với `1 + 0,42 × (0,5 − tỷ lệ thắng)` rồi làm tròn ba chữ số thập phân. Chạy năm vòng với hạt giống 8101 đến 8105. Không thay hệ số theo đối thủ, chế độ, số người hoặc thứ hạng.
- Kiểm tra trên hai hạt giống riêng 482002 và 681344. Mỗi phương án có 990 cặp × 24 trận × 2 lượt = 47.520 trận. Một tổ hợp gặp 44 đối thủ, tổng 2.112 trận. Hòa tính nửa điểm. Hai cột trước và sau dùng cùng điều kiện đối chứng này.
- Unity dùng phần hiệu chỉnh tương đối trong ba asset Variant, chỉ khi đã mở ô 8. Không đưa nguyên hệ số toàn cục 0,14, hồi KI tự động, AI né đòn, trần chí mạng và các giả định khác của mô hình sang game. Độ dài trận, cách bắt mục tiêu, sát thương lan, hồi máu và hành vi boss có thể khác. Cần đo lại khi luồng PK thật hoạt động.

## 45 tổ hợp

38/45 tổ hợp nằm trong khoảng 45–55% khi đấu đơn. Thủy · Lôi · Tâm Linh thấp nhất và Thổ · Triệu Hoán · Không Gian cao nhất.

| Tổ hợp | Hệ số | Trước | Sau |
|---|---:|---:|---:|
| Kim · Lôi · Không Gian | 1,024 | 41,74% | 46,45% |
| Kim · Lôi · Tâm Linh | 1,011 | 45,34% | 47,47% |
| Kim · Lôi · Quang | 1,008 | 43,77% | 45,55% |
| Kim · Ám Ảnh · Không Gian | 1,006 | 51,14% | 51,61% |
| Kim · Ám Ảnh · Tâm Linh | 1,003 | 50,73% | 51,25% |
| Kim · Ám Ảnh · Quang | 0,987 | 55,14% | 52,91% |
| Kim · Triệu Hoán · Không Gian | 0,991 | 50,80% | 48,89% |
| Kim · Triệu Hoán · Tâm Linh | 0,995 | 54,19% | 53,95% |
| Kim · Triệu Hoán · Quang | 0,982 | 55,54% | 52,89% |
| Mộc · Lôi · Không Gian | 1,035 | 37,07% | 44,51% |
| Mộc · Lôi · Tâm Linh | 1,055 | 37,52% | 47,99% |
| Mộc · Lôi · Quang | 1,021 | 40,91% | 45,60% |
| Mộc · Ám Ảnh · Không Gian | 1,006 | 47,96% | 49,24% |
| Mộc · Ám Ảnh · Tâm Linh | 1,007 | 48,39% | 49,38% |
| Mộc · Ám Ảnh · Quang | 0,980 | 54,92% | 50,71% |
| Mộc · Triệu Hoán · Không Gian | 0,975 | 59,28% | 54,78% |
| Mộc · Triệu Hoán · Tâm Linh | 0,971 | 60,65% | 55,37% |
| Mộc · Triệu Hoán · Quang | 0,960 | 62,74% | 55,73% |
| Thủy · Lôi · Không Gian | 1,025 | 41,86% | 46,45% |
| Thủy · Lôi · Tâm Linh | 1,023 | 39,82% | 44,34% |
| Thủy · Lôi · Quang | 0,997 | 49,24% | 49,12% |
| Thủy · Ám Ảnh · Không Gian | 1,011 | 47,02% | 49,53% |
| Thủy · Ám Ảnh · Tâm Linh | 1,010 | 43,94% | 45,50% |
| Thủy · Ám Ảnh · Quang | 0,983 | 56,82% | 53,46% |
| Thủy · Triệu Hoán · Không Gian | 0,996 | 51,56% | 50,90% |
| Thủy · Triệu Hoán · Tâm Linh | 1,000 | 51,68% | 51,02% |
| Thủy · Triệu Hoán · Quang | 0,966 | 62,03% | 55,11% |
| Hỏa · Lôi · Không Gian | 1,007 | 44,63% | 45,64% |
| Hỏa · Lôi · Tâm Linh | 1,010 | 45,79% | 47,06% |
| Hỏa · Lôi · Quang | 1,018 | 46,40% | 49,69% |
| Hỏa · Ám Ảnh · Không Gian | 0,979 | 55,09% | 51,11% |
| Hỏa · Ám Ảnh · Tâm Linh | 1,001 | 48,51% | 48,72% |
| Hỏa · Ám Ảnh · Quang | 0,979 | 55,87% | 52,79% |
| Hỏa · Triệu Hoán · Không Gian | 0,996 | 51,75% | 51,30% |
| Hỏa · Triệu Hoán · Tâm Linh | 0,995 | 52,13% | 52,08% |
| Hỏa · Triệu Hoán · Quang | 0,989 | 52,79% | 50,47% |
| Thổ · Lôi · Không Gian | 1,028 | 39,23% | 45,98% |
| Thổ · Lôi · Tâm Linh | 1,024 | 40,79% | 46,24% |
| Thổ · Lôi · Quang | 0,994 | 49,20% | 47,61% |
| Thổ · Ám Ảnh · Không Gian | 1,020 | 45,43% | 48,22% |
| Thổ · Ám Ảnh · Tâm Linh | 1,020 | 40,89% | 46,00% |
| Thổ · Ám Ảnh · Quang | 0,981 | 53,08% | 49,24% |
| Thổ · Triệu Hoán · Không Gian | 0,976 | 62,36% | 57,34% |
| Thổ · Triệu Hoán · Tâm Linh | 0,977 | 57,55% | 54,17% |
| Thổ · Triệu Hoán · Quang | 0,947 | 66,71% | 56,61% |

## Đấu đội và săn boss

Mỗi thể thức 3v3 và 5v5 có 900 trận sau khi chỉnh. Tỷ lệ thắng tính theo số lần nhân vật mỗi hệ xuất trận. Last Hit tính trên 576 lần hạ boss. Tỷ lệ sống tính theo số nhân vật tham gia nên nhóm đông có trọng số cao hơn.

| Hệ | 3v3 | 5v5 | Last Hit | Sống sót |
|---|---:|---:|---:|---:|
| Kim | 50,81% | 52,58% | 23,44% | 96,17% |
| Mộc | 49,95% | 48,13% | 19,97% | 99,89% |
| Thủy | 48,78% | 47,74% | 23,61% | 99,53% |
| Hỏa | 52,42% | 53,46% | 16,67% | 86,46% |
| Thổ | 48,10% | 48,07% | 16,32% | 99,95% |

Mỗi dòng có 72 lượt chia đều cho boss vô hệ và năm hệ cố định. Boss mang hệ dùng mức thử 4%. Không thử chuyển hệ giữa trận trong đợt này. Năm cột cuối là tỷ lệ sống sót của mỗi hệ.

| Người | Boss | Hạ được | Giây TB | Kim | Mộc | Thủy | Hỏa | Thổ |
|---:|---|---:|---:|---:|---:|---:|---:|---:|
| 10 | Đứng yên | 72/72 | 34.6 | 69,85% | 100,00% | 97,28% | 37,76% | 100,00% |
| 10 | Di chuyển | 72/72 | 43.9 | 45,59% | 95,83% | 85,03% | 25,17% | 98,67% |
| 30 | Đứng yên | 72/72 | 32.4 | 95,85% | 100,00% | 100,00% | 81,82% | 100,00% |
| 30 | Di chuyển | 72/72 | 38.9 | 93,41% | 100,00% | 100,00% | 71,79% | 99,78% |
| 50 | Đứng yên | 72/72 | 31.9 | 98,06% | 100,00% | 100,00% | 92,32% | 100,00% |
| 50 | Di chuyển | 72/72 | 38.3 | 97,65% | 100,00% | 100,00% | 83,52% | 100,00% |
| 100 | Đứng yên | 72/72 | 31.8 | 99,37% | 100,00% | 100,00% | 95,78% | 100,00% |
| 100 | Di chuyển | 72/72 | 38.2 | 99,51% | 100,00% | 100,00% | 92,31% | 100,00% |

## Các quyết định khi tích hợp

- Giữ mã Phong và tài nguyên cũ, loại khỏi danh sách lựa chọn kể cả cảnh đã dựng. Ô 1–2 trúng đích tích tối đa 1 Điện Ấn mỗi giây, ô 6 Lôi thêm 2, tối đa 5 trong 8 giây. Ô 7 dùng hết ấn. Phần cộng thêm mỗi ấn không chí mạng. Ám Ảnh phá tối đa 4 ấn và khóa kỹ năng, linh thú vẫn đánh và ghi công cho chủ. Thông số từng nhánh nằm trong Assets/_Project/Data/Variants.
- Các mức khắc thử hiện tại là 2% khi PK, 1% với quái và 4% với boss có hệ. Cấu hình ở ElementDefinition. Mục tiêu vô hệ không chịu ảnh hưởng. Chưa gán hệ tự động hoặc đổi hệ cho từng loài. Boss miễn cả ba lĩnh vực. Khống chế từ các ô khác vẫn áp dụng kháng của boss. Giữ miễn phản sát thương.
- Sổ sát thương boss phát sự kiện BossMilestone cho người gây sát thương trong từng đoạn, kể cả đòn vượt nhiều mốc. Giá trị thưởng chưa chốt. Người kết liễu có 30 giây độc quyền với vàng rơi đang có. Chưa bổ sung bảng vật phẩm rơi mới hoặc tính công hỗ trợ không gây sát thương.
- Tiến trình Cụm 1 hiện mở tối đa năm ô. Có thể thử đủ tám ô bằng chức năng thử chiêu trong Unity Editor. Không tự cấp đột phá, tạo vật phẩm xóa nhánh hoặc tự chuyển bản lưu cũ. Điều kiện học giai đoạn sau trong PLAN vẫn giữ nguyên.

## Thông số đang thử trong Unity

Bảng ghi sức đánh ở cấp 1 theo % Công Lực, hồi chiêu tính bằng giây. Cấp 7 nhân thời gian hồi với 0,8.

| Dị biến | Ô 6 | Ô 7 |
|---|---|---|
| Lôi | 280%, nảy tối đa 3 lần, mỗi lần giảm 20%, hồi 6 giây | 320% + 60% mỗi ấn, cần ít nhất 1 ấn, hồi 15 giây |
| Ám Ảnh | 220%, trói 1,5 giây, giảm hồi phục 30% trong 4 giây, phá 8% Giáp boss trong 5 giây, hồi 6 giây | 300%, ngắt chiêu, khóa ô 2–8 trong 0,85 giây, phá tối đa 4 ấn, hồi 16 giây |
| Triệu Hoán | Linh thú có 35% HP chủ, đánh 65% mỗi 0,8 giây, chia 6% sát thương, tồn tại 25 giây, hồi 12 giây sau khi biến mất | Cần linh thú. Giảm 6% sát thương chủ nhận trong 6 giây, linh thú khiêu khích 3 giây, hồi 20 giây |

- Lôi dùng ô 6–7 làm hao khiên gấp 1,7 và bỏ qua 25% phần giảm sát thương nhận. Mỗi lần khiên Thổ thật sự đỡ đòn vẫn chỉ được xét hồi KI một lần.
- Khi linh thú có mặt, thời gian khóa kỹ năng do Ám Ảnh còn một phần tư. Linh thú tăng 40% sát thương khi chủ bị trói, choáng hoặc khóa chiêu.
- Khống chế khác loại nối trong 6 giây lần lượt có 100%, 50%, 25% thời lượng, sau đó miễn khống chế thêm 3 giây. Giữ thời gian chống lặp cùng loại. Các lĩnh vực không nhận hệ số khắc lẫn nhau.
- Mở Unity và chọn MaPhap → Chơi thử → Mở 8 ô và đổi hệ Q R T (F6). Q đổi hệ gốc trong chế độ thử, R xoay qua Lôi, Ám Ảnh, Triệu Hoán, T đổi lĩnh vực. F7 đổi cấp. Tắt tùy chọn KI tối đa, luôn đầy để kiểm tra chi phí. Tắt F6 để trở về khóa kỹ năng theo nhiệm vụ.

## Đối chứng đã loại · Giảm hồi Mộc trước khi mở lĩnh vực

Thử riêng với đúng hai hạt giống cũ, giảm lượng tự hồi của Mộc trong mô hình về 70% khi mở năm ô và 90% khi mở bảy ô. Mộc còn 47,01–48,13% và 49,59–51,27%. Kim lên 58,13–58,92% ở mốc năm ô. Chưa đưa thử nghiệm này vào game. Cần kiểm tra lại các cặp đấu với Kim, khả năng trụ boss của Hỏa và vai trò hồi máu của Mộc trong đội.
