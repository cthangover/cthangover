# Cửa hàng và giao dịch

`trading` thêm thực thể `shop` và hành động `trade.open`. Tiền là vật phẩm thông thường trong túi đồ. Mặc định là `money/coin` do mod này cung cấp. Hàng hóa có số lượng vô hạn và cửa hàng không lưu kho riêng. Vật phẩm bán đi không trở thành hàng mới của cửa hàng.

Đặt cửa hàng trong `shops/` và khai báo phụ thuộc vào `trading` cùng các mod định nghĩa hàng hóa.

```json
{
  "Kind": "shop",
  "Items": [{
    "Id": "my_game/merchant", "Name": "my_game/merchant/name",
    "Currency": "money/coin",
    "Sells": [{"Item": "rpg_plus/elixir", "Price": 10}],
    "Buys": [{"Item": "rpg_plus/branches", "Price": 1}]
  }]
}
```

`Name` là khóa bản địa hóa. `Sells` liệt kê hàng người chơi mua được, còn `Buys` liệt kê thứ thương nhân chấp nhận mua. Đơn giá là số nguyên dương. Giá dưới 1 bị bỏ qua. Vật phẩm của ví dụ thuộc `rpg_plus_game`.

```scenario
action trade.open shop=my_game/merchant
end
```

Cửa sổ giao dịch hiển thị hàng hóa bên trái và túi người chơi bên phải. Chọn vật phẩm, đặt số lượng bằng thanh trượt, −/+, hoặc Tất cả rồi nhấn Mua hay Bán. Lượng mua bị giới hạn bởi tiền đang có, lượng bán bởi số vật phẩm trong túi. Thương nhân chỉ mua hàng trong danh sách. Người chơi không di chuyển được khi giao dịch và có thể đóng bằng Esc.

RPG Plus cung cấp cửa hàng `rpg_plus/village_merchant` trong `mods/rpg_plus_game/shops/village_merchant.json`. Để mở rộng cửa hàng hiện có, dùng `patches/shop/<your_mod>.json` và khai báo phụ thuộc vào mod sở hữu. Danh sách hàng không có khóa gộp riêng. Để cập nhật một món hàng, dùng thao tác rõ ràng như `"Sells$add": {"$key": "Item", "$items": [{"Item": "rpg_plus/elixir", "Price": 12}]}`. `$add` thông thường nối mục mới vào cuối. Xem [Bản vá mảng](../patches/arrays-and-identity.md).

Thay đổi túi đồ được lưu trong ô `items_base`. Trình sửa dữ liệu và bảng chọn lệnh dùng `mods/trading/schemas/trading.json`. Phần triển khai nằm trong `mods/trading/src/`.
