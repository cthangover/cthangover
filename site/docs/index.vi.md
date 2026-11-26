![Logo cthangover](/img/logo.png)

# Tài liệu

Hướng dẫn, ví dụ mã và tài liệu tham khảo cấu hình để phát triển lõi và mod.

## Lõi

Lõi C# (`Core/`) khởi động game, biên dịch assembly trong lúc chạy, tìm tài nguyên và hỗ trợ cảnh, bản lưu, sự kiện và giao diện. Lõi dùng .NET 10 trên Godot 4.6.3 .NET. Bộ sưu tập chỉ định các hệ thống được dùng và cảnh bắt đầu.

| Chủ đề | Nội dung |
| --- | --- |
| [Tổng quan lõi](core/) | Biên dịch, khởi động, tải lại và bộ đệm |
| [Đối số khởi động](core/launch-arguments.md) | Tham số có kiểu và giá trị đang có hiệu lực |
| [DebugHost](core/debug-host.md) | Truyền lệnh cục bộ, chẩn đoán và kết quả |
| [Bộ nhớ và bộ đệm](core/memory.md) | Kho có thể theo dõi và số liệu heap |
| [Cài đặt hiển thị](core/display-settings.md) | Hồ sơ hiển thị và tỷ lệ kết xuất 3D |
| [Khám phá tài nguyên](resources/) | Bộ quét, bộ nạp và bộ cung cấp tệp |

## Mod động cơ và trò chơi

Trò chơi chọn các thành phần từ mod động cơ (`*_base`), gồm khung 2D `shell2d_base`, hội thoại và DSL `dialog_base`, nhân vật, vật phẩm, nhiệm vụ, kỹ năng, bản đồ thế giới, thời gian và ánh sáng, chiến đấu theo lượt với `card_battle` hoặc `ff_battle`, thế giới ô vuông `rpg`, giao diện và menu.

Mỗi trò chơi là một [bộ sưu tập](mods/collections/) gồm nội dung riêng và các cơ chế được chọn. Trình khởi chạy có thể chuyển giữa các bộ sưu tập trò chơi trong cùng một tiến trình. Bảng dưới đây đưa ra bốn ví dụ.

| Trò chơi | Mod nội dung | Cách chơi |
| --- | --- | --- |
| `cthangover` | `cthangover_game`, `cthangover_murakami` | Tiểu thuyết hình ảnh có nhân vật, nhiệm vụ, vật phẩm, nấu ăn và chiến đấu theo lượt |
| `rpg_plus` | `rpg_plus_game`, `village_pack`, `classic_rpg_pack` | RPG phong cách RPG Maker. Chọn lớp nhân vật trong phần mở đầu, đi bằng WASD và tương tác bằng E/F. Có [chỉ số, phép thử và trang bị](mods/stats/), kỹ năng theo công thức, trình sửa bản đồ và [Trình sửa dữ liệu](mods/schemas/) |
| `junior_reaper_paper_grief` | `junior_reaper_paper_grief` | Điều tra dưới góc nhìn đẳng trắc, dùng chuột trong nội thất, có sự kiện trên bản đồ và thoại nền đồng thời của NPC |
| `novel_template` | `my_novel_game`, `town_pack` | Tiểu thuyết ngắn chơi được, làm điểm khởi đầu cho câu chuyện mới |

| Lớp | Vị trí | Vai trò |
| --- | --- | --- |
| Lõi | `Core/` | Dịch vụ chung cho mod, dữ liệu, cảnh, bản lưu, sự kiện và giao diện |
| Mod động cơ | `mods/<subject>_base` và các cơ chế | Khung, hội thoại, nhân vật, chiến đấu, bản đồ ô vuông và menu |
| Trò chơi | `collections/<game>` | Các cơ chế và cảnh bắt đầu của một trò chơi |
| Mod nội dung | `mods/<game>_game`, `mods/<theme>_pack` | Cảnh, bản đồ, kịch bản, nhân vật, hình ảnh và văn bản |

Lõi cung cấp các dịch vụ chung cho nhiều thể loại. Khi một mod cần mod khác, khai báo nó trong `depends`. Xem [Bản kê mod](mods/configs/).

## Tài nguyên và dữ liệu mod

| Chủ đề | Nội dung |
| --- | --- |
| [Hình đại diện](mods/avatars/) | Chân dung hội thoại và [hình đại diện nhiều lớp PNG](mods/avatars/layers.md) |
| [Phông nền](mods/backgrounds/) | Ảnh nền cảnh và bản đồ độ sâu |
| [Nhân vật](mods/characters/) | Định nghĩa JSON và thuộc tính |
| [Đối tượng tương tác](mods/interactives/) | Vùng nhấp và hành động trong cảnh |
| [Vật phẩm](mods/items/) | Đồ tiêu hao, nguyên liệu và công thức |
| [Bản vá thuộc tính](mods/patches/) | Mở rộng thực thể của mod khác bằng bản vá |
| [Kỹ năng](mods/skills/) | Hệ thống thẻ kỹ năng |
| [Hiệu ứng âm thanh](mods/sounds/) | Định nghĩa âm thanh |
| [Shader](mods/shaders/) | Hiệu ứng shader tùy chỉnh |

## Cấu hình mod

