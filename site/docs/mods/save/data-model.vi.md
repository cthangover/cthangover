# Mô hình dữ liệu lưu

## Gói lưu

| Trường | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `SaveId` | `string` | Tên lưu logic, ví dụ `slot_1`. |
| `Timestamp` | `DateTime` | Thời điểm lưu theo UTC. |
| `CoreVersion` | `string` | Phiên bản lõi đã ghi tệp lưu. |
| `ModData` | `Dictionary<string, ModSlot>` | Ô của lõi và mod đang hoạt động, khóa là ID chủ sở hữu. |
| `Game` | `SaveGameInfo` | ID, tên và phiên bản game, cùng ID và phiên bản mod theo thứ tự nạp. `null` khi lưu không có game. ID cũ đọc từ manifest hiện tại. |
| `Dormant` | `Dictionary<string, ModSlot>` | Ô tạm ngưng hoặc không tương thích được giữ lại. `null` nếu không có ô tạm ngưng. |

## Ô của lõi

| Khóa khối | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `Time` | `long` | Đồng hồ trong game theo phút. |
| `Lamp` | `Dictionary<string, float>` | `Radius` và `Influence` dạng số thực. |
| `ActionPool` | `List<string>` | ID thẻ hành động được giữ lại. |
| `Skills` | `List<string>` | ID kỹ năng đã mở khóa. |
| `CompletedScenarios` | `List<string>` | ID kịch bản đã hoàn tất. |
| `MapZones` | `MapZoneStateData` | Ghi đè hiển thị và truy cập trên bản đồ thế giới. |
| `Flags` | `Dictionary<string, string>` | Cờ toàn cục và cờ theo phạm vi có khóa như `<map>/<event>:<name>`. |

## Ô của từng mod

| ID mod | Khóa các khối | Ý nghĩa |
| --- | --- | --- |
| `characters_base` | `Characters`, `BattleSet` | Trạng thái đội và ID thành viên tham chiến. |
| `items_base` | `Inventory`, `Recipes`, `Storage`, `Instances` | Số lượng vật phẩm, công thức đã học, kho đồ và vật phẩm cá thể. Giữ cả dữ liệu chưa nhận diện được. |
| `quests_base` | `Quests` | Trạng thái nhiệm vụ, gồm bản ghi chưa nhận diện được. |
| `rpg` | `Position` | Bản đồ và vị trí RPG hiện tại. |
| `stats_base` | `Stats` | Chỉ số và tiến độ phát triển. |
| `equipment` | `Worn` | Trang bị đang dùng. |
| `recruiting` | `Recruits` | Danh sách tuyển mộ. |
| `npc_barks_base` | `History` | Lời thoại nền đã phát và thời gian chờ còn lại. |
| `map_battle` | `Encounter` | Trạng thái cuộc chạm trán giữa các lệnh và sổ trận đã hoàn thành. |
| `fog2d_base` | `RememberedScenes` | Hình ảnh đã ghi nhớ theo cảnh. |
| `exploration_base` | `Exploration` | Các ô đã khám phá. |

Mỗi mod ghi ô của mình qua `IModSaveable`. Dữ liệu nhân vật, túi đồ và nhiệm vụ cũ trong `__core__` cần được chuyển đổi rõ ràng. Trận đang diễn ra của `turn_battle_base` và vị trí chạy của lời thoại song song chỉ là trạng thái tạm thời.

## Siêu dữ liệu ô

`ModSlot` có `Metadata` (`ModMetadata`) để kiểm tra và `Data` (`Dictionary<string, DataBlob>`) cho khối có tên. Lõi điền danh tính và trạng thái tạm ngưng. Mod đặt `MinCoreVersion`, `CustomData` tùy chọn và các khối riêng.

| Trường | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `ModId` | `string` | ID mod từ `IModInfo.Id`. |
| `ModName` | `string` | Tên hiển thị từ `IModInfo.DisplayTitle`. |
| `ModVersion` | `string` | Phiên bản mod đã nạp, thường từ `manifest.json`. |
| `MinCoreVersion` | `string` | Phiên bản lõi tương thích tối thiểu. |
| `Dormant` | `bool` | Ô có đang tạm ngưng hay không. |
| `DormantReason` | `string` | `NotLoaded`, `Downgrade`, `CoreTooOld` hoặc `LoadFailed`. |
| `DormantSince` | `DateTime?` | Ngày ô bắt đầu tạm ngưng. |
| `CustomData` | `string` | JSON tùy chọn lưu dưới dạng chuỗi. |

## Khối dữ liệu có phiên bản

`DataBlob` chứa `Version` và dữ liệu byte. Đánh phiên bản riêng cho từng khối logic và dùng một cách truy cập cho mỗi khối.

| Cách truy cập | API |
| --- | --- |
| Khóa-giá trị | `GetInt`/`SetInt`, `GetFloat`/`SetFloat`, `GetString`/`SetString`, `GetBool`/`SetBool` |
| JSON | `ReadJson<T>()`, `WriteJson<T>(data)` |
| Nhị phân | `GetBytes()`, `SetBytes(byte[])` |

```csharp
new DataBlob();                          // version=1, empty
new DataBlob(version: 2);               // version=2, empty
new DataBlob(version: 2, myObject);      // version=2, serialises myObject as JSON byte payload
new DataBlob(rawBytes);                  // version=1, stores raw bytes
```

`Payload` là `byte[]`. Gán `null` tạo mảng rỗng. Gọi `GetBytes()` để chuyển các thay đổi theo khóa vào mảng byte trước khi tuần tự hóa. Đọc trực tiếp `Payload` sẽ bỏ qua bước đó.

## Xem trước tệp lưu

`CustomData` của `__core__` lưu `CurrentSceneName`, `GameTime` và `CharacterCount` dạng JSON. Game chuyển đến cảnh đã ghi sau khi tải. `RuntimeData.CurrentScene` được xác định khi chạy. `SaveService.ListSaves(gameId)` và `GetSaveSlots(slotCount)` cũ cung cấp bản xem trước bằng `SaveSlotInfo`.

| Trường | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `FileName` | `string` | Tên ô logic và định danh tệp, ví dụ `slot_1`. |
| `SaveTime` | `DateTime` | Dấu thời gian UTC, hoặc `DateTime.MinValue` với ô trống. |
| `SceneName` | `string` | Cảnh trong bản xem trước. Nếu thiếu thì dùng `unknown`. |
| `ScreenshotPath` | `string` | Đường dẫn Godot của ảnh PNG tùy chọn. |
| `HasScreenshot` | `bool` | Ảnh thu nhỏ có tồn tại không. |
| `IsEmpty` | `bool` | Ô này có phải là chỗ trống không. |
| `GameTime` | `long` | Thời gian trong game theo phút. |
| `CharacterCount` | `int` | Số nhân vật khi lưu. |
| `GameId, GameName` | `string` | ID và tên hiển thị của game. |
| `Mods` | `List<SaveGameMod>` | Ảnh chụp cấu hình mod khi lưu. |
| `LampPercent` | `float` | Hiện là giá trị giữ chỗ `0f`. |
