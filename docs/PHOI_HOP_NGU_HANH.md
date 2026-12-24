> **Tư liệu lịch sử.** Tra [nguồn hiện hành theo chủ đề](INDEX.md) trước khi dùng thông số hoặc quy tắc trong bản này.

# Ngũ hành khi đi một mình, đánh boss và PK

**Bản đánh giá ngày 16/12/2026** · Đọc theo mã tại `b323d1d`. Các thay đổi gameplay dưới đây là **[ĐỀ XUẤT]** để Hào duyệt. Bản hiệu ứng đi kèm giữ nguyên luật chiến đấu.

## Kết luận

Nên giữ năm vai trò Hào chọn. Điểm thiếu lớn nhất là **cách một người tạo cơ hội cho người khác**. Thổ có thể gom quái, Mộc có thể hồi cho nhiều mục tiêu, nhưng boss miễn khống chế có thể khiến Thủy mất việc. Kim cần mục tiêu đứng yên trong một dải hẹp, còn Hỏa chỉ cần trúng nhịp đầu. Đó là cơ sở tốt để phân biệt sát thương duy trì với dồn sát thương.

Ưu tiên thử một trận boss có đòn báo trước, một lần phá chiêu và một khoảng thời gian phản công. Chưa cần thêm ô kỹ năng. Người solo phải có cách né hoặc tự xử lý đòn đó. Đội đủ năm hệ được lợi vì phối hợp đúng nhịp.

## Những gì mã hiện tại đã hỗ trợ

| Hệ | Đi một mình | Có thể giúp đội | Nút thắt |
|---|---|---|---|
| **Thổ** | Ô 2 cộng sát thương theo Giáp. Ô 5 có khiên, phản sát thương và hồi KI khi đỡ đòn. | Ô 4 kéo quái về, khiêu khích và giảm 20% sát thương nhận. | Dữ liệu ghi khiêu khích 3 giây. Hàm `Taunt` hiện đổi mục tiêu ngay và không đếm thời hạn. Chưa có bảng đe dọa để so người đỡ đòn với người gây sát thương. |
| **Mộc** | Ô 1 hút máu. Ô 2 được lợi khi địch trúng độc. | Ô 4 vừa đánh vừa hồi. Ô 5 xóa một hiệu ứng xấu, hồi ngay 15% rồi 2% mỗi giây trong 4 giây ở cấp 1. | Đứng đủ hai vùng có thể nhận tối đa khoảng 33% HP tối đa trước làm tròn và giảm hồi. Cần quy tắc cho hai người Mộc đặt vùng trùng nhau. |
| **Thủy** | Ô 1 làm chậm. Ô 2 tăng 40% khi mục tiêu chậm hoặc đóng băng. Ô 3 chống làm chậm. | Ô 4 dập lửa cho phe mình lúc đặt, làm chậm, đóng băng sau khi địch ở đủ 2 giây. | Chưa có thanh phá thế. Cờ boss và miễn khống chế cứng là hai thuộc tính riêng. Cần định nghĩa rõ cho từng boss. |
| **Kim** | Ô 2 đánh xa, tăng khả năng chí mạng. Ô 5 tăng nhịp ô 1–2 và chí mạng, đổi lại giảm Giáp. | Ô 4 gây 8 nhịp trong 2 giây. Quái bị gom và giữ đúng vị trí sẽ nhận đủ nhịp. | Dải chỉ rộng 64 × 48 px ở cấp 1. Đẩy boss ra ngoài hay buộc boss chạy liên tục đều làm giảm hiệu quả. |
| **Hỏa** | Ô 1 lan, ô 2 sát thương cao, ô 5 đổi 10% HP hiện tại lấy KI và tăng sát thương. | Ô 4 nổ ngay 350% Công Lực rồi thêm 3 nhịp 30%. Phù hợp lúc boss sơ hở hoặc cần diệt quái phụ ngay. | Nếu đòn mở đầu đã quyết định trận PK, đối thủ không kịp phản ứng. Nếu boss luôn di chuyển, Hỏa dễ lấn vai Kim. |

