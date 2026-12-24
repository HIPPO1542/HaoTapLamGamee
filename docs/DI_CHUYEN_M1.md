# Di chuyển M1

Chọn `Assets/_Project/Data/M1_Movement.asset` trong Project, mở **Settings** ở Inspector. Một unit tương ứng 32 pixel. Các scene dùng chung asset này. Nếu muốn lưu thay đổi lâu dài, chỉnh khi Unity đang dừng Play.

| Trường Inspector | Mặc định | Tác dụng |
|---|---:|---|
| Walk Speed | 5 | Tốc độ chạy trên nền thường, unit/giây |
| Ground Acceleration / Ground Brake | 250 / 350 | Tăng tốc và phanh, unit/giây². Với bước vật lý 0,02 giây, chạy và dừng trong một bước ở tốc độ mặc định |
| Turn Boost | 2 | Hệ số tăng gia tốc khi đảo chiều |
| Air Acceleration | 100 | Điều khiển ngang khi nhảy và rơi |
| Jump Velocity | 13 | Vận tốc bật nhảy, unit/giây |
| Gravity Scale / Fall Gravity Multiplier | 3,5 / 1,25 | Trọng lực cơ bản và hệ số nhân riêng khi đi xuống trong không khí |
| Max Fall Speed | 20 | Tốc độ rơi tối đa, unit/giây |
| Fly Speed / Takeoff Velocity | 8 / 7 | Tốc độ bay và vận tốc cất cánh theo chiều dọc |
| Fly Acceleration / Fly Brake | 100 / 160 | Tăng tốc và phanh khi bay |
| Hover Time | 1 | Số giây lơ lửng sau khi thả điều khiển |
| Fly Ki Percent Per Second | 1 | Mỗi giây bay trả trước 1% KI tối đa, tối thiểu 1 KI khi có tính phí |
| Ki Drain Per Second | 0 | Đặt số dương để trả KI cố định mỗi giây thay cho phần trăm |
| Dash Distance | 0 | 0 dùng tầm từng hệ. Số dương đặt tầm lướt cơ bản ô 3 theo unit trước thưởng tầm. Mộc lùi và tầm bắn khi đứng yên vẫn dùng dữ liệu chiêu |

## Kiểm tra khi chơi

1. Ở Bìa Rừng, giữ A hoặc D rồi đổi chiều và thả phím trên nền phẳng. Thử tiếp trên dốc và mép cầu.
2. Nhấn Space để nhảy. Bấm lần hai khi đang trên không để bay. Dùng A/D và W/S để bay, giữ Space hoặc nút phía dưới trên tay cầm khi ngừng di chuyển để giữ độ cao. Thả hết phím để tự rơi sau thời gian lơ lửng. Kiểm tra cả lúc cạn KI.
3. Bay qua bục và hố. Bóng phải bám mặt gần nhất dưới chân, nhỏ dần khi lên cao và ẩn khi không có nền.
4. Giữ hướng chạy và đánh J. Chân dừng trong động tác đánh, sau đó chạy tiếp. Dùng ô 3 kèm hướng để lướt và kiểm tra khi gặp tường.
5. Bấm hai lần vào quái trên cao để kiểm tra tự bay tới và đánh liên tục.

`PlayerMotor2D.State` ưu tiên Dash, sau đó là động tác Attack hoặc Hurt, rồi Fly, Jump, Fall, Run hoặc Idle. Jump và Fall dùng các khung riêng trong cùng bộ Air. Dash dùng cơ chế ô 3 hiện có. Khi mang hiệu ứng khống chế, luật của StatusEffects vẫn có hiệu lực.
