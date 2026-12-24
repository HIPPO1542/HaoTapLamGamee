# Hệ thống kỹ năng (bản làm việc trong repo)

Nguồn: tài liệu "Thiết kế hệ thống kỹ năng" Hào tải lên ngày 2026-12-11 (thư viện project), cộng các quyết định Hào chốt cùng ngày.
Tra [hệ chiến đấu hiện hành](HE_CHIEN_DAU.md), [chi phí KI](KI_CHIEU.md) và [buff ô 5](BUFF_O_5.md) khi đối chiếu thông số trong bản làm việc này.

## Quyết định Hào chốt 2026-12-11
1. Kỹ năng có **7 cấp** (thay cho 5 cấp trong bàn giao).
2. Thổ gây choáng **15%**.
3. Tên mốc: **Đột phá lần 1** = 1 tỷ Tinh Lực (mở ô 6–7, Dị Biến); **Đột phá lần 2** = 10 tỷ Tinh Lực (mở ô 8, Lĩnh Vực).
4. Ô 1–4 tốn KI cố định theo cấp. Ô 5 tốn 5% KI tối đa ở mọi cấp cho cả năm hệ. Ô 6–8 tốn phần trăm KI tối đa theo cấp.
5. Cập nhật 22/12/2026 theo [hệ chiến đấu](HE_CHIEN_DAU.md). Thiêu đốt gây 30% Công Lực người đánh mỗi giây trong 4 giây, kể cả với boss.
6. Dùng chữ **Tinh Năng** (không dùng "Tiềm năng"). Lướt ô 3 hệ Kim (Ảnh Kim Độn) để lại tàn ảnh. Bảng số 15/12 ghi lại là **tàn ảnh kiếm** chém đường lướt; luật tay không chỉ áp cho ô 1.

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

## KI và cấp kỹ năng · 17/12/2026

Dùng [phí KI của 8 ô](KI_CHIEU.md), [hiệu ứng ô 5](BUFF_O_5.md) và [mốc học của Cụm 1](CUM_1.md). Hồi chiêu cấp 1 của ô 1–5 lần lượt 0,6 / 3,5 / 2 / 5 / 10 giây, nhân hệ số cấp. Không nhân thêm sát thương vào hồi máu và khiên ô 5.

## Cập nhật 15/12/2026
Hào duyệt bảng số liệu kỹ năng (thư viện: de-xuat/De_Xuat_So_Lieu_Ky_Nang.md). Phần chi phí KI đã được thay ngày 17/12. Chiêu 1: chuỗi 3 đòn 100/100/150%, nối 1s; Kim đòn 3 +10% cơ hội hiệu ứng, KI ô 1 ×0,85; Mộc hút máu 3%; Thủy chậm 10% 1s; Hỏa lan 24px 50%; Thổ đòn 3 đẩy 16px (các hệ khác 8px).

Ô 2 (đã làm, `Skill2Trait` trong asset Element_*): hồi 3,5s → 2,8s. Kim 300% tầm 320px, +10% chí mạng, chí mạng ×2,5, KI ×0,85; Mộc 3 × 90% tầm 224px quạt 15°, +30% khi địch Trúng độc; Thủy 280% tầm 288px, +40% khi địch bị chậm/đóng băng; Hỏa 340% tầm 256px, nổ 32px, trúng 1 mục tiêu; Thổ 200% + 30 × Giáp, tầm 192px, ném vòng cung.
Claude chọn, bảng chưa ghi: tốc độ đạn Mộc 700, Hỏa 600, Thổ 480 px/s; một lần bắn chỉ gieo hiệu ứng hệ một lần (kể cả 3 gai của Mộc); tầm cấp 6 = +15% (cộng dồn cấp 2 và 6).
Ngắm ô 2 khi không khóa (sửa 15/12, trước đó đạn chỉ bay ngang nên đang bay là trượt qua đầu quái): bắn về phía con đang chọn, không có thì con gần nhất, chỉ khi nó ở phía trước và trong tầm; không có ai thì bắn thẳng. Gai thấp nhất của Mộc lướt sát đất. Mục tiêu tránh vẫn được.

