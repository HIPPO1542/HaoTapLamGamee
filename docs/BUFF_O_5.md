# Buff ô 5 của năm hệ — ĐÃ CHỐT 17/12/2026

**Bản thiết kế để Claude triển khai.** Mục 1–2 và quy tắc phối hợp ở mục 4 thay thế thông số buff ô 5 cũ. Hỏa cấp 7 hồi đúng **3% KI tối đa** một lần sau khi trả phí. Cấp 1–6 theo bảng tăng trưởng. Hồi chiêu cơ bản 10 giây, còn 8 giây ở cấp 7. Phí KI từng cấp theo bảng riêng của Claude. Chưa triển khai trong Unity.

## 1. Mỗi hệ giải quyết một tình huống

| Hệ và chiêu | Bản thân ở cấp 7 | Đồng đội ở cấp 7 | Thời gian |
|---|---|---|---|
| Kim · Sát Ý Bộc Phát | +20% tốc đánh ô 1–2, +6 điểm phần trăm chí mạng, hệ số chí mạng ×2,2 thay cho ×2, giảm 10% Giáp bản thân | +10% tốc đánh ô 1–2 | 5 giây |
| Mộc · Kết Giới Mộc Linh | Xóa 1 hiệu ứng xấu, hồi ngay 12% HP tối đa, sau đó 2% mỗi giây trong 4 nhịp | Như người dùng, theo HP tối đa của từng người | Tức thì và 4 giây |
| Thủy · Thủy Giáp Hộ Thể | Khiên bằng 14% HP tối đa, giảm 10% sát thương nhận, xóa chậm và +20% tốc chạy | Xóa chậm và +20% tốc chạy | 5 giây |
| Hỏa · Cuồng Viêm Nội Tức | Trả 10% HP hiện tại, hồi 3% KI tối đa một lần, tăng 20% sát thương trong 4 giây | +8% sát thương, không đổi HP lấy KI | 4 giây |
| Thổ · Bất Hoại Kim Thân | Khiên bằng 25% HP tối đa, +40% Giáp, phản 10% sát thương. Hồi KI có giới hạn khi đỡ đòn | Giảm 12% sát thương nhận | 6 giây |

**Ý đồ khi chơi** — Kim duy trì áp lực bằng ô 1–2, Hỏa canh 4 giây để dồn chiêu khi Kim phá giáp hoặc Thủy khống chế. Thủy giúp cả nhóm thoát vùng nguy hiểm, không xóa choáng hay đóng băng. Mộc cứu người sau đòn lớn. Thổ bật trước đòn lớn, chịu đòn thay vì đợi mất máu. Chơi đơn vẫn hưởng đầy đủ cột bản thân.

## 2. Chỉ số theo cấp ô 5

Mọi số trong bảng là phần trăm, trừ hàng ghi điểm phần trăm hoặc hệ số. Dùng trực tiếp bảng này, không nhân tiếp hệ số sát thương theo cấp. Thời gian, chi phí HP, trừ Giáp và số hiệu ứng được xóa giữ nguyên. Chỉ số riêng của người dùng không cộng thêm cột đồng đội.

| Hiệu ứng | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---:|---:|---:|---:|---:|---:|---:|
| Kim · Tốc đánh bản thân | 14 | 15 | 16 | 17 | 18 | 19 | 20 |
| Kim · Chí mạng, điểm phần trăm | 3 | 3,5 | 4 | 4,5 | 5 | 5,5 | 6 |
| Kim · Hệ số chí mạng | 2,05 | 2,05 | 2,10 | 2,10 | 2,15 | 2,15 | 2,20 |
| Kim · Tốc đánh đồng đội | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
| Mộc · Hồi ngay | 6 | 7 | 8 | 9 | 10 | 11 | 12 |
| Mộc · Mỗi nhịp hồi | 1 | 1 | 1,25 | 1,5 | 1,5 | 1,75 | 2 |
| Mộc · Tổng sau 4 nhịp | 10 | 11 | 13 | 15 | 16 | 18 | 20 |
| Thủy · Khiên | 8 | 9 | 10 | 11 | 12 | 13 | 14 |
| Thủy · Giảm sát thương | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
| Thủy · Tốc chạy cho mọi người trúng buff | 8 | 10 | 12 | 14 | 16 | 18 | 20 |
| Hỏa · Sát thương bản thân | 14 | 15 | 16 | 17 | 18 | 19 | 20 |
| Hỏa · Sát thương đồng đội | 5 | 5,5 | 6 | 6,5 | 7 | 7,5 | 8 |
| Hỏa · Hồi KI một lần | 1,5 | 1,75 | 2 | 2,25 | 2,5 | 2,75 | 3 |
| Thổ · Khiên | 13 | 15 | 17 | 19 | 21 | 23 | 25 |
| Thổ · Giáp | 22 | 25 | 28 | 31 | 34 | 37 | 40 |
| Thổ · Phản sát thương | 4 | 5 | 6 | 7 | 8 | 9 | 10 |
| Thổ · Giảm sát thương đồng đội | 6 | 7 | 8 | 9 | 10 | 11 | 12 |

