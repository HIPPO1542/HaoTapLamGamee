Bản lưu lịch sử. Khi triển khai Cụm 1, ưu tiên [điều phối ngày 17/12](CUM_1.md). Mỗi ô có 7 cấp, ô 6–7 mở ở lần đột phá thứ nhất, ô 8 ở lần thứ hai.

# BÀN GIAO NGỮ CẢNH — Ma Pháp Huyễn Giới 2D

> Dán toàn bộ file này vào tin nhắn đầu tiên trong Project **Game** (app Claude desktop) để Claude tiếp tục đúng hướng.

## 1. Tình trạng hiện tại
- Dự án **làm mới hoàn toàn**. Project Godot cũ đã bị xóa, không dùng lại code cũ.
- Engine đã chốt: **Unity 6 LTS**, template **Universal 2D**, ngôn ngữ **C#**.
- Mọi thứ chạy **local** trên máy của Hào (Windows). Không dùng GitHub ở giai đoạn đầu, nhưng **có dùng Git local** để lưu lịch sử thay đổi.
- Folder project dự kiến: `D:\Games\MaPhapHuyenGioi` (không dấu, không khoảng trắng).
- Việc cần làm trước:
  1. Cài Unity Hub, cài bản Unity 6 LTS mới nhất, tạo project Universal 2D.
  2. Chạy `git init` trong folder project.
  3. Trong Project Game của app Claude desktop, bấm **+** → **Add folder** để Claude đọc file, viết code và chạy lệnh trong project.

