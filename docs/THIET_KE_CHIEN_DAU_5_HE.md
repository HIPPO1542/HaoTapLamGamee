> **Tư liệu lịch sử.** Tra [nguồn hiện hành theo chủ đề](INDEX.md) trước khi dùng thông số hoặc quy tắc trong bản này.

# Chiến đấu 5 hệ · Nhìn rõ đòn, chọn đúng lúc

**Ghi chú 23/12/2026.** Tài liệu hình ảnh này lưu cả ý tưởng cũ. [Quy tắc chiến đấu hiện hành](HE_CHIEN_DAU.md) tạm khóa Phong và miễn ba lĩnh vực cho boss.

Bản thiết kế để triển khai sau mốc `5dbf7b9`. Xem [thứ tự công việc và kiểm thử](KE_HOACH_CHIEN_DAU_VA_HIEU_NANG.md). Chưa thay đổi Unity. Giữ luật Hào đã chốt. Phần tạo hình, nhịp trình diễn và thử nghiệm mới bên dưới là **[ĐỀ XUẤT]**. Tách thay đổi hình ảnh khỏi thay đổi sức mạnh để đo được tác động riêng.

## 1. Một trận đánh nên diễn ra thế nào?

Một người có thể tự vượt chính tuyến. Ô 1 áp sát, ô 2 đánh liên tục ở tầm trung. Ô 3 giúp đổi vị trí hoặc cứu nguy. Ô 4 là dấu hiệu nhận ra từng hệ. Ô 5 tạo thời cơ đánh hoặc sống sót. Người chơi có lý do giữ lại ô 3–5 khi boss sắp ra đòn. Không khóa người chơi vào một chuỗi phím, không thêm điều kiện phải có đủ năm hệ.

**Ví dụ ở Thác Bạc sau MQ-07.** Khi boss chuẩn bị đánh mạnh, Thổ dùng 5 để che đội và 4 giữ quái phụ. Thủy dành 5 giải chậm khi cần chạy khỏi cảnh báo. Kim dùng 3 phá Giáp, Hỏa tận dụng trạng thái đó với 3, rồi tung 4 khi an toàn. Mộc giữ 5 cho lúc cả đội vừa mất máu. Nếu boss miễn khống chế, hiển thị miễn nhiễm và vẫn cho đội tận dụng quái phụ. Không giả vờ boss đã bị đóng băng.

**Ví dụ đi một mình.** Hỏa tự dùng 2 cấu máu, giữ 3 né đòn hoặc áp sát khi có cơ hội. Chỉ dùng 5 khi chịu được phí HP. Mộc vừa gây sát thương vừa tự hồi khi trong tầm. Khi thử solo, đo thời gian hạ quái, HP và KI hao hụt cùng số lần phải nghỉ của cả năm hệ.

## 2. Bộ chiêu cơ bản

Đối chiếu [kỹ năng](KY_NANG.md), [phối hợp](PHOI_HOP_NGU_HANH.md), [cân bằng hệ](CAN_BANG_HE.md). Các số dưới đây là mốc đối chiếu từ thiết kế. Tra hệ số cấp, phạm vi và ngoại lệ theo dữ liệu từng chiêu trước khi nghiệm thu. Không nhân lại hệ số đã tính.

