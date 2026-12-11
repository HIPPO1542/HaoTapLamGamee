# Cân bằng 5 hệ cho Chiêu 1 (bản đầu, 2026-12-11)

Hào yêu cầu: mỗi hệ sát thương khác nhau, hiệu ứng lên mục tiêu khác nhau, buff chỉ số khác nhau, nhưng cân bằng.
Số liệu nằm trong `Assets/_Project/Data/Elements/Element_*.asset` (chỉnh trực tiếp trong Inspector).

| Hệ | Sát thương Chiêu 1 | Hiệu ứng lên mục tiêu | Buff nhân vật | Lối chơi |
|---|---|---|---|---|
| Hỏa | 115% | Đốt thêm 20% sát thương đòn đó trong 2 giây, bỏ qua Giáp | +10% KI | Dồn sát thương |
| Kim | 110% | Xuyên 40% Giáp mục tiêu | +5% Công Lực, +3% Chí Mạng | Phá Giáp, chí mạng |
| Thổ | 105% | Mục tiêu giảm 15% sát thương gây ra trong 2 giây | +15% HP | Đỡ đòn |
| Thủy | 95% | Làm chậm 30% trong 1,5 giây | +30% KI, +10% HP | Khống chế, đánh bền |
| Mộc | 90% | Hồi HP bằng 15% sát thương gây ra | +30% HP | Hồi phục, trâu |

## Cách cân bằng
Điểm = % sát thương + giá trị hiệu ứng + giá trị buff, mỗi hệ ~140 điểm (`Scripts/Elements/ElementBalance.cs`, test `ElementBalanceTests`).

- Hiệu ứng: Đốt = % đốt; Xuyên giáp = % × 0,5; Làm chậm = % × giây × 0,444; Hút máu = % × 4/3; Làm yếu = % × giây × 0,667.
- Buff: 1% HP = 1; 1% KI = 0,5; 1% Công Lực = 1,1; 1% Giáp = 0,5; 1% Chí Mạng = 1.

Trọng số là ước lượng ban đầu, sẽ chỉnh khi có quái (1.6) và chơi thử.

## Quy tắc
- Buff cộng vào chỉ số thực; giá cộng điểm và giới hạn vẫn tính theo chỉ số gốc.
- Hiệu ứng cùng loại không cộng dồn (đòn mới làm mới thời gian).
- Làm chậm và làm yếu đã có trên mục tiêu; quái (1.6) sẽ đọc để chạy chậm và đánh yếu đi.