Đối chiếu [số liệu hệ](../Assets/_Project/Scripts/Elements/ElementPresets.cs), [vùng kỹ năng](../Assets/_Project/Scripts/Skills/Basic/AreaSkill.cs), [hỗ trợ](../Assets/_Project/Scripts/Skills/Basic/SupportSkill.cs), [AI quái](../Assets/_Project/Scripts/Enemies/EnemyController.cs) và [quy tắc đã chốt](KY_NANG.md).

### Vì sao chưa nên tăng sát thương cho Kim

Ví dụ tính riêng ô 4 cấp 1, Công Lực 1.000, Giáp mục tiêu 50, hệ số cấp 1, giữ nội tại Kim +6% và Hỏa +4%. Không chí mạng, dao động, đốt, buff, khiên hay khắc hệ. Giáp trừ trên **từng nhịp**. Đây là phép tính theo công thức, chưa phải số đo DPS.

| Thời gian mục tiêu ở trong vùng | Kim | Hỏa |
|---|---:|---:|
| Vừa trúng đòn mở đầu | 0 | 3.590 |
| Hết 0,5 giây | 1.172 | 3.852 |
| Hết 1,5 giây | 3.516 | 4.376 |
| Hết 2 giây | **4.688** | **4.376** |

Kim gây 8 × (636 − 50). Hỏa gây (3.640 − 50) + 3 × (312 − 50). Kim hụt chỉ một nhịp đã còn 4.102. Với Giáp 128, hai bên cùng đạt 4.064 nếu trúng đủ. Do đó, **thời gian boss đứng yên và Giáp boss** cần được thử trước khi tăng hệ số. Đo thêm cả chuỗi 30 giây có ô 1, 2, 5 để kết luận về sát thương duy trì.

## Ba game tham khảo

