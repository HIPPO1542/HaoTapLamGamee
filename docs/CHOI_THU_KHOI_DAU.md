# Chơi thử phần mở đầu Cụm 1

Mở [Map_KhoiDau](../Assets/_Project/Scenes/Map_KhoiDau.unity) trong Unity và bấm Play. Mở thẳng Map_Lang vẫn vào bản thử map cũ. Các cảnh thử kỹ năng độc lập.

## Một vòng chơi

1. Chọn hệ, đặt tên 2–16 ký tự. Mỗi hệ dùng một ô lưu cục bộ. Bấm khung nhiệm vụ rồi chọn **Đổi nhân vật** để trở lại màn chọn. Hệ gắn với ô lưu.
2. Dùng A/D để đi, Space để nhảy, F hoặc nút trên màn hình để tương tác. Đi sang phải gặp trưởng làng, lần theo mũi tên đến hai manh mối rồi nói chuyện với Đạo Sư. Mỗi quê có một câu chuyện và bài tập riêng.
3. Dùng Tab hoặc bấm cọc để chọn mục tiêu. Đánh bằng phím 1 hoặc J. Thiếu KI thì tới sát Đạo Sư và bấm F. Mộc nhân không cho TL/TN.
4. Xong bài tập, gặp Đạo Sư để học ô 2. Qua mép trái làng về Nhà. Hái Linh Thảo bên trái, cất hoặc lấy Linh Đan tại rương bên phải. Phím H dùng Linh Đan. Trở lại làng trả MQ-01.
5. Qua mép phải làng tới Cánh Đồng. Hạ 30 Bọ Cạp Đất và 20 Sói Non, trở lại Đạo Sư trả MQ-02 để mở ô 3. Nói chuyện lại phải giữ nguyên thưởng.
6. Mở K, chọn Nhiệm vụ rồi đổi nhân vật. Chọn lại đúng hệ và kiểm tra tên, TL/TN, vàng, vật phẩm, tiến độ. Bản này lưu theo map, vào lại tại điểm xuất phát của map.

| Hệ | Bài luyện | Địa hình và kiến trúc |
|---|---|---|
| Kim | Khóa cọc giữa và đánh trúng 6 lần | Lầu chuông, cầu dây trên biển mây |
| Mộc | Mỗi cọc 2 lần rồi mở van | Nhà trên cây, cầu qua suối, giếng tưới |
| Thủy | Đón cọc di chuyển và đánh trúng 4 lần | Cầu cảng trên cọc, thuyền buồm, guồng nước |
| Hỏa | Đánh trúng 3 lần khi cọc báo MỞ | Sân võ phía tây, thung lũng lò gốm |
| Thổ | Đứng giữa xe và cọc đang sáng, lần lượt 3 đòn mỗi cọc | Thành đá, cầu vòm, tháp canh |

## Trạm Vân Môn và chợ làng

