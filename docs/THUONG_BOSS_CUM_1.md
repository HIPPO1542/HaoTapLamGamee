# Phần thưởng săn boss Cụm 1

**23/12/2026.** [Boss gồng hồi máu](HE_CHIEN_DAU.md) không phát lại các mốc thưởng đã qua. Giữ quyền nhặt của người kết liễu.

Xem [trạng thái bản chơi đơn](TRANG_THAI_SAN_THU.md) trước khi thử. Xem [quyền nhặt](NGU_THON_CUM_1.md) và [mục 4 của bản điều phối](CUM_1.md) về khu và các tình huống ngoại lệ.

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

**Tạm hoãn** xác định vật phẩm, giá trị thưởng và mức tăng của từng mốc cho đến khi chốt cơ chế vật phẩm. Tra [sao trang bị](nguon-claude/trang-bi.md) và [nguồn tiền tệ](nguon-claude/kinh-te.md) riêng. Không dùng bảng rương hoặc gói cũ làm phần thưởng cho từng mốc.

## 2. Tình huống nghiệm thu khi triển khai

- Người bắt đầu đánh khi boss còn 50% HP và tham chiến đủ năm đoạn còn lại nhận mốc 6–10.
- Người chỉ tham chiến từ 100% đến 90% HP nhận mốc 1. Nếu đứng ngoài đoạn 90% đến 80% thì bỏ qua mốc 2. Nếu quay lại đánh trong đoạn 80% đến 70% thì nhận mốc 3.
- Thủy Quái Chúa còn 288.001 HP chưa phát. Còn 288.000 HP phát mốc 1. Hồi máu rồi xuống lại 288.000 không phát lại.
- Thủy Quái Chúa từ đầy máu xuống 224.000 HP xét đủ ba mốc đầu. Kiểm tra giá trị thưởng tăng qua từng mốc.
- Khi boss chết, xét mốc 10 một lần và chỉ trao một quyền Last Hit kể cả khi hai đòn đến cùng lúc. Kiểm tra quyền nhặt của người khác ở 29,9 và 30 giây.
- Không cấp rương theo tổng sát thương hoặc gói 5%. Xác nhận lượt hồi sinh mới có đủ mười mốc.
