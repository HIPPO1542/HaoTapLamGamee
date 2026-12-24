# PLAN — Ma Pháp Huyễn Giới 2D

[Map ẩn công cộng và lịch săn trùm](docs/MAP_AN.md) thay cho phòng riêng, phạt thưởng và boss ẩn. Tàn Tích và Động Sau Thác có Tinh Anh và Thủ Lĩnh. Giữ mức TL tối thiểu, chỉ miễn trần khi còn mục tiêu của nhiệm vụ đã nhận tại đúng map ẩn. Xem luật cửa và ví dụ MQ-12 trong [Map ẩn](docs/MAP_AN.md).

**Thiết kế mới, chưa triển khai đầy đủ.** Xem [Boss Trùm và Huyền Thú](docs/BOSS_VA_HUYEN_THU.md) và [Linh Thú](docs/LINH_THU.md) trước khi sửa game.

MMORPG 2D cuộn ngang, Unity 6 LTS (Universal 2D, C#). Folder: `H:\Game`.
Tra [tài liệu hiện hành theo phạm vi](docs/INDEX.md). Các mốc đã qua bên dưới ghi lại lịch sử triển khai. Không tự ý đổi lối chơi; ý tưởng mới ghi rõ **[ĐỀ XUẤT]** và chờ Hào duyệt.

## Lộ trình bám sát từ 23/12/2026

Thứ tự ưu tiên dưới đây cập nhật thứ tự thực hiện các mục chi tiết bên dưới. Dấu [~] là đang làm.

- [x] Chốt chiến đấu V1 với 45 tổ hợp, tạm khóa Phong, boss gồng hồi máu. Giữ kết quả mô phỏng làm mốc so sánh.
- [~] [Thế giới mở](docs/BAN_DO_CUM_2_5.md). Giữ năm tuyến Cụm 1, dựng map 7–28 và các nhánh thức tỉnh. Kiểm tra hai chiều, địa hình, quái, camera, chuyển cảnh, tải tài nguyên và hiệu năng trước khi duyệt hình chính thức.
- [ ] Hoàn thiện NPC, quái đặc thù, nhiệm vụ và điều kiện đi tiếp. Phân biệt đường thử trong Editor với tiến trình thật.
- [ ] Chốt kinh tế trước trang bị. Xác định nguồn thu, khoản chi, tiền tệ, vật liệu, giá mua bán và giá trị thưởng boss.
- [ ] Hoàn thiện hành trang, kho, cửa hàng, trang bị, chế tạo và nâng cấp theo dữ liệu kinh tế.
- [ ] Hoàn thiện tăng trưởng, thông thạo, đột phá, nội tại và thú. Đo thời gian đạt từng mốc khi đã có trang bị.
- [ ] Kiểm chứng hai người chơi chung map, đánh cùng quái và nhận thưởng trước khi nhân rộng nội dung tổ đội. Tách xử lý ở Shared/Server xuyên suốt.
- [ ] Phó bản, hoạt động, sự kiện và trải nghiệm chơi xuyên suốt.
- [ ] Hoàn thiện client và server độc lập, đăng nhập, lưu trữ, đồng bộ, tổ đội, bang hội, PK.
- [ ] Khi các hệ thống ổn định, tối ưu và cân bằng tổng thể lần nữa theo dữ liệu chơi thật. Đo cả tốc độ mạnh lên, kinh tế, trang bị, PK và săn boss.
- [ ] Android, cảm ứng và tối ưu thiết bị.

Ký hiệu: `[ ]` chưa làm · `[~]` đang làm · `[x]` xong (đã kiểm thử và commit).

## Giai đoạn 0 — Chuẩn bị
- [x] Folder `H:\Game`, git init
- [x] `.gitignore`, `.gitattributes`, `PLAN.md`, `AGENTS.md`
- [x] Cài Unity Hub + Unity 6000.7.0f1
- [x] Tạo project Universal 2D ngay tại `H:\Game`, commit bản trống
- [x] Tạo cấu trúc thư mục `Assets/_Project/` theo `AGENTS.md`

## Giai đoạn 1 — Bản chơi thử một người (prototype)
Hình tạm vẽ bằng code, dễ thay bằng sprite thật.
- [x] 1.1 Scene Bìa rừng: mặt đất + parallax đơn giản (L1, L2, L3, L6), camera bám theo
- [x] 1.2 M1: đi, nhảy, bay (A/D đi; W hoặc Space nhảy, bấm lần nữa khi đang trên không thì bay (Hào đổi 15/12, thay cách W bật bay); khi bay WASD đi 4 hướng, chạm đất thì đáp; không bấm gì và không ra chiêu 1 giây thì rơi; bay tốn 1% KI tối đa mỗi giây, ít nhất 1 (Hào chốt bay tốn KI 15/12, mức do Claude chọn); hết KI thì rơi)
- [x] 1.3 Chỉ số kiểu NRO (Hào duyệt 2026-12-11): HP, KI, Công Lực, Giáp, Chí Mạng; Tinh Lực + Tinh Năng nhận theo sát thương; cộng chỉ số bằng Tinh Năng (HP/KI +20, Công Lực/Giáp/Chí Mạng +1, giá tăng dần, x1/x10/x100); giới hạn chỉ số theo mốc đột phá; sát thương = Công Lực × % chiêu ±10%, chí mạng ×2, trừ thẳng Giáp, tối thiểu 1; HP/KI chỉ hồi bằng vật phẩm (Hào chốt), không tự hồi. Chỉ số ban đầu HP 200, KI 100, Công Lực 10 (Hào duyệt). Số liệu tạm trong Data/M1_Stats.asset
- [x] 1.4 Chiêu 1 đấm/đá bọc nguyên tố: chuỗi 3 đòn đấm, đá, đòn kết (100/100/150%, tầm 48/48/56px), nối trong 1s sau hồi chiêu; hồi 0,6s; KI cấp 1 = 2 (bảng 7 cấp trong docs/KY_NANG.md); đặc trưng 5 hệ; không vũ khí, không vệt chém (phím J hoặc 1; có cọc tập tạm để thử)
- [x] 1.5 Đổi 5 nguyên tố Kim/Mộc/Thủy/Hỏa/Thổ bằng phím (chỉ bản thử để test; game thật chọn 1 hệ khi tạo nhân vật, Hào chốt 2026-12-11), mỗi nguyên tố hiệu ứng riêng
- [x] 1.6 Quái thật ở Bìa rừng: 4 Sói Xám Mắt Đỏ, 3 Gấu Rừng Độc Giáp (`Data/Enemies`). Bị động, bị đánh thì đánh trả; chết rơi Vàng 75%, hồi sinh 5 giây, 2% ra Siêu Quái (HP ×5, miễn khống chế cứng). Vàng nhặt bằng phím E, Top 1 sát thương giữ 15 giây, công cộng 45 giây. SỐ TẠM: tốc độ, tầm đánh, nhịp đánh 2 giây, quái bỏ đuổi khi đi xa 13 ô. Chết theo tổng quan v3 mục 05: hiện bia mộ và bảng hồi sinh, "Về nhà" miễn phí, HP/KI đầy, giữ TL/TN (nhà tạm = điểm xuất phát); hồi sinh tại chỗ tốn Vàng để sau
- [x] 1.7 Gây 1 HP sát thương lên quái nhận 1 Tinh Lực + 1 Tinh Năng, tính theo HP thực mất, gồm cả chảy máu và thiêu đốt (`Damageable.GivesTinh`). Khắc hệ nhân sau khi trừ Giáp. Cọc tập không cho TL/TN. Lệnh thử trong Editor: menu MaPhap > Chơi thử
- [x] 1.8 HUD (UI engine) bố cục kiểu NRO (Hào yêu cầu): khung nhân vật trên trái (chân dung, HP, KI, Tinh Lực, nguyên tố đang dùng), tên map + nút Menu trên phải, 8 ô kỹ năng dưới, Menu (Nhân vật: cộng điểm Tinh Năng; Hành trang; Kỹ năng), tinh linh nhiệm vụ và bố cục quầy hàng/giao dịch
- [ ] 1.9 Kiểm thử tổng, Hào chơi thử và duyệt

## Giai đoạn 2 — Hệ kỹ năng
- [x] 2.1 Khung kỹ năng chung (`ActiveSkill`, `SkillHit`, `SkillUnlocks`): cấp 1–7, tốn KI, hồi chiêu, khóa/mở ô, khắc hệ, hiệu ứng hệ; ô 2 tầm xa một mục tiêu đủ 5 hệ (phím 2), đạn bay thật, số theo bảng Hào duyệt 15/12. TẠM: bản thử mở sẵn ô 2; tốc độ đạn Mộc/Hỏa/Thổ; quái bỏ đuổi khi đi xa 13 ô. Chưa làm đột biến cấp 4/7 (làm cùng nâng cấp kỹ năng)
- [x] 2.1b Chọn mục tiêu (Hào yêu cầu 15/12): tam giác nhỏ trên đầu quái, khung tên/máu/chỉ số/trạng thái ở trên phải; tự chọn con gần nhất trong 9 ô, Tab đổi con, bấm chuột/chạm để chọn, đánh trúng con khác thì chuyển. Ô 2 ngắm vào con đang chọn ở phía trước. Số sát thương nổi; điều khiển bổ sung: bấm điểm để tự chạy/tự bay vượt vách tới điểm, NPC hoặc đuổi đánh quái trên cao
- [x] 2.2 Ô 3 lướt/né đủ 5 hệ (phím 3): Ảnh Kim Độn, Lướt Dây Leo, Thủy Lưu Bộ, Hỏa Diệm Xung, Địa Long Độn; cách điều khiển trong docs/KY_NANG.md
- [x] 2.3 Ô 4 diện rộng đủ 5 hệ (phím 4), hệ buff theo thời gian và khiên (đã thu gọn hiệu ứng ô 1–4)
- [x] 2.4 Ô 5 buff/khiên đủ 5 hệ (phím 5), dòng buff dưới khung nhân vật
- [x] Khóa/mở kỹ năng (phím 1 có từ đầu; NPC Đạo Sư mở ô 2–5 ở giai đoạn 4)
- [x] 2.5 Ô 6–7 Dị Biến: Lôi, Ám Ảnh, Triệu Hoán (tạm khóa Phong, phím R trong bản thử)
- [x] [Chiến đấu phương án B](docs/HE_CHIEN_DAU.md) với 45 tổ hợp. Boss gồng hồi ở 65% và 30% HP, miễn lĩnh vực.
- [x] 2.6 Ô 8 Lĩnh Vực: Không Gian, Tâm Linh, Quang (phím 8; bản thử phím T đổi; lĩnh vực bám theo dốc). Bản thử mở sẵn cả 8 ô. Chưa làm: đột biến cấp 4/7, phần chỉ có ý nghĩa khi PvP (xem cuối docs/KY_NANG.md)

## Giai đoạn 3 — Map và parallax
- [~] Hệ parallax đủ lớp L1, L2, L2.5, L3, L4, L5, L6, FX (đã có `ParallaxLayer` và các map Cụm 1 dùng L1, L2, L3, L6; còn bổ sung đủ lớp L2.5, L4, L5, FX khi làm art)
- [x] Mặt đất và vật gắn đất giữ tọa độ thế giới, không trôi theo parallax
- [x] [Cụm 1](docs/CUM_1.md) có 5 tuyến × 7 địa điểm (Nhà, Làng, Cánh Đồng, Bìa Rừng, Đường Mòn, Hang Sói, Tàn Tích). Trạm Vân Môn nối năm làng sau MQ-02. Thác Bạc dùng chung sau MQ-06.
- [x] Hoàn thành [MQ-03 tới MQ-06 theo từng hệ](docs/CHOI_THU_KHOI_DAU.md#chơi-từ-mq-03-đến-mq-06), kèm MQ-05A–C. Trả MQ-06 cho Đạo Sư quê để mở cổng Thác Bạc.
- [x] Chuyển map (`MapTravel`, `MapExit`, `OriginRoute`: mang theo nhân vật, HUD, chỉ số, hồi chiêu và Vàng qua scene)

## Giai đoạn 4 — NPC và nhiệm vụ
- [x] Hệ hội thoại, hệ nhiệm vụ (`NpcDialogue`, `QuestSpirit`, `OriginCampaign`, `OriginJourney.Campaign` cho chuỗi nhiệm vụ Cụm 1)
- [~] NPC Đạo Sư: dạy/mở khóa kỹ năng mới (kể cả chiêu cấp 1 sau khi thức tỉnh Dị Biến và Lĩnh Vực) — đã có Đạo Sư dạy và mở ô kỹ năng theo chuỗi nhiệm vụ Cụm 1; chưa có luồng học chiêu sau thức tỉnh và nâng cấp nhanh tại Đạo Sư
- [x] Chuỗi nhiệm vụ mở phím 2–5

## Giai đoạn 5 — Tinh Lực, Tinh Năng, đột phá
- [ ] Tinh Năng, thức tỉnh và Thông Thạo kỹ năng (dùng chiêu trúng quái/giao chiến hợp lệ để tăng Thông Thạo và tự lên cấp 1–7, cân bằng theo hồi chiêu từng ô; giữ tùy chọn nâng tại Đạo Sư nếu cần)
- [ ] Đột phá lần 1: đủ 1 tỷ Tinh Lực + farm Tinh Thể tại vùng dị thường tương ứng (Lôi Trì cho Lôi, v.v.) để thức tỉnh hệ Dị Biến → về gặp Đạo Sư học chiêu cấp 1 cho phím 6–7 (đã có khung `CapTier` trong `CharacterStats`)
- [ ] Đột phá lần 2: đủ 10 tỷ Tinh Lực + farm Tinh Thể vùng Lĩnh Vực để thức tỉnh Không Gian / Tâm Linh / Quang → về gặp Đạo Sư học chiêu cấp 1 cho phím 8 (đã có khung `CapTier` trong `CharacterStats`)
- [ ] Nội Tại (mở ở mốc 1 tỷ TL): 1 ô Nội Tại quay ngẫu nhiên theo cùng một dải % chỉ số (mở bằng Vàng hoặc Tinh Thạch đều có thể ra tới trần, Tinh Thạch chỉ tăng nhẹ tỷ lệ ra số cao; cho chọn Giữ cũ hoặc Đổi mới), chi tiết biên độ 3 nhóm tại [bảng Nội Tại](docs/NOI_TAI.md)
- [ ] Triển khai [Linh Thú](docs/LINH_THU.md) với một Pet khóa nhân vật, bốn loài, năm hệ, bốn ô kỹ năng, bốn ô đồ +5 và Nhập Thể 40–60%. Thú Cưỡi ở giai đoạn sau giúp miễn/giảm KI bay, tăng tốc chạy đường dài và tự ẩn khi đánh.
- [ ] [Săn Huyền Thú và lịch trùm](docs/BOSS_VA_HUYEN_THU.md) dùng 10 khu/map, 12 người/khu. Trùm Cụm 1–4, tối đa 50 vị trí thú Cụm 2–4. Kiểm tra hồi sinh, chuyển ngày và quyền kết liễu.
- [ ] Võ Đài (3 chế độ): Đồng Hệ (xếp hạng riêng từng hệ, bỏ khắc hệ), Hỗn Hệ (ghép theo cảnh giới đột phá, có Domain Clash), và Thử Thách (PvE đánh quái/boss 15 ải); hỗ trợ **Thách Đấu Đặt Cược Vàng/Tinh Thạch kiểu NRO** (thuế thắng 5% Vàng chống chuyển lậu). Cô lập trạng thái, giới hạn 3 bình hồi phục/trận, không farm TL/TN hay Thông Thạo trong võ đài, khôi phục HP/KI/cooldown khi rời sân ([bảng thưởng Võ Đài](docs/BANG_SO_LIEU_MO_RONG.md#iv-bảng-số-liệu-võ-đài--kết-giới-luyện-ngục-3-chế-độ--đặt-cược-nro))
- [~] Túi đồ, vật phẩm, lưu game (đã có `OriginBag`, vật phẩm/trang bị cơ bản Cụm 1 và lưu `OriginProfile`; chưa làm đầy đủ rương, cường hóa giữ **trần +5**, đá khảm)

## Giai đoạn 6 — Server online
- [ ] Server tách riêng (Node.js hoặc C#, chốt sau)
- [ ] Đăng nhập, đồng bộ người chơi, server quyết định sát thương
- [ ] Lĩnh Vực: tranh chấp giữa người chơi, server quyết định; đổi nền chỉ ở client
- [ ] Tổ Đội & Bang Hội (Chiến Đoàn): mở Tổ Đội từ Thác Bạc (Cụm 2, giữ TL/TN theo HP thực từng người + Cộng Hưởng +20% TN Bang chống AFK, cờ đồng minh không đè phá Lĩnh Vực của nhau) và mở Bang Hội từ Pháo Đài Cầu Đá (Cờ Bang, Kho Bang, **Chỉ số Bang cộng thêm cho thành viên** nâng bằng Điểm Năng Động + Vàng + **Tinh Thạch Bang** từ Phó Bản Bang, nhiệm vụ dẫn đường 1 lần + nhiệm vụ Bang cày Điểm Năng Động, Phó Bản Tổ Đội *Liên Tầng / Vườn Linh Thảo Cổ* dùng **4 Chìa Khóa Kết Giới cấp/ngày + 2 chìa từ Nhiệm vụ Ngày**, Phó Bản Bang Riêng *Đồn Trú / Thủ Thành Bang* kèm khóa chống nhảy Bang, Bang Chiến Tranh Đoạt Tháp Kết Giới). Xem [Cây nhiệm vụ & Phó bản](docs/CAY_NHIEM_VU.md) và [Bảng số liệu mở rộng](docs/BANG_SO_LIEU_MO_RONG.md)
- [ ] Triển khai cốt truyện, cụm bản đồ & sự kiện dài hạn theo [Cốt truyện 4 Hồi](docs/COT_TRUYEN.md), [Địa hình & Parallax Cụm 2–5](docs/DIA_HINH_VA_PARALLAX_CUM_2_5.md) và [Sự kiện Thường Nhật / Tuần / Lễ Hội](docs/SU_KIEN_THUONG_NHAT.md) (Cụm 2–5, Boss Cụm 2–5, Chiến Trường Kết Giới và Cổng Không Gian Viễn Chinh sau Map 28)

## Giai đoạn 7 — Bản điện thoại (Android)
- [ ] Điều khiển cảm ứng, tối ưu, build Android

## Asset
Hình tạm (placeholder) và asset thật để riêng thư mục. Asset chỉ được ghi "xong" khi Hào duyệt.