## Chốt mục tiêu khi dùng chiêu

- Nhấp quái, dùng Tab hoặc nút Đổi mục tiêu để khóa. Nhấp lại cùng mục tiêu để tự đánh. Nhấp chỗ trống để bỏ khóa. Dấu tự chọn có thể vẫn hiện.
- Chiêu đơn đánh đúng mục tiêu đã khóa. Đạn đang đi không đổi đích khi đổi khóa. Chiêu đa mục tiêu lấy quái đã khóa làm tâm nếu trong tầm, rồi chọn thêm các quái gần đó theo tầm riêng của chiêu. Đòn lan sau cú đấm Hỏa và các đòn lướt vẫn dựa trên đường đánh.
- Nhịp tiếp theo bám danh sách lúc thi triển. Quái rời chỗ vẫn trúng, quái vào sau không bị đánh. Hồi máu cũng theo danh sách đồng đội ban đầu. Không cộng dồn số nhịp của mục tiêu vắng mặt vào mục tiêu chính.
- Lĩnh vực ô 8 giữ quy tắc vùng cũ. Khi có khóa thủ công lúc vận, chỉ quái đã khóa chịu hiệu ứng của lĩnh vực. Không khóa thì xét địch đi vào vùng như trước.
- Thử với ba sói. Khóa con thứ nhất, đặt con thứ hai gần nó và con thứ ba ở xa. Bấm ô 4 Thủy rồi đổi vị trí hai con sau. Chỉ hai con đầu nhận mưa và chậm. Thử tương tự với đồng đội khi Mộc dùng ô 4 và ô 5.

## Phối hợp ngũ hành từ ô 3 đến ô 5 (16/12/2026)

Ô 3–4 minh họa cấp 1, cột ô 5 minh họa cấp 7. Cụm 1 dùng tối đa cấp 4. Tầm chọn mục tiêu chung là 192 px (6 đơn vị), tăng theo cấp. Ô 1 và 2 giữ bộ chiêu cũ. Khi không khóa, ô 3 và 4 ưu tiên mục tiêu tự chọn ở phía trước, rồi tới địch gần nhất phía trước. Khi khóa, nhân vật có thể quay lại để đánh mục tiêu phía sau.

| Hệ | Ô 3 đánh tại chỗ, hồi 2 giây | Ô 4 chọn nhóm quanh mục tiêu, hồi 5 giây | Ô 5 cấp 7 theo [bản chốt 22/12](BUFF_O_5.md), hồi 8 giây |
|---|---|---|---|
| Thổ | 105% Công Lực, khiêu khích 2 giây | Gom địch quanh tâm, khiêu khích và tự giảm 20% sát thương nhận trong 3 giây | Tự tạo khiên, tăng Giáp và phản đòn. Đồng đội giảm 12% sát thương nhận |
| Mộc | 90%, hồi 4% HP tối đa cho người có tỉ lệ HP thấp nhất trong tầm, kể cả mình | Quấn địch và hồi 1% HP mỗi 0,5 giây cho đồng đội đã chọn | Giải một hiệu ứng, hồi máu tức thì và theo thời gian cho đồng đội trong 96 px lúc dùng |
| Thủy | 95%, chậm 35% trong 2 giây. Mục tiêu đã chậm bị khóa ô 2–8 tối đa 0,7 giây mỗi 8 giây. Boss đang gồng giảm hồi từ 8% xuống 6% | Mưa làm chậm, đóng băng nếu ở lại | Khiên và giảm sát thương cho mình. Cả bản thân và đồng đội hết chậm, tăng 20% tốc chạy |
| Kim | 135%, giảm 15% Giáp trong 3 giây | 8 nhịp × 60% trong 2 giây | Tự tăng chí mạng và tốc đánh. Đồng đội tăng 10% tốc đánh ô 1–2 |
| Hỏa | 165%, nhân 1,25 nếu địch bị chậm, mất khả năng hành động hoặc giảm Giáp | Nổ 350%, thêm 3 nhịp × 30%. Mỗi lần trúng lúc địch vận chiêu tăng 40% sát thương | Trả 2% HP hiện tại, không hồi KI, tăng 20% sát thương. Đồng đội tăng 8% sát thương. Bản thân nhận thêm 3% sát thương trong 3 giây sau buff |

