# Thời gian trong game

Đồng hồ làm thời gian tiến lên và đổi ánh sáng ngày đêm qua `light_use_time`. Mod có thể phản ứng với `TimeTickEvent`.

## Dữ liệu thời gian

`TimeData` tính các giá trị đồng hồ từ bộ đếm phút. Mỗi tháng có 30 ngày, mỗi năm 12 tháng, tổng cộng 360 ngày.

| Thuộc tính | Kiểu | Ý nghĩa |
| --- | --- | --- |
| `Tick` | `long` | Số phút trong game từ mốc bắt đầu |
| `Years` | `int` | Năm hiện tại |
| `Months` | `int` | Tháng (0–11) |
| `Days` | `int` | Ngày (0–29) |
| `Hours` | `int` | Giờ (0–23) |
| `Minutes` | `int` | Phút (0–59) |
| `Text` | `string` | Chuỗi hiển thị dạng `"HH:MM"` |

### Thuộc tính buổi trong ngày

| Thuộc tính | Ý nghĩa |
| --- | --- |
| `IsMorning` | Đúng từ 06:00 đến 09:59 |
| `IsDay` | Đúng từ 10:00 đến 17:59 |
| `IsEvening` | Đúng từ 18:00 đến 21:59 |
| `IsNight` | Đúng từ 22:00 đến 05:59 |
| `Phase` | Buổi thuộc `PhaseType`: `Morning`, `Day`, `Evening`, `Night` |
| `Normalized` | Giờ dạng số thực `Hours + Minutes / 60f`, từ 0 đến khoảng 23.983, dùng cho shader chiếu sáng. |

## Các buổi trong ngày

| Buổi | Khoảng giờ | Ý nghĩa |
| --- | --- | --- |
| `Morning` | 06:00–09:59 | Ánh sáng bình minh |
| `Day` | 10:00–17:59 | Ánh sáng ban ngày |
| `Evening` | 18:00–21:59 | Ánh sáng hoàng hôn |
| `Night` | 22:00–05:59 | Trời tối, có thể dùng đèn |

## Tiến thời gian

- Khi được bật, `TimeTickController` dùng bộ định thời gian thực.
- Mã mod có thể đặt số phút tuyệt đối bằng `GameData.Instance.Runtime.Time.SetTime(minutes)`. Bảng nấu ăn và chế tạo dùng `AddTime` để tiến đồng hồ theo thời lượng công thức.
- `TimeData.AddTick()` thêm một phút và tính lại các giá trị liên quan.
- `TimeData.AddTime(years, months, days, hours, minutes)` thêm khoảng thời gian đã chỉ định.

## Tích hợp ánh sáng

Lệnh DSL và trường siêu dữ liệu `light_use_time` điều khiển ánh sáng theo giờ trong game.

```scenario
light_use_time true
```

Shader đọc `TimeData.Normalized` để điều chỉnh nhiệt độ màu của cảnh và cường độ đèn. Đèn người chơi (`LampData`) cung cấp bán kính và mức ảnh hưởng của nguồn sáng ban đêm.

Ví dụ siêu dữ liệu kịch bản.

```yaml
scene: home_kitchen
priority: 10
light_use_time: true
---
# scenario body
```

## Lưu

Tệp lưu ghi bộ đếm phút ở dạng `long`. Khi nạp, game tính lại giờ, buổi và các thuộc tính khác.
