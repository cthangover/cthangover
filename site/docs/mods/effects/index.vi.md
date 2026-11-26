# Hiệu ứng và hồ sơ môi trường

`effects_base` cung cấp hiệu ứng cảnh và hiệu ứng môi trường liên tục. Lệnh kịch bản `effect <id>` nạp một cảnh hiệu ứng từ `effects/`. Môi trường dùng thực thể `atmosphere` chứa dữ liệu bộ phát. Hồ sơ có thể phủ cả bản đồ hoặc một nhóm ô được tô.

## Ví dụ hồ sơ

```json
{
  "Kind": "atmosphere",
  "Items": [{
    "Id": "my_game/ash", "Name": "my_game/ash/name",
    "Emitters": [{
      "Type": "particles", "Shape": "flake", "Count": 80,
      "Color": "#a0a0a070", "Velocity": [0.1, 0.02, -0.4],
      "Height": [0.1, 5], "Size": [0.5, 1.2], "Sway": 0.2, "Seed": 17
    }]
  }]
}
```

Đặt hồ sơ trong `atmospheres/`. `Atmosphere` của bản đồ chọn hồ sơ cho toàn bản đồ. Danh sách `Effects` thêm hồ sơ với mặt nạ `Cells` tùy chọn. Công cụ Hiệu ứng trong trình sửa bản đồ RPG tô và xóa mặt nạ. Trình sửa hiệu ứng chỉnh tham số và mở trình sửa bản đồ với hồ sơ đã chọn. Xóa ô cuối cùng sẽ xóa mục đặt mặt nạ đó. Mô hình v2 hỗ trợ mặt nạ.

`particles` hỗ trợ `flake`, `leaf`, `glow`, `dust` và `streak`. `Velocity` là tốc độ XYZ theo đơn vị thế giới mỗi giây, Z dương hướng lên. `Height` là khoảng đơn vị thế giới, `Size` là khoảng bán kính pixel. `Pulse` làm mờ theo chu kỳ và `Trail` chỉnh thời lượng vệt. Kiểm tra cho phép 0–512 hạt mỗi bộ phát và tối đa 2048 hạt mỗi hồ sơ. `ripples` vẽ vòng chiếu trên vùng `Region` có tên. Bản đồ ô vuông cung cấp `water`. Nếu không có vùng thì không vẽ vòng. Yếu tố ngẫu nhiên của hiệu ứng độc lập với lối chơi.

## Mở rộng và nhúng

Triển khai `IAtmosphereEmitterFactory` trong mod phụ thuộc vào `effects_base`. `Id` tương ứng với `Type` trong JSON. `Create` nhận `AtmosphereEmitterInfo` gồm cả `ExtraFields` tùy chỉnh rồi trả `IAtmosphereEmitter`. `Advance` cập nhật một lần mỗi khung hình. `Draw` vẽ theo phép chiếu của ngữ cảnh. `Dispose` giải phóng tài nguyên riêng. Hệ thống mod đăng ký và gỡ factory, đồng thời báo kiểu trùng, kiểu không xác định và khoảng giá trị không hợp lệ.

Ngoài bản đồ RPG, tạo `AtmosphereView`. Gọi `Configure(profileId, context)` với giới hạn và phép chiếu `Func<Vector3, Vector2>`, rồi gọi `Advance(delta)` mỗi khung hình. Gọi `Release()` trước khi giải phóng thủ công. Khi rời cây cảnh, tài nguyên cũng được giải phóng. Hệ thống môi trường dùng được độc lập với RPG. Khi rời cảnh, thay bộ kết xuất hay đổi hồ sơ, hệ thống giải phóng các bộ phát. Thay đổi hình học tương thích giữ trạng thái hoạt ảnh.

Xem phần triển khai trong `mods/effects_base/src/Atmosphere/`, `mods/effects_editor/`, lược đồ môi trường và `mods/rpg/src/Model/RpgMap.cs`.