| Chủ đề | Nội dung |
| --- | --- |
| [Bản kê mod](mods/configs/) | Tham khảo `manifest.json` |
| [Cấu hình trò chơi](mods/configs/game_config) | Cài đặt mặc định của trò chơi |
| [Cấu hình mod](mods/configs/mod_config) | Bộ đệm và khám phá tệp |
| [Danh mục và mạng](mods/catalog/) | Lược đồ danh mục trực tuyến, hợp nhất và xuất |
| [Bộ sưu tập](mods/collections/) | Trò chơi, bộ công cụ, cơ chế và phụ thuộc |

## Kịch bản và DSL

| Chủ đề | Nội dung |
| --- | --- |
| [Cảnh](mods/scenes/) | Định nghĩa và vòng đời cảnh |
| [Cảnh TSCN khi chạy](mods/scenes/tscn-runtime/) | Nạp tệp Godot `.tscn` từ mod khi chạy |
| [Kịch bản](mods/scenes/scenarios/) | Định dạng `.scenario` và siêu dữ liệu |
| [Hành động kịch bản](mods/scenes/scenarios/actions/) | Tham khảo lệnh `action` |
| [Lệnh DSL](mods/scenes/scenarios/dsl/) | Lệnh tích hợp và lệnh do mod cung cấp |
| [Điều kiện](mods/scenes/scenarios/dsl/conditions/) | Ngôn ngữ điều kiện dùng chung cho cờ, nhiệm vụ và cơ chế |
| [Biểu thức](mods/scenes/scenarios/expressions.md) | Gán số, hàm ngẫu nhiên và biến hội thoại nghiêm ngặt |
| [Kịch bản nền](mods/scenes/scenarios/background.md) | Thoại NPC đồng thời, điều kiện không gian, phản ứng, bản vá và gỡ lỗi |

## Hệ thống trò chơi

| Chủ đề | Nội dung |
| --- | --- |
| [Thế giới RPG](mods/rpg/) | Bản đồ, đối tượng, bố trí, phép chiếu, đồng đội và trận đánh tùy chọn |
| [Sự kiện bản đồ](mods/rpg/events.md) | Vùng tương tác vô hình, script nội tuyến và cờ cục bộ |
| [Chỉ số và trang bị](mods/stats/) | Lớp, phép thử, trang bị, công thức và bảng nhân vật |
| [Chế tạo](mods/crafting/) | Bàn chế tạo, công thức và trao đổi vật liệu |
| [Giao dịch](mods/trading/) | Cửa hàng, tiền tệ, mua và bán |
| [Hiệu ứng](mods/effects/) | Hiệu ứng cảnh, bộ phát môi trường và mặt nạ bản đồ |
| [Chiến đấu](mods/battle/) | Kiến trúc chiến đấu và mod chiến đấu tùy chỉnh |
| [Nhiệm vụ](mods/quests/) | Định nghĩa và tiến độ nhiệm vụ |
| [Hiệu ứng trạng thái](mods/status_effects/) | Tăng sức mạnh, suy yếu và choáng |
| [Thời gian](mods/time/) | Đồng hồ, ngày đêm và ánh sáng |
| [Bản đồ và vùng di chuyển](mods/map/) | Bản đồ thế giới, di chuyển, lệnh và trình sửa |
| [Chiêu mộ](mods/recruiting/) | Cách nhân vật gia nhập phe người chơi |
| [Lưu trò chơi](mods/save/) | Mô hình dữ liệu và cách lưu hoặc nạp |
| [Thiết lập mod](mods/settings/) | Cài đặt từng mod trong game |

## Âm thanh

| Chủ đề | Nội dung |
| --- | --- |
| [Nhạc và danh sách phát](mods/musics/) | Nhạc nền và cấu hình danh sách phát |
| [Định dạng danh sách phát](mods/musics/playlists/) | Lược đồ JSON |

## Phát triển mod

| Chủ đề | Nội dung |
| --- | --- |
| [Chạy và thử nghiệm](mods/testing/) | Chọn game, cờ phát triển, phép thử và báo cáo chẩn đoán |
| [Tích hợp và tải lại](mods/src/integrations.md) | Liên kết có điều kiện giữa mod, xử lý assembly và tải nóng |
| [Mô-đun đi kèm](mods/modules/) | Hệ thống con, cơ chế, công cụ và nội dung |
| [Mã nguồn C#](mods/src/) | Biên dịch Roslyn và các giao diện |
| [GDScript trong mod](mods/src/gdscript/) | Hành động, điều kiện, chiến đấu, vật phẩm và vòng đời |
| [Công cụ phát triển](mods/editor_tools/) | Cửa sổ chỉnh sửa và thanh công cụ |
| [Bản địa hóa](mods/locale/) | Tài nguyên ngôn ngữ |
| [Mẫu giao diện](mods/wrappers/) | Hệ thống wrapper UI |
| [Sự kiện cảnh](mods/metadata/) | Thuộc tính `[SceneEvent]` |
| [Phân phối ZIP](mods/zip/) | Đóng gói và phát hành mod |

## Nguồn mod

| Chủ đề | Nội dung |
| --- | --- |
| [Tổng quan tài nguyên](resources/) | Bộ quét → bộ nạp → bộ cung cấp tệp |
| [Bộ cung cấp tệp](resources/providers/) | `IModFileProvider` cho thư mục và gói nén |
| [Bộ quét](resources/scanners/) | `IModScanner` cho thư mục người dùng, trò chơi và nguồn khác |
| [Bộ nạp](resources/loaders/) | `IModLoader` cho thư mục, ZIP và 7z |
| [Sổ đăng ký khám phá](resources/discovery-registry/) | Đăng ký và tra cứu ngược thứ tự trong `ModDiscoveryRegistry` |
