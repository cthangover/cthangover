# Avatar logic và các lớp PNG

`avatar_base` cung cấp định nghĩa avatar, nhóm thiết lập sẵn và trạng thái riêng cho mỗi đối tượng. `avatar_layers` cung cấp bộ kết xuất `layers` dùng PNG trong suốt. Các API này được gọi từ C#. `first=` và `second=` trong hội thoại vẫn nhận đường dẫn ảnh chân dung. Hãy chủ động tích hợp phần hiển thị và lưu avatar.

## Định nghĩa và hình ảnh

Khai báo phụ thuộc `avatar_layers>=0.1.0`. Đặt ảnh trong `avatar_layers/<prefix>/` và tạo thực thể `Kind: avatar`, ví dụ `avatars/hero.json`.

```json
{
  "Kind": "avatar",
  "Items": [{
    "Id": "my_game/hero", "Renderer": "layers",
    "BaseValues": {
      "canvas": {"Width": 512, "Height": 1024},
      "layers/body": {"Image": "hero/body.png", "Order": 0}
    },
    "Groups": {
      "eyes": {
        "Default": "open", "Priority": 100,
        "Presets": {
          "open": {"Values": {"layers/eyes": {"Image": "hero/eyes_open.png", "Order": 10}}},
          "closed": {"Values": {"layers/eyes": {"Image": "hero/eyes_closed.png", "Order": 10}}}
        }
      }
    }
  }]
}
```

Dùng đường dẫn chính xác tính từ `avatar_layers/`, gồm đuôi `.png`. Các trình cung cấp tệp mod xử lý cả ảnh trong ZIP. Dùng tiền tố riêng cho nội dung của bạn.

## Kết hợp thiết lập sẵn

Chọn một thiết lập mỗi nhóm. Bắt đầu với `BaseValues`, rồi áp dụng các nhóm theo `Priority` tăng dần, nếu bằng nhau thì theo thứ tự ký tự của tên nhóm. Giá trị áp dụng sau sẽ thay cả giá trị cũ của khóa. Tên có phân biệt hoa thường. Thiết lập rỗng không thêm giá trị và `auto` là tên bình thường.

`ApplyPresets` kiểm tra mọi cặp trước khi thay đổi. Tên lạ gây lỗi, còn nhóm không được chỉ định giữ nguyên lựa chọn. Mỗi đối tượng giữ bản sao định nghĩa và lựa chọn riêng. `Resolve()` trả về trạng thái đầy đủ, vì vậy lớp vắng trong trạng thái mới sẽ bị gỡ khi cập nhật.

## Trường của lớp

| Khóa hoặc trường | Ý nghĩa |
| --- | --- |
| `canvas` | `Width` và `Height` dương và hữu hạn. Mặc định 512×1024. |
| `layers/<id>` `string` | Đường dẫn PNG phủ khung vẽ. Thứ tự 0. |
| `layers/<id>` `object` | Dùng các thiết lập bên dưới. |
| `layers/<id>` `null` | Ẩn lớp. Ở đây `null` là giá trị mà bộ kết xuất trực tiếp diễn giải. |
| `Image` | Bắt buộc với lớp hiển thị. |
| `Order` | Vẽ theo thứ tự tăng dần. Nếu bằng nhau, dùng thứ tự ký tự của ID khóa. |
| `X`, `Y`, `Width`, `Height` | Đơn vị pixel của khung vẽ. Kích thước 0 dùng kích thước tương ứng của khung. |
| `Visible`, `Opacity` | Mặc định là `true` và `1`. Alpha từ 0 đến 1. |
| `FlipH`, `FlipV` | Lật ảnh trong hình chữ nhật của ảnh. |

Khóa hoặc thuộc tính không nhận diện được và kích thước sai đều bị từ chối. PNG đổi ngay cả khi thời lượng chuyển cảnh lớn hơn 0. Bộ kết xuất chưa có chớp mắt, biến dạng xương, mặt nạ hay hoạt ảnh từng lớp.

## Hiển thị và lưu

```csharp
IAvatar avatar = AvatarCatalog.Create("my_game/hero");
IAvatarRenderer renderer = AvatarRenderers.Create(avatar);
host.AddChild(renderer.View);
avatar.ApplyPresets(new Dictionary<string, string> { ["eyes"] = "closed" });
renderer.Apply(avatar.Resolve(), transitionSeconds: 0.15);
AvatarState state = avatar.CaptureState();
// Before freeing the host or unloading the renderer mod:
renderer.Dispose();
```

Dùng `Cthangover.Mods.Avatars`. `AvatarRenderers.Create(avatar)` áp dụng khung hình đầu tiên. Hệ thống sở hữu ghi `AvatarState` vào dữ liệu riêng và phục hồi bằng `AvatarCatalog.Create(state.AvatarId, state)`. Nhóm vắng trong tệp lưu dùng mặc định. ID avatar không khớp hoặc lựa chọn lạ sẽ gây lỗi. Hãy chuyển đổi rõ ràng các thiết lập đã bị xóa.

Thực hiện thao tác hình ảnh trên luồng chính của Godot. Hủy bộ kết xuất trước nút cha vì nó sở hữu các nút và texture của mình. Nếu kiểm tra hình ảnh thất bại, khung hình cũ vẫn hiển thị. Hệ thống sở hữu vẫn cần xử lý thay đổi logic đã thực hiện. `IAvatarRendererFactory` được đăng ký khi nạp mod và gỡ khi dỡ mod.

Mã nằm trong `mods/avatar_base/src/` và `mods/avatar_layers/src/`. Bộ `avatar_layers__contracts` kiểm tra kết xuất và quyền sở hữu tài nguyên.
