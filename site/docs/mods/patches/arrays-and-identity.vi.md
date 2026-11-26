# Thao tác mảng và khai báo khóa định danh

Bộ máy áp dụng bản vá ở mọi cấp của JSON. Các đối tượng được hợp nhất đệ quy, còn giá trị đơn và mảng thông thường thay thế giá trị cũ. `null` không kèm toán tử xóa thuộc tính để khi giải tuần tự sẽ dùng mặc định. `Key$set` thay toàn bộ giá trị, kể cả đối tượng.

| Khóa trong bản vá | Hành vi |
| --- | --- |
| `Skills` / `Skills$set` | Thay thế mảng. |
| `Skills$add` | Nối phần tử. Nếu có khóa định danh và đã có phần tử khớp, hợp nhất các trường của phần tử đó. |
| `Skills$remove` | Xóa theo khóa khai báo. Nếu không có khóa, so sánh giá trị JSON theo ngữ nghĩa. |

```json
{"Items": [{"Id": "Marao", "Skills$add": ["cook"], "Skills$remove": ["block"]}]}
```

Thêm không có khóa cho phép giá trị trùng. Thứ tự thuộc tính JSON không ảnh hưởng đến phép so sánh. `$add` có thể tạo mảng đang thiếu. Xóa trong mảng không tồn tại không làm gì. Thao tác không phù hợp trả lỗi kèm đường dẫn trong thực thể.

## Khai báo khóa định danh

Engine tìm khóa theo thứ tự sau.

1. Giá trị thao tác ghi rõ `{"$key": ..., "$items": [...]}`.
2. Thuộc tính `[MergeKey("Id")]` trên danh sách trong DTO.
3. Thuộc tính `IMergeable.MergeKeyProperty` của kiểu phần tử trong danh sách.

Tên `Id`, `ItemId` hoặc `Name` không tự trở thành khóa. Khi duyệt đối tượng, danh sách và từ điển lồng nhau, engine dùng tên thuộc tính JSON. Trường mở rộng không có siêu dữ liệu DTO cần `$key` rõ ràng. Khóa gồm một hoặc nhiều thuộc tính. So sánh tên khóa và chuỗi không phân biệt hoa thường.

Ví dụ sau cập nhật phần thưởng `gold` và xóa `exp` theo trường `Id`.

```json
{
  "Items": [{
    "Id": "daily_hunt",
    "Rewards$add": {"$key": "Id", "$items": [{"Id": "gold", "Count": 200}]},
    "Rewards$remove": {"$key": "Id", "$items": ["exp"]}
  }]
}
```

`$add` chỉ hợp nhất các trường được cung cấp với phần tử khớp. Nếu không có kết quả khớp, nó nối thêm phần tử. `$remove` nhận đối tượng chứa trường khóa. Với khóa một trường, có thể truyền thẳng giá trị. Với khóa ghép, ví dụ `"$key": ["Layer", "X", "Y"]`, mỗi phần tử cần đủ các trường khóa.

Trong RPG, `Parts`, `States`, `Strokes` và `Events` dùng `Id`, còn `Lights` dùng `id`. `LootEntry` dùng `ItemId` qua `IMergeable`. Mục bán trong cửa hàng không khai báo khóa. Dùng `"Sells$add": {"$key": "Item", "$items": [...]}` để cập nhật giá.

## Các lớp áp dụng sau

`Variants`, phần ghi đè vị trí và thành phần trạng thái có thể giữ bản vá đến lúc tạo đối tượng cuối cùng. `[PatchLayer(typeof(...))]` cho phép hợp nhất các lớp và giữ lại thao tác để áp dụng sau. Ví dụ, lệnh thêm vào `Interact.Commands` trong bản vá vị trí sẽ được áp dụng khi tính vị trí đó. Hãy dùng trình sửa bản vá theo trường hoặc giữ nguyên cấu trúc lớp đã lưu.

## Xóa, cách ly lỗi và API

`"$delete": true` xóa thực thể khi bản vá nhắm tới ID cụ thể. Mẫu `*` không thể xóa thực thể. `null` thông thường chỉ xóa thuộc tính. Bản vá `*` chạy trước bản vá đích, mỗi nhóm theo thứ tự nạp mod. Bộ phân giải áp dụng từng bản vá vào bản sao và kiểm tra giải tuần tự. Nếu lỗi, nó ghi mod, tệp, thực thể và đường dẫn JSON rồi tiếp tục với các bản vá khác.

`JsonPatchMerger.Apply(JsonObject target, JsonObject patch, Type targetType)` sửa trực tiếp đối tượng. Bên gọi trực tiếp cần tự xử lý hoàn tác. `JsonPatchMerger.Merge(...)` áp dụng các nhóm bản vá và nhận tùy chọn kiểu DTO. `MergeTypeMap` cung cấp kiểu và khóa của các cấp lồng nhau.

Tệp triển khai

- `Core/Mods/Patches/JsonPatchMerger.cs`
- `Core/Mods/Patches/MergeTypeMap.cs`
- `Core/Mods/Patches/PatchLayerComposer.cs`
- `Core/Mods/Resolvers/Impls/PatchResolver.cs`