| Game | Cơ chế đáng học | [ĐỀ XUẤT] Áp dụng |
|---|---|---|
| Guild Wars 2 | [Thanh chống khống chế](https://wiki.guildwars2.com/wiki/Defiant) cho phép nhiều người dùng khống chế để phá thế. Kết quả tùy boss. [Combo vùng và đòn kết hợp](https://wiki.guildwars2.com/wiki/Combo_skill) tạo thêm tác dụng khi kỹ năng giao nhau. | Cho Thủy làm suy yếu đòn vận của boss, tạo khoảng đánh cho Kim và Hỏa. Giới hạn mỗi lần tung chiêu chỉ tính phá thế một lần để mưa nhiều nhịp không phá tức thì. |
| Final Fantasy XIV | [Paladin](https://na.finalfantasyxiv.com/jobguide/paladin/) có công cụ tăng đe dọa và Intervention để giảm sát thương cho đồng đội. [Hướng dẫn PvP](https://na.finalfantasyxiv.com/jobguide/pvp/) mô tả bộ hành động và cân bằng phòng thủ riêng. | Cho Thổ cứu người đang bị nhắm. Cân bằng hiệu lực khi đánh người riêng với khi đánh quái, giữ nguyên phím và dấu hiệu nhận biết. |
| The Elder Scrolls Online | [Energy Orb](https://eso-skillbook.com/skill/energy-orb) cho đồng đội gần đó chủ động kích hoạt hồi máu vùng và nhận lại tài nguyên. | Đồng đội tự chọn lúc vào vùng Mộc. Dùng một hành động đã có, ví dụ lướt qua vùng để kích hoạt một lần hỗ trợ. Thử hồi HP hoặc giải chậm, tránh thêm nguồn hồi KI ngoài luật Hào đã chốt. |

## [ĐỀ XUẤT] Một trận boss chơi được với 1–5 người

1. **Boss báo đòn.** Vạch trên đất chỉ hướng đánh. Người chơi có thể bước hoặc lướt khỏi vùng. Thổ dùng ô 4 để hướng boss ra xa đội trước khi boss khóa hướng. Đã khóa hướng thì không xoay đòn sang đồng đội ở giây cuối.
2. **Phá thế.** Boss mở thanh phá thế trong lúc vận. Thủy đặt mưa đón đầu để tích đủ hai giây. Thổ góp bằng ô 4. Mỗi hệ đều có thể góp bằng đòn kết ô 1. Thanh tính theo số người thực sự tham chiến lúc bắt đầu pha, giữ nguyên đến hết pha.
3. **Phản công.** Phá thành công thì boss ngừng vận và đứng yên khoảng 2,5 giây. Kim có thời gian đặt đủ 8 nhịp. Hỏa chọn nổ ngay hoặc giữ chiêu cho đợt quái tiếp theo. Không nhân thêm sát thương trong lần thử đầu để đo riêng giá trị của việc giữ boss.
4. **Phục hồi.** Mộc đặt ô 5 sát đường rút, chọn thời điểm xóa hiệu ứng xấu. Thổ ô 5 có thể che một phần sát thương cho một đồng minh đứng gần nhất trong khoảng ngắn. Chỉ tính một lần che, không chuyển tiếp giữa hai Thổ và không phản lại sát thương nhận thay.
5. **Nếu không phá được**, đòn vẫn có hướng né. Người solo thắng bằng đọc đòn và quản lý KI. Không bắt buộc phải có Thủy hoặc Mộc, không thêm tự hồi ngoài giao tranh. Boss không nên yêu cầu kỹ năng 6–8 trước mốc mở tương ứng.

**Thử đội thiếu vai** — Thổ + Kim giữ mục tiêu ổn định. Mộc + Hỏa dùng vùng hồi để bù rủi ro đổi máu. Thủy + Kim tận dụng thời gian phá thế. Hai người cùng hệ vẫn qua được bằng né đòn. Với vùng cùng tên, chỉ lấy mức hồi mạnh nhất trên từng mục tiêu tại mỗi nhịp, không cộng dồn toàn bộ. Thử quy tắc này riêng trước khi áp dụng cho các chiêu khác tên.

## PK theo ngũ hành

Giữ chiều **Kim → Mộc → Thổ → Thủy → Hỏa → Kim**. [ElementCounter](../Assets/_Project/Scripts/Shared/Elements/ElementCounter.cs) đang cộng 12% sát thương và 5 điểm phần trăm cơ hội hiệu ứng cho chiều khắc, giảm 10% sát thương chiều ngược. Boss được loại khỏi hai điều chỉnh. Trên cùng sát thương sau Giáp, chênh lệch hai chiều đã là 1,12 / 0,90 ≈ 1,244 lần trước làm tròn. Chưa nên tăng tiếp.

| Cặp | Hiện có | [ĐỀ XUẤT] Cách phản công và giới hạn |
|---|---|---|
| Kim → Mộc | Chảy máu làm hồi từ `HealAlly` còn một nửa. | Cho Mộc giữ ô 5 để giải chảy máu trước khi hồi. Hiện chiêu xóa một hiệu ứng theo thứ tự ưu tiên nên có thể xóa khống chế trước. Không cộng thêm khóa hồi. |
| Mộc → Thổ | Độc hạ Giáp. Xuyên khiên còn chờ PvP. | Thử cho **một** nhịp ô 2 xuyên một phần khiên nếu đã trúng độc. Thổ có thể né gai hoặc chờ hết độc mới bật khiên. Không bỏ qua toàn bộ cả Giáp lẫn khiên. |
| Thổ → Thủy | Ô 4–5 của Thổ giải chậm. | Thổ cần dùng đúng lúc để bước ra trước khi đóng băng. Thủy có thể dụ Thổ dùng sớm. Khiêu khích trong PK không cưỡng ép người chơi mất điều khiển. |
| Thủy → Hỏa | Ô 4 xóa thiêu đốt cho phe mình, ô 5 xóa trên bản thân. | Thử giảm vùng nổ Hỏa khi tâm nổ nằm trong mưa, theo phương án 30% trong tài liệu. Cần hiển thị chính xác biên đã thu nhỏ. Hỏa vẫn có thể nhắm ngoài mưa. |
| Hỏa → Kim | Nội tại khắc đã có. Hạ hiệu lực buff Kim khi bị đốt còn chờ PvP. | Thử giảm riêng phần tốc đánh cộng thêm trong lúc cháy, giữ chí mạng. Kim có thể chờ hết cháy rồi mới dùng ô 5 hoặc lướt thoát. |

**[ĐỀ XUẤT]** Không cho cùng một đòn vừa nhận nhiều lớp tăng sát thương mới vừa kéo dài khống chế. Giữ thời gian miễn và giảm khống chế nối tiếp. Kiểm tra Lôi, Phong, Ám Ảnh, Triệu Hoán cùng ba Lĩnh Vực trong vòng thử riêng để tránh một lựa chọn bắt buộc cho mọi hệ.

## Hai việc cần giải quyết trước khi thử tổ đội thật

- **Chọn mục tiêu theo người dùng chiêu.** [SkillTargets](../Assets/_Project/Scripts/Skills/SkillTargets.cs) đang dùng cờ Friendly chung. Cần xác định quan hệ theo người tung chiêu, tổ đội, cờ PK và khu an toàn. Cùng một người có thể là đồng minh của A và đối thủ của B. Khiêu khích phải có thời hạn, hết giờ thì AI xét lại mức đe dọa. Không đổi mục tiêu của đòn boss đã khóa hướng.
- **Công sức hỗ trợ.** Theo [quy định thưởng boss](nguon-claude/vang-map-tui-do.md), người tham gia cần gây ít nhất 5% HP boss và còn ở map khi boss chết. [Damageable](../Assets/_Project/Scripts/Combat/Damageable.cs) cũng cấp TL/TN theo sát thương thực. Người chuyên hồi và đỡ đòn có thể tụt tiến độ. **[ĐỀ XUẤT]** Đo thử điều kiện phụ cho rương tham gia dựa trên hồi HP thực mất do boss, sát thương boss được che và đóng góp phá thế. Loại hồi dư, tự trả máu của Hỏa, đứng yên và đánh mục tiêu ngoài trận. Giữ quyền nhặt của Last Hit và Rương Chiến Công của Top 1 theo [quy định đã chốt](NGU_THON_CUM_1.md).

## [ĐỀ XUẤT] Kiểm thử trước khi chốt số

| Mẫu thử | Dữ liệu cần ghi | Dấu hiệu cần sửa |
|---|---|---|
| 5 hệ solo, cùng mốc TL và trang bị | Thời gian hạ boss, số lần né, HP/KI và vật phẩm tiêu hao | Một hệ không thể qua dù né đúng, hoặc phải có Dị Biến chưa mở |
| 10 cặp khác hệ, 5 cặp trùng hệ, đội đủ 5 và đội thiếu từng vai | Số lần phá thế, nhịp Kim trúng, sát thương 2 giây và 30 giây, hồi hữu ích, thời gian giữ mục tiêu, người đủ thưởng | Bắt buộc có một hệ, xếp chồng hồi bất tử, người hỗ trợ thường mất thưởng |
| 10 cặp PK khác hệ và 5 cặp cùng hệ, đổi bên và đổi người cầm | Tỉ lệ thắng, thời gian bị khóa, thời gian hạ gục, số cơ hội phản công | Thắng chỉ nhờ chọn hệ, chết trong một chuỗi không thể phản ứng |
| 5 người tung chiêu cùng lúc | Thời gian khung hình ở phân vị 95, cấp phát bộ nhớ, khả năng nhìn vạch báo đòn và nhân vật | Mất dấu boss, nhầm vùng hồi với vùng sát thương, khựng khi nhiều hiệu ứng kết thúc |

Chưa có số đo tổ đội, boss hay PK thực tế. Ưu tiên thử cơ chế phá thế và điều kiện nhận thưởng trước khi thay hệ số sát thương.
