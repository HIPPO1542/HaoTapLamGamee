# Kiến trúc chạy cục bộ và chuẩn bị cho online

Code game nằm dưới `Assets/_Project/Scripts/`. Các mục dưới đây mô tả bản đang chạy. Thông số thiết kế chưa triển khai trong tài liệu cân bằng không thay thế dữ liệu Unity.

## Phụ thuộc khi biên dịch

```text
MaPhap.Runtime (ghép các thành phần trong Unity)
  ├── MaPhap.Client  (hiển thị cơ sở)
  ├── MaPhap.Shared  (kiểu dữ liệu và quy tắc)
  └── MaPhap.Server  (kiểm tra và xử lý tại máy)
        └── MaPhap.Shared
```

- **Shared** chứa chỉ số, tính giáp và sát thương, tương khắc, trạng thái, cấp kỹ năng, KI, combo, bộ đếm hồi chiêu và định danh bản đồ. Các trường trong `StatSettings` và `StatBonus` giữ Tooltip khi Unity biên dịch. Bản .NET không cần Unity.
- **Server** nhận dữ liệu trận đấu và thời gian từ bên gọi. Assembly Unity đặt `noEngineReferences`. Code kiểm tra dùng chiêu, tính đòn đánh, tính người gây sát thương cao nhất, quyền nhặt, hạn chế chuyển map và cửa hàng đều có thể biên dịch lại cho tiến trình độc lập.
- **Client/Rendering** là assembly MaPhap.Client, chứa nhịp hình, thiết lập chi tiết, bộ tái sử dụng đối tượng và phát khung hình. `Client/Characters`, `Client/Scenery`, `Client/SkillEffects` vẫn biên dịch trong MaPhap.Runtime vì còn kết nối nhân vật, camera, địa hình và mục tiêu Unity.
- **Runtime** đọc Input System và ScriptableObject, vận hành scene, AI, va chạm, lựa chọn mục tiêu, thời gian hiệu ứng, nhiệm vụ, UI, lưu cục bộ. Các namespace cũ được giữ để script và mã gọi tiếp tục hoạt động. Vị trí file và assembly do thư mục và .asmdef quyết định.

## Nên bắt đầu đọc ở đâu?

| Công việc | Đầu mối và đường đi của dữ liệu |
|---|---|
| Phím bấm, tự đánh | `Input/PlayerInputReader.cs`, `Player/PlayerAutoAttack.cs`, `Player/PlayerMotor2D.cs` |
| Chiêu 1 đến 8 | `Skills/ActiveSkill.cs` điều phối dùng chiêu. `Skills/Basic` cho ô 1–5, `Skills/Variants` cho ô 6–7 và thú, `Skills/Domains` cho ô 8 |
| Phí KI, hồi chiêu | `Skills/SkillDefinition.cs` đọc dữ liệu, `Shared/Skills/SkillCost.cs` tính giá, `Server/Skills/SkillActivation.cs` kiểm tra, trừ KI và khởi động hồi chiêu. Thành công mới quay hướng, giữ bay và gửi sự kiện Used |
| Đánh trúng | `Skills/SkillHit.cs` lấy hệ và trạng thái, `Server/Combat/SkillDamage.cs` tính đòn, `Combat/Damageable.cs` xử lý hiệu ứng, `Shared/Stats/CharacterStats.cs` cập nhật HP |
| Quái và đồ rơi | `Enemies/EnemyController.cs`, `Server/Combat/DamageLedger.cs`, `Server/Loot/LootRights.cs`, `World/Loot`. Quyền nhặt hiện dùng danh tính đối tượng tại máy |
| Đi giữa các map | `World/Maps/MapTravel.cs`, `World/Maps/RegionalMap.cs`, `Core/OriginRoute.cs`, `Shared/World/MapCatalog.cs`, `Server/World/MapAccess.cs` |
| Làng và nhiệm vụ | `World/OriginJourney.cs` và hai phần Campaign, Journal. `World/Villages/OriginVillage.cs` dựng mộc nhân và phao. `Core/VillageLore.cs` chứa lời hướng dẫn |
| Giao dịch NPC | `Core/OriginBag.cs` xử lý túi và tiền, gọi `Server/Commerce/VillageShop.cs` cho quyền mua theo làng, mặt hàng và ngày UTC+7 |
| Hình và âm thanh | `Client/SkillEffects/SkillLook.cs`, `Client/SkillEffects/SkillFeedback.cs`, `Client/Characters`, `Client/Scenery`, `UI`. Dữ liệu asset vẫn tại `Assets/_Project/Data` |

## Kiểm tra

Ở thư mục gốc chạy `dotnet build Tools/Headless/Server -c Release`. Hai project .NET Standard 2.1 đọc trực tiếp cùng các file C# trong Unity. Chỉ cần .NET SDK hỗ trợ C# 9 và .NET Standard 2.1 để build hai thư viện. Mở Unity Test Runner để chạy EditMode và PlayMode.

- `ServerRulesTests` kiểm tra thiếu KI, đang hồi, tốc đánh, quyền đi map, mua hàng và phụ thuộc assembly.
- `OriginPlayTests.EveryVillageHasItsOwnLandmarkAndPracticePosts` kiểm tra vị trí mộc nhân cả năm làng. Ở Bích Hải Thôn, đến sân tập sau khi theo phao. Mộc nhân đứng tại điểm Yard, đánh bốn lần bằng ô 1 để qua bước luyện tập. Phao vẫn trôi khi làm nhiệm vụ thu thập.
- Thử cổng chuyển map khi đang dùng kỹ năng, mua đồ tại quê và làng khác, nhận đồ sau khi hạ quái. Tránh thay đổi GUID khi chuyển file hoặc đổi thư mục.

## Phạm vi online còn lại

Hiện game gọi các hàm Server trực tiếp trong cùng tiến trình. Chưa có kết nối mạng, đăng nhập, đồng bộ hoặc lưu dữ liệu trên máy chủ. Không thể dùng các DLL này như một máy chủ hoàn chỉnh.

Khi làm online, máy chủ cần sở hữu thời gian, trạng thái nhân vật, cấu hình kỹ năng, kiểm tra mục tiêu và phạm vi, nguồn ngẫu nhiên, quyền nhận thưởng và giao dịch. Chỉ gửi ý định dùng chiêu, mã mục tiêu và dữ liệu điều khiển từ máy khách. Không dùng chi phí, damage, quyền miễn phí KI hay trạng thái do máy khách khai làm dữ liệu tin cậy. Cần thay tham chiếu đối tượng của DamageLedger và LootRights bằng định danh do máy chủ cấp trước khi truyền qua mạng.
