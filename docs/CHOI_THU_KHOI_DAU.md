# Chơi thử phần mở đầu Cụm 1

Mở [Map_KhoiDau](../Assets/_Project/Scenes/Map_KhoiDau.unity) trong Unity và bấm Play. Mở thẳng Map_Lang vẫn vào bản thử map cũ. Các cảnh thử kỹ năng độc lập.

## Một vòng chơi

1. Chọn hệ, đặt tên 2–16 ký tự. Mỗi hệ dùng một ô lưu cục bộ. Bấm khung nhiệm vụ rồi chọn **Đổi nhân vật** để trở lại màn chọn. Hệ gắn với ô lưu.
2. Dùng A/D để đi, Space để nhảy, F hoặc nút trên màn hình để tương tác. Đi sang phải gặp trưởng làng, kiểm tra hai điểm ở cầu rồi nói chuyện với Đạo Sư. Mỗi quê có một câu chuyện và bài tập riêng.
3. Dùng Tab hoặc bấm cọc để chọn mục tiêu. Đánh bằng phím 1 hoặc J. Thiếu KI thì tới sát Đạo Sư và bấm F. Mộc nhân không cho TL/TN.
4. Xong bài tập, gặp Đạo Sư để học ô 2. Qua mép trái làng về Nhà. Hái Linh Thảo bên trái, cất hoặc lấy Linh Đan tại rương bên phải. Phím H dùng Linh Đan. Trở lại làng trả MQ-01.
5. Qua mép phải làng tới Cánh Đồng. Hạ 30 Bọ Cạp Đất và 20 Sói Non, trở lại Đạo Sư trả MQ-02 để mở ô 3. Nói chuyện lại phải giữ nguyên thưởng.
6. Mở K, chọn Nhiệm vụ rồi đổi nhân vật. Chọn lại đúng hệ và kiểm tra tên, TL/TN, vàng, vật phẩm, tiến độ. Bản này lưu theo map, vào lại tại điểm xuất phát của map.

| Hệ | Bài luyện | Điểm nhận diện gần sân |
|---|---|---|
| Kim | Khóa cọc giữa và đánh trúng 6 lần | Sao vàng |
| Mộc | Mỗi cọc 2 lần rồi mở van | Bướm |
| Thủy | Đón cọc di chuyển và đánh trúng 4 lần | Đài phun nước |
| Hỏa | Đánh trúng 3 lần khi cọc báo MỞ | Đuốc |
| Thổ | Đứng giữa xe và cọc đang sáng, lần lượt 3 đòn mỗi cọc | Tinh thể |

## Phạm vi

Năm quê dùng chung địa hình Map_Lang và thay NPC, đạo cụ, bài tập theo hệ. Nhà có cờ quê và rương chỉ cất Linh Đan trong bản đầu. Trạm liên làng, mua bán, sử dụng Dược Thủy và nhiệm vụ sau MQ-02 chưa nằm trong bản này. Bài đầu dùng hai điểm tương tác đại diện cho manh mối. Cây có sẵn trái đầu tiên để có thể thu hoạch ngay.

## Tài nguyên và kiểm tra

- [OriginSettings](../Assets/_Project/Data/OriginSettings.asset) chứa chỉ số, thưởng, ảnh và thông số khung hình. [OriginJourney](../Assets/_Project/Scripts/World/OriginJourney.cs) theo nhân vật qua các map. [VillageLore](../Assets/_Project/Scripts/Core/VillageLore.cs) chứa lời dẫn và mục tiêu từng quê.
- Sheet tạm xuất từ [patch-gg/pixelfx](https://github.com/patch-gg/pixelfx/tree/5294518ce7c72e48b6100a744596e0acf57f2826) bằng `node tools/render.mjs <id> --sheet --fps <fps>`. Dùng 12 fps cho critters/butterfly, water/fountain, pickups/crystal-shard và 16 fps cho pickups/power-star, fire/torch, impacts/blunt-hit, pickups/collect-burst. [Giấy phép MIT](../Assets/_Project/Art/Placeholder/OriginFX/LICENSE.txt). Unity chạy trực tiếp từ sheet, không cần Node hay Claude.
- Trong Test Runner, chạy EditMode OriginTests và PlayMode OriginPlayTests, MapTravelTests. PlayMode dùng hồ sơ trong bộ nhớ để tránh ghi đè nhân vật thật. Bài kiểm tra săn quái mô phỏng đòn kết liễu qua Damageable.
