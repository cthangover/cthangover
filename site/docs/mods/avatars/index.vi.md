# Chân dung hội thoại

Trong hội thoại, `first=` đặt chân dung bên trái, `second=` đặt bên phải. Thông thường đó là người chơi và người đối thoại.

Xem [Hình đại diện logic và lớp PNG](layers.md) về nhóm thiết lập sẵn và ghép lớp PNG trong suốt. API đó hoạt động riêng với chân dung hội thoại.

## Cấu trúc thư mục

```filestree
avatars/
└── {character_name}/
    └── {expression}.png
```

## Ví dụ trong game: Murakami

Các tệp từ `mods/cthangover_murakami/avatars/murakami/`.

```filestree
murakami/
├── normal_1.png      # neutral expression
├── normal_2.png      # neutral variant
├── fear_1.png        # scared
└── fear_2.png        # terrified
```

Danh sách hằng `Avatars.cs` cũng có `murakami/normal_3`. Trong `first=` và `second=`, dùng `<character>/<expression>` và bỏ `.png`.

## Dùng trong kịch bản

Đặt chân dung trong lệnh `text`.

```scenario
text "- Help me..." key=murakami/help second=murakami/fear_1
text "- What are you doing here alone?" key=murakami/alone first=marao/think
```

- `first=` là người nói bên trái, thường là người chơi.
- `second=` là người nói bên phải, thường là NPC.
- Dùng giá trị `{character}/{expression}` không có `.png`.

## Thêm bộ chân dung mới

1. Tạo `avatars/{character_name}/` trong mod.
2. Thêm PNG cho các biểu cảm cần dùng.
3. `Image` trong JSON nhân vật chọn hình trên bảng nhân vật. Kịch bản chỉ định chân dung theo từng dòng hội thoại.

   ```jsonc
   {
     "Id": "Murakami",                                        // Unique character identifier
     "Image": "characters/player/murakami"                    // Base path to character textures
   }
   ```

4. Dùng `first=murakami/normal_1` hoặc `second=murakami/fear_1`.

## Nhiều nhân vật

Mọi nhân vật dùng cùng quy tắc đặt tên biểu cảm.

```filestree
avatars/
├── marao/
│   ├── sad.png
│   ├── smile.png
│   └── think.png
└── murakami/
    ├── normal_1.png
    ├── normal_2.png
    ├── fear_1.png
    └── fear_2.png
```

Danh sách hằng có thể khác các tệp. `Avatars.cs` còn liệt kê `angry`, `what`, `relax` của Marao và `normal_3` của Murakami. Biểu cảm `sad` của Marao chỉ có trong tệp. Hãy kiểm tra thư mục `avatars/` trong mod.

## Định dạng

- PNG trong suốt.
- Chọn kích thước hợp với bố cục hội thoại. Hỗ trợ hình chữ nhật ở kích thước tùy ý.
- Dùng chữ thường, nối từ bằng `_`, ví dụ `fear_1`, `very_happy`.
- Động cơ đổi tên không đuôi thành `avatars/{character}/{expression}.png`.
