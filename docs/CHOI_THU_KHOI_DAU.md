# Chơi thử phần mở đầu Cụm 1

Mở [Map_KhoiDau](../Assets/_Project/Scenes/Map_KhoiDau.unity) trong Unity và bấm Play. Mở thẳng Map_Lang vẫn vào bản thử map cũ. Các cảnh thử kỹ năng độc lập.

Trong tab **Game**, kéo thanh **Scale** về mức nhỏ nhất để thấy toàn bộ khung hình. Khi phóng to, Unity cắt cả cảnh lẫn giao diện ở mép. Ở Free Aspect, thử thay đổi chiều rộng cửa sổ. Chân dung, thanh HP/KI và bảng nhiệm vụ phải thẳng lề trái, không chồng lên dòng buff hoặc nút Linh Đan.

## HUD và menu nhân vật

Khi chơi, bên trái có chân dung, HP, KI, Tinh Lực, hệ, mục tiêu nhiệm vụ và Linh Đan. Khi chọn quái hoặc cọc, kiểm tra khung mục tiêu ở giữa mép trên. Tên địa điểm, Vàng và nút Menu ở góc phải. Dưới cùng là 8 ô chiêu và nút đổi mục tiêu. Bấm chân dung để vào Kỹ năng, bấm bảng nhiệm vụ để xem nhật ký hoặc bấm **K** để vào Hành trang.

| Tab | Thao tác kiểm tra |
|---|---|
| Nhiệm vụ | Đối chiếu tên map, yêu cầu và số quái đã hạ với bảng bên ngoài. Thử Quay lại hoặc Đổi nhân vật. |
| Hành trang | Chọn **Đang mặc** hoặc **Túi đồ** để cuộn đến đúng phần. Thử mặc, tháo, dùng thuốc và kéo tới ô cuối. Xem Vàng và Tinh Thạch ở chân menu. |
| Kỹ năng | Bấm dấu cộng để xem chi phí cho 1, 10 hoặc 100 lần tăng. Cuộn xuống để xem chi tiết từng chiêu. |
| Bang hội | Xem các hàng Tìm bang hội, Thành viên và Tin nhắn. Nội dung trực tuyến chưa mở. |
| Chức năng | Cờ PK, Treo máy, Đổi khu và Cài đặt vẫn là các mục chờ triển khai. |

Khi mở menu, HUD thu gọn để nhường chỗ cho bảng bên trái. Nhấn Esc để đóng bảng con trước rồi đóng menu. [HudLayout](../Assets/_Project/Scripts/UI/HudLayout.cs) sắp xếp các nút và khung khi vào game. Bộ hình tạm [HudIcons](../Assets/_Project/Data/Resources/HudIcons.asset) tham chiếu 25 biểu tượng trong cùng một ảnh.

## Năm tuyến Cụm 1

Mỗi tuyến có Nhà, Làng, Cánh Đồng, Bìa Rừng, Đường Mòn, hang boss và Tàn Tích. [OriginRoute](../Assets/_Project/Scripts/Core/OriginRoute.cs) phân biệt 35 địa điểm bằng hệ của làng và tên map. [RegionalMap](../Assets/_Project/Scripts/World/RegionalMap.cs) nạp địa hình, cửa và quái theo vùng. [Xem các lối đi, hai mục tiêu đi săn và boss của từng làng](DIA_HINH_VA_QUAI_CUM_1.md).

