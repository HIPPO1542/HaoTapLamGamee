# Hệ chiến đấu · Phương án B · 23/12/2026

Bản Unity dùng 5 hệ gốc × 3 dị biến × 3 lĩnh vực. Tạm khóa Phong trong danh sách chọn và đổi hệ. Giữ định danh và tài nguyên cũ để đọc dữ liệu. Các quy tắc dưới đây thay thế những bảng cũ mâu thuẫn. Phần thức tỉnh, đổi nhánh và máy chủ là kế hoạch riêng.

## Cân bằng theo vai trò

Kim duy trì sát thương, Mộc hồi phục, Thủy ngắt combo, Hỏa dồn sát thương và Thổ chịu đòn. Dùng cùng hệ số cho PK và PvE. Không giảm tự hồi của Mộc. Trước ô 5 chưa cộng hệ số B.

| Mốc mở ô | Kim | Mộc | Thủy | Hỏa | Thổ |
|---|---:|---:|---:|---:|---:|
| 5 | +8,5% | 0 | +7% | +10% | 0 |
| 6–7 | +1,7% | 0 | +1,8% | +2,2% | 0 |
| 8 | +0,3% | 0 | +0,3% | +0,3% | 0 |

Bảng trên nhân vào sát thương kỹ năng trước Giáp. Theo cùng ba mốc, Thủy giảm sát thương nhận 4% / 0,9% / 0,1%, Thổ giảm 9% / 1,6% / 0,3%. Chỉ dùng một hàng theo mốc hiện tại. Khi mở ô 8, nhân thêm [hệ số từng tổ hợp](CAN_BANG_45_UNITY.md). Giữ nguyên các hệ số gốc của kỹ năng trong Unity. Hồi máu, giá trị khiên và thiêu đốt không nhân thêm hệ số đòn đánh.

- **Thủy ô 3** gây sát thương lên địch đã bị chậm sẽ ngắt vận lĩnh vực và khóa ô 2–8 tối đa 0,7 giây, vẫn di chuyển và dùng ô 1. Tính giảm thời lượng khống chế như thường. Cách 8 giây trên từng mục tiêu kể từ lần khóa thành công. Trúng boss đang gồng chỉ giảm lượng hồi của lần đó, không khóa boss.
- **Hỏa ô 4** tăng 40% sát thương của từng nhịp trúng khi địch đang vận lĩnh vực, quái chuẩn bị đánh hoặc boss gồng hồi. Kiểm tra từng nhịp tại thời điểm trúng. Không nhân thêm vào thiêu đốt.
- **Hỏa ô 5** giữ phí 2% HP hiện tại, chừa 1 HP và 5% KI tối đa. Khi buff 4 giây kết thúc, bản thân nhận thêm 3% sát thương trong 3 giây. Đồng đội không chịu bất lợi này.
- **Lĩnh vực** vẫn đặt được, tốn KI và tính hồi chiêu bình thường. Boss miễn cả giảm sát thương, làm chậm, choáng và rút HP/KI. Các địch khác trong cùng vùng vẫn bị tác động.

## Boss Trùm và Huyền Thú Thức Tỉnh

[Thiết kế săn đã chốt](BOSS_VA_HUYEN_THU.md) giữ Thủ Lĩnh cố định cho nhiệm vụ. Thú non có thể chết, dùng hồi phục riêng dưới 20% HP, không dùng gồng boss. Thức tỉnh xong mới áp dụng gồng dưới đây. Chỉ trùm thế giới dùng thưởng mốc. Xem [quy tắc sát thương Pet và PK](LINH_THU.md).

Áp dụng cho EnemyRank.Boss. Đòn đánh dùng 135% Công Lực thay cho 100%. Không đổi chỉ số quái thường, tinh anh hoặc Siêu Quái thông thường.

1. Khi HP còn tối đa 65% rồi 30%, boss gồng lần lượt sau khi kết thúc đòn đang vung. Mỗi mốc dùng một lần mỗi mạng, kể cả bị phá. Không gồng chồng nhau.
2. Boss ngừng đánh và di chuyển khi gồng, hiện đếm ngược 2,5 giây. Người chơi vẫn gây sát thương được. Tính từ HP khi bắt đầu gồng, nếu mất ít nhất 6,5% HP tối đa thì hủy hồi ngay. Mọi người cùng góp sát thương.
3. Nếu gồng xong, hồi 8% HP tối đa. Thủy ô 3 đánh trúng trong lúc gồng hạ mức này xuống 6%. Nhiều Thủy không cộng dồn. Tính trước hiệu ứng giảm hồi thông thường. Hết lần gồng thì xóa dấu.
4. Hồi máu không đặt lại mốc thưởng 10% đã phát. Vẫn xét đòn kết liễu. Chết xóa gồng và hồi sinh đặt lại cả hai mốc.

Dữ liệu chỉnh tại [CombatTuning.asset](../Assets/_Project/Data/Resources/CombatTuning.asset). Ba asset Variant lưu bảng hệ số 45 tổ hợp. Kết quả mô phỏng ngoại tuyến là mốc tham chiếu, chưa đo PK máy chủ thật.

## Kiểm tra trên Unity

