# CỐT TRUYỆN CHI TIẾT & KIẾN TRÚC THẾ GIỚI (DARK FANTASY)

> **Thiết kế đã chốt, chưa triển khai đầy đủ.** Ưu tiên [lịch Boss Trùm và săn Huyền Thú](BOSS_VA_HUYEN_THU.md) và [Linh Thú chiến đấu](LINH_THU.md). [Map ẩn](MAP_AN.md) ghi riêng trạng thái Unity hiện có.
## Ma Pháp Huyễn Giới 2D — Bản chuẩn dài hạn (Cụm 1 – Cụm 5 & Mở rộng)

> **Tông giọng chủ đạo:** **Dark Fantasy (Huyền huyễn u tối)** pha **Bí ẩn sinh tồn**.
> Thế giới không vận hành bằng phép màu vô hại: mọi kết giới đều được trả giá bằng máu, mọi bước đột phá đều là một lần đánh cược lý trí với ma khí, và ranh giới giữa *kẻ bảo vệ* với *kẻ phản bội* luôn mờ nhòe trước áp lực sinh tồn.
>
> **Tính nhất quán:** Giữ nguyên toàn bộ địa danh, NPC, tên quái, `MQ-01` → `MQ-30`, `L01–L05`, hệ thống **Nội Tại**, **Thông Thạo**, **Tinh Thể vùng**, **Võ Đài 3 chế độ** và **Khế Ước Thú**.

---

## PHẦN I — NGUYÊN LÝ THẾ GIỚI & CÁI GIÁ CỦA MA PHÁP

### 1. Tội lỗi của "Đêm Thành Đóng Cửa" (100 năm trước)
- Một thế kỷ trước, **Ngũ Hành Thành** (nay là Thành Phố Trung Tâm — Cụm 5) là pháo đài đô thị rực rỡ nhất nhân loại, vận hành bằng **Ngũ Hành Đại Trận** chạy ngầm qua hệ thống đường ống, lõi ma thạch và tàu điện dưới lòng đất.
- Vì tham vọng rút cạn lõi năng lượng nguyên thủy để kéo dài tuổi thọ và quyền lực, Hội đồng Ngũ Hành Thành đã khoan nứt **Mạch Lõi Trung Tâm**, xé toang **Khe Nứt Dị Giới**. Từ vết nứt đó, ma khí tràn ngập đại lộ, biến thường dân thành **Yêu Ma** và kết tinh vô số oán niệm thành **Quân Chủ Hắc Ám**.
- Để ngăn thảm họa nuốt chửng phần đất bên ngoài, năm vị thủ lĩnh vòng ngoài đã đưa ra quyết định tàn nhẫn nhất lịch sử: **hạ sập Ngũ Hành Đại Trận, khóa chặt mọi cổng thành khi bên trong vẫn còn hàng ngàn dân thường chưa kịp thoát ra.**
- Họ dựng lên **5 Làng Tiền Tiêu** quanh 5 trụ xả khí ngoài rìa để canh giữ ngôi mộ tập thể khổng lồ mang tên Ngũ Hành Thành. Sau 100 năm đứt gãy văn minh, hậu duệ 5 làng chỉ còn sống như những thôn quê cổ (lò gốm, cầu gỗ, vườn thuốc, xưởng đúc), chôn giấu tội lỗi năm xưa dưới những bài hát ru và tiếng chuông chiều.