| Hệ | Ô 1 và ô 2 giữ nguyên công dụng | Ô 3 giữ cơ động | Ô 4 tạo khác biệt | Lúc nên giữ ô 5 |
|---|---|---|---|---|
| Kim · sát thương duy trì | Quyền bọc ánh kim, Xuyên Tâm Chỉ | Ảnh Kim Độn, 135% Công Lực, giảm Giáp 15% trong 3 giây | Loạn Vũ Kim Châm, 8 nhịp × 60% trong 2 giây. Vệt kim tập trung vào địch đã chọn | Chờ có thể đứng đánh liên tục, tránh lúc boss sắp biến mất |
| Mộc · cứu người | Quyền bọc mầm, Độc Châm Liên Xạ | Lướt Dây Leo, 90%, hồi 4% HP tối đa cho người có tỷ lệ HP thấp nhất trong tầm, kể cả mình | Vùng Bào Tử Sinh Mệnh, rễ quấn từng địch và hồi 1% HP mỗi 0,5 giây cho người đã chọn | Giải hiệu ứng xấu và cứu người vừa mất nhiều máu |
| Thủy · khống chế | Quyền bọc nước, Thủy Tiễn Xoáy | Thủy Lưu Bộ, 95%, chậm 35% trong 2 giây | Hàn Băng Trận, mưa tích lạnh trên mục tiêu đã chốt, đủ nhịp mới xét đóng băng | Trước đòn lớn hoặc khi đội bị làm chậm |
| Hỏa · bùng nổ | Quyền bọc than hồng, Hỏa Cầu Nén | Hỏa Diệm Xung, 165%, ×1,25 nếu địch bị chậm, mất khả năng hành động hoặc giảm Giáp | Liệt Hỏa Bạo Oanh, một lần nổ 350% rồi 3 nhịp × 30%. Dấu lửa co vào là tín hiệu hình ảnh, không đòi tích dấu trước | Khi đủ HP và có 4 giây để dồn sát thương |
| Thổ · giữ mục tiêu | Quyền bọc đất đá, Phi Thạch Kích | Địa Long Độn, 105%, khiêu khích 2 giây | Địa Chấn Khiêu Khích, gom địch hợp lệ, khiêu khích, tự giảm 20% sát thương nhận trong 3 giây. Boss không bị kéo | Trước đòn lớn, tránh trùng hết thời gian với lúc boss ngừng đánh |

Ô 1 luôn là đấm hoặc đá bọc nguyên tố, không có vũ khí hay vệt chém. Ô 2 chỉ có một hình đạn chủ đạo, khi chạm mới lóe. Không gắn thêm đòn thứ hai cho dư ảnh. Không thay đổi tầm, thời điểm trúng, đường bay hoặc chi phí vì hiệu ứng đến trễ.

### Ô 5 ở cấp 7

Dùng [bảng 7 cấp và luật chồng buff](BUFF_O_5.md) và [phí KI](KI_CHIEU.md) làm chuẩn. Hiệu ứng kích hoạt ngắn, biểu tượng thời hạn tồn tại đến hết hiệu lực.

| Hệ | Bản thân | Đồng minh đủ điều kiện | Thời hạn |
|---|---|---|---|
| Kim | +20% tốc đánh ô 1–2, +6 điểm % chí mạng, hệ số chí mạng ×2,2, mất 10% Giáp | +10% tốc đánh ô 1–2 | 5 giây |
| Mộc | Giải một bất lợi, hồi ngay 12% HP, thêm 2% mỗi giây trong 4 nhịp | Như bản thân, tính theo HP từng người | Ngay và 4 giây |
| Thủy | Khiên 14% HP, giảm 10% sát thương nhận, giải chậm, +20% tốc chạy | Giải chậm và +20% tốc chạy | 5 giây |
| Hỏa | Trả 10% HP hiện tại, hồi một lần 3% KI tối đa sau phí, +20% sát thương | +8% sát thương, không trả HP hay hồi KI | 4 giây |
| Thổ | Khiên 25% HP, +40% Giáp, phản 10%, hồi KI có giới hạn khi đỡ đòn | Giảm 12% sát thương nhận | 6 giây |

Cùng tên giữ giá trị mạnh nhất của từng chỉ số. Cùng cấp làm mới thời gian. Mộc trong 4 giây chỉ làm mới hồi theo thời gian, không giải hoặc hồi ngay lần nữa. Boss nhận 0% phản từ mọi nguồn, kể cả bộ 25 viên. Trần phản lên quái thường, tinh anh và PK là 20%. Hỏa cấp 7 với 500.000 KI tối đa, đang có 100.000 KI, không có bổ trợ, sau khi dùng còn 107.000 KI. Tệp Element_Hoa.asset đã ghi 1,5% đến 3% theo cấp.

