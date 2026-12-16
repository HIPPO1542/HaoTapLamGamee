# AGENTS.md — Quy tắc cho Codex, Antigravity và Claude

Dự án: **Ma Pháp Huyễn Giới 2D**, Unity 6 LTS, template Universal 2D, C#. Repo root = project Unity = `H:\Game`.

Khi bắt đầu phiên, đọc [ngữ cảnh từ Claude](docs/NGU_CANH.md) và [kế hoạch](PLAN.md). Tra tài liệu nguồn theo công việc đang được giao.

## 1. Quy tắc bắt buộc
- Chỉ làm đúng đặc tả Claude giao. Không tự đổi lối chơi đã chốt (xem file bàn giao và `PLAN.md`). Ý tưởng thêm: ghi **[ĐỀ XUẤT]** trong báo cáo, không tự làm.
- **Chiêu 1 luôn là đấm/đá bọc nguyên tố.** Không kiếm, đao, vũ khí, không vệt chém.
- Không dùng nhân vật, tên, hình ảnh, âm thanh hay code của Ngọc Rồng Online / Dragon Ball.
- Không xóa hoặc sửa file ngoài phạm vi việc được giao.
- Không tự cài package Unity mới khi đặc tả không yêu cầu.

## 2. Cấu trúc thư mục
Mọi thứ của game nằm trong `Assets/_Project/`:

```
Assets/_Project/
  Scenes/                 Scene game (Map_BiaRung.unity, ...)
  Scripts/
    Core/                 Khởi động, service, tiện ích chung
    Input/                Đọc input (Input System)
    Player/               Di chuyển, nhảy, bay của nhân vật
    Combat/               Sát thương, hitbox, nhận đòn
    Skills/               Kỹ năng 1–8, dữ liệu kỹ năng
    Elements/             Nguyên tố Kim, Mộc, Thủy, Hỏa, Thổ và Dị Biến
    Stats/                HP, KI, Công Lực, Giáp, Tinh Lực, Tinh Năng
    Enemies/              Quái, AI
    World/                Map, parallax, camera
    UI/                   HUD, menu
    Placeholder/          Code vẽ hình tạm
    Editor/               Script chỉ chạy trong Editor
  Data/                   ScriptableObject (kỹ năng, quái, nguyên tố, map)
  Prefabs/
  Art/
    Placeholder/          Hình tạm (sinh bằng code hoặc vẽ nhanh)
    Final/                Asset thật đã được Hào duyệt
  Audio/
  Tests/
    EditMode/
    PlayMode/
```

## 3. Hình tạm và asset thật
- Code **không** tham chiếu trực tiếp tới file hình. Hình được gắn qua ScriptableObject hoặc field `Sprite` trên prefab, để thay asset thật chỉ cần đổi sprite.
- Hình tạm sinh bằng code đặt trong `Scripts/Placeholder/`, file hình tạm trong `Art/Placeholder/`.
- Không gọi hình tạm là asset hoàn thành. Asset vào `Art/Final/` chỉ khi Hào duyệt.
- Pixel art: Filter Mode = Point, Compression = None, Pixels Per Unit = **32** (1 unit = 32px; M1 cao 48px = 1,5 unit).
- 7 scene Cụm 1 được dựng bằng menu **MaPhap > Dựng lại các map Cụm 1** (`Scripts/Editor/BiaRungSceneBuilder.cs`, bố cục từng map ở `Cum1Maps.cs`). PNG hình tạm chỉ được ghi khi file chưa có, nên thay asset thật = ghi đè PNG cùng tên trong `Art/Placeholder/BiaRung/` hoặc `Cum1/` hoặc gán sprite khác.
- Địa hình (dốc, vách, hố, hầm) khai báo bằng `Solids` trong `Cum1Maps.cs`; hình `Cum1/Dat_*.png`, `VachSau_*.png`, `Nuoc_*.png` được tô lại từ PNG đất mỗi lần dựng map (`TerrainBaker.cs`), đừng sửa tay. Test chiêu và quái chạy trong `Tests/Scenes/Map_PhongThu.unity` (đất phẳng), không phụ thuộc bố cục map thật.

## 4. Quy tắc code C#
- Namespace: `MaPhap.<Thư mục>` (ví dụ `MaPhap.Player`).
- Tên: `PascalCase` cho class, method, property; `_camelCase` cho field private; `camelCase` cho biến cục bộ.
- Field chỉnh trong Inspector: `[SerializeField] private`, không dùng `public` field.
- Một class chính mỗi file, tên file trùng tên class.
- Số liệu game (sát thương, hồi chiêu, tốn KI, tầm đánh) đặt trong ScriptableObject, không viết cứng trong code.
- Logic game tách khỏi hiển thị để sau này server quyết định sát thương được (giai đoạn online).
- Dùng **Input System** mới, không dùng `Input.GetKey` cũ.
- Không dùng `FindObjectOfType`/`GameObject.Find` trong `Update`.
- Comment tiếng Việt hoặc tiếng Anh đều được, ngắn gọn.
- Không để warning hay lỗi Console khi bàn giao.

## 5. Unity Editor
- Asset Serialization: **Force Text**. Version Control: **Visible Meta Files**.
- Luôn commit file `.meta` cùng file asset.
- Không commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build/` (đã có `.gitignore`).

## 6. Kiểm thử
- Mỗi việc phải có cách kiểm thử ghi trong đặc tả (Unity Test Framework hoặc các bước chơi thử).
- Chạy test EditMode/PlayMode liên quan trước khi bàn giao, dán kết quả vào báo cáo.
- Khi Hào đang mở Unity, chạy batchmode trên một bản sao project (copy `Assets`, `Packages`, `ProjectSettings`) rồi chép kết quả về, không đụng vào Editor đang mở.

## 7. Git và commit
- Git local, nhánh `main`. Không push lên GitHub ở giai đoạn đầu.
- Chỉ commit khi kiểm thử đạt. Mỗi commit một việc nhỏ.
- Định dạng message: `<loại>(<phạm vi>): <mô tả ngắn>`
  - loại: `feat`, `fix`, `refactor`, `test`, `docs`, `chore`, `art`
  - ví dụ: `feat(player): thêm nhảy và bay cho M1`
- Codex/Antigravity làm trên nhánh riêng `ai/<tên-việc>`; Claude review và merge vào `main`.
- Hai công cụ không sửa cùng một file cùng lúc.

## 8. Báo cáo khi xong việc
Liệt kê: file đã đổi, cách kiểm thử và kết quả, việc còn dở, các **[ĐỀ XUẤT]** (nếu có).
