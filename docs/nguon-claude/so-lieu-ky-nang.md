# ĐỀ XUẤT số liệu kỹ năng — Ma Pháp Huyễn Giới 2D

> **Trạng thái: ĐỀ XUẤT, CHỜ HÀO DUYỆT. Chưa code.** Claude soạn ngày 15/12/2026.
> Số nào tài liệu đã có thì giữ nguyên (đánh dấu **[Gốc]** (lấy từ tài liệu gốc, không phải Tinh Lực)). Số còn lại là đề xuất **[ĐX]**, Hào sửa thẳng vào bảng là được.

## 0. Quy ước chung
- Sát thương chiêu = **Công Lực × % chiêu × hệ số cấp** (cấp 1 100% → cấp 7 225%) **[Gốc]**, dao động ±10%, chí mạng ×2, rồi Giáp trừ thẳng (như code hiện tại).
- Đơn vị tầm: **px, 32 px = 1 ô (unit)**. Tốc chạy hiện tại 160 px/s. Ô 1 hiện tầm 48 px.
- Hồi chiêu cấp 1 và giảm theo cấp (trần 80%) **[Gốc]**: ô1 0,6s · ô2 3,5s · ô3 6s · ô4 11s · ô5 16s · ô6 14s · ô7 19s · ô8 50s.
- Khống chế cứng không tăng theo cấp, ICD 6s cùng mục tiêu, nối khống chế trong 6s giảm 50% **[Gốc]**.
- Cấp 2 +5% tầm, cấp 6 +10% tầm; cấp 3/5 +2%/+5% cơ hội hiệu ứng; đột biến cấp 4/7 theo Bảng 6 **[Gốc]**.
- "Hiệu quả" (máu hồi, khiên) cũng nhân hệ số cấp. **Thời lượng** buff/khiên chỉ +1s ở cấp 4 **[Gốc]**.

---

## 1. Chuỗi combo chiêu 1 (mọi hệ, tay không, KHÔNG vũ khí)
| Đòn | Động tác | Sát thương | Tầm | Ghi chú |
|---|---|---|---|---|
| 1 | Đấm thẳng | 100% | 48 px | |
| 2 | Đá ngang | 100% | 48 px | |
| 3 | Đấm mạnh/đá xoay (đòn kết) | **150%** | 56 px | Đẩy lùi 8 px (Thổ 16 px). Cấp 4: lan hình nón 64 px, 60% sát thương **[Gốc ý, ĐX số]** |

- Mỗi lần bấm = 1 đòn, mỗi đòn tốn KI và hồi chiêu 0,6s **[Gốc]**. Giữ phím = đánh liên tục.
- Cửa sổ nối: bấm trong **1,0s** sau khi hết hồi chiêu thì sang đòn kế, quá thì về đòn 1. Bị choáng/đóng băng cũng về đòn 1.
- Nhịp ra đòn: vung 0,08s → trúng → thu tay 0,12s. Cấp 6 vung còn 0,05s.
- Khác biệt theo hệ (sát thương gốc cả 5 hệ đều 100%/100%/150%):

| Hệ | Đặc trưng ô 1 |
|---|---|
| Kim | Đòn 3: +10% cơ hội Chảy máu |
| Mộc | Hút máu 3% sát thương gây ra |
| Thủy | Mỗi đòn trúng làm chậm 10% trong 1s (không cộng dồn) |
| Hỏa | Mỗi đòn lan thêm 24 px phía sau mục tiêu, 50% sát thương |
| Thổ | Đòn 3 đẩy lùi gấp đôi (16 px) |

---

## 2. KI cố định ô 1–5 theo cấp (Hào đã chốt cố định)
Cách tính: lấy % KI tối đa trong tài liệu (mức thấp) × một mức KI "điển hình" lúc người chơi lên được cấp đó (100 · 1.000 · 8.000 · 40.000 · 100.000 · 160.000 · 400.000). Ai cộng KI cao hơn mức điển hình thì đánh được lâu hơn, nên cộng điểm KI có ý nghĩa.

