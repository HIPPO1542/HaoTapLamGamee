# Phần thưởng săn boss Cụm 1

**23/12/2026.** [Boss gồng hồi máu](HE_CHIEN_DAU.md) không phát lại các mốc thưởng đã qua. Giữ quyền nhặt của người kết liễu.

**Cập nhật thiết kế 22/12/2026.** Chưa triển khai trong Unity. Xem [quyền nhặt](NGU_THON_CUM_1.md) và [mục 4 của bản điều phối](CUM_1.md) về khu và các tình huống ngoại lệ.

| Boss | Nơi săn | HP | Hồi sinh | HP boss mất mỗi mốc | Lý do quay lại |
|---|---|---:|---:|---:|---|
| Thủy Quái Chúa | Một bãi công khai được chọn mỗi đợt | 320.000 | 04h, 12h, 20h | 32.000 HP | Tranh kết liễu |

Gấu Cổ Thụ và Hắc Lang Vương là Thủ Lĩnh cố định. Hắc Lang Vương vẫn tính MQ-06. Chỉ trùm sự kiện dùng lịch săn thế giới. Xem [bãi ẩn](MAP_AN.md) và [lịch trùm Cụm 1–4](BOSS_VA_HUYEN_THU.md). Huyền Thú chỉ có ở Cụm 2–4, dùng bảng thưởng riêng.

## 1. Thưởng theo mốc HP và Last Hit

- **Thưởng theo mốc.** Mỗi khi boss mất thêm 10% HP tối đa, phát thưởng một lần cho người đủ điều kiện. Mốc càng muộn, phần thưởng càng lớn. Mốc tính theo HP của boss, không theo phần sát thương riêng của từng người.
- **Điều kiện nhận.** Chỉ người tham chiến trong đoạn 10% HP vừa mất mới nhận thưởng của mốc đó. Xét lại từng đoạn, không tự động chuyển quyền nhận sang mốc sau. Người vào muộn không nhận bù các mốc đã qua.
- **Last Hit.** Người có đòn hợp lệ đưa HP về 0 độc quyền nhặt đồ rơi trong 30 giây. Sau đó ai cũng được nhặt phần còn lại. Quyền này độc lập với thưởng mốc cuối.
- Bỏ xếp hạng sát thương boss, Rương Chiến Công Top 1 và gói tham gia theo ngưỡng cá nhân 5%. Giữ cách tính nhiệm vụ và TL/TN hiện có.

| Mốc | HP còn lại | Thủy Quái Chúa |
|---:|---:|---:|
| 1 | 90% | 288000 |
| 2 | 80% | 256000 |
| 3 | 70% | 224000 |
| 4 | 60% | 192000 |
| 5 | 50% | 160000 |
| 6 | 40% | 128000 |
| 7 | 30% | 96000 |
| 8 | 20% | 64000 |
| 9 | 10% | 32000 |
| 10 | 0% | 0 |

Mỗi mốc chỉ phát một lần trong một lượt boss. Nếu một đòn vượt nhiều mốc, xét đủ từng mốc. Boss hồi máu rồi tụt qua mốc cũ không phát lại. Boss hồi sinh bắt đầu lượt mới.

**Tạm hoãn** xác định vật phẩm, giá trị thưởng và mức tăng của từng mốc cho đến khi chốt cơ chế vật phẩm. Các bảng đồ rơi trên đất vẫn áp dụng khi boss chết. Không dùng bảng rương hoặc gói cũ làm phần thưởng cho từng mốc.

**Cách đọc bảng đồ đất** — Trừ hai nhóm chọn một ở mục 3.1, mỗi dòng được xét độc lập một lần mỗi trận. Nhiều dòng có thể cùng trúng.

## 2. Lưu trữ · Gấu Cổ Thụ

Toàn bộ mục 2 đã ngừng áp dụng. Xem [Thủ Lĩnh map ẩn](MAP_AN.md).

### 2.1. Đồ rơi trên đất

| Vật phẩm | Số lượng khi trúng | Tỷ lệ mỗi lần hạ |
|---|---:|---:|
| Vàng | 150–250, chia 3 đống | 100% |
| Dược Thủy Sơ Cấp | 1 | 40% |
| Trang bị cấp 1 | 1 món | 4% |
| Ngọc Tinh Cầu cấp 1 | 1 | 1% |
| Đá Cường Hóa | 1 viên | 20% |
| Đá Khảm | 1 viên | 8% |
| Đá Bảo Vệ | 1 | 0,5% |
| Búa Đục Lỗ | 1 | 0,1% |
| Tinh Thạch | 1 | 0,1% |
| Mầm Cổ Thụ | 1 | 1% |

