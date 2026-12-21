# Vàng rơi, Map theo cấp, Quyền nhặt đồ, Túi đồ — ĐÃ CHỐT 15/12/2026

Ma Pháp Huyễn Giới 2D. Hào chỉnh và chốt bản này ngày 15/12/2026 (thay bản đề xuất đầu). Mốc tiến trình tính bằng **Tinh Lực (TL)**. Cụm 1 dùng [bản điều phối ngày 17/12](../CUM_1.md).

---

## 1. Vàng rơi theo map (chống lạm phát) — ĐÃ CHỐT

Mục tiêu: ở map cuối (Thành phố) kiếm khoảng **1,5 – 2,5 triệu Vàng/giờ** (chưa tính Đá Vàng). Mua 1 món Cấp 5 ở Shop mất khoảng 10–15 giờ farm, hoặc săn Boss/mua Chợ.

| Map | Cấp đồ rơi | Vàng mỗi lần rơi (quái thường) | Tỷ lệ rơi Vàng |
|---|:-:|:-:|:-:|
| 1. Bìa rừng | Cấp 1 (0 – 15 triệu TL) | 15 – 25 | 75% |
| 2. Thác nước | Cấp 2 (15 – 200 triệu TL) | 80 – 120 | 75% |
| 3. Cầu | Cấp 3 (200 triệu – 1 tỷ TL) | 350 – 500 | 75% |
| 4. Rừng sâu | Cấp 4 (1 – 10 tỷ TL) | 1.400 – 2.000 | 75% |
| 5. Thành phố | Cấp 5 (trên 10 tỷ TL) | 4.500 – 6.500 | 75% |

- Quái Tinh Anh ×3 lượng Vàng. Boss Khu Vực / Boss Thế Giới ×20 lượng Vàng, **rơi thành nhiều đống nhỏ** để người chơi nhặt.
- Vàng không chiếm ô túi.
- Dược Thủy rơi đúng cấp map (theo file kinh tế).

## 2. Cấu trúc map và khu chức năng — ĐÃ CHỐT

Mỗi map luyện công có 15 khu. Bảng 5 map dưới đây mô tả bậc vùng. Cụm 1 dùng [35 địa điểm theo tuyến và Trạm Vân Môn](../CUM_1.md), có tinh anh từ Hang Sói Hoang. Chỉ mở Thác Bạc khi trả MQ-06.

**Vùng an toàn**
- **Nhà riêng (Gia Viên):** Cây Linh Thảo (thu hoạch, nâng cấp) và Rương Đồ cá nhân.
- **Làng (Thị Trấn Trung Tâm):**
  - NPC **Shop** và lò chỉ bán cho người trong làng, kể cả vật phẩm chung. Cụm 1 có Ngọc và thuốc cấp 1. Lò từng làng bán bộ cấp 1 của hệ sở tại theo [chợ làng](../NGU_THON_CUM_1.md).
  - NPC **Đạo Sư**: nhiệm vụ chính tuyến, học và nâng 8 kỹ năng, nhiệm vụ Đột phá.
  - NPC **Thợ Rèn**: cường hóa +1 đến +5, đục lỗ, khảm và tháo đá.
  - NPC **Thương Hội**: mở Chợ Ký Gửi.

**5 map luyện công (nối tiếp theo cấp)**
| Map | Đồ rơi | Điều kiện vào | Ghi chú |
|---|:-:|---|---|
| Bìa rừng | Cấp 1 | Tự do | Quái sơ cấp, tân thủ làm quen combo |
| Thác nước | Cấp 2 | Trả MQ-06 sau khi đạt 15 triệu TL | Tinh anh bậc 2 |
| Cầu | Cấp 3 | Mở từ 200 triệu TL | Có điểm dịch chuyển nhanh về Làng |
| Rừng sâu | Cấp 4 | **Đã hoàn thành Đột phá lần 1** (1 tỷ TL) | Chặn người yếu vào nhặt ké |
| Thành phố | Cấp 5 | **Đã hoàn thành Đột phá lần 2** (10 tỷ TL) | Có Boss Khu Vực / Thế Giới cấp cao nhất |

Cần quy định rõ điểm dịch chuyển giữa các map để tránh kẹt map.

**Tinh Thạch đầu ngày** xét theo cụm cao nhất đã mở, không dùng ba mốc TL rời rạc. Xem [nguồn tiền](kinh-te.md).

**Ngọc Tinh Cầu Cụm 1** — Quái thường và Gấu cấp 1. Tinh anh và Lang cấp 1–2. Xem [bảng boss](../THUONG_BOSS_CUM_1.md). Bảng lịch sử cho cụm sau giữ riêng để rà khi triển khai (Thác nước 3–4, Cầu 4–5, Rừng sâu 6–7, Thành phố 8–10).

## 3. Quyền nhặt đồ và chia thưởng Boss (chống cướp quái) — ĐÃ CHỐT

**Quái thường và Quái Tinh Anh**
- Người gây nhiều sát thương nhất (Top 1) được ưu tiên nhặt đồ rơi trong **15 giây**.
- Sau 15 giây đồ thành công cộng, ai cũng nhặt được. Công cộng 45 giây, **biến mất ở giây 60 kể từ lúc rơi** nếu không ai nhặt.

**Boss Khu Vực và Boss Thế Giới**
Theo [quy định chốt ngày 17/12/2026](../NGU_THON_CUM_1.md), Last Hit độc quyền nhặt toàn bộ đồ boss rơi trong 30 giây, kể cả khi gây dưới 5% HP boss. Sau đó ai cũng nhặt được. Top 1 tổng sát thương nhận riêng Rương Chiến Công vào hành trang. Người gây ít nhất 5% HP gốc và còn ở map khi boss chết nhận thưởng tham gia. Các quyền lợi cộng dồn.

Xem [thưởng từng boss](../THUONG_BOSS_CUM_1.md) và [luật thử Cụm 1](../CUM_1.md). Đồ boss công khai ở giây 30 và biến mất ở giây 60. Túi đầy thì quà cấp trực tiếp gửi thư 7 ngày. Quyền trong tổ đội thuộc Cụm 2.

## 4. Túi đồ và Rương đồ (công cụ hút Vàng và Tinh Thạch) — ĐÃ CHỐT

**Túi đồ cá nhân: 30 ô → tối đa 80 ô** (mỗi lần +5 ô, 10 lần)
- 5 lần đầu (30 → 55 ô), bằng Vàng: 500k → 1M → 2M → 4M → 8M.
- 5 lần sau (55 → 80 ô), bằng Tinh Thạch: 10 → 15 → 20 → 30 → 50.

**Rương đồ tại Nhà: 40 ô → tối đa 120 ô** (mỗi lần +10 ô, 8 lần)
- 4 lần đầu (40 → 80 ô), bằng Vàng: 1M → 3M → 7M → 15M.
- 4 lần sau (80 → 120 ô), bằng Tinh Thạch: 15 → 25 → 40 → 60.

**Xếp chồng**
| Vật phẩm | Tối đa 1 ô |
|---|:-:|
| Vàng | Không chiếm ô |
| Linh Đan, Dược Thủy, Đá Cường Hóa, Đá Khảm (cùng loại), Đá Bảo Vệ, Búa Đục Lỗ | 99 |
| Trang bị (Áo, Quần, Găng, Giày, Ngọc Tinh Cầu), Cải Trang | 1 món / 1 ô |