| Ô | C1 | C2 | C3 | C4 | C5 | C6 | C7 |
|---|---|---|---|---|---|---|---|
| 1 Cận chiến | 2 | 15 | 130 | 700 | 1.800 | 3.100 | 8.400 |
| 2 Đơn mục tiêu | 5 | 50 | 440 | 2.300 | 6.100 | 10.000 | 28.000 |
| 3 Cơ động | 6 | 60 | 530 | 2.800 | 7.300 | 12.000 | 34.000 |
| 4 Chuyên biệt | 12 | 130 | 1.100 | 5.500 | 15.000 | 25.000 | 67.000 |
| 5 Hỗ trợ | 15 | 160 | 1.300 | 6.900 | 18.000 | 31.000 | 84.000 |

- Kim: ô 1–2 ×0,85 **[Gốc]**. Mộc: ô 4 ×1,2 (tài liệu 18% so với 15%) **[Gốc]**.
- Kiểm tra: KI đầu 100 đánh ô 1 cấp 1 được 50 đòn. Trần khởi đầu 60.000 với ô 1 cấp 4: 1,2%/đòn (khoảng 85 đòn); ô 5 cấp 4: 11,5%. Trần 500.000 với ô 5 cấp 7: 16,8% (khớp tài liệu 15–25%).
- **Thay đổi so với code:** bảng cũ ô 1 (1 · 2 · 5 · 12 · 30 · 75 · 180) quá rẻ, ở KI 60.000 gần như không tốn. Bảng này thay bảng cũ nếu Hào duyệt.
- Rủi ro: người nâng cấp kỹ năng nhanh mà không cộng KI sẽ hụt KI. Giá Tinh Năng ở mục 5 giữ nhịp này.
- Ô 6–8 vẫn theo % KI tối đa như tài liệu **[Gốc]**: 16% · 20% · 35% (cấp 1), nhân hệ số KI theo cấp, Lôi +20%.

---

## 3. Sát thương, tầm, thời lượng ô 2–5 (cấp 1, trước hệ số cấp)

### Ô 2 — Đơn mục tiêu
| Hệ | Chiêu | Sát thương | Tầm / đạn | Đặc trưng |
|---|---|---|---|---|
| Kim | Xuyên Tâm Chỉ | 300% | 320 px, đạn 800 px/s | +10% tỷ lệ chí mạng cho chiêu này; chí mạng ×2,5 |
| Mộc | Độc Châm Liên Xạ | 3 × 90% | 224 px, quạt 15° | Mỗi gai +30% nếu mục tiêu đang Trúng độc |
| Thủy | Thủy Tiễn Xoáy | 280% | 288 px, 700 px/s | +40% lên mục tiêu bị chậm/đóng băng |
| Hỏa | Hỏa Cầu Nén | 340% | 256 px, nổ bán kính 32 px | Chỉ trúng 1 mục tiêu |
| Thổ | Phi Thạch Kích | 200% + 30 × Giáp hiện tại | 192 px, ném vòng cung | |

### Ô 3 — Cơ động
| Hệ | Chiêu | Quãng lướt | Sát thương / hiệu ứng |
|---|---|---|---|
| Kim | Ảnh Kim Độn | 160 px, xuyên địch | Sau 0,3s **tàn ảnh KIẾM** chém lại đường lướt 120% (đã chốt 15/12; ô 1 vẫn tay không) |
| Mộc | Lướt Dây Leo | Kéo tới 192 px hoặc bật lùi 96 px | Không sát thương |
| Thủy | Thủy Lưu Bộ | 144 px | Miễn chậm khi lướt + 0,5s sau |
| Hỏa | Hỏa Diệm Xung | 128 px | Vệt lửa 2s, 15% mỗi 0,5s |
| Thổ | Địa Long Độn | Lao tới mục tiêu tối đa 160 px | Húc 120%, hất 24 px |