## 3. Ai thực sự trúng chiêu?

1. Kiểm tra cùng map, phe, mục tiêu hợp lệ, tầm và điều kiện của từng ô. Khóa thủ công chọn tâm hoặc hướng theo con đã khóa. Giữ hình học riêng của chiêu, kể cả dải kim. Không tự biến mọi đòn thành vòng tròn.
2. Đòn đa mục tiêu chọn con khóa và các địch lân cận hợp lệ khi tung. Không khóa thì dùng cách ngắm mặc định. Hồi máu chốt danh sách đồng minh riêng theo điểm phát và tầm của chiêu. Không dùng danh sách địch làm danh sách hồi.
3. Đối tượng đã chốt ra ngoài hình mưa vẫn nhận các nhịp hợp lệ. Người vào sau không nhận. Bỏ qua mục tiêu chết, hủy hoặc sang map khác, không tìm người thay. Không tái sử dụng danh sách khi đòn trước còn đọc. Riêng đạn và đòn đơn giữ luật va chạm hiện hành.
4. Ô 8 là vùng thật. Khi có khóa thủ công lúc vận, chỉ địch đã khóa chịu tác động nếu ở trong vùng. Không khóa thì xét địch vào trong vùng. Vùng mới chồng lên thay vùng cũ trong cùng map. Rời vùng và quay lại không lặp hiệu ứng một lần.
5. **[ĐỀ XUẤT]** Mô tả Thủy ô 4 trong menu dùng “Mưa bám những địch đã chọn. Đủ nhịp lạnh sẽ thử đóng băng.” Chữ “nếu ở lại” trong bảng cũ dễ khiến người chơi tưởng phải đứng trong vùng. Giữ đám mây ghép, không vẽ vòng sàn.

## 4. Ngôn ngữ hình ảnh [ĐỀ XUẤT]

Mỗi đòn có một hình chủ đạo. Màu nhấn chỉ nằm ở điểm phát và điểm trúng. Giữ đường nét pixel art riêng, 32 px mỗi unit, không rung camera. Có thể phân biệt hệ bằng hình dáng khi xem ảnh xám.

| Hệ | Dấu hiệu lướt xuất hiện từ khung đầu | Ô 4 khi đông người | Biểu tượng ô 5 |
|---|---|---|---|
| Kim | Dư ảnh ngắt đoạn và chấm sáng | Kim ngắn hội tụ theo nhịp, không phủ dải sáng kín | Hai chấm hình thoi |
| Mộc | Dây cong bật khỏi gót, lá tách về sau | Rễ trên địch, chồi lá trên người được hồi | Chồi hai lá |
| Thủy | Sóng chữ S trắng xanh từ gót, đầu sóng vỡ | Mây ghép phía trên, giọt thưa, tinh thể băng bám địch khi khống chế thành công | Giọt trong khiên |
| Hỏa | Lõi than ngắn, tàn lửa tắt nhanh | Lõi nén rồi bật ra một lần, ba nhịp sau chỉ lóe | Lõi lửa |
| Thổ | Mảnh đất dọc chân, bụi thu về sau | Nứt và cọc tại chân từng địch đất, với mục tiêu bay dùng dấu va chạm trên thân nếu đòn hợp lệ | Phiến giáp nứt |

| Ô | Thời lượng điểm nhấn | Cách thể hiện |
|---|---|---|
| 1 | 0,10–0,16 giây | Một chớp tại nắm đấm hoặc chân và một điểm va chạm |
| 2 | 0,15–0,30 giây tại đích | Giữ đạn và hướng bay, rút vệt phụ trước |
| 3 | 0,15–0,25 giây | Thấy rõ điểm đi và đến, vẫn thấy khi bay hoặc trước vách |
| 4 | 0,35–0,60 giây | Nhấn nhịp đầu, nhịp sau nhỏ hơn, không bỏ các lần tính đòn |
| 5 | 0,40–0,65 giây | Biểu tượng bật lên một lần rồi thu về HUD |
| 6–7 | 0,45–0,75 / 0,50–0,85 giây | Lôi hiện nấc nối đích, Phong hiện hướng cuốn, Ám Ảnh hiện dấu khóa, Triệu Hoán hiện chủ và linh thú |
| 8 | 0,80–1,20 giây kể cả vận | Biên vùng rõ suốt hiệu lực. Giảm lớp phủ và linh thể phụ trước |