**Mầm Cổ Thụ** là vật phẩm sưu tầm độc quyền. Đặt trong sân Nhà để mọc cây phát sáng như rêu ở Tàn Tích. Chỉ trang trí, không sinh thuốc, không tăng chỉ số. Cây Linh Thảo hiện có vẫn giữ nguyên.

<details>
<summary>Lưu trữ 17/12 · Bảng cũ đã ngừng áp dụng</summary>

### 2.2. Rương Chiến Công · Gấu Cổ Thụ

**Chắc chắn** nhận 100–150 Vàng và 1 Dược Thủy Sơ Cấp. Mở thêm đúng một phần dưới đây.

| Phần thưởng thêm | Số lượng | Xác suất |
|---|---:|---:|
| Dược Thủy Sơ Cấp | 2 | 65% |
| Đá Cường Hóa | 1 | 22% |
| Đá Khảm | 1 | 10% |
| Trang bị cấp 1 loại Tốt | 1 | 2,8% |
| Tinh Thạch | 1 | 0,2% |
| **Tổng** | | **100%** |

### 2.3. Gói tham gia · Gấu Cổ Thụ

**Chắc chắn** nhận 30–50 Vàng. Nhận thêm đúng một phần dưới đây.

| Phần thưởng thêm | Số lượng | Xác suất |
|---|---:|---:|
| Dược Thủy Sơ Cấp | 1 | 90% |
| Dược Thủy Sơ Cấp | 2 | 7% |
| Đá Hộ Thể | 1 | 2% |
| Đá Sinh Lực | 1 | 1% |
| **Tổng** | | **100%** |

</details>

## 3. Lưu trữ · Hắc Lang Vương

Bảng dưới đây là thiết kế cũ của boss khu vực, chưa dùng để phát quà trùm thế giới.

### 3.1. Đồ rơi trên đất

| Vật phẩm | Số lượng khi trúng | Tỷ lệ mỗi lần hạ |
|---|---:|---:|
| Vàng | 400–600, chia 5 đống | 100% |
| Dược Thủy Sơ Cấp | 3–5 | 40% |
| Trang bị cấp 1 | 1 món | 15% |
| Trang bị cấp 1 | 2 món | 5% |
| Ngọc Tinh Cầu cấp 1 | 1 | 5% |
| Ngọc Tinh Cầu cấp 2 | 1 | 3% |
| Đá Cường Hóa | 3–6 viên | 50% |
| Đá Khảm | 2–4 viên | 25% |
| Đá Bảo Vệ | 1 | 8% |
| Búa Đục Lỗ | 1 | 4% |
| Tinh Thạch | 1 | 1% |
| Chuông Hắc Lang | 1 | 2% |

**Hai nhóm chọn một.** Trang bị dùng một lần xét duy nhất với 80% không rơi, 15% một món, 5% hai món. Ngọc cũng dùng một lần xét với 92% không rơi, 5% cấp 1, 3% cấp 2. Trang bị và ngọc có thể cùng rơi. Nếu có hai món, xét riêng từng món, có thể trùng.

**Chuông Hắc Lang** là vật phẩm sưu tầm độc quyền. Treo ở cửa Nhà. Khi chạm vào, chuông phát năm tiếng rồi vọng lại tiếng sói con ở nhịp thứ sáu. Đây là chi tiết kể chuyện, không tăng sức mạnh và không bắt buộc cho MQ-06.

<details>
<summary>Lưu trữ 17/12 · Bảng cũ đã ngừng áp dụng</summary>

### 3.2. Rương Chiến Công · Hắc Lang Vương

**Chắc chắn** nhận 500–700 Vàng và 1 Đá Cường Hóa. Mở thêm đúng một phần dưới đây.

| Phần thưởng thêm | Số lượng | Xác suất |
|---|---:|---:|
| Đá Cường Hóa | 2 | 38% |
| Đá Khảm | 2 | 30% |
| Trang bị cấp 1 loại Tốt | 1 | 20% |
| Đá Bảo Vệ | 1 | 10% |
| Tinh Thạch | 1 | 2% |
| **Tổng** | | **100%** |