1. Thử mua đồ ngay ở quê. Tìm biển Thợ rèn hoặc Tiệm. Xem [vị trí các quầy và bến](NGU_THON_CUM_1.md#3-trạm-vân-môn-và-luật-chơi-chung). Bấm F hoặc nút tên NPC. Bấm giá để mua một món. Không đủ tiền thì quầy báo số còn thiếu. F lần nữa, bấm Đóng hoặc đi xa để rời quầy.
2. Lò bán áo, quần và giày giá 2.000 Vàng mỗi món, găng 3.000 Vàng. Tiệm có Ngọc Tinh Cầu, Dược Thủy Sơ Cấp, ba loại đá nâng, Đá Bảo Vệ và Búa Đục Lỗ. Đá Bảo Vệ và búa mua bằng Vàng có giới hạn 5 và 2 mỗi ngày theo giờ Việt Nam. Hàng mua bằng Tinh Thạch được khóa, xếp riêng.
3. Bấm K, chọn Hành trang. Bấm món trong túi để mặc hoặc dùng thuốc. Bấm ô đang mặc để tháo. Mỗi lần mua một trang bị chiếm một ô, vật tư xếp 99 mỗi chồng. Túi hiện có 30 ô.
4. Tại thuyền ở bến hoặc người coi bến, bấm F. Trước khi trả MQ-02 chỉ xem được tuyến. Sau khi trả, chọn **Đến Trạm Vân Môn**. Vân Chi hướng dẫn đường đi. Đi sang phải gặp Lâm Phong, bấm F và chọn **Lên thuyền** ở dòng làng muốn đến. Mọi chuyến đều miễn phí.
5. Thử cho nhân vật Hỏa tới Bích Hải. Cả Sa Vũ lẫn dì San phải từ chối bán, kể cả thuốc, Ngọc và vật tư. **Chỉ được mua hàng ở quê mình.** Vật phẩm chung có cùng công dụng ở cả năm hệ. Từ làng khách, ra Cánh Đồng và quay lại sẽ về đúng làng vừa ghé. Chọn **Về quê** ở bến để về Xích Viêm. Lối vườn sau dẫn tới Nhà riêng.
6. Sau khi gây hoặc nhận sát thương thù địch, chờ 10 giây trước khi đổi đồ, mua hàng hoặc đi thuyền. Tắt game và vào lại để kiểm tra số dư, hành trang, trang bị, làng đang ghé và số lượt mua.

## Phạm vi

Mỗi làng có mặt cắt, đường đi, bến và nền riêng. Map_Lang là cảnh khung. [VillageLayout](../Assets/_Project/Scripts/World/VillageLayout.cs) đặt đường và vị trí tương tác. [VillageStage](../Assets/_Project/Scripts/World/VillageStage.cs) dựng cảnh từ bộ hình tạm [Ngũ Thôn](../Assets/_Project/Art/Placeholder/NguThon). Trạm dùng đoạn đất phẳng của cùng cảnh với sân ga, NPC và thuyền tạm riêng. Nhà có cờ quê và rương chỉ cất Linh Đan trong bản đầu. Chưa có bán lại cho NPC, cường hóa, đục lỗ hoặc nhiệm vụ liên làng. Bài đầu dùng hai điểm tương tác đại diện cho manh mối. Cây có sẵn trái đầu tiên để có thể thu hoạch ngay.

## Tài nguyên và kiểm tra

- [OriginSettings](../Assets/_Project/Data/OriginSettings.asset) chứa chỉ số, thưởng, ảnh và thông số khung hình. [OriginJourney](../Assets/_Project/Scripts/World/OriginJourney.cs) theo nhân vật qua các map. [VillageLore](../Assets/_Project/Scripts/Core/VillageLore.cs) chứa lời dẫn và mục tiêu từng quê.
- Hai hiệu ứng đánh cọc và nhận vật phẩm dùng sheet tạm xuất từ [patch-gg/pixelfx](https://github.com/patch-gg/pixelfx/tree/5294518ce7c72e48b6100a744596e0acf57f2826) bằng `node tools/render.mjs <id> --sheet --fps <fps>`. Dùng 16 fps cho impacts/blunt-hit và pickups/collect-burst. Các sheet trang trí làng cũ đã ngừng dùng. [Giấy phép MIT](../Assets/_Project/Art/Placeholder/OriginFX/LICENSE.txt). Unity chạy trực tiếp từ sheet, không cần Node hay Claude.
- [OriginBag](../Assets/_Project/Scripts/Core/OriginBag.cs) kiểm tra quyền mua và sức chứa. [OriginCounter](../Assets/_Project/Scripts/UI/OriginCounter.cs) hiển thị bảng chuyến, hai quầy và hành trang. [OriginStation](../Assets/_Project/Scripts/World/OriginStation.cs) dựng sân ga.
- Trong Test Runner, chạy EditMode OriginTests, OriginBagTests và PlayMode OriginPlayTests, MapTravelTests. PlayMode dùng hồ sơ trong bộ nhớ để tránh ghi đè nhân vật thật. Bài kiểm tra săn quái mô phỏng đòn kết liễu qua Damageable.