## 2. Mục tiêu game
- **MMORPG 2D cuộn ngang**, đồ họa **phong cách giống Ngọc Rồng Online (NRO)**: nhân vật chibi pixel, màu tươi, nền nhiều lớp parallax. Lối chơi là của riêng Hào.
- **Không** dùng nhân vật, tên, hình ảnh, âm thanh hay source code của NRO hoặc Dragon Ball. Thế giới, nhân vật và vật phẩm đều tự thiết kế.
- Nền tảng: máy tính trước, sau này xuất thêm cho điện thoại (Android).
- Phần online: **server tách riêng** (Node.js hoặc C#), làm sau khi bản chơi một người đã ổn. Server quyết định sát thương và tranh chấp Lĩnh Vực.

## 3. Lối chơi (đã chốt từ thiết kế trước)
### Phát triển nhân vật
- **Không có Level.** Nhân vật mạnh lên bằng **Tinh Lực**, **Tinh Năng** và các lần **thức tỉnh / đột phá**.
- Đột phá 2: 1 tỷ Tinh Lực + 99 Tinh Chất Dị Biến (mở phím 6–7).
- Đột phá 3: 10 tỷ Tinh Lực + 99 Tinh Chất Cấm Chú (mở phím 8).
- Chỉ số chính: HP, KI, Công Lực, Giáp.

### Nguyên tố
- 5 nguyên tố cơ bản: **Kim, Mộc, Thủy, Hỏa, Thổ**, mỗi nguyên tố có hiệu ứng hình ảnh riêng.
- Các hệ Dị Biến: **Lôi, Phong, Ám Ảnh, Triệu Hoán**.

### 8 kỹ năng (đều tốn KI, mỗi kỹ năng có 5 cấp nâng cấp)
| Phím | Vai trò |
|---|---|
| 1 | Võ thuật cận chiến: đấm/đá bọc năng lượng nguyên tố |
| 2 | Tấn công tầm xa một mục tiêu |
| 3 | Lướt / né / cơ động |
| 4 | Tấn công diện rộng (AOE) |
| 5 | Buff hoặc tạo khiên |
| 6 | Tấn công Dị Biến |
| 7 | Khống chế Dị Biến |
| 8 | Lĩnh Vực (Domain): người chơi tranh chấp với nhau, server quyết định kích hoạt; đổi hình nền chỉ ở client |

- **Chiêu 1 bắt buộc là đấm/đá, KHÔNG dùng kiếm, đao hay vũ khí, không dùng vệt chém.**
  - Thông số prototype cũ để tham khảo: tốn 1 KI, hồi chiêu 0,7 giây, tầm đánh 48px phía trước.
- Mở khóa: phím 1 có từ đầu; phím 2–5 học lần lượt qua nhiệm vụ và **NPC Đạo Sư** (Đạo Sư chỉ dạy và nâng cấp kỹ năng, không nâng chỉ số); phím 6–7 mở ở đột phá 2; phím 8 mở ở đột phá 3.

### Nhân vật và thế giới
- Nhân vật chính **M1**: nam chibi, tóc đen dựng, quần đen, đai đỏ.
- 7 map: **Bìa rừng, Thác nước, Làng, Nhà, Cầu, Rừng sâu, Thành phố**.
- Cấu trúc lớp nền của map:
  - L1: trời, mây, nắng
  - L2: núi, lâu đài xa
  - L2.5: rừng và đồi trung xa
  - L3: đồi, rừng gần, hồ, thác
  - L4: cây lớn, đá, bụi
  - L5: cỏ, hoa, dây leo
  - L6: mặt đất
  - FX: sương, lá bay, ánh sáng, hiệu ứng nước
- Mặt đất và vật thể gắn với mặt đất phải giữ đúng tọa độ thế giới, không trôi theo parallax.
- Giao diện HUD, menu và nút bấm phải làm bằng UI của engine, không dùng ảnh chụp giao diện.

## 4. Phong cách đồ họa
- Anime fantasy chibi, pixel art vừa phải: không quá thô, không mờ, không dùng hình vector đơn giản.
- Màu tươi, có chiều sâu, ánh sáng và bóng đổ rõ.
- Mọi asset phải đồng bộ một phong cách.
- **Giai đoạn đầu dùng hình tạm vẽ bằng code (placeholder).** Kiến trúc phải giúp thay hình đẹp sau này dễ dàng, chỉ cần thay file sprite là xong. Hình đẹp sẽ do Hào tạo bằng công cụ AI khác hoặc thuê họa sĩ.
- Phải phân biệt rõ đâu là hình tạm, đâu là asset thật. Không báo một asset là "đã xong" khi chưa được Hào duyệt.

## 5. Phân vai làm việc
- **Claude:** lên kế hoạch, viết đặc tả công việc, kiểm thử, review code, tự viết code khi cần, và báo tiến độ.
- **Codex** và **Antigravity** (cả hai chạy local trên máy Hào): viết code theo đặc tả Claude giao. Claude điều khiển hai công cụ này qua **chế độ điều khiển máy tính (computer use)** của app desktop. Nếu việc điều khiển chậm hoặc lỗi, Claude soạn yêu cầu để Hào tự dán vào.
- Chỉ giao cho Codex hoặc Antigravity những việc làm song song được. Việc nhỏ thì Claude tự làm cho nhanh.
- Mọi thay đổi phải được commit Git sau khi kiểm thử đạt.

## 6. Quy tắc chung
- Làm từng phần nhỏ, kiểm thử rồi mới làm tiếp.
- Không tự ý đổi lối chơi đã chốt ở mục 3. Đề xuất mới phải ghi rõ là đề xuất và chờ Hào duyệt.
- Không báo hoàn thành khi chưa kiểm thử.

## 7. Việc đầu tiên sau khi nối folder
1. Tạo `.gitignore` chuẩn cho Unity.
2. Tạo `PLAN.md`: chia dự án thành các giai đoạn (prototype chơi một người → hệ kỹ năng → map và parallax → NPC và nhiệm vụ → đột phá → server online → bản điện thoại).
3. Tạo `AGENTS.md`: quy tắc code, cấu trúc thư mục và cách commit cho Codex và Antigravity.
4. Làm **bản chơi thử đầu tiên**:
   - 1 map (Bìa rừng) có parallax đơn giản.
   - M1 đi, nhảy và bay.
   - Chiêu 1 đấm/đá có đủ 5 nguyên tố (đổi nguyên tố bằng phím).
   - 2–3 loại quái, đánh để nhận Tinh Lực.
   - HUD hiển thị HP, KI và Tinh Lực.
   - Hình tạm vẽ bằng code, dễ thay sau này.