### 3.3. Gói tham gia · Hắc Lang Vương

**Chắc chắn** nhận 150–250 Vàng và 2 Dược Thủy Sơ Cấp. Nhận thêm đúng một phần dưới đây.

| Phần thưởng thêm | Số lượng | Xác suất |
|---|---:|---:|
| Dược Thủy Sơ Cấp | 3 | 65% |
| Đá Cường Hóa | 1 | 20% |
| Đá Khảm | 1 | 13% |
| Đá Bảo Vệ | 1 | 2% |
| **Tổng** | | **100%** |

</details>

## 4. Xác suất bên trong từng nhóm

Dùng cùng bảng theo boss cho đồ đất và đồ trong rương, trừ dòng đã ghi đích danh vật phẩm. Mỗi viên đá bốc riêng một loại. Các tỷ lệ này chỉ áp dụng sau khi trúng nhóm.

| Loại trang bị cấp 1 | Gấu | Lang |
|---|---:|---:|
| Áo | 35% | 15% |
| Quần | 35% | 15% |
| Găng | 15% | 45% |
| Giày | 15% | 25% |

Mỗi món có 20% cho từng hệ Kim, Mộc, Thủy, Hỏa, Thổ. Dùng tên bộ của làng tương ứng. Đồ boss dùng bảng chung cho mọi người để quyền nhặt sau 30 giây không phụ thuộc hệ người nhặt. Các cửa hàng vẫn chỉ bán đồ địa phương.

| Loại đá | Gấu | Lang |
|---|---:|---:|
| **Cường hóa** | | |
| Đá Hộ Thể | 65% | 20% |
| Đá Chiến Thần | 20% | 55% |
| Đá Tinh Tú | 15% | 25% |
| **Khảm** | | |
| Đá Sinh Lực | 25% | 5% |
| Đá Phòng Thủ | 20% | 5% |
| Đá Phản Đòn | 15% | 5% |
| Đá Nội Lực | 10% | 10% |
| Đá Hút HP | 10% | 15% |
| Đá Hút KI | 5% | 15% |
| Đá Sức Đánh | 5% | 25% |
| Đá Vàng | 5% | 10% |
| Đá Tinh Năng | 5% | 10% |

**Số sao đã chốt ngày 17/12/2026** theo [bảng trang bị](nguon-claude/trang-bi.md). Áp dụng cho cả Gấu Cổ Thụ và Hắc Lang Vương. Mỗi món nhận được xét sao riêng.

| Nguồn | 0 sao | 1 sao | 2 sao | 3 sao |
|---|---:|---:|---:|---:|
| Boss rơi trực tiếp, gồm cả Ngọc Tinh Cầu | 78% | 15% | 6% | 1% |
| Rương cũ (đã ngừng cấp) | 84% | 10% | 5% | 1% |

- Áo, quần, găng, giày dưới đất có 60% Phổ thông (+0 đến +3%), 30% Tốt (+4 đến +7%), 10% Cực phẩm (+8 đến +10%). Chọn đều một mức phần trăm nguyên trong khoảng và làm tròn chỉ số lên.
- Trang bị trong rương vẫn thuộc bậc Tốt, kể cả khi có 0 sao. Cả hai nguồn bắt đầu ở cường hóa +0. Chỉ đồ dưới đất có thể ra Cực phẩm và vật phẩm độc quyền.
- Ngọc Tinh Cầu có chỉ số cố định theo cấp. Mỗi sao là một lỗ đã mở. Có thể dùng Búa Đục Lỗ từ 0 sao đến tối đa 5 sao.
- Vàng là tổng mỗi lần rơi. Chia đều theo số đống rồi cộng mỗi đống đầu 1 Vàng đến khi hết phần dư.

**Ví dụ xác suất thực** — Một lần hạ Gấu có 4% × 35% = 1,4% rơi áo bất kỳ. Với Lang, xác suất có ít nhất một món Cực phẩm là 15% × 10% + 5% × (1 − 0,9²) = 2,45%. Với áo, quần, găng, giày, xác suất có ít nhất một món 3 sao dưới đất là 15% × 1% + 5% × (1 − 0,99²) = 0,2495%. Nếu yêu cầu vừa Cực phẩm vừa 3 sao, tỷ lệ là 15% × 0,1% + 5% × (1 − 0,999²) = 0,024995%. Mỗi rương Lang có 20% × 1% = 0,2% ra trang bị 3 sao, mỗi rương Gấu có 2,8% × 1% = 0,028%.

