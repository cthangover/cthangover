# Vật phẩm và công thức

`items_base` nạp định nghĩa vật phẩm, công thức và cung cấp túi đồ. ID định nghĩa nối JSON, kịch bản và tệp lưu. Một loại vật phẩm có thể nằm trong nhiều chồng riêng.

## Định nghĩa vật phẩm

Đặt các định nghĩa trong mảng `Items` của tệp JSON có `Kind: item`. Ví dụ là khẩu phần và thịt sói trong `mods/cthangover_game/items/food/`.

```json
{
  "Kind": "item",
  "Items": [
    {
      "Id": "food/ration",
      "Name": "items/food/ration/name",
      "Description": "items/food/ration/desc",
      "Cost": 5,
      "Sprite": "food/ration",
      "ItemType": "Food",
      "ItemAction": "null"
    },
    {
      "Id": "food/wolf_meat",
      "Name": "items/food/wolf_meat/name",
      "Description": "items/food/wolf_meat/desc",
      "Cost": 1,
      "Sprite": "food/wolf_meat",
      "ItemType": "Resource,Food",
      "ItemAction": "null"
    }
  ]
}
```

| Trường | Công dụng |
|---|---|
| `Id` | ID duy nhất của định nghĩa vật phẩm. |
| `Name`, `Description` | Khóa tên và mô tả. Dịch trong tệp `locale/` của mod. |
| `Cost`, `Sprite` | Giá cơ sở và ID biểu tượng trong nhóm hình `items`. |
| `ItemType` | Các cờ cách nhau bằng dấu phẩy. Có thể kết hợp `Quest`, `Used`, `TargetUsed`, `Food`, `Resource`, `Recipe`, `CantDrop`. |
| `ItemAction` | ID hành động khi dùng. Giá trị rỗng hoặc `"null"` cho vật phẩm không có hành động dùng. |

Trường JSON bổ sung được đưa vào `Item.Properties`. Giá trị đơn được giữ nguyên, còn mảng và đối tượng lưu dưới dạng văn bản JSON. Mod khác có thể đọc các thuộc tính này. Ví dụ, `equipment` đọc `Equip` và `Traits`, còn túi đồ dùng kích thước vật phẩm khi sắp xếp.

## Hành động khi dùng

Triển khai `IItemAction` với `ID` trùng `ItemAction` trong JSON. Nếu cần chọn nhân vật mục tiêu, có thể triển khai `ITargetedItemAction`. `UseAction` trả kết quả thành công. Khi trả `false`, vật phẩm vẫn ở trong túi.

```csharp
public interface IItemAction
{
    string ID { get; }
    bool UseAction(IItem item);
}
```

`ItemActionConsumer` đăng ký triển khai khi nạp assembly của mod và gỡ khi dỡ mod. Với cùng ID, hệ thống dùng triển khai đăng ký đầu tiên. GDScript có thể cung cấp `get_item_action_id()` và `use(item)` để nhận `GDItem`.

## Công thức và vật phẩm công thức

Công thức là thực thể `Kind: recipe`. `Type` hiện hỗ trợ `Cooking`, còn `Time` tính bằng phút trong trò chơi. Mỗi mục `Input` và `Output` chứa `Id` của vật phẩm và số lượng `Count`. Ví dụ lấy từ `mods/cooking/recipes/cooking.json`.

```json
{
  "Kind": "recipe",
  "Items": [
    {
      "Id": "recipe/wolf_meat_to_ration",
      "Name": "recipe/wolf_meat_to_ration/name",
      "Description": "recipe/wolf_meat_to_ration/desc",
      "Type": "Cooking",
      "Time": 15,
      "Input": [
        {
          "Id": "food/wolf_meat",
          "Count": 1
        },
        {
          "Id": "resource/branches",
          "Count": 2
        }
      ],
      "Output": [
        {
          "Id": "food/ration",
          "Count": 1
        }
      ]
    }
  ]
}
```

Công thức có thể có vật phẩm riêng trong túi. Vật phẩm công thức thịt sói trong `cooking` dùng `ItemType: Recipe,Used` và `ItemAction: action/recipe/wolf_meat_to_ration`. Dùng vật phẩm sẽ học công thức.

## Túi đồ và bố cục

`IInventory.HasItem(id)` kiểm tra số lượng dùng được, `TryGet(id)` tìm chồng đầu tiên dùng được và `CheckCount(id)` cộng số lượng ở mọi chồng có thể truy cập. `Add(id, count)` thêm cả số lượng nếu tiếp nhận được. `Remove(id, count)` trừ qua nhiều chồng và trả `false` mà không đổi túi nếu giao dịch thất bại. GDScript dùng `GDInventoryService` với ID hoặc `GDItem`.

Đặt `inventory.profile` trong bộ mod thành `inventory/grid`, `inventory/slots`, `inventory/list` hoặc ID `Kind: inventory_profile` tự tạo. `Layout`, `Width`, `Height` đặt cách hiển thị và phân bổ ô. Lưới đi kèm có cỡ 10×6. Mọi bố cục dùng cùng ID chồng.

Khi số lượng đổi, `inventory_changed` mang theo `item_id`, chênh lệch có dấu `delta` và số lượng có thể dùng `new_count`. Thay vị trí cũng có thể phát sự kiện với `delta` bằng 0.

- [Hành động vật phẩm trong GDScript](../src/gdscript/items.md)
- [Công cụ phát triển và trình sửa vật phẩm](../editor_tools/)
- [Chỉ số và trang bị](../stats/)
- [Bus sự kiện](../events/)