Buff chia cho đồng đội trong 192 px lúc tung chiêu, cùng thời hạn với buff cá nhân. Mộc chốt danh sách nhận hồi máu riêng. Buff cùng tên tuân theo giới hạn ở mục 4 của BUFF_O_5.md, gồm ngoại lệ hồi tức thời của Mộc. Bản thử phân biệt phe bằng `Friendly`, chưa có mã tổ đội online.

Thử ở cọc tập cách 160 px. Đứng yên bấm 3 rồi 4, trong lúc chờ dùng 2, sau 2 giây có thể bấm lại 3 nếu đủ KI. Giữ hướng và bấm 3 để thoát. Khi có đội, Thổ gom trước, Thủy giữ chân, Mộc canh lúc tuyến trước áp sát để vừa quấn địch vừa hồi máu. Kim phá giáp rồi đánh nhiều nhịp. Hỏa chờ địch dính giảm Giáp hoặc chậm để bắn 3 rồi nổ 4. Khi solo, Hỏa vẫn có sát thương gốc và có thể tự tạo điều kiện qua hiệu ứng làm chậm của Không Gian.

## Ô 3 tấn công và cơ động

Giữ hướng hoặc không có địch hợp lệ sẽ chuyển sang lướt. Bắn và lướt dùng chung hồi chiêu và chi phí KI.
- Lướt theo hướng đang quay mặt, xuyên qua quái, đụng tường thì dừng, dùng được khi đang bay.
- Mộc: đang bấm hướng nào thì dây leo kéo về hướng đó (kể cả lên), không bấm gì thì kéo tới trước; giữ S/↓ thì bật lùi 96px.
- Thổ: trong 160px phía trước có quái (ưu tiên con đang chọn) thì lao tới sát mặt nó; không có thì lao hết quãng.
- Thời gian lướt: Kim 0,16s, Mộc 0,28s, Thủy 0,22s, Hỏa 0,2s, Thổ 0,3s.
- Chiêu nhiều nhịp: mỗi lần dùng chiêu, mỗi mục tiêu chỉ gieo hiệu ứng hệ một lần.

## Ô 4 (đã làm, `AreaSkill`, `Skill4Trait`)
Tầm chọn chỉ xét một lần. Kim chọn dải hướng về mục tiêu, các hệ còn lại chọn theo bán kính. Kiếm đuổi mục tiêu, dây leo và lửa bám vào quái. Mưa ghép nhiều cụm mây, giọt nước và tia băng là hiệu ứng hình ảnh.
- Khi hết khiêu khích, quái quay lại mục tiêu cũ nếu còn sống và trong giới hạn đuổi. Nếu trước đó chưa đuổi ai thì tiếp tục đuổi người đánh nó.
- Thủy gây chậm theo nhịp và thử đóng băng 1,5 giây sau mỗi 2 giây, theo quy tắc miễn khống chế.
- Tương khắc đã có: Thổ dùng ô 4–5 thì hết chậm; Thủy dùng ô 4–5 thì tắt thiêu đốt; người đang Chảy máu chỉ nhận nửa máu hồi từ Mộc.
- Chờ PvP: Thủy làm vùng nổ của Hỏa nhỏ đi 30%, Mộc xuyên khiên Thổ, thiêu đốt làm yếu ô 5 hệ Kim.

## Ô 5 — thiết kế đã chốt 22/12/2026

Áp dụng [bảng buff ô 5 cấp 1–7](BUFF_O_5.md) thay cho thông số cũ trong bản thử. Hồi chiêu cơ bản 10 giây, cấp 7 còn 8 giây. Hồi máu và khiên dùng trực tiếp tỷ lệ theo cấp. Tốc đánh của Kim chỉ áp dụng cho ô 1–2. Phí KI theo bảng riêng. Cụm 1 chỉ hưởng phần cá nhân.