### 2. Giải thích các cơ chế gameplay theo góc nhìn Dark Fantasy
| Cơ chế trong game | Sự thật u tối phía sau |
|---|---|
| **Không có Level; 1 HP quái mất = 1 Tinh Lực + 1 Tinh Năng** | Dấu Ấn trên tay là một **vết khắc cộng sinh với Khe Nứt**. Mỗi nhát đánh xé thịt Yêu Ma, Dấu Ấn hút trực tiếp **Tinh Phách** rò rỉ từ máu đối phương (*Phản Hồi Tinh Phách*). Kẻ mạnh lên là kẻ hấp thụ nhiều tinh phách nhất mà chưa bị ma khí nuốt mất thần trí. |
| **Chết hiện bia mộ, "Về nhà" đầy HP/KI, không mất TL/TN** | Trước khi rời kết giới, mỗi pháp sư phải buộc một sợi chỉ linh hồn vào **Cây Linh Thảo** tại Nhà riêng. Khi cơ thể bị xé nát ngoài hoang dã, **Ấn Hồi Quy** giật mạnh linh thể về lại xác tái tạo bên gốc cây, để lại **bia mộ** đánh dấu nơi cái chết vừa xảy ra. Cây Linh Thảo héo rễ mỗi lần nuốt thay phần ma khí bám trên xác chủ nhân. |
| **Học 1 hệ ban đầu → Đột phá mở Dị Biến (ô 6–7) & Lĩnh Vực (ô 8)** | Cơ thể người thường chỉ chịu được 1 mạch Ngũ Hành sạch. Để bước lên **1 tỷ TL**, pháp sư phải bước vào các vùng ma khí rò rỉ (*Lôi Trì, Hẻm Gió, Vùng Tối...*), săn **Tinh Thể Dị Biến** và **cấy thẳng mảnh dị thường đó vào kinh mạch mình** — chấp nhận mang nửa dòng máu của tai họa, rồi về nhờ **Đạo Sư** dùng bí thuật kìm nén thành chiêu thức (`ô 6–7`). Tới **10 tỷ TL**, người chơi mới chạm tới **Quy Tắc Lĩnh Vực (`ô 8`)** — thứ quyền năng từng dựng nên thành cổ. |
| **Lên cấp kỹ năng bằng Thông Thạo** | Đạo Sư chỉ dám mở khóa chiêu cấp 1 để đệ tử không tự nổ kinh mạch. Muốn chiêu thức lột xác tới cấp 7, người chơi phải tự đem ra đổ máu thực chiến trên thân xác Yêu Ma; cọc gỗ vô hồn hay đánh vào không khí không tạo được áp lực sinh tử để ép Dấu Ấn tiến hóa. |
| **Nội Tại (mở ở 1 tỷ TL)** | Khi kinh mạch bước sang cảnh giới Tinh Vân, Dấu Ấn bộc lộ **Bản Chất Thiên Phú** bị đè nén sâu bên trong. Dùng Vàng (kim loại dẫn khí) hoặc Tinh Thạch (tinh thể kết giới) để ép mạch thiên phú lộ diện — nhưng không ai biết trước dấu ấn của mình mang phúc hay mang họa. |
| **5 Làng không bán đồ cho người hệ khác** | Không chỉ vì giữ bí mật nghề rèn — suốt 100 năm, 5 làng sống trong nỗi nghi kỵ âm ỉ: mỗi làng đều tin rằng bốn làng kia đang giấu một phần tội lỗi của *Đêm Thành Đóng Cửa*. Họ chỉ bán binh khí và thuốc cho người cùng huyết mạch, ngay cả khi Trạm Vân Môn đã mở. |
| **Chiêu 1 luôn là đấm/đá bọc nguyên tố** | Kim loại rèn từ vùng nhiễm ma khí rất dễ phản chủ hoặc dẫn ngược độc khí vào tim người cầm. Tân binh chỉ được dạy **biến chính nắm đấm và bàn chân mình thành vũ khí** trước khi đủ sức điều khiển đại chiêu. |
| **Boss miễn phản sát thương (0%) & miễn khắc hệ (0%)** | Khí trường của Thủ Lĩnh và Quân Chủ là thứ ma khí đặc quánh đã nuốt chửng hàng trăm sinh mạng; mọi đòn phản chấn tầm thường hay ưu thế khắc hệ đơn lẻ đều bị nghiền nát trước khi chạm vào thân xác chúng. |

---

## PHẦN II — NHÂN VẬT & CÁC THẾ LỰC TRONG BÓNG TỐI

### 1. Hội đồng 5 Làng & Trạm Vân Môn (Cụm 1)
- **Kim Vân Thôn (Kim):** **Kim Kha** (Trưởng làng), **Bạch Tâm** (Đạo Sư), **Thiết An** (Thợ rèn), **bà Lan** (Tiệm), **Đồng Tử** (Bến).
- **Thanh Diệp Thôn (Mộc):** **Diệp Bà** (Trưởng làng), **Thanh Y** (Đạo Sư), **Trúc Sinh** (Thợ rèn), **chị Mầm** (Tiệm), **Lá Nhỏ** (Bến).
- **Bích Hải Thôn (Thủy):** **Hải Ông** (Trưởng làng), **Lam Khê** (Đạo Sư), **Sa Vũ** (Thợ rèn), **dì San** (Tiệm), **Hà Lưu** (Bến).
- **Xích Viêm Thôn (Hỏa):** **Hồng Nương** (Trưởng làng), **Liệt Phong** (Đạo Sư), **Xích Đào** (Thợ rèn), **chú Tro** (Tiệm), **Đốm** (Bến).
- **Huyền Sơn Thôn (Thổ):** **Sơn Bá** (Trưởng làng), **Thạch Bình** (Đạo Sư), **Nham Công** (Thợ rèn), **cô Sỏi** (Tiệm), **A Lĩnh** (Bến).
- **Trạm Vân Môn:** Trạm trưởng **Vân Chi** (người giữ mạng thư tín và hồ sơ đen của 5 làng) và hoa tiêu **Lâm Phong**.

### 2. Những nhân vật bi kịch & thế lực đối lập (Cụm 2 – Cụm 5)
- **Kỹ sư trưởng Trình Khải (Thị Trấn Thác Bạc / Hồi II):** Kẻ thực dụng tuyệt vọng. Khi Thác Bạc hạn hán kéo dài, dân trấn chết khát và bắt đầu uống nước đục nhiễm độc phát điên, Trình Khải tự tay moi quả **Chuông Thứ Sáu** từ Tàn Tích lên gắn vào trạm bơm. Ông biết rõ tiếng chuông đang hút cạn sinh khí của 5 làng và đánh thức ma khí dưới lòng đất — nhưng ông chọn **giết chậm vùng khác để cứu trăm mạng người trước mắt mình**.
- **Phó đoàn Hàn Mặc (Phe Hiến Tế / Hồi III):** Từng là học giả tin vào kết giới, nhưng sau khi chứng kiến dân làng run sợ co cụm như gia súc trong chuồng suốt 100 năm, Hàn Mặc hóa điên theo một lý tưởng lạnh lùng: **kết giới là nhà tù, chỉ kẻ dám hòa làm một với ma khí mới xứng đáng sống sót**. Hắn tách đoàn, tự tay cấy Tinh Chất Dị Biến vào đồng đội và dùng máu đoàn trinh sát để mở khóa Rừng Sâu.
- **Tướng quân Mạnh Cương (Pháo Đài Cầu Đá / Hồi II cuối):** Vị tướng già mang lời nguyền canh giữ cây cầu xây trên **xương cốt của tiểu đội đoạn hậu 100 năm trước**. Những con **Kỵ Sĩ Đá Vỡ** lang thang trên cầu chính là thi thể đồng đội cũ của ông bị ma khí Thổ hóa đá. Ông dựng nên **Võ Đài (Luyện Ngục Kết Giới)** để ép thế hệ trẻ rèn bản năng sát phạt trước khi bước ra khỏi ranh giới an toàn.
- **Trưởng lão Cố Vân — Người Giữ Chuông Cuối Cùng (Ngũ Hành Thành / Hồi IV):** Truyền nhân của những người bị 5 làng bỏ rơi lại trong thành phố 100 năm trước. Ông sống lay lắt bằng phần sinh lực cạn kiệt để giữ một vòm sáng nhỏ trong **Ga Tàu Điện Ngầm**, mang trong lòng vừa nỗi cô độc trăm năm vừa mối hận chưa nguôi với hậu duệ 5 làng bên ngoài.
- **Quân Chủ Hắc Ám — Vực Chủ Vô Diện (Boss cốt truyện Cụm 5 / Map 28):** Không phải con quái vật vô tri, mà là **hợp thể oán niệm của hàng ngàn thường dân bị khóa chết trong Đêm Thành Đóng Cửa**, bị lõi Ngũ Hành đảo ngược nghiền nát và đúc thành một thực thể không còn khuôn mặt.

