# Bộ sưu tập mod

Một bộ sưu tập chọn mod rồi nhóm theo cơ chế như cốt truyện, chiến đấu và công cụ biên soạn. Trình khởi chạy dựng trò chơi từ cấu hình đã chọn. Cùng một mod có thể bắt buộc trong bộ này và tùy chọn trong bộ khác.

## Gói và thứ tự ưu tiên

Thư mục hay ZIP có thể chứa `collection.json`, ảnh bìa tùy chọn và `locale/<lang>.properties`. Gói kèm game ở `res://collections/`, gói người chơi ở `user://collections/`. `ModCollectionStore.LoadAll()` gộp cùng ID với ưu tiên tăng dần: danh mục, gói kèm game, gói người chơi. Công bố trong mảng `collections` ở gốc danh mục, và thêm mục tải xuống để cung cấp cả tài nguyên.

`kind` nhận `game`, `component`, `toolset` và `frontend`. Mặc định là `game`. Trò chơi xuất hiện trong danh sách khởi chạy. Component và bộ công cụ có thể chèn như khối. `frontend` cung cấp trình đơn chung và có thể chạy trước khi chọn game.

## Trường của bộ sưu tập

Ví dụ là bản rút gọn từ Novel Template, thêm khối đấu thẻ tùy chọn và tắt mặc định.

```json
{
  "id": "my_novel",
  "kind": "game",
  "name": "My Novel",
  "entry": { "scene": "my_novel_town" },
  "settings": { "battle.core": "card_battle" },
  "locale": [
    { "lang": "ru", "name": "Моя новелла", "description": "Вечер в маленьком городе." }
  ],
  "mechanics": [
    {
      "id": "story",
      "name": "Story",
      "role": "story",
      "mods": ["my_novel_game>=0.1.0", "town_pack>=0.1.0"]
    },
    {
      "id": "cards",
      "name": "Card battles",
      "role": "battle",
      "mods": ["card_battle>=0.1.0"],
      "optional": true,
      "selected": false
    }
  ]
}
```

| Trường | Vai trò |
|---|---|
| `id`, `name`, `description`, `author`, `version`, `cover`, `tags` | ID, tên hiển thị, mô tả, tác giả, phiên bản, ảnh bìa và thẻ tìm kiếm. |
| `entry.scene`, `settings` | Cảnh logic bắt đầu và thiết lập dạng chuỗi như `battle.core` hay `tile.renderer`. |
| `mechanics` | Các khối ID mod có thứ tự. Mỗi cơ chế có thể định nghĩa `id`, `name`, `description`, `role`, `mods`. |
| `includes` | Tham chiếu bộ sưu tập khác. Có thể đặt `ref`, `role`, `optional`, `selected`, cùng tên và mô tả tại đây qua `label`, `note`. |
| `provides`, `requires` | ID năng lực. Sơ đồ có thể báo yêu cầu chưa đủ hay nhiều khối cùng vai trò bắt buộc. |
| `locale` | Bản dịch với `lang`, `name`, `description`. Từng cơ chế cũng có mảng `locale` riêng. |

`mechanics[].mods` và `includes[].ref` dùng cú pháp phụ thuộc, như `card_battle>=0.1.0`. Dùng `optional: true` để người chơi tắt được khối. Thiếu `selected` nghĩa là bật. Khối bắt buộc luôn bật. `includes` tra trong kho bộ sưu tập đã gộp.

## Dịch tên và mô tả

Game tìm ngôn ngữ trong `locale`, sau đó dùng trường thường, tiếng Anh, mục đầu có văn bản, rồi ID cho tên hay chuỗi rỗng cho mô tả. `@key` trong trường hiển thị nhờ hệ thống bản địa hóa tra khóa. Lưu bản dịch trong `locale/<lang>.properties` của gói. Ví dụ là `@collections/my_novel/name`.

## Xử lý và sửa cấu hình trò chơi

`ModCollectionResolver` mở rộng các khối lồng nhau và nhóm theo cơ chế. Nó đọc quan hệ phụ thuộc và phụ thuộc bắc cầu từ manifest. Sơ đồ báo khối thiếu, vòng lặp, xung đột vai trò và yêu cầu thiếu. Mỗi mod có `Installed`, `Disabled`, `InCatalog`, `VersionMismatch` hoặc `Missing`. `ModCollectionPlan.Build` tạo kế hoạch tải và bật, đánh dấu phiên bản không khớp và mod thiếu.

Mở Mod và bộ sưu tập → Bộ sưu tập rồi chọn game. Sửa sơ đồ để thêm cơ chế hay khối danh mục, thay mục tùy chọn, xem phụ thuộc, kiểm tra và kế hoạch. Lưu ghi gói người chơi. Áp dụng tải mod có sẵn và bật mod đã cài. Thiếu mod bắt buộc hay lỗi sơ đồ sẽ chặn áp dụng. Kế hoạch hiển thị phiên bản không khớp. Khi vào lại game có thể nạp cấu hình mới.

## Tạo bộ sưu tập riêng

Sao chép `collections/novel_template` vào thư mục mới rồi đặt `id` duy nhất, `entry.scene`, `cover` và `mechanics` và dịch tên, mô tả. Đặt truyện và dữ liệu trong mod như `<game>_game`, tái sử dụng engine và tài nguyên qua phụ thuộc. Cthangover và RPG Plus là hai bộ chọn lõi chiến đấu khác nhau. Chạy `--game=novel_template --new` để thử mẫu.

- [Danh mục mod](../catalog/)
- [Thứ tự nạp và phụ thuộc](../load-order/)
- [Các mod đi kèm](../modules/)
- [Cấu hình trò chơi](../configs/game_config.md)