### Ô 4 — Chuyên biệt
| Hệ | Chiêu | Vùng | Thời lượng | Sát thương / hiệu quả |
|---|---|---|---|---|
| Kim | Loạn Vũ Kim Châm | Dải 64 × 48 px phía trước | 2s | 8 nhịp × 60% (480%) |
| Mộc | Vùng Bào Tử Sinh Mệnh | Bán kính 96 px | 5s | Quái 20%/0,5s; đồng đội hồi 1% HP tối đa/0,5s |
| Thủy | Hàn Băng Trận | Bán kính 112 px | 4s | 25%/0,5s, chậm 25%; đứng trong 2s đủ tầng thì Đóng băng (theo ICD) |
| Hỏa | Liệt Hỏa Bạo Oanh | Bán kính 128 px (lớn nhất) | Tức thì + 1,5s | 350% rồi 30%/0,5s |
| Thổ | Địa Chấn Khiêu Khích | Bán kính 112 px | 3s | 180%, kéo quái lại 48 px, quái nhắm vào mình 3s, bản thân giảm 20% sát thương nhận 3s |

### Ô 5 — Hỗ trợ / sinh tồn
| Hệ | Chiêu | Thời lượng | Độ mạnh |
|---|---|---|---|
| Kim | Sát Ý Bộc Phát | 5s | Chí mạng ×2 → ×2,5; +8% tỷ lệ chí mạng; +20% tốc đánh; −15% Giáp bản thân **[Gốc]** |
| Mộc | Kết Giới Mộc Linh | Tức thì + 4s, bán kính 96 px | Hồi 15% HP tối đa ngay + 2%/s; xóa 1 hiệu ứng xấu |
| Thủy | Thủy Giáp Hộ Thể | 5s | Khiên 15% HP tối đa; giảm 20% sát thương nhận **[Gốc]** |
| Hỏa | Cuồng Viêm Nội Tức | 6s | Mất 10% HP hiện tại, hồi 35% KI tối đa, +20% sát thương **[Gốc]** |
| Thổ | Bất Hoại Kim Thân | 6s | Khiên 20% HP tối đa; +50% Giáp; phản 15% sát thương nhận |

> ✔ Hào chốt 15/12: giữ chiêu hồi máu của Mộc (ô 4, ô 5) và hồi KI của Hỏa (ô 5) như **ngoại lệ** của luật "HP/KI chỉ hồi bằng vật phẩm".

---

## 4. Ô 6–8 (cấp 1)

### Ô 6 — Dị Biến tấn công
| Hệ | Sát thương | Tầm / vùng | Ghi chú |
|---|---|---|---|
| Lôi | 400% mục tiêu đầu, nảy 3 lần −20% mỗi lần **[Gốc]** | 288 px, nảy 128 px | |
| Phong | 8 nhịp × 50% trong 3s | Lốc đi 192 px, hút 64 px | |
| Ám Ảnh | 150% + 60%/s trong 4s | 256 px | −30% hồi phục **[Gốc]** |
| Triệu Hoán | Linh thú đánh 60% Công Lực chủ mỗi 1s, 10s | Linh thú HP 30% chủ, chia 15% sát thương **[Gốc]** | |

### Ô 7 — Dị Biến khống chế (thời lượng khống chế theo tài liệu)
| Hệ | Sát thương | Tầm / vùng | Hiệu ứng |
|---|---|---|---|
| Lôi | 120% | Lưới bán kính 96 px, tầm 192 px | Tê liệt 1,2s, ngắt vận chiêu, −30% tốc đánh 3s |
| Phong | 80% | Bán kính 128 px quanh mình | Đẩy 160 px (không đẩy Boss lớn), +25% tốc chạy 3s |
| Ám Ảnh | 60% | 224 px | Trói 1,8s |
| Triệu Hoán | 100% | Lồng bán kính 64 px quanh linh thú | Giam 2s |

