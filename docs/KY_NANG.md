# Hệ thống kỹ năng (bản làm việc trong repo)

Nguồn: tài liệu "Thiết kế hệ thống kỹ năng" Hào tải lên ngày 2026-12-11 (thư viện project), cộng các quyết định Hào chốt cùng ngày.
Bảng hiệu ứng 5 hệ: xem `CAN_BANG_HE.md`.

## Quyết định Hào chốt 2026-12-11
1. Kỹ năng có **7 cấp** (thay cho 5 cấp trong bàn giao).
2. Thổ gây choáng **15%**.
3. Tên mốc: **Đột phá lần 1** = 1 tỷ Tinh Lực (mở ô 6–7, Dị Biến); **Đột phá lần 2** = 10 tỷ Tinh Lực (mở ô 8, Lĩnh Vực).
4. Tốn KI: **ô 6, 7, 8 theo % KI tối đa** như tài liệu; **ô 1–5 tốn số KI cố định tăng theo cấp** (cộng điểm KI có ý nghĩa).
5. Thiêu đốt 1,5% máu tối đa: giữ, chỉ giới hạn với Boss.
6. Dùng chữ **Tinh Năng** (không dùng "Tiềm năng"). Lướt ô 3 hệ Kim (Ảnh Kim Độn) để lại **tàn ảnh đấm**, không phải "chém phụ" (đúng phong cách tay không).

## Cấp kỹ năng (đã làm trong code: `SkillLevelRules`)
| Cấp | Sát thương | Hệ số KI (ô 6–8) | Hồi chiêu | Mốc |
|---|---|---|---|---|
| 1 | 100% | 100% | 100% | Mở kỹ năng |
| 2 | 115% | 105% | 97% | +5% tầm |
| 3 | 130% | 110% | 94% | +2% cơ hội hiệu ứng |
| 4 | 150% | 115% | 90% | Đột biến bậc 1 |
| 5 | 170% | 122% | 87% | +5% cơ hội hiệu ứng (tổng) |
| 6 | 195% | 130% | 84% | Ra chiêu nhanh, +10% tầm |
| 7 | 225% | 140% | 80% | Đột biến bậc 2 |

Trần cấp: khởi đầu ô 1–5 tối đa cấp 4; Đột phá lần 1 ô 1–5 cấp 6, ô 6–7 cấp 5; Đột phá lần 2 mở cấp 7 tất cả.
Khống chế cứng (đóng băng, choáng): cùng mục tiêu không dính lại trong 6 giây.

## KI cố định cho ô 1–5 (Claude đề xuất, Hào cho chỉnh)
| Ô | C1 | C2 | C3 | C4 | C5 | C6 | C7 | Hồi chiêu C1 → C7 |
|---|---|---|---|---|---|---|---|---|
| 1 Cận chiến | 2 | 15 | 130 | 700 | 1.800 | 3.100 | 8.400 | 0,6s → 0,48s |
| 2 Đơn mục tiêu | 5 | 12 | 30 | 75 | 180 | 450 | 1.100 | 3,5s → 2,8s |
| 3 Cơ động | 6 | 15 | 36 | 90 | 220 | 550 | 1.300 | 6s → 4,8s |
| 4 Chuyên biệt | 12 | 30 | 72 | 180 | 450 | 1.100 | 2.700 | 11s → 8,8s |
| 5 Hỗ trợ | 15 | 36 | 90 | 220 | 550 | 1.300 | 3.300 | 16s → 12,8s |

Mỗi cấp tăng khoảng ×2,4 vì cấp cao chỉ mở ở giai đoạn sau, khi KI tối đa đã lớn hơn nhiều. Ô 1 đã dùng bảng này.
Ô 6–8 theo % KI tối đa (cấp 1): ô 6 16%, ô 7 20%, ô 8 35%; Lôi tốn thêm 20%. Hệ Kim giảm 15% KI ô 1–2 (làm khi có ô 2).

## Cập nhật 15/12/2026
Hào duyệt bảng số liệu kỹ năng (thư viện: de-xuat/De_Xuat_So_Lieu_Ky_Nang.md). Bảng KI ô 1–5 trong file đó thay bảng KI ở trên (ô 1 đã làm). Chiêu 1: chuỗi 3 đòn 100/100/150%, nối 1s; Kim đòn 3 +10% cơ hội hiệu ứng, KI ô 1 ×0,85; Mộc hút máu 3%; Thủy chậm 10% 1s; Hỏa lan 24px 50%; Thổ đòn 3 đẩy 16px (các hệ khác 8px).

Ô 2 (đã làm, `Skill2Trait` trong asset Element_*): KI 5/50/440/2.300/6.100/10.000/28.000, hồi 3,5s → 2,8s. Kim 300% tầm 320px, +10% chí mạng, chí mạng ×2,5, KI ×0,85; Mộc 3 × 90% tầm 224px quạt 15°, +30% khi địch Trúng độc; Thủy 280% tầm 288px, +40% khi địch bị chậm/đóng băng; Hỏa 340% tầm 256px, nổ 32px, trúng 1 mục tiêu; Thổ 200% + 30 × Giáp, tầm 192px, ném vòng cung.
Claude chọn, bảng chưa ghi: tốc độ đạn Mộc 700, Hỏa 600, Thổ 480 px/s; một lần bắn chỉ gieo hiệu ứng hệ một lần (kể cả 3 gai của Mộc); tầm cấp 6 = +15% (cộng dồn cấp 2 và 6).
Ngắm ô 2 (sửa 15/12, trước đó đạn chỉ bay ngang nên đang bay là trượt qua đầu quái): bắn về phía con đang chọn, không có thì con gần nhất, chỉ khi nó ở phía trước và trong tầm; không có ai thì bắn thẳng. Gai thấp nhất của Mộc lướt sát đất. Mục tiêu tránh vẫn được.
