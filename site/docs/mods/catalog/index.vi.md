# Danh mục mod và kho lưu trữ

Trò chơi đọc danh mục JSON trực tuyến để tìm bản mod và bộ sưu tập, so với bản cài cục bộ và cung cấp lượt tải. Có thể bật nhiều máy chủ danh mục.

## Tài liệu danh mục

Danh mục có phần đầu `catalog`, mảng `mods` và mảng tùy chọn `collections`. ID mod khớp `manifest.json`. Định dạng bộ sưu tập có hướng dẫn riêng.

```json
{
  "catalog": { "version": 1, "updated_at": "2026-11-26T00:00:00Z" },
  "mods": [
    {
      "id": "example_mod",
      "name": "Example Mod",
      "version": "0.1.0",
      "categories": ["gameplay", "RPG"],
      "locale": [
        { "lang": "ru", "name": "Мод-пример", "description": "Пример записи каталога." }
      ],
      "downloads": [
        { "version": "0.1.0", "urls": ["https://example.com/mods/example_mod.zip"] }
      ]
    }
  ],
  "collections": []
}
```

| Trường | Vai trò |
|---|---|
| `id`, `name`, `version`, `author`, `description`, `tags` | Metadata phát hành và thẻ tìm kiếm. |
| `locale` | Mục `locale` có `lang`, `name` và `description`. Game thử ngôn ngữ đã chọn, tiếng Anh, mục đầu rồi đến trường thường. |
| `categories`, `depends`, `conflicts_with` | Phân loại, phiên bản phụ thuộc và thông tin xung đột. Nhóm đầu là chính. |
| `icon_url`, `status`, `min_game_version`, `max_game_version` | URL biểu tượng, trạng thái phát hành và khoảng tương thích. |
| `downloads` | Mỗi phiên bản có thể có `urls` máy chủ dự phòng, `size_bytes`, `changelog`, `archive_sha256` và `install_sha256`. |

## Phiên bản và tính toàn vẹn

Cùng ID thường dùng metadata mới nhất và gộp địa chỉ dự phòng theo phiên bản. Nếu một phiên bản cùng ID có hash đã biết khác nhau, trình quản lý giữ biến thể riêng và báo xung đột. Phiên bản mới là bản cập nhật. Cùng phiên bản nhưng hash cài đặt khác có thể hiện là sửa cục bộ.

`archive_sha256` kiểm tra byte ZIP. `install_sha256` kiểm tra đường dẫn và nội dung đã cài, ghép hash từng tệp theo đường dẫn không phân biệt hoa thường. `catalog_ignore_patterns` đi kèm là `.*`, `bin`, `obj`. Mặc định trong mã chỉ loại `.*`.

## Cấu hình máy chủ

Mở Danh mục trong Mod và bộ sưu tập để thêm, sửa hoặc tắt nguồn. Địa chỉ máy chủ thiếu đường dẫn được thêm `/v1/catalog`. Danh sách đầu lấy từ `catalog_urls` và `catalog_token_files` trong `config/mod_config.json`. Sau khi lưu, dùng `user://catalog_servers.json`. Làm mới sẽ lấy các nguồn đang bật.

Với nguồn riêng, nhập khóa đã cấp vào trình quản lý. Khóa gồm 1024 ký tự Base64URL. Client dùng HTTPS hoặc HTTP tới địa chỉ loopback dạng số, gửi bearer chỉ tới URL đã đặt và tắt chuyển hướng. Khóa mới nằm trong `user://catalog_keys/`, còn danh sách lưu đường dẫn. Mục riêng và URL tạm nằm trong bộ nhớ. Bộ nhớ đệm công khai ở `user://catalog_cache.json`.

## Xuất và công bố

Xuất ra danh mục tạo tệp nén và mục cho mod đã cài. Công bố mod hoặc bộ sưu tập gửi bản chụp đến phần của máy chủ riêng nếu khóa có quyền. Chọn đích và xem nội dung đồng ý nếu biểu mẫu yêu cầu. Có thể lưu phân loại vào manifest phát triển trước khi xuất hay công bố.

Dựng bản phát hành cục bộ bằng `python3 build_mod_releases.py --no-git --only=audio_base`. Script ghi ZIP tái tạo được, mục theo mod và `catalog.json` vào `releases/`. `--skip`, `--hosts` và `--out` chọn mod, máy chủ dự phòng và đích đầu ra. `sync_mods.py` cũng có thể công bố lên các kho từ xa đã cấu hình.

- [Gói bộ sưu tập](../collections/)
- [Metadata và phân loại mod](../metadata/)
- [Thiết lập danh mục](../configs/mod_config.md)
- [Bộ quét tìm mod](../../resources/scanners/)