<details>
<summary>Lưu trữ 17/12 · Bảng cũ đã ngừng áp dụng</summary>

## 5. Kiểm tra cân bằng

Dự tính cho một khu, giả sử hạ ngay sau mỗi lần hồi sinh, liên tục trong nhiều giờ, mọi rương đều được mở. Chưa tính thưởng nhiệm vụ, hệ số tăng rơi hay giá bán lại.

| Trung bình mỗi giờ | Gấu · 12 trận | Lang · 2 trận |
|---|---:|---:|
| Vàng dưới đất | 2.400 | 1.000 |
| Vàng trong các rương Top 1 | 1.500 | 1.200 |
| Vàng tham gia cho mỗi người đủ điều kiện mọi trận | 480 | 400 |
| Trang bị dưới đất, số món | 0,48 | 0,50 |
| Ngọc Tinh Cầu cấp 2 dưới đất | 0 | 0,06 |
| Đá Cường Hóa dưới đất | 2,4 | 4,5 |
| Búa Đục Lỗ dưới đất | 0,012 | 0,08 |
| Tinh Thạch dưới đất và trong rương Top 1 cộng lại | 0,036 | 0,06 |

Gấu cho nhiều Vàng theo giờ nếu chịu quay lại liên tục. Lang cho nhiều đá và cơ hội lấy ngọc cấp 2. Nếu áp bảng 20% trang bị của boss khu vực cho cả Gấu, số món từ Gấu mỗi giờ sẽ gấp sáu lần Lang với cùng phân bố số lượng. Vì vậy dùng 4% một món cho Gấu.

**Tác động số người** — Tối đa 20 người có thể cùng đạt 5% nếu chỉ tính HP gốc mất một lần. Với 5 người đủ điều kiện mỗi lần, tổng Vàng phát ra mỗi giờ gồm cả ba nguồn là 6.300 từ Gấu và 4.200 từ Lang. Nếu 20 người cùng đạt, hai con số tăng lên 13.500 và 10.200. Theo dõi thêm số người chuyển khu liên tục và Vàng bán đá cho NPC khi thử 15 khu.

**Ngoại lệ Cụm 1**

1. [Bảng kinh tế](nguon-claude/kinh-te.md) bổ sung hai boss Cụm 1 vào nguồn săn boss, chỉ cho rơi trên đất và trong rương Top 1. Cả hai boss cộng lại phát trung bình 0,096 viên mỗi giờ mỗi khu. Giữ thưởng tham gia ngoài nguồn này để số người đánh không nhân lượng Tinh Thạch.
2. [Dữ liệu Gấu](../Assets/_Project/Data/Enemies/Enemy_GauCoThu.asset) và [dữ liệu Lang](../Assets/_Project/Data/Enemies/Enemy_HacLangVuong.asset) đang ghi 75% rơi Vàng. Bản thiết kế dùng 100% theo luật boss và giữ khoảng Vàng riêng trong dữ liệu từng con. Đây đã là tổng sau điều chỉnh, không nhân thêm 20.
3. Mầm Cổ Thụ và Chuông Hắc Lang là trang trí Nhà. Cất trong kho khi chưa đặt, không áp hiệu ứng chiến đấu.

</details>

## 6. Tình huống nghiệm thu khi triển khai

- Người bắt đầu đánh khi boss còn 50% HP và tham chiến đủ năm đoạn còn lại nhận mốc 6–10.
- Người chỉ tham chiến từ 100% đến 90% HP nhận mốc 1. Nếu đứng ngoài đoạn 90% đến 80% thì bỏ qua mốc 2. Nếu quay lại đánh trong đoạn 80% đến 70% thì nhận mốc 3.
- Gấu còn 7.201 HP chưa phát. Còn 7.200 HP phát mốc 1. Hồi máu rồi xuống lại 7.200 không phát lại.
- Lang từ đầy máu xuống 12.500 HP xét đủ ba mốc đầu. Kiểm tra giá trị thưởng tăng qua từng mốc.
- Khi boss chết, xét mốc 10 một lần và chỉ trao một quyền Last Hit kể cả khi hai đòn đến cùng lúc. Kiểm tra quyền nhặt của người khác ở 29,9 và 30 giây.
- Không cấp rương theo tổng sát thương hoặc gói 5%. Xác nhận lượt hồi sinh mới có đủ mười mốc.
