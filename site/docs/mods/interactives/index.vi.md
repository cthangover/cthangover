# Vật thể tương tác

`interactive_base` đọc vật thể có thể bấm từ `.json` trong `interactives/` và thư mục con. Mỗi tệp có mảng `Items`. Mod nạp sau có thể thay định nghĩa cùng ID. `dialog_base` cung cấp lệnh kịch bản và trình chạy hội thoại khi bấm.

## Ví dụ trong dự án

Định nghĩa từ bộ kiểm thử `interactives` của `interactive_base`. Đặt texture và kịch bản trong mod sở hữu. Với bản đồ và bố trí RPG, xem [Sự kiện RPG](../rpg/events.md).

```json
{
  "Items": [{
    "id": "kitchen_lamp",
    "texture": "lamp",
    "layer": "foreground",
    "zIndex": 10,
    "hitArea": {
      "type": "rect",
      "x": 0.68,
      "y": 0.40,
      "width": 0.08,
      "height": 0.08
    },
    "highlight": {
      "color": "#FFFF0033",
      "scale": 1.1,
      "duration": 0.12
    },
    "cursor": "PointingHand",
    "actions": {
      "onClick": {
        "scenario": "scenarios/kitchen_clicked.scenario"
      },
      "onHoverEnter": "set cursor_hint Кликни_лампу",
      "onHoverLeave": "set cursor_hint \"\""
    }
  }]
}
```

## Trường định nghĩa

| Trường | Ý nghĩa |
| --- | --- |
| `id` | ID dùng trong lệnh kịch bản. |
| `texture` | Khóa texture không có đuôi tệp. Hình phủ vùng nội dung nên dùng nền trong suốt bên ngoài vật thể. |
| `layer`, `zIndex` | `background`, `foreground` (mặc định) hoặc `ui`, với `zIndex` số nguyên trong lớp. |
| `enabled`, `visible` | Trạng thái nhận đầu vào và hiển thị ban đầu. Cả hai mặc định `true`. |
| `cursor` | Tên con trỏ Godot tùy chọn, ví dụ `PointingHand`. |
| `hitArea` | Hình vùng bấm được mô tả bên dưới. Bỏ qua thì toàn vùng nội dung có thể bấm. |
| `highlight` | Hiệu ứng di chuột tùy chọn. Mặc định màu `#FFFF0033`, tỉ lệ `1.02`, thời lượng `0.15` giây. |
| `actions` | Thao tác con trỏ. `onClick.scenario` chạy `.scenario` trong mod sở hữu. `onClick.commands` là mảng dòng DSL. Nếu có cả hai, trình chạy thêm lệnh sau khi đọc kịch bản. `onHoverEnter` và `onHoverLeave` là chuỗi DSL. |

## Vùng bấm

Tọa độ được chuẩn hóa theo vùng nội dung. `(0,0)` là góc trên trái, `(1,1)` là góc dưới phải.

| Hình | Tham số |
| --- | --- |
| `rect` | `x`, `y` đặt góc trên trái. `width` và `height` mặc định `0.1`. Đây là loại mặc định. |
| `circle` | `x`, `y` đặt tâm. `radius` mặc định `0.05` theo chiều nhỏ hơn của vùng. |
| `polygon` | Ít nhất ba `vertices`, mỗi đỉnh có `x` và `y`. |

## Lệnh kịch bản

| Lệnh | Tác dụng |
| --- | --- |
| `interactive_add kitchen_lamp` | Tạo vật thể có thể bấm theo ID định nghĩa. |
| `interactive_set kitchen_lamp enabled=false visible=true` | Đặt `enabled`, `visible` hoặc cả hai. |
| `interactive_remove kitchen_lamp` | Gỡ một vật thể theo ID. |
| `interactive_clear` | Gỡ mọi vật thể tương tác hiện tại. |

Chọn lớp trong JSON. Bộ phân tích `interactive_add` hiện nhận tham số `layer`, nhưng trình thực thi dùng giá trị trong định nghĩa.