1. Trong chế độ thử F6, dùng R để đổi đúng ba dị biến. Dùng Q và T để kiểm tra năm hệ và ba lĩnh vực. Tắt tùy chọn KI luôn đầy trước khi đo chi phí.
2. Dùng Thủy ô 3 với mục tiêu chưa chậm, rồi thử trên mục tiêu đã chậm. Chỉ lần sau khóa ô 2–8. Với boss, so sánh gồng thành công khi có và khi không có Thủy.
3. Với boss 10.000 HP tối đa, đưa về 6.500 HP. Canh 2,5 giây gồng, gây 650 sát thương để phá. Khi xuống 3.000 HP, để gồng thành công và kiểm tra hồi 800 HP hoặc 600 HP sau khi trúng Thủy. Kiểm tra hồi sinh cho dùng lại hai mốc. Kiểm tra không phát lại thưởng đã nhận.
4. So sánh Hỏa ô 4 trúng lúc gồng và sau khi phá gồng, tắt chí mạng và giữ nguyên Giáp. Kiểm tra thêm 3 giây sau buff Hỏa ô 5. Thử từng lĩnh vực lên boss đứng cạnh quái thường.
5. Chạy EditMode CombatTuningTests và SkillTableTests. Trong PlayMode chạy EnemyPlayTests, DomainSkillPlayTests, VariantSkillPlayTests, ElementPlayTests và Skill3PlayTests đến Skill5PlayTests.

## Nhân vật

| Nhóm | Lựa chọn | Quy tắc |
|---|---|---|
| Hệ gốc | Kim, Mộc, Thủy, Hỏa, Thổ | Cố định suốt đời nhân vật. Không có vật phẩm đổi hoặc xóa hệ gốc. |
| Dị biến | Lôi, Ám Ảnh, Triệu Hoán | Có thể mua vật phẩm xóa dị biến rồi cày lại đá của dị biến muốn học. |
| Lĩnh vực | Không Gian, Tâm Linh, Quang | Có thể mua vật phẩm xóa lĩnh vực rồi cày lại đá của lĩnh vực muốn học. |

Khi mở đủ có 5 × 3 × 3 = 45 tổ hợp. Loại Phong khỏi lựa chọn, giữ tài nguyên cũ. Chưa chốt cách xử lý nhân vật đã có Phong trong bản lưu thử.

Chỉ xóa nhánh được chọn. Không chuyển trực tiếp sang hệ mới. Không xóa hoặc đổi khi đang PK hoặc săn boss. Giữ điều kiện đột phá và học chiêu theo [kế hoạch](../PLAN.md). Chưa chốt giá, loại tiền, số đá và cách xử lý cấp chiêu cũ. Phím đổi hệ trong bản thử chỉ phục vụ kiểm thử.

## Chiến đấu

- Dùng chung công thức và hệ số sát thương của nhân vật khi PK và PvE. Không dùng bảng riêng cho từng chế độ. Tính sát thương linh thú vào đóng góp của chủ.
- Chiêu 5 của Kim, Mộc, Thủy, Hỏa và Thổ tốn **5% KI tối đa** mỗi lần kích hoạt ở mọi cấp. Phí này thay phí cố định và không nhân hệ số KI theo cấp. Riêng Hỏa trả thêm 2% HP hiện tại và không hồi KI khi kích hoạt. Giữ hồi KI có điều kiện của khiên Thổ theo [bảng ô 5](BUFF_O_5.md).
- **Thiêu đốt của Hỏa** gây sát thương gốc mỗi giây bằng 30% Công Lực người gây trong 4 giây. Đủ bốn nhịp là 120% Công Lực trước điều chỉnh sát thương chung. Bỏ qua Giáp, không chí mạng, không cộng dồn, kích hoạt lại làm mới thời gian. Công thức áp dụng cả với boss. Bỏ cách tính theo HP tối đa, trần riêng cho boss và hệ số riêng 65% của mô phỏng cũ.
- Ngũ hành khắc nhẹ khi PK. Kim khắc Mộc, Mộc khắc Thổ, Thổ khắc Thủy, Thủy khắc Hỏa, Hỏa khắc Kim. Không miễn nhiễm hoàn toàn một nguyên tố.
- Lôi khắc Triệu Hoán qua phá khiên và xuyên phòng thủ. Triệu Hoán khắc Ám Ảnh nhờ linh thú còn đánh khi chủ bị khống chế. Ám Ảnh khắc Lôi qua ngắt chiêu và phá Điện Ấn. Ba lĩnh vực không khắc trực tiếp nhau.
- Khống chế liên tiếp giảm dần thời lượng rồi có miễn nhiễm tạm thời.
- Quái thường có thể vô hệ hoặc có nguyên tố. Quái tinh anh có nguyên tố đặc trưng. Có thể phối nhiều hệ trên một map. Tương khắc quái nhẹ hơn boss.
- Boss có thể mang một trong năm nguyên tố hoặc vô hệ. Boss có kháng khống chế, giới hạn sát thương theo phần trăm HP và giữ miễn phản sát thương. [Thưởng tăng dần mỗi 10% HP mất và giữ Last Hit](THUONG_BOSS_CUM_1.md). Bỏ xếp hạng sát thương boss và gói tham gia 5%.
- Chưa thêm hệ thứ sáu, dị biến thứ tư, nhân vật song hệ, dị biến hoặc lĩnh vực cho boss, hay trang bị khắc hệ trực tiếp.

## Phạm vi mô phỏng

Thử riêng ngoài game với 5 mốc sức mạnh, PK 1v1, 3v3, 5v5 và boss 10, 30, 50, 100 người. Đối chiếu boss vô hệ với năm hệ cố định và boss chuyển hệ, cả đứng yên và di chuyển. Các mức 2%, 4%, 6%, 8%, 10% chỉ là thông số thử. Chưa chốt hệ cho từng loài, quy tắc chuyển hệ hoặc mức khắc chế.
