# Bản vá thực thể

Bản vá sửa các trường của thực thể do bộ phân giải theo loại nạp. Khai báo phụ thuộc mod cung cấp đích. Với nút `.tscn` kế thừa, xem [Bản vá cảnh](scenes.md).

## Vị trí và định dạng

Dùng `patches/<kind>.json` hoặc các tệp `.json` ngay trong `patches/<kind>/`. Loại lấy từ `Kind` của tệp đích, như `character`, `item`, `action`, `quest`, `recipe`. Với mỗi mod, các tệp trong thư mục được đọc theo thứ tự tên ký tự trước tệp riêng của loại đó. Mỗi mục `Items` có `Id` và các trường sửa.

So sánh `Id` không phân biệt hoa thường. `Id: "*"` áp dụng cho mọi thực thể cùng loại. Ví dụ từ `patches/character.json` của fixture `test_defaults_and_patches`.

```json
{
  "Items": [
    { "Id": "Marao", "TestPatched": 42, "TestDefault": 100 },
    { "Id": "*", "TestDefault": -20, "TestGlobalPatch": 1 }
  ]
}
```

## Thứ tự thay đổi

Bộ phân giải bắt đầu từ dữ liệu thực thể. Với `Extends`, nó giải quyết và vá cha trước rồi hợp nhất trường mà con đã khai báo. Sau đó vá `*` trước, ID cụ thể sau. Trong mỗi nhóm theo [thứ tự nạp mod](../load-order/), trong tệp theo thứ tự ghi.

Trong ví dụ, nhân vật khác nhận `TestDefault: -20` và `TestGlobalPatch: 1`. `Marao` giữ `TestGlobalPatch: 1` và nhận `TestDefault: 100`, `TestPatched: 42`. Khi cùng trường, bản vá theo ID được ưu tiên.

## Bản vá vật phẩm

`ItemInfo` nhận thuộc tính mở rộng, có thể đọc qua `IItem.Properties`. Fixture cũng có ví dụ vật phẩm.

```json
{
  "Items": [
    { "Id": "food/ration", "Durability": 99, "SpecialProp": true },
    { "Id": "*", "Durability": 50, "GlobalItemProp": "patched" }
  ]
}
```

## Thay thế, thêm và xóa

Đối tượng được hợp nhất đệ quy. Giá trị đơn hoặc mảng thường thay giá trị cũ. `null` thường xóa thuộc tính. `$set` thay toàn bộ giá trị, `$add` nối hoặc hợp nhất theo khóa khai báo và `$remove` xóa mục khớp. `"$delete": true` xóa thực thể có ID cụ thể. Xem [Thao tác mảng và khóa](arrays-and-identity.md).

`PatchResolver` sửa trên bản sao và kiểm tra giải tuần tự. Nếu lỗi, nhật ký ghi mod, tệp, thực thể và đường dẫn JSON. Các bản vá hợp lệ khác vẫn được áp dụng.

## API và fixture kiểm thử

`Patches.Collect(kind)` trả bản vá theo ID đích. `JsonPatchMerger.Apply(JsonObject, JsonObject, Type)` sửa đối tượng được truyền. `JsonPatchMerger.Merge(..., Type targetType = null)` áp dụng bản vá theo mẫu và theo ID. Dùng `MergeTypeMap` cho siêu dữ liệu khóa của danh sách có kiểu.

Fixture nằm ở `tests/fixtures/mods/test_defaults_and_patches/`. Kiểm thử `property_patches` nạp nó rồi xác minh vật phẩm và nhân vật. Để chọn thủ công, truyền `--test-fixtures` và `--with-mods=test_defaults_and_patches`.

```text
dotnet run --project tests/Cthangover.TestRunner -- --test property_patches
```
