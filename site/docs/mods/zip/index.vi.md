# Đóng gói mod thành ZIP

Có thể phân phối mod dưới dạng tệp `.zip`. Khi phát triển, dùng thư mục để có thể sửa từng tệp và nạp lại mod trong game.

## Cấu trúc gói

Đặt `manifest.json` và các thư mục của mod ngay ở gốc ZIP. Hãy khai báo `id` cố định trong manifest. Nếu thiếu trường này, `ZipModLoader` dùng tên tệp nén để xác định ID, vì vậy việc đổi tên tệp có thể làm đổi ID mod.

```filestree
my_mod.zip/
├── manifest.json
├── src/
│   └── MyCode.cs
├── scenarios/
│   └── my_scene.scenario
├── items/
│   └── rations.json
├── backgrounds/
│   └── my_bg.png
└── locale/
    └── en.properties
```

## Tạo tệp ZIP

Chạy lệnh sau từ thư mục cha của mod. Lệnh đưa thẳng nội dung của `my_mod/` vào gốc gói.

```bash
(cd my_mod && zip -r ../my_mod_v0.1.0.zip .)
```

Nếu đóng gói bằng Python, hãy truyền thư mục của mod làm thư mục gốc của gói.

```python
import shutil

shutil.make_archive("my_mod_v0.1.0", "zip", root_dir="my_mod")
```

## Phát hiện và nạp

`UserDataModScanner` và `GameDirModScanner` tìm các gói và thư mục trong các thư mục gốc chứa mod. `ZipModLoader` nhận diện tệp `.zip` còn `ZipModFileProvider` lập chỉ mục đường dẫn có phân biệt chữ hoa và chữ thường. Các mục được đọc khi cần. Lõi dùng cùng quy trình như mod dạng thư mục để đọc manifest, tìm tài nguyên và biên dịch mã. Xem [Bộ nạp tài nguyên](../../resources/loaders/).

## Kiểm tra mod đã đóng gói

Đặt ZIP vào `mods/`, chuyển thư mục gốc của mod ra ngoài phạm vi quét, mở game và kiểm tra nhật ký. Kho mã có gói mẫu tại `tests/fixtures/mods/test_mod.zip`.

Nếu có nhiều ứng viên cùng ID mod, `ModDiscoveryService` xét mức ưu tiên của thư mục gốc trước. Nếu cùng mức ưu tiên, ứng viên có `version` cao hơn được chọn. Nếu cả phiên bản cũng giống nhau, ứng viên tìm thấy trước được giữ lại. Định dạng gói không ảnh hưởng đến lượt chọn.

## Phiên bản trong manifest

Dùng phiên bản như `1.2.0` để theo dõi bản phát hành và để bộ nạp so sánh các mod cùng ID.

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "1.2.0",
  "author": "you",
  "description": "..."
}
```

## Tài nguyên trong tệp nén

Sau khi chỉnh sửa, đóng gói lại và khởi động lại game để kiểm tra. Dùng thư mục khi phát triển và nạp lại từng tệp. `GetFileSystemPath()` trả về `null` với các tệp trong gói. Các bộ phân giải cần đường dẫn thật, chẳng hạn bộ phân giải shader, có thể giải nén tài nguyên cần dùng vào bộ nhớ đệm của mod. Gói càng nhiều mục thì thời gian và bộ nhớ để lập chỉ mục càng tăng.