---

## PHẦN III — KỊCH BẢN CHI TIẾT 4 HỒI (MAP 1 – MAP 28)

### HỒI I · TIẾNG CHUÔNG THỨ SÁU *(Cụm 1 · Map 1 – 6 & Tàn Tích · 0 → 15 triệu TL)*
*Gắn với [Ngũ Thôn Cụm 1](NGU_THON_CUM_1.md) và `MQ-01` → `MQ-06`.*

1. **Mở màn — Vết cháy trên mu bàn tay (`Bài quê 01–02`, `MQ-01`):**
   - Năm làng đánh chuông mỗi chiều để xác nhận vùng đất chưa bị nuốt chửng. Chiều hôm đó, sau hồi chuông thứ năm tắt lịm, từ dưới lớp đất sâu vang lên **hồi chuông thứ sáu** nặng nề như tiếng gõ nắp quan tài.
   - Trên mu bàn tay nhân vật, dấu ấn bùng rát như bị sắt nung. Sau bài thử quyền cước cùng Đạo Sư (`ô 1–2`) và hái mầm **Cây Linh Thảo** tại Nhà (`MQ-01`), người chơi nhìn thấy **nhựa đen rỉ ra từ bộ rễ cây — giống hệt thứ bùn tanh bám dưới đáy chuông làng**.
2. **Dấu máu ngoài rìa kết giới (`MQ-02` → `MQ-04`):**
   - Dọn Cánh Đồng Cỏ Hoang (`MQ-02`) để mở đường lên **Trạm Vân Môn** (`ô 3`).
   - Tiến vào Bìa Rừng (`MQ-03`), bầy sói có đôi mắt đục ngầu và **nanh dính độc bên ngoài chứ không phải nọc tự nhiên** — chúng vừa cắn xé một thứ gì đó rỉ máu đen trong lòng đất. Tại Lò rèn quê (`MQ-04`), Thợ rèn gắp ra **mạt đồng gỉ lẫn cặn cháy** kẹt trong kẽ răng sói.
3. **Ngũ Thôn Thú Tội — 5 chuyến liên làng (`L01–L05`, mở song song sau `MQ-02`):**
   - Cả 5 làng đều đang che giấu điềm gở ở quê mình: dây chuông Kim Vân tự rung dù búa bị trói; giếng Thanh Diệp tưới cây nào héo cây nấy; nước Bích Hải kéo phao trôi ngược lên nguồn; tro dưới đáy lò nguội Xích Viêm tự đỏ rực như máu đông; trụ đá Huyền Sơn nứt toác từ lõi bên trong.
   - Khi người chơi hoàn thành 5 chuyến tương sinh (`Kim → Thủy → Mộc → Hỏa → Thổ → Kim`), **Quả Cầu Vân Môn** hiện mặt cả 5 Trưởng làng. Trong im lặng nặng nề, họ buộc phải thừa nhận mọi dị biến xảy ra **cùng một khắc** — và bản vẽ cổ 5 mảnh ghép lại chỉ thẳng tới một cơ quan chôn giấu bị kẻ nào đó vừa động vào. Người chơi nhận danh hiệu **Sứ Giả Ngũ Thôn**.
4. **Ngoại truyện · Khoảng trống trên bệ đá (*Tàn Tích Rêu Phong*):**
   - Lách qua lối ẩn vào **Tàn Tích Rêu Phong**, hạ **Boss Ẩn** canh mộ, người chơi chạm tới hầm mộ cổ của những người thợ tu sửa đại trận năm xưa. Trên bệ đá trống trơn, quả chuông cổ đã bị bẩy mất, chỉ còn hàng chữ khắc sâu bằng móng tay rỉ máu:
     > *"Chuông thứ sáu là Van Xả Câm của ngôi mộ Ngũ Hành Thành. Nó phải nằm yên dưới đất để chôn chặt tiếng gào của những kẻ bị bỏ lại. Kẻ nào nhấc nó lên nối vào dòng nước, nước sẽ không chảy xuôi nữa — mà chảy ngược về thành cổ, dẫn thứ dưới tháp trung tâm trồi lên mặt đất."*
   - Chà bản khắc mang về Vân Chi và nhận **Tranh Phong Ấn cổ** treo tại Nhà — mảnh ghép sự thật tàn nhẫn đầu tiên trước khi rời Cụm 1.