- Khiên đỡ phần sát thương còn lại sau Giáp, khắc hệ và giảm sát thương; hết giờ thì mất.
- Dội sát thương bỏ qua Giáp và không dội qua lại.
- Kết Giới Mộc Linh chốt đồng đội khi tung chiêu và tiếp tục hồi máu cho họ khi di chuyển. Xóa hiệu ứng xấu theo thứ tự: khống chế, thiêu đốt, chảy máu, trúng độc, chậm.
- Chiêu 5 Hỏa trừ thêm 2% HP hiện tại của người kích hoạt, giữ ít nhất 1 HP.

## Ô 6–7 Dị Biến (đã làm, `VariantAttackSkill`, `VariantControlSkill`, asset Data/Variants)
Trong chế độ thử, R đổi Lôi → Ám Ảnh → Triệu Hoán. Tạm khóa Phong. Xem [phương án B, Thủy ô 3, Hỏa ô 4–5 và boss gồng](HE_CHIEN_DAU.md).
- Chiêu Dị Biến không thuộc ngũ hành: không có khắc hệ, không gieo hiệu ứng hệ.
- Chiêu cần mục tiêu (Lôi ô 6–7, Ám Ảnh ô 6–7) mà phía trước không có ai thì không ra chiêu và không mất KI. Lồng Giam cần linh thú đang còn.
- Tia sét Lôi chốt cả chuỗi nảy trước nhịp đầu.
- Linh thú tự đánh con chủ đang chọn, không có thì con gần chủ nhất (trong 224px); quái chưa đánh thẳng linh thú, nó chỉ mất máu phần chịu thay chủ.
- Tê liệt, trói: cùng loại không dính lại trong 6 giây; bị khống chế kiểu khác nối tiếp trong 6 giây thì lần lượt còn 50% rồi 25% thời lượng. Siêu Quái miễn tê liệt, trói, giam (vẫn bị ngắt đòn và bị đẩy); Boss không bị đẩy.
- Chờ PvP: Lôi yếu đi lên người có khiên Thổ, Ám Ảnh che tầm nhìn.

## Ô 8 Lĩnh Vực (đã làm, `DomainSkill`, `DomainField`, asset Data/Domains)
Dùng T để đổi loại trong bản thử, phím 8 để vận 0,6 giây. Bị ngắt chiêu vẫn mất KI và thời gian hồi. Vùng đứng yên 5 giây. Nếu hai vùng chồng nhau thì vùng mới thay vùng cũ. Chỉ phe địch bị tác động.

| Loại | Bán kính | Địch thường | Boss |
|---|---|---|---|
| Không Gian | 192 px | Giảm 30% sát thương gây ra trước Giáp, giảm 40% tốc chạy khi ở trong | Miễn |
| Tâm Linh | 224 px | Choáng 2 giây khi vào lần đầu | Miễn |
| Quang | 128 px | Mất 50% HP và KI hiện có khi vào lần đầu | Miễn |

Ở trong lúc mở cũng tính là lần vào đầu. Tâm Linh dùng quy tắc miễn và giảm thời gian khống chế liên tiếp. Quang trừ phần nguyên, chừa ít nhất 1 HP, không kích hoạt chí mạng hay phản sát thương. Ra vào lại cùng vùng không trừ thêm. Phép thử gồm địch thường và cọc gắn cờ `StatusEffects.IsBoss`. Siêu Quái là trạng thái riêng.

## Chưa làm
Đột biến cấp 4 và cấp 7 của từng ô (chờ có hệ thống nâng cấp kỹ năng) và các phần ghi "Chờ PvP" ở trên.