### Ô 8 — Lĩnh Vực (duy trì 5s **[Gốc]**)
| Lĩnh Vực | Bán kính | Vận chiêu | Số liệu |
|---|---|---|---|
| Không Gian | 192 px | 0,6s (cấp 4: 0,3s **[Gốc]**) | Cấm lướt; −35% đạn tầm xa; +15% hồi chiêu **[Gốc]** |
| Tâm Linh | 224 px | 0,6s | Đảo phím 1,5s đầu; −20% Giáp **[Gốc]**; mất 2% KI tối đa/giây; Boss 50% **[Gốc]** |
| Quang | 128 px (nhỏ nhất) | 0,6s | Hồi 3% HP/s, xóa 1 hiệu ứng mỗi 2s **[Gốc]**; 80%/s sát thương chuẩn lên Ám Ảnh và quái |

---

## 5. Giá nâng cấp kỹ năng (giá để lên cấp đó)
Tài nguyên theo Bảng 7: khởi đầu dùng Tinh Năng + Vàng + Bí kíp; Đột phá lần 1 thêm Tinh Chất Dị Biến; Đột phá lần 2 dùng Bí Kíp Thất Truyền / Tinh Thạch Quy Tắc **[Gốc]**. Số Vàng là tương đối, chỉnh lại khi có nhịp kiếm Vàng.

**Ô 1–5 (mỗi ô)**
| Lên cấp | Tinh Năng | Vàng | Vật phẩm |
|---|---|---|---|
| 2 | 1 triệu | 20.000 | 1 Bí kíp cơ bản |
| 3 | 10 triệu | 100.000 | 3 Bí kíp cơ bản |
| 4 | 50 triệu | 500.000 | 8 Bí kíp cơ bản |
| 5 | 300 triệu | 3 triệu | 10 Tinh Chất Dị Biến |
| 6 | 1 tỷ | 10 triệu | 25 Tinh Chất Dị Biến |
| 7 | 3 tỷ | 30 triệu | 3 Bí Kíp Thất Truyền |

**Ô 6–7 (mỗi ô)**
| Lên cấp | Tinh Năng | Vàng | Vật phẩm |
|---|---|---|---|
| 2 | 200 triệu | 2 triệu | 10 Tinh Chất Dị Biến |
| 3 | 500 triệu | 5 triệu | 20 Tinh Chất Dị Biến |
| 4 | 1 tỷ | 10 triệu | 30 Tinh Chất Dị Biến |
| 5 | 2 tỷ | 20 triệu | 50 Tinh Chất Dị Biến |
| 6 | 4 tỷ | 40 triệu | 5 Tinh Thạch Quy Tắc |
| 7 | 8 tỷ | 80 triệu | 10 Tinh Thạch Quy Tắc |

**Ô 8**
| Lên cấp | Tinh Năng | Vàng | Vật phẩm |
|---|---|---|---|
| 2 | 1 tỷ | 10 triệu | 5 Tinh Thạch Quy Tắc |
| 3 | 2 tỷ | 20 triệu | 8 Tinh Thạch Quy Tắc |
| 4 | 4 tỷ | 40 triệu | 12 Tinh Thạch Quy Tắc |
| 5 | 6 tỷ | 60 triệu | 18 Tinh Thạch Quy Tắc |
| 6 | 10 tỷ | 100 triệu | 25 Tinh Thạch Quy Tắc |
| 7 | 15 tỷ | 150 triệu | 30 Tinh Thạch Quy Tắc + 1 Bí Kíp Thất Truyền |

- Tổng nâng 5 ô lên cấp 4 ở giai đoạn khởi đầu: khoảng 305 triệu Tinh Năng, bằng 1/3 chi phí cộng đầy trần chỉ số (0,95 tỷ), nên vẫn phải chọn ưu tiên.
- Trần cấp theo đột phá giữ như Bảng 7 **[Gốc]**.

---

## 6. Hào cần chốt
1. Combo ô 1: 3 đòn 100/100/150%, cửa sổ nối 1,0s.
2. Bảng KI cố định mục 2 (thay bảng cũ trong code).
3. Sát thương/tầm/thời lượng mục 3–4.
4. Giá nâng cấp mục 5.
5. ~~Kỹ năng hồi máu/KI~~: Hào đã chốt giữ, là ngoại lệ.
