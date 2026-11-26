# Sự kiện thuộc bản đồ

Vùng tương tác vô hình nằm trực tiếp trong danh sách `Events` của bản đồ RPG. Nó không cần hình, `rpg_object` hay `rpg_placement`. Dùng mục bố trí cho rương và nhân vật hữu hình, còn lối đi, vùng cốt truyện và kích hoạt bằng phím có thể dùng sự kiện.

```json
{
  "Id": "greeting", "X": 1, "Y": 1, "Width": 2, "Height": 1,
  "Trigger": "Step", "When": "self.done != 1", "Solid": false,
  "Commands": ["text \"Welcome to the meadow.\"", "flag self.done 1", "end"]
}
```

Ví dụ là một mục `Events` của thực thể `rpg_map`. `Width` và `Height` mặc định là 1, `Trigger` là `Use` (E/F) và `Solid` là `false`. `When` được đánh giá trong phạm vi sự kiện. `Name` là khóa ngôn ngữ tùy chọn cho lời nhắc. Có thể chạy `Scenario` dùng chung trước `Commands`, hoặc dùng riêng `Teleport`.

Sự kiện `greeting` trên `my_meadow` có phạm vi `my_meadow/greeting`. Lệnh `flag self.done 1` ghi vào `my_meadow/greeting:done`. ID phải duy nhất giữa các mục bố trí và sự kiện của bản đồ. Khi chuyển mục bố trí vô hình cũ vào `Events`, giữ đúng ID để bảo toàn các cờ.

## Biên tập bằng chuột

Trong trình sửa bản đồ RPG, chọn Sự kiện và kéo một vùng chữ nhật. Chọn kích hoạt khi bước vào hoặc qua E/F, nhập lệnh rồi áp dụng và lưu. Có thể chọn thêm điều kiện, kịch bản dùng chung hoặc dịch chuyển. Công cụ chọn di chuyển vùng. Kéo góc để đổi kích thước ở cả hai phép chiếu. Hoàn tác khôi phục cả lượt kéo.

Sự kiện lưu `X`, `Y`, `Width`, `Height` trên bản đồ. Các mục bố trí không hình cũ vẫn dùng `Footprint.Size` và vẫn được hỗ trợ. Công cụ tô va chạm hiển thị cả hai. `o` và `#` ghi đè khả năng đi qua.

## Mở rộng bản đồ của mod khác

Khai báo phụ thuộc vào mod sở hữu bản đồ rồi tạo bản vá `patches/rpg_map/<your_mod>.json`.

```json
{
  "Items": [{
    "Id": "my_meadow",
    "Events$add": [{
      "Id": "my_mod_exit", "X": 3, "Y": 1,
      "Trigger": "Step", "Teleport": {"Map": "rpg_village", "X": 1, "Y": 8, "Dir": "Right"}
    }]
  }]
}
```

`Events` dùng `Id` làm khóa hợp nhất. `$add` cập nhật mục có cùng ID hoặc thêm mới. `"Events$remove": ["my_mod_exit"]` xóa theo ID. Sự kiện thuộc bản vá bản đồ. Trình sửa, trình xác thực và sơ đồ tài nguyên kiểm tra điều kiện, lệnh nội tuyến, kịch bản chung và đích dịch chuyển.

Xem `RpgMap.Events`, `RpgMapEvent`, bộ xử lý tương tác RPG và `mods/rpg_editor/src/Document/RpgMapDocument.Events.cs`.