1. Tạo nhân vật Hỏa, ra Cánh Đồng Xích Viêm. Sau MQ-02, đi qua Trạm Vân Môn đến Bích Hải. Cổng phải dẫn tới hai cầu gỗ ở Cánh Đồng Bích Hải, có Cua Càng Đỏ và Cá Thòi Lòi. Từ đồng, bay lên Đường Mòn rồi vào Động Giao Long qua khe nứt. Hoặc đi phải đến Bìa Rừng, tìm thùng gỗ ở bờ đông để vào Tàn Tích. Đổi nhân vật rồi vào lại để kiểm tra cả bản đồ và tuyến.
2. Kiểm tra mái nhà trong làng và các bệ ngoài làng. Không còn rương vàng hay lời nhắc mở rương bằng phím E. Mỗi tuyến có 9 quái ở Cánh Đồng, 8 ở Bìa Rừng, 9 ở Đường Mòn, 7 trong hang và 9 ở Tàn Tích. Hạ boss trong hang, sang tuyến khác để kiểm tra boss bên đó vẫn còn. Quay lại tuyến cũ trong cùng phiên chơi, boss đã hạ vẫn chờ hồi.
3. Từ làng khách, đi về qua bến, lối vườn ở đồng hoặc hồi sinh tại Nhà để trở lại tuyến quê. Cửa Nhà ở làng khách vẫn đóng. Trạm không cho đi thẳng Cụm 2.
4. Tới mép phải Đường Mòn. Trước khi trả MQ-06, cổng phải báo khóa, kể cả khi đã đủ 15 triệu TL. Khi đã trả MQ-06, cả năm cổng cùng đến Thị Trấn Thác Bạc. Mép trái thị trấn đưa về Đường Mòn của tuyến vừa rời.

**Giới hạn bản thử** — Đã có điểm đến đầu Cụm 2 và cổng hai chiều. Nhiệm vụ chơi trực tiếp hiện đến MQ-02. Khi triển khai MQ-06, đặt `OriginProfile.Mq06TurnedIn` lúc trả thành công cho Đạo Sư quê. Không cấp quyền này khi vừa đủ TL, khi hạ boss hoặc khi mở bến. Kiểm thử `RouteGateNeedsTurnInAndReturnsToVisitedTrail` dùng hồ sơ tạm để kiểm tra cả hai trạng thái. Chưa có hoạt động Cụm 2 hay máy chủ nhiều người.

**Kiểm tra chân vật trang trí.** Đến bên phải Đường Mòn Huyền Sơn và Xích Viêm. Hai trụ cổng cùng đặt trên thềm phẳng. Quan sát tảng nhọn ở dốc đầu Cánh Đồng Xích Viêm khi đi qua hai hướng. Ở hầm đá, kiểm tra riêng các vật trên nóc và dưới hầm. Dựng lại các tuyến bằng lệnh trong [hướng dẫn địa hình](DIA_HINH_VA_QUAI_CUM_1.md) khi sửa bố cục trong mã nguồn.

## Một vòng chơi

1. Chọn hệ, đặt tên 2–16 ký tự. Mỗi hệ dùng một ô lưu cục bộ. Bấm khung nhiệm vụ rồi chọn **Đổi nhân vật** để trở lại màn chọn. Hệ gắn với ô lưu.
2. Dùng A/D để đi, Space để nhảy, F hoặc nút trên màn hình để tương tác. Đi sang phải gặp trưởng làng, lần theo mũi tên đến hai manh mối rồi nói chuyện với Đạo Sư. Mỗi quê có một câu chuyện và bài tập riêng.
3. Dùng Tab hoặc bấm cọc để chọn mục tiêu. Đánh bằng phím 1 hoặc J. Thiếu KI thì tới sát Đạo Sư và bấm F. Mộc nhân không cho TL/TN.
4. Xong bài tập, gặp Đạo Sư để học ô 2. Qua mép trái làng về Nhà. Hái Linh Thảo bên trái, cất hoặc lấy Linh Đan tại rương bên phải. Phím H dùng Linh Đan. Trở lại làng trả MQ-01.
5. Qua mép phải làng tới Cánh Đồng. Hạ 30 con ở dòng đầu và 20 con ở dòng sau trên bảng nhiệm vụ. Tên quái thay đổi theo quê. Trở lại Đạo Sư trả MQ-02 để mở ô 3. Nói chuyện lại phải giữ nguyên thưởng.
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
- Trong Test Runner, chạy EditMode RegionalMapTests, OriginTests, OriginBagTests và PlayMode OriginPlayTests, MapTravelTests. PlayMode dùng hồ sơ trong bộ nhớ để tránh ghi đè nhân vật thật. Bài kiểm tra săn quái mô phỏng đòn kết liễu qua Damageable.
