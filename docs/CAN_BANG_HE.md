> **Tư liệu lịch sử.** Tra [nguồn hiện hành theo chủ đề](INDEX.md) trước khi dùng thông số hoặc quy tắc trong bản này.

# 5 hệ cho Chiêu 1 (bản Hào chốt 2026-12-11)

Số liệu nằm trong `Assets/_Project/Data/Elements/Element_*.asset` (chỉnh trong Inspector). Bảng khởi tạo: `Scripts/Elements/ElementPresets.cs`.

| Hệ | Cơ hội mỗi đòn trúng | Hiệu ứng | Buff nhân vật |
|---|---|---|---|
| Kim | 15% | Chảy máu | +6% sát thương |
| Mộc | 15% | Trúng độc | +10% HP |
| Thủy | 12% | Đóng băng | +10% KI |
| Hỏa | 15% | Thiêu đốt | +4% sát thương, +5% KI |
| Thổ | 15% | Choáng | +5% HP, +8% Giáp |

- **Chảy máu (4s):** +25% sát thương chí mạng nhận vào; mỗi giây mất máu vật lý (bị Giáp trừ).
- **Trúng độc (4s):** -25% Giáp, -30% hồi phục.
- **Đóng băng (1,5s):** tê cứng (không đi, không đánh), hết băng thì chậm 35% tốc chạy và tốc đánh trong 2,5s.
- **Thiêu đốt (4s):** mỗi giây chịu sát thương gốc bằng 30% Công Lực người gây, bỏ qua Giáp. Xem [chốt ngày 22/12](HE_CHIEN_DAU.md).
- **Choáng (1,2s):** không cử động, không dùng kỹ năng; hết choáng thì không bay được trong 2,5s.

## Thông số dùng cho bản thử Cụm 1
- Chảy máu mỗi giây: **10% Công Lực người đánh**.
- Boss dùng cùng công thức thiêu đốt. Unity còn dùng công thức cũ cho đến khi triển khai.

## Quy tắc
- Cùng hiệu ứng không cộng dồn, trúng lại thì làm mới thời gian.
- "+% sát thương" nhân vào sát thương mọi kỹ năng. Buff cộng vào chỉ số thực; giá cộng điểm và giới hạn tính theo chỉ số gốc.
- Tốc đánh chậm = hồi chiêu dài ra (0,7s / 0,65).

## Tương khắc ngũ hành (tài liệu Co_Che_Tuong_Khac_Ngu_Hanh_v3 của Hào)
Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim.
- Hệ khắc đánh hệ bị khắc: +12% sát thương, +5% cơ hội gây hiệu ứng. Bị khắc đánh ngược: -10% sát thương.
- Không áp lên Boss (Hào chốt 0%).
- Đã làm cho Chiêu 1. Quái có hệ thì gắn component ElementAffinity. Phần phá chiêu ô 4, ô 5 làm khi có các chiêu đó.