Cấp 1–3 giữ nét cơ bản. Cấp 4 thêm một chi tiết hình dáng. Cấp 7 nhấn rõ điểm trúng, không tăng diện tích che boss. Đất che phần chìm dưới dốc, tách đường biên khi gặp vách hoặc hố. Cảnh báo boss phải đọc được cả trên sương Thác Bạc và nền tối Tàn Tích.

## 5. Dị Biến, Lĩnh Vực, PK và tiến trình

- Dị Biến ở mốc 1 tỷ TL và Lĩnh Vực ở 10 tỷ TL cần Tinh Thể đúng vùng, thức tỉnh rồi học cấp 1 tại Đạo Sư. Lôi chốt chuỗi trước nhịp đầu, Phong chốt nhóm khi cuốn, Ám Ảnh cần đích, Lồng Giam cần linh thú. Không áp khắc Ngũ Hành lên Dị Biến. Phân biệt linh thú kỹ năng và Pet Khế Ước.
- Ô 8 vận 0,6 giây, bị ngắt vẫn trả KI và hồi chiêu. Vùng đứng yên 5 giây. Không Gian bán kính 192 px giảm 30% sát thương gây ra và 40% tốc chạy, trên boss 3% và 4%. Tâm Linh 224 px choáng lần đầu 2 giây, boss 0,2 giây nếu đủ điều kiện. Quang 128 px trừ 50% HP và KI hiện có một lần, boss 5%, chừa ít nhất 1 HP. Không lấy mức giảm 90% này áp cho mọi chiêu khác.
- PK theo vòng Kim → Mộc → Thổ → Thủy → Hỏa → Kim. Chiều khắc +12% sát thương và +5 điểm % xác suất gây hiệu ứng, chiều ngược −10% sát thương. Võ đài đồng hệ bỏ khắc. Tách đấu đơn, 3v3 và thử thách PvE. Giữ miễn khống chế cùng loại và giảm thời lượng khi nối loại khác theo từng trạng thái trong [kỹ năng](KY_NANG.md).
- Thông Thạo chỉ tính thực chiến hợp lệ, bỏ cọc và đánh hụt. Buff, khiên cần giao chiến. **[ĐỀ XUẤT]** Ghi tối đa một lần mỗi lượt dùng hợp lệ dù có 8 nhịp hoặc nhiều đích. Thử đặt ngưỡng theo số lần dùng khả thi trong cùng thời lượng giao tranh. Đo thời gian lên cấp trước khi chốt ngưỡng. Không cộng theo số hiệu ứng hiển thị.
- [Nội Tại](NOI_TAI.md) có một ô ở 1 tỷ TL. Giữ dải chung khi quay, giữ cũ hoặc đổi mới. Kiểm tra hồi ô 3 giảm tối đa 20%, tăng khiên/hồi ô 5 tối đa 25% đúng loại, và tăng Thông Thạo tối đa 45%. Không tự nhân hồi KI Hỏa hoặc tỷ lệ buff sát thương bằng hệ số hồi máu.
- **[ĐỀ XUẤT]** Đợt đầu giữ toàn bộ hệ số. Nếu thử nghiệm cho thấy xoay phím liên tục vẫn luôn tối ưu, thử riêng một thay đổi mỗi lượt, ví dụ tín hiệu Kim phá Giáp để Hỏa nhận biết lúc dùng 3. Chỉ cân nhắc chỉnh sát thương sau khi so cùng trang bị, cấp, KI, chủng quái và thời lượng.