5. **Cao trào & Kết Hồi I (`MQ-05`, `MQ-05A–C`, `MQ-06`):**
   - Dọn Đường Mòn Đá Cuội (`MQ-05`) và lần theo ba chặng cọc đo – xe hàng – đầu ống rỉ (`MQ-05A–C`), người chơi thấy bầy thú rừng đang tụ về cửa Hang một cách bất thường.
   - Đối đầu Thủ Lĩnh Hang Động (**Hắc Lang Vương** / thú vương 5 tuyến, `MQ-06`), trên cổ con quái vật đeo một **thẻ đồng dính máu của Đoàn Khảo Sát Thác Bạc**. Khi nó gục xuống, người chơi nhìn vào đoạn ống đồng nằm giữa hang: **vết răng cắn nát nằm ở mặt trong**. Con thú dữ ấy đã cắn đứt đường ống dẫn ma khí để bảo vệ đàn con — cho đến khi có bàn tay con người nối nó lại từ phía bên kia.
   - Ngay khoảnh khắc con thú non đẩy mẩu ống đồng tới chân người chơi, **nước trong khe đá rít lên rồi chảy ngược lên vách núi**, mở lối sang **Thị Trấn Thác Bạc**.

---

### HỒI II · DÒNG NƯỚC CHẢY NGƯỢC *(Cụm 2 & Cụm 3 · Map 7 – 17 · 15 triệu → 1 tỷ TL)*
*Gắn với `MQ-07` → `MQ-18` trong [nhiem-vu.md](file:///h:/Game/docs/nguon-claude/nhiem-vu.md).*

1. **Tội Ác Cứu Người & Ấn Đồng Hành Tại Thác Bạc (`MQ-07` – `MQ-09`):**
   - Qua cổng, năm tuyến hợp nhất tại **Thị Trấn Thác Bạc (Map 7)**. Sau 5 chuyến liên làng ở Cụm 1, 5 Trưởng làng chính thức dỡ bỏ lệnh cấm hợp tác ngoài biên giới và trao **Ấn Đồng Hành — chính thức mở tính năng Tổ Đội**. Ở vùng nước độc này, đi lẻ đồng nghĩa với tự sát: một tổ đội đủ vai trò (**Mộc** giải độc/hồi máu đồng đội, **Thổ** dựng khiên/khiêu khích, **Thủy** khống chế, **Kim/Hỏa** kết liễu) mới đủ sức trụ vững.
   - Quả **Chuông Thứ Sáu** đang treo lơ lửng ngay trên guồng bơm chính của thị trấn, dây xích ăn sâu xuống giếng đá sủi bọt đen. **Kỹ sư trưởng Trình Khải** không trốn tránh; ông đứng cạnh guồng nước, mắt thâm quầng, thú nhận thẳng thừng:
     > *"Hạ lưu cạn sạch rồi. Tuần trước ba đứa trẻ chết vì khát, hai gã thợ mỏ phát điên sau khi uống bùn đầm. Ta biết quả chuông này đang rút cạn mạch 5 làng và kéo độc khí từ thành cổ lên — nhưng tháo nó lúc này thì ngày mai cả thị trấn này thành xác khô. Ngươi muốn làm anh hùng? Vậy hãy tìm cho ta nguồn nước sạch khác trước khi chặt xích!"*
   - Người chơi buộc phải lội xuống **Hạ Lưu Suối Nguồn** (`MQ-08`) và **Rừng Trúc Sương Mù** (`MQ-09`), tận mắt thấy những con **Thủy Quái** và **Rắn Độc** thực chất bị biến dạng do uống phải dòng nước xả từ chính trạm bơm Thác Bạc.
2. **Đường Nước Thay Thế & Cuộc Đào Tẩu Của Hàn Mặc (`MQ-10` – `MQ-12`):**
   - Chiến đấu trên **Vách Đá Cheo Leo** (`MQ-10`) và rèn khảm ngọc (`MQ-11`), người chơi ghép vật liệu từ 5 làng dựng lên hệ thống dẫn nước lọc từ tầng thác thượng nguồn thay thế cho trạm bơm chuông.
   - Nhưng khi tiến vào **Động Sau Thác (Map 12)** hạ **Thủ Lĩnh Động Sau Thác** (`MQ-12`), người chơi phát hiện công trình đã bị phản bội từ bên trong: **Phó đoàn Hàn Mặc** đã cắt bỏ lõi điều áp của quả chuông, dùng xác công nhân bị biến dị chặn cửa hang rồi rút chạy về phía **Pháo Đài Cầu Đá**.
   - Trình Khải tự tay tháo quả chuông đã tắt tiếng nhưng nét mặt nặng trĩu: *"Lõi chuông đã rơi vào tay Hàn Mặc. Thứ hắn muốn không phải nước — hắn muốn mở thẳng tới Ngũ Hành Thành."*
3. **Cầu Xương Cốt, Chiến Đoàn & Bài Khảo Nghiệm Của Mạnh Cương (`MQ-13` – `MQ-18`):**
   - Tại **Pháo Đài Cầu Đá (Map 13)** (`MQ-13`), **Tướng quân Mạnh Cương** đang ra lệnh bắn hạ bất kỳ ai mang dấu ấn dị thường tới gần cầu. Sau khi thấy **Hàn Mặc** dùng lõi chuông đập vỡ trụ phong ấn ngoài **Đầu Cầu Cổ Đại**, ma khí Thổ tràn qua **Hẻm Núi Gió Hú** (`MQ-14`), dựng dậy các thi thể hóa đá của quân đồn trú cũ — **Kỵ Sĩ Đá Vỡ** (`MQ-15`).
   - Chứng kiến một tiểu đội nhỏ không thể giữ nổi chiến tuyến trước quân đoàn xác đá và phe phản bội của Hàn Mặc, Mạnh Cương khôi phục **Huyết Ước Chiến Đoàn — chính thức mở tính năng Bang Hội**. Các nhóm pháp sư kết thề chung cờ, dựng kho tiếp tế và chia ca giữ cầu.
   - Băng qua **Nhịp Cầu Gãy** (`MQ-16`) và tôi luyện giáp trụ lên +3 (`MQ-17`), người chơi đối mặt **Thủ Vệ Cầu Đá** (`MQ-18`) trên **Đài Canh Gác Trung Tâm (Map 17)**. Cỗ máy cổ đại ấy không thử lòng tốt — nó chỉ kiểm tra xem kẻ mang **1 tỷ Tinh Lực** trước mặt có đủ tàn nhẫn và vững vàng để sống sót khi bước vào **Rừng Sâu Cấm Địa** hay không.

---

### HỒI III · NGƯỜI MANG HAI DẤU ẤN *(Cụm 4 · Rừng Sâu Cấm Địa · Map 18 – 23 · 1 tỷ → 10 tỷ TL)*
*Gắn với `MQ-19` → `MQ-24` + **Đột Phá Lần 1 (Tinh Thể vùng & Đạo Sư)** + **Nội Tại**.*

1. **Rừng Nuốt Người & Lời Nguyền Đột Phá (`MQ-19` – `MQ-21`):**
   - **Trạm Gác Rừng Sâu (Map 18)** (`MQ-19`) là những căn chòi treo chênh vênh trên ngọn cổ thụ mục, bên dưới là màn sương độc dày đặc nơi mặt đất không còn thuộc về con người. Trong **Rừng Rậm U Ám** (`MQ-20`) và **Đầm Lầy Độc Khí** (`MQ-21`), những đội trinh sát đi trước treo lủng lẳng trên tán cây, thân thể bị rễ **Mộc Yêu Biến Dị** quấn thành kén.
   - Đạt mốc **1 tỷ Tinh Lực**, Dấu Ấn thứ nhất rạn nứt — nhân vật thức tỉnh **Thiên Phú Ấn (Nội Tại)** và đứng trước thực tế tàn khốc: ma pháp Ngũ Hành thuần túy không còn xuyên thủng nổi lớp giáp biến dị ở đây.
2. **Cấy Dị Biến Vào Máu & Khống Chế Tại Đạo Sư (`MQ-22` – `MQ-23`):**
   - Người chơi tiến vào **Vùng Đất Chết (Map 21)** và các **Vùng Dị Thường** quanh **Tàn Tích Đền Cổ (Map 22)** — nơi từng mảng không gian bị xé rách từ Ngũ Hành Thành rò rỉ ra ngoài:
     - **Lôi Trì:** Sấm sét đen giật chết mọi sinh vật yếu ớt, quái mang điện rơi **Tinh Thể Lôi**.
     - **Hẻm Phong Bạo:** Gió rít như dao cạo, rơi **Tinh Thể Phong**.
     - **Khe Vực Ám Ảnh:** Bóng tối nuốt ánh sáng, rơi **Tinh Thể Ám Ảnh**.
     - **Tế Đàn Khế Ước Cổ:** Nơi xương thú chất thành núi, rơi **Tinh Thể Triệu Hoán**.
   - Nghi thức **Đột Phá Lần 1 (Cảnh giới Tinh Vân)** thực chất là ép kinh mạch nuốt trọn **Tinh Thể Dị Biến**. Cơn đau khiến nhân vật mang trên tay **Dấu Ấn Thứ Hai** màu sẫm — nhưng lúc này chỉ là luồng lực hỗn loạn chưa thành chiêu. Người chơi phải quay về gặp **Đạo Sư chuyên trách**, dùng bí thuật ghìm lại luồng sức mạnh ấy thành kỹ năng cấp 1 (**ô 6–7**), rồi mang ra chém giết thực chiến để cày **Thông Thạo** lên cấp.
3. **Vụ Hiến Tế Tại Lõi Rừng Cổ Thụ (`MQ-24`):**
   - Ở **Lõi Rừng Cổ Thụ (Map 23)**, người chơi chứng kiến **Hàn Mặc** tự cắt cổ tay mình cùng tàn quân của hắn đổ máu lên rễ cây tổ để đánh thức **Chúa Tể Rừng Sâu**, dùng cú nổ sinh học phá toang bức tường kết giới trăm năm của thành cổ.
   - Khi bị đánh gục dưới gốc cổ thụ đang mục rữa, Hàn Mặc cười ra máu:
     > *"Các ngươi tự hào về năm ngôi làng thanh bình kia lắm sao? Hãy bước vào bên trong cánh cổng đó đi — nhìn xem tổ tiên các ngươi đã xây thiên đường bên ngoài bằng xác ai bên trong!"*
   - Kết giới **Thành Phố Bị Phong Tỏa** vỡ vụn, để lộ con đường xám xịt dẫn tới **Cổng Thành Phố Trung Tâm (Map 24)**.

---

### HỒI IV · ĐÊM THÀNH MỞ CỬA *(Cụm 5 · Thành Phố Bị Phong Tỏa · Map 24 – 28 · Trên 10 tỷ TL)*
*Gắn với `MQ-25` → `MQ-30` + **Đột Phá Lần 2 (Lĩnh Vực)**.*

1. **Những Con Người Dưới Lòng Ga Ngầm (`MQ-25` – `MQ-27`):**
   - Tiến qua **Cổng Thành Phố Trung Tâm (Map 24)** (`MQ-25`) và **Khu Ngoại Ô Đổ Nát (Map 25)** (`MQ-26`), nơi những tòa nhà chọc trời gãy đôi bị rêu đen phủ kín, người chơi xuống **Ga Tàu Điện Ngầm Bỏ Hoang (Map 26)** (`MQ-27`).
   - Giữa những toa tàu gỉ sét và xác **Hắc Long Vệ Binh**, người chơi tìm thấy **Tiểu Kết Giới** đang leo lét như ngọn nến sắp tắt — và **Trưởng lão Cố Vân**, một ông lão mù lòa với nửa thân dưới đã hóa thành tượng đá ma thạch vì gồng mình giữ trận suốt mấy chục năm.
   - Cố Vân không chào đón người chơi như anh hùng. Giọng ông khàn đặc:
     > *"Suốt một trăm năm, bọn ta ăn rêu ẩm, uống nước nhỏ giọt từ thành ống rỉ, nhìn con cháu mình chết dần trong bóng tối chỉ vì năm trưởng lão của các ngươi khóa cổng bỏ chạy. Tiếng chuông thứ sáu? Không phải ma quỷ gõ đâu — là lũ trẻ trong này đập vào tường sắt xin được mở cửa suốt ba thế hệ, cho tới khi oán khí của người chết hòa vào mạch lõi thành thứ đang gào thét ngoài quảng trường kia."*
2. **Đột Phá Lần 2 · Quy Tắc Lĩnh Vực (`MQ-28` – `MQ-29`):**
   - Để chấm dứt cơn ác mộng trăm năm mà không làm cả thành phố sụp đổ, người chơi mở đường máu qua **Đại Lộ Thương Mại (Map 27)** (`MQ-28`), gom đủ **10 tỷ Tinh Lực** và săn **Tinh Thể Quy Tắc** tại ba điểm rò rỉ cuối cùng (*Không Gian* trong khoang dịch chuyển ga ngầm, *Tâm Linh* dưới tàn tích tháp chuông, *Quang* trên nóc đài kính vỡ).
   - Kích hoạt **Đột Phá Lần 2 (Cảnh giới Tinh Hà)**, người chơi quay lại gặp Cố Vân / Đạo Sư tối cao học chiêu **Ô 8 — Lĩnh Vực** (`MQ-29`): dùng ý chí áp đặt lại quy luật không gian lên một vùng đất đã bị ma khí bẻ cong.
3. **Bản Chuông Cuối Cùng Tại Quảng Trường Tháp Trung Tâm (`MQ-30`):**
   - Trước mặt **Quân Chủ Hắc Ám — Vực Chủ Vô Diện** tại **Quảng Trường Tháp Trung Tâm (Map 28)**, năm Trưởng làng từ bên ngoài cuối cùng cũng bước qua Cầu Đá đặt chân vào cố đô hoang tàn, quỳ xuống nhận tội trước tấm bia không tên của những người bị bỏ lại.
   - Cuộc tổng công kích đòi hỏi sự phối hợp của cả **Tổ Đội và Bang Hội**: các Chiến Đoàn chia nhau giữ 5 trụ Ngũ Hành quanh quảng trường, người đánh cận chiến/sát thương chủ lực đứng tuyến đầu trong khi Mộc/Thổ giữ nhịp sống cho cả đội, còn các pháp sư Tinh Hà dùng **Lĩnh Vực** kích hoạt cộng hưởng tại các trụ để giữ Hắc Vực không lan rộng. Bản thân boss vẫn miễn hiệu ứng Lĩnh Vực.
   - Khi **Quân Chủ Hắc Ám** tan rã trong tiếng chuông hòa âm đầu tiên sau một thế kỷ, những linh hồn mắc kẹt mới thực sự siêu thoát, còn dòng người sống sót dưới ga ngầm bước ra nhìn thấy bầu trời thật lần đầu tiên.
   - **Vết Nứt Chưa Khép:** Lõi Tháp Trung Tâm ổn định, nhưng **Khe Nứt Dị Giới** ngoài quảng trường vẫn mở lơ lửng thành **Cổng Không Gian Viễn Chinh** — lời nhắc rằng thế giới bên ngoài Ngũ Hành Thành rộng lớn hơn và tàn khốc hơn tất cả những gì nhân loại từng biết.

---

## PHẦN IV — TÍCH HỢP LORE CHO TỔ ĐỘI, BANG HỘI, VÕ ĐÀI & KHẾ ƯỚC THÚ

### 1. Hệ Thống Tổ Đội (Ấn Đồng Hành) & Bang Hội (Chiến Đoàn Kết Giới)
*Lore:* Năm làng từng trả giá bằng 100 năm chia cắt vì nghi kỵ lẫn nhau. Từ Thác Bạc trở đi, liên kết **Tổ Đội** và **Bang Hội** vừa là vũ khí sinh tồn, vừa là lý do thực tế buộc 5 hệ phải đi cùng nhau (giảm tình trạng chỉ dồn sang Kim/Hỏa).

- **Tổ Đội (Mở tại Thị Trấn Thác Bạc — đầu Hồi II):**
  - **Vai trò chiến đấu 5 hệ trong đội:** **Mộc** (hồi máu & giải độc cho cả đội ở Ô 5), **Thổ** (khiêu khích, dựng khiên & giảm sát thương tuyến đầu), **Thủy** (đóng băng, làm chậm giữ vị trí boss), **Kim & Hỏa** (xuyên giáp, thiêu đốt dồn sát thương).
  - **Quy tắc chống gian lận & giữ công bằng:**
    - **TL/TN vẫn tính riêng theo HP thực từng người gây mất** (không cho 1 người mạnh kéo người đứng im ăn TL miễn phí).
    - **Chia sẻ tiến độ nhiệm vụ săn quái & quyền nhặt đồ tổ đội** cho thành viên cùng map/khu và có tham gia chiến đấu thực tế; người rời Cụm 2 về Cụm 1 tạm ngưng quyền lợi đội theo luật [CUM_1.md](CUM_1.md).
    - **Cờ đồng minh (`IsAlly`):** Chiêu AOE và **Lĩnh Vực** của thành viên cùng đội không gây sát thương hay đè phá Lĩnh Vực của nhau (trừ trường hợp bật PK riêng).
- **Bang Hội / Chiến Đoàn (Mở tại Pháo Đài Cầu Đá — cuối Hồi II):**
  - **Cơ cấu Chiến Đoàn:** Có **Cờ Bang**, cấp độ Chiến Đoàn, **Kho Bang Hội**, **Chỉ số Bang cộng thêm cho thành viên** (tách lớp `_guildBonus` riêng trong `CharacterStats`, nâng cấp bằng **Điểm Năng Động Bang + Vàng Quỹ Bang + Tinh Thạch Bang** kiếm trong Phó Bản Bang), danh sách thành viên và **Trại Bang**.
  - **Hoạt động gắn kết Bang Hội:**
    1. **Nhiệm vụ Bang & Gia cố Kết Giới:** Các thành viên cùng đi săn, hộ tống xe hàng hoặc góp vật liệu để nhận **Điểm Năng Động Bang** (mở cổng Phó Bản Bang & nâng cấp Bang) và **Điểm Cống Hiến Bang**.
    2. **Phó Bản Bang Riêng (*Công Phá Đồn Trú Cổ*, *Thủ Thành Trại Bang*):** Cả Bang cùng vào đánh để kiếm **Tinh Thạch Bang** (nâng chỉ số Bang), trang bị Kho Bang, Đá Khảm và Huyết Khế Khế Ước Thú.
    3. **Bang Chiến — Tranh Đoạt Tháp Kết Giới:** Hoạt động định kỳ giữa các Bang Hội (mở rộng cả trong **Võ Đài Hỗn Chiến Bang Hội** lẫn ngoài bản đồ tranh chấp) để giành quyền quản lý các Tháp vệ tinh, nhận thuế **Chợ Ký Gửi** và đặc quyền bãi farm.

### 2. Võ Đài — Kết Giới Luyện Ngục (3 Chế Độ & Mở Rộng Đội/Bang)
*Lore:* Do **Tướng quân Mạnh Cương** (Pháo Đài Cầu Đá) dựng nên bằng mảnh vỡ trụ kết giới, nơi các pháp sư đổ máu giả lập để không biến thành xác chết thật ngoài Rừng Sâu.

| Chế độ | Luật chơi & Ý nghĩa cân bằng | Quy chuẩn kỹ thuật (Code/Server) |
|---|---|---|
| **1. Võ Đài Đồng Hệ** *(Cùng hệ)* | Kim đấu Kim, Mộc đấu Mộc, Thủy đấu Thủy, Hỏa đấu Hỏa, Thổ đấu Thổ. **Loại bỏ khắc hệ (`+12%/-10%`)**, chỉ so bản lĩnh, combo, trang bị và Nội Tại. Hỗ trợ **Thách Đấu Đặt Cược Vàng/Tinh Thạch kiểu NRO**. | Bảng xếp hạng tách riêng cho 5 hệ (danh hiệu *Đệ Nhất [Hệ]*); đặt cược áp thuế thắng 5% (Vàng) chống lách giao dịch. |
| **2. Võ Đài Hỗn Hệ** *(Khác hệ)* | Tự do giao đấu liên hệ, tính đủ **tương khắc Ngũ Hành**, Dị Biến và **tranh chấp Lĩnh Vực (Domain Clash)**. Hỗ trợ **Thách Đấu Đặt Cược Vàng/Tinh Thạch kiểu NRO**, sảnh **Đấu Đội (3v3 / 5v5)** và **Bang Chiến**. | Ghép cặp theo **cùng Cảnh Giới Đột Phá** (`Tinh Trần` / `Tinh Vân` / `Tinh Hà`); giới hạn 3 bình hồi phục mỗi trận. |
| **3. Võ Đài Thử Thách** *(Đấu Quái / Leo Ải)* | PvE đơn hoặc **Tổ Đội (từ Cụm 2+)**: vượt từng đợt quái & Boss ảo ảnh trong thời gian giới hạn để nhận **Vàng, Đá, Mảnh Tinh Thể, Xu Đổi Quà** (lập đội đa hệ leo được tầng cao hơn). | **Cô lập hoàn toàn:** Không rơi TL/TN vô hạn và không tính Thông Thạo treo máy; khi rời Võ Đài khôi phục sạch HP/KI/Debuff/Cooldown về trước lúc vào. |

### 3. Khế Ước Thú và Thú Cưỡi

Ở những vùng rò rỉ ma khí thuộc Cụm 2–4, Thanh Long, Bạch Hổ, Huyền Quy và Phượng Hoàng non có thể thức tỉnh sau mười lần cận tử hoặc nhờ linh khí ban đêm. Dã Lang ở Cầu Đá dạy cách lập khế ước và Nhập Thể.
- Người kết liễu [Huyền Thú Thức Tỉnh](BOSS_VA_HUYEN_THU.md) được xem hệ và chỉ số trước khi nhận. Mỗi nhân vật gắn bó với một [Linh Thú](LINH_THU.md) có bốn chiêu và bốn ô trang bị.
- **Thú Cưỡi *(Giai đoạn sau · Cụm 3–5)*:** Tách riêng với Pet chiến đấu; giúp **miễn/giảm 80% KI tiêu hao khi bay**, tăng `25–35%` tốc chạy đường dài và **tự ẩn khi tung chiêu chiến đấu**.
- **Lưu ý kiến trúc Code bắt buộc:**
  - Đòn đánh của Pet ở chế độ Đồng Hành **bắt buộc truyền `attacker = Owner.Stats`** trong [Damageable.ReceiveHit](file:///h:/Game/Assets/_Project/Scripts/Combat/Damageable.cs#L85) để chủ nhân nhận đủ TL/TN, tiến độ nhiệm vụ và quyền sát thương Boss.
  - Chỉ số **Nhập Thể** phải tách thành một lớp `_petBonus` riêng trong [CharacterStats.cs](file:///h:/Game/Assets/_Project/Scripts/Stats/CharacterStats.cs), tránh lỗi cộng dồn sai hoặc tụt âm HP/KI khi tách hợp thể hoặc tử vong.

---

## PHẦN V — ĐIỂM NEO SỰ KIỆN THƯỜNG NHẬT, NGÀY LỄ & MỞ RỘNG SAU MAP 28

### 1. Sự Kiện Thường Nhật & Theo Tuần
- **Huyền Thú.** Săn cả ngày ở Cụm 2–4, thêm [tám đợt thức tỉnh tự nhiên](BOSS_VA_HUYEN_THU.md) từ 23h đến trước 01h.
- **Hộ Tống Đường Máu Vân Môn (hằng tuần):** Bảo vệ xe tiếp tế / thuyền mây qua Đường Mòn và Cầu Đá khỏi đợt phục kích của Yêu Ma, thưởng Danh Vọng Ngũ Thôn, Vàng, Đá Bảo Vệ.
- **Giải Luyện Ngục Võ Đài (theo tuần/tháng):** Chốt bảng xếp hạng *Đệ Nhất Đồng Hệ* & *Hỗn Hệ*, trao danh hiệu có hào quang và Tinh Thạch.
- **Bão Ma Khí (giờ vàng):** Một bản đồ ngẫu nhiên ở Cụm 1–5 ngập trong sương đen 30 phút, tăng mạnh tỷ lệ xuất hiện Quái Tinh Anh và Siêu Quái.

### 2. Sự Kiện Ngày Lễ Trong Năm (4 Mùa)
- **Đầu Xuân — *Lễ Gióng Chuông Cầu An*:** Thắp đèn dẫn hồn quanh 5 Làng & Thác Bạc; dâng trà Linh Thảo cầu an cho những linh hồn Đêm Thành Đóng Cửa để đổi bùa tăng rơi đồ và ngoại trang.
- **Mùa Hè — *Đêm Thủy Triều Đen*:** Nước dâng dị thường ở Bích Hải và Thác Bạc, xuất hiện Boss Biển sâu mang ngọc và vật phẩm sự kiện.
- **Trung Thu — *Nguyệt Thực Tinh Vân*:** Mặt trăng ngả đỏ trên Trạm Vân Môn; săn Boss Nguyệt Linh rơi bánh tăng tốc độ Thông Thạo kỹ năng.
- **Cuối Năm — *Đêm Kết Giới Rạn Nứt*:** Các bản đồ tối (Hang Sói, Rừng Rậm U Ám, Ga Ngầm) rộ lên quái mang mặt nạ xương và oán linh rơi vật phẩm đổi ngoại trang tối màu và đồ trang trí Nhà riêng.
- **Mùa Bang Chiến (theo tháng/quý):** Các Bang Hội tranh đoạt quyền trấn giữ **5 Trụ Ngũ Hành** và **Tháp Kết Giới** vệ tinh, vinh danh tượng Bang chủ tại quảng trường Thác Bạc / Ngũ Hành Thành.

### 3. Đường Mở Rộng Dài Hạn (Sau Map 28 — Không Đụng Cốt Truyện Gốc)
Qua **Cổng Không Gian Viễn Chinh** tại Quảng Trường Tháp Trung Tâm (Map 28), game mở rộng thoải mái về sau:
1. **Bản mở rộng 1 — *Lục Địa Bên Kia Khe Nứt*:** Khám phá vùng đất gốc của các thực thể Dị Biến (Thành Lôi Phạt, Vực Phong Bạo, Vùng Đất Vô Quang), trang bị bậc 6+ và Boss Quân Chủ cấp cao.
2. **Bản mở rộng 2 — *Tranh Đoạt Tháp Kết Giới (Bang Hội)*:** Các Bang Hội chiến đấu giành quyền kiểm soát các Tháp vệ tinh để thu thuế Chợ Ký Gửi và mở bãi săn riêng.
3. **Bản mở rộng 3 — *Đột Biến Hình Thái Kỹ Năng (Cấp 4/7)*:** Thu thập tàn tích cổ thư từ các chuyến Viễn Chinh để tiến hóa hình thái chiêu 1–8.