**Thổ** hồi 0,5% KI tối đa khi chính khiên ô 5 hấp thụ sát thương thực, tối đa một lần mỗi giây và ba lần mỗi lần dùng ở mọi cấp. Cả lượt tối đa 1,5%. Không tính sát thương tự gây, sát thương phản hay đòn bị né. Khiên vỡ thì ngừng hồi. Sát thương phản không phản tiếp. Mọi boss miễn sát thương phản (0%), kể cả phản từ ô 5 Thổ và bộ Kinh Cức. Quái thường, tinh anh và PK giữ trần phản tổng cộng 20%. Khiên, Giáp, hồi KI khi đỡ đòn và giảm sát thương cho đồng đội vẫn hoạt động khi đánh boss.

**Hỏa** phải đủ KI để trả phí trước, sau đó trừ HP hiện tại, giữ ít nhất 1 HP và hồi KI một lần đến tối đa thanh KI. Khi gần đầy KI, phần vượt trần mất. Đồng đội không trả HP. Hiệu ứng tăng sát thương không khuếch đại phản đòn hay chi phí HP.

## 3. Ví dụ kiểm tra lượng KI thực nhận

Giả sử 500.000 KI tối đa, còn 300.000 KI trước khi dùng và phí ô 5 cấp 7 là 8.000 KI theo bảng Claude đang thử. Phí này chỉ dùng cho ví dụ. Khi đổi bảng phí, tính lại KI ròng theo phí thực tế.

| Trường hợp | KI hồi | KI sau khi dùng |
|---|---:|---:|
| Hỏa cấp 7 | 15.000 một lần | 307.000 |
| Thổ đỡ đủ 3 nhịp hợp lệ | 7.500 tổng cộng | 299.500 |
| Kim, Mộc, Thủy | 0 | 292.000 |

Nếu Hỏa đang đầy KI, sau khi trả phí và hồi vẫn chỉ có 500.000 KI. Nếu không đủ phí ban đầu, không kích hoạt và không trừ HP. Khi kiểm thử, tách lượng hồi theo chiêu khỏi các nguồn hồi từ trang bị và vật phẩm.

## 4. Quy tắc phối hợp và kiểm thử

- Cụm 1 chưa mở đội, chỉ nhận phần bản thân. Khi có tổ đội, chốt đồng đội trong tầm lúc bấm, giữ bán kính cơ bản 96 px cho Mộc và 192 px cho bốn hệ còn lại. Người đi ra vẫn nhận các nhịp còn lại, người mới bước vào không nhận. Không tác động người lạ cùng map.
- Cùng tên chiêu trên một người chỉ giữ giá trị mạnh hơn từng chỉ số, không cộng dồn. Cùng cấp thì làm mới thời hạn. Với Mộc, trong 4 giây sau khi nhận một lần hồi tức thời, lần chồng tiếp theo chỉ làm mới hồi theo thời gian, không thêm nhịp song song, không hồi tức thời hay giải hiệu ứng lần nữa.
- Không cho Kim giảm hồi chiêu ô 3–8. Khiên và hồi máu không nhân hệ số sát thương ×2,25 lần nữa. Ở cấp 7, Mộc hồi tổng cộng 20% HP và Thổ tạo khiên 25% HP.
- Thử 60.000, 200.000 và 500.000 KI với cấp kỹ năng tương ứng, thêm một lượt có đồ tăng KI. Kiểm tra lượng KI hồi của Hỏa theo cấp khi đánh ô 1–2 kèm ô 5, đánh ô 1–5 và đánh đủ tám ô. Ghi thời gian cạn KI, HP tiêu hao và số lần không đủ KI bấm. Thử riêng bộ Hút KI để phân biệt nguồn hồi.
- Thử Thổ đỡ một đòn lớn và nhiều đòn nhỏ cùng lúc. Thử Mộc chồng hai lần, Kim phối hợp Hỏa khi boss bị phá giáp, Thủy giúp thoát chậm. So sánh thời gian hạ boss, sát thương trong 4 giây và lượng hồi thực nhận. Kiểm tra PK riêng trước khi quyết định áp hệ số PvP.

Đối chiếu [tổng quan kỹ năng](KY_NANG.md), [mục tiêu phối hợp](PHOI_HOP_NGU_HANH.md), [trần chỉ số gốc](TRAN_CHI_SO.md) và [dữ liệu hồi chiêu](../Assets/_Project/Data/Skill5_HoTro.asset). Cần đo lại khi bảng KI của Claude được đồng bộ.
