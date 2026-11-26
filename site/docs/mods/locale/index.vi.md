# Bản địa hóa mod

Lưu văn bản game trong tệp `.properties` UTF-8 ở thư mục `locale/` của mod. Game nạp tệp theo ngôn ngữ được chọn.

## Tệp và thứ tự ưu tiên

Bộ nạp đọc `<lang>.properties` và mọi tệp ngay trong `locale/` có hậu tố `_<lang>.properties`. `scenarios_en.properties` là quy ước tên cho hội thoại, và khóa được hợp nhất với khóa giao diện. Mỗi dòng ghi một `key=value`. Khoảng trắng đầu cuối bị bỏ, dòng bắt đầu bằng `#` là chú thích. Tách tại dấu `=` đầu tiên.

Chuỗi của các bộ sưu tập, gồm tên và mô tả game, được nạp trước. Sau đó hợp nhất chuỗi của mod đang hoạt động theo thứ tự nạp. Giá trị đến sau được dùng. Launcher cũng đọc `mod_<id>_name` và `mod_<id>_desc` của mod đã cài nhưng chưa nạp nếu chưa có khóa tương ứng.

## Đặt tên khóa

Dùng khóa ổn định. Có thể chọn tiền tố như `characters/`, `items/`, `rooms/`, `quest/`, `settings/` hoặc `ui/`. Tên và mô tả vật phẩm thường kết thúc bằng `name` và `desc`. Dấu trong nhật ký nhiệm vụ dùng `{quest Name}/tag/{tag}`. Giữ các chỗ chèn định dạng như `{0}` và `{1}` trong mọi bản dịch.

Các dòng này trích từ tệp ngôn ngữ của `menu_base`, `cthangover_game` và `cooking`.

```properties
settings/language = Language
settings/volume = Volume
characters/player/marao = Marao
mod_cooking_name = Cooking
```

## Khóa hội thoại

Đặt lời thoại trong `scenarios_<lang>.properties` và tham chiếu bằng `key=`. Ví dụ lấy lựa chọn Cook từ `cooking/locale/scenarios_en.properties`. Nếu thiếu khóa có thể dùng văn bản trong kịch bản làm dự phòng. `select ""` không có lời nhắc thì không cần khóa.

```properties
rooms/kitchen/opt_cook = Cook
```

```scenario
option "Cook" key=rooms/kitchen/opt_cook -> :cook
```

## Ngôn ngữ và API

Menu cài đặt dùng thứ tự của `LanguageCode.Supported`.

| Ngôn ngữ | Mã |
| --- | --- |
| Tiếng Nga | `ru` |
| Tiếng Anh | `en` |
| Tiếng Tây Ban Nha | `es` |
| Tiếng Trung | `zh` |
| Tiếng Nhật | `ja` |
| Tiếng Hàn | `ko` |
| Tiếng Việt | `vi` |

`LocaleLoader.LoadCurrentLanguage()` đọc `settings.language` của bộ sưu tập hiện tại hoặc cài đặt đã lưu, chuẩn hóa `en-US`, `en_us` và `EN` thành `en`. Giá trị không hỗ trợ dùng `ru` kèm cảnh báo. `LoadLocale(locale)` tạo Godot `Translation`, thay tài nguyên của ngôn ngữ đó và kích hoạt. Khi gọi trực tiếp, hãy truyền đúng mã.

Trong C#, `GodotTranslationProvider.Instance.Get(key)` trả `null` khi Godot trả nguyên khóa chưa dịch. Mã gọi có thể dùng văn bản dự phòng. Giao diện không có dự phòng có thể hiện chính khóa đó.

Để thêm ngôn ngữ, mở rộng `LanguageCode.Supported` và các khóa trong `SettingsMenu`, thêm tên hiển thị đã dịch vào `menu_base/locale/languages_<lang>.properties`, rồi dịch nội dung của bạn.

## Kiểm tra tệp

`locale_atlas` quét mod đã cài, tham chiếu kịch bản và mã, văn bản bộ sưu tập, `.tscn` và mã hóa tệp. Thiếu bản dịch là cảnh báo. Khóa bắt buộc chưa khai báo, mã hóa sai và khai báo mâu thuẫn có thể là lỗi. Xem vị trí trong `report.md` và `report.json`. Trình chỉnh sửa bản dịch ghi thay đổi vào mod sở hữu.

```bash
godot --path . -- --locale-atlas --locale-out=res://tests/artifacts/locale_atlas
```