## Chơi thử 15/12: lỗi đã sửa
- Bay lên quá mép trên màn hình: thêm trần map. Bục thấp cấn đầu người đứng dưới: chỉ lớp mặt bục là đứng được.
- Tự chọn mục tiêu đổi theo con gần nhất; Tab, bấm chọn hoặc đánh trúng thì giữ con đó.
- `PlayGuard` (Editor): đang Play thì không nạp code mới, scene trên đĩa đổi thì tự mở lại. Phím F8 khi chơi thử trong Editor: hồi đầy HP và KI (không thuộc game).

## Điều khiển và cảm giác đòn đánh (15/12)
- Bấm vào quái lần 1: chọn. Bấm lần 2 vào đúng con đó: tự chạy tới đánh bằng ô 1 tới khi nó gục (dấu tam giác đỏ). Bấm phím di chuyển, bấm chỗ trống, đổi mục tiêu hoặc hết KI thì dừng.
- Bấm phím đánh khi con đang chọn ở sau lưng và trong tầm: tự quay lại.
- Cảm giác đòn (KHÔNG rung màn hình, Hào không thích; quái giật, tia lửa, chồm người, âm thanh) chỉnh ở `Data/SkillFeedback.asset`, không ảnh hưởng sát thương. Âm thanh trong `Audio/Placeholder/` là tạm, ghi đè WAV cùng tên để thay.
- Khiên Thổ, Thủy: hai vách đứng trước và sau người, mờ dần theo lượng khiên còn lại. Ô 3 Kim: bóng vàng đứng lại dọc đường lướt rồi chém, xong quay lại nhìn con vừa chém.
- Mục tiêu: con Hào tự bấm, Tab hoặc nút "Đổi mục tiêu" được giữ tới khi nó chết hoặc đi xa, kể cả khi đánh trúng con khác. Chưa tự chọn con nào thì máy chọn con gần nhất.
- Sát thương có phần lẻ thì làm tròn lên (`DamageCalculator.RoundUp`). Âm thanh đang tắt: bỏ chọn `Muted` trong `Data/SkillFeedback.asset` để bật lại.
- Animation nhân vật: PNG 96x96 (chân ở hàng 8 từ dưới lên) trong `Art/Placeholder/M1/`, tốc độ trong `Data/M1Animation.asset`. Hào chọn mẫu A ngày 15/12. Hình do Codex vẽ, vẫn là bản nháp, chưa được duyệt vào `Art/Final/`.
- Hiệu ứng chiêu phạm vi (Hào yêu cầu: dứt khoát, **không dùng vòng tròn**): ô 4 Thổ chông nhô lên từ đất; Hỏa cột lửa rồi cháy trên từng mục tiêu; Thủy mây ghép nhiều lớp, mưa xiên và nước bắn khi chạm đất hoặc bục; Mộc dây leo quấn từng con quái; Kim mỗi loạt 3 thanh kiếm lao vào quái. Ô 7: Lôi sét đánh từ trời, Triệu Hoán nanh mọc từ đất. Ô 8: nền tối nhẹ, khe nứt trên nền sao (Không Gian), trăng khuyết và tháp (Tâm Linh) hoặc mặt trời có cánh (Quang); hai mốc ở biên báo tầm.
- Code hình: `StagedFx` (nở, giữ, tan), `RainFx`, `SwordVolley`, `RisingMotes`, `DomainStage`. Hình mọc từ đất có pivot ở đáy.
- File hình: `Art/Placeholder/Fx/` gồm `FX_Hit_*`, `FX_Shot_*` (đạn ô 2, kiêm icon), `FX_Area_*`, `FX_AreaLoop_*`, `FX_Support_*`, `FX_Drop_*`, `FX_Strike_*`, `FX_Control_*`, `FX_Domain_*`, `FX_DomainEdge_*`, `FX_Loop_*` (lốc, linh thú). Codex vẽ, bản nháp. Còn hình tạm cũ: dây ô 3 Mộc.
- Nguồn mẫu: ý tưởng icon theo Game Icons (game-icons.net, CC BY 3.0, tác giả Lorc, Delapouite và cộng sự); dáng chạy tham khảo LPC; chuyển động tham khảo Sunny Land và Gothicvania Cemetery của ansimuz (CC0). Chưa chép hình nào của các gói này vào game.
