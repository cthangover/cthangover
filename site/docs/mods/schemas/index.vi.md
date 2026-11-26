# Lược đồ cho chỉnh sửa và kiểm tra

Đặt JSON trong `schemas/` của mod. `schema_base` hợp nhất mô tả thao tác, lệnh và loại thực thể. `schema_tools` dùng mô tả để dựng trường chỉnh sửa. Trình kiểm tra và atlas tài nguyên cũng dùng chúng.

## Ví dụ từ các mod của engine

Các đoạn trích mô tả `stat.add` từ `stats_base`, `check` từ `stat_checks` và trường do `equipment` thêm vào `item`. Đăng ký thao tác hoặc lệnh như thường trong mã và dùng cùng ID trong lược đồ.

```json
{
  "Actions": [{
    "Id": "stat.add",
    "Name": "stats/schema/stats/add",
    "Params": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "value", "Type": "number", "Default": "1" },
      { "Key": "who", "Type": "who" }
    ]
  }],
  "Commands": [{
    "Id": "check",
    "Arrow": "checks/schema/checks/arrow_success",
    "Positional": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "difficulty", "Type": "int", "Required": true }
    ],
    "Params": [{ "Key": "else", "Type": "label" }, { "Key": "dice", "Type": "text" }]
  }],
  "Kinds": [{
    "Kind": "item",
    "Fields": [
      { "Key": "Equip", "Type": "pick", "Kind": "equip_slot", "From": "Accepts" },
      { "Key": "Traits", "Type": "list", "Of": [
        { "Key": "Stat", "Type": "ref", "Kind": "stat", "Required": true },
        { "Key": "Add", "Type": "number" }
      ] }
    ]
  }]
}
```

## Trường và quy tắc hợp nhất

Mục `Actions` hoặc `Commands` cùng `Id` thay toàn bộ mục trước theo thứ tự nạp mod. `Kinds` hợp nhất `Fields` theo `Key` không phân biệt hoa thường. Một mod có thể thêm trường cho loại của mod khác.

`Name` và `Description` là khóa bản địa hóa. `Required` đánh dấu giá trị bắt buộc. `Default` cho giá trị khởi đầu của biểu mẫu. Dùng cùng mặc định với nơi xử lý lúc chạy.

| Kiểu | Tùy chọn hoặc công dụng |
| --- | --- |
| `text`, `locale` | Văn bản và khóa có bản dịch. |
| `int`, `number`, `bool` | Số nguyên, số thập phân và Boolean. |
| `choice` | `Options` liệt kê giá trị hợp lệ. Kiểm tra cũng chấp nhận chỉ số từ 0. |
| `ref`, `ref_list` | Tham chiếu hoặc danh sách tham chiếu thực thể `Kind`. |
| `who`, `scene`, `picture`, `flag`, `label` | Nhân vật, cảnh, tài nguyên nhóm `Group`, cờ hoặc nhãn kịch bản. |
| `formula`, `condition` | Công thức số hoặc điều kiện chung. |
| `list`, `map` | Cấu trúc phần tử trong `Of` hoặc ánh xạ dùng khóa từ `Kind`. |
| `pick` | Thu thập trường `From` trên các thực thể `Kind`, như `Accepts` của ô trang bị. Giá trị được chọn độc lập với ID thực thể. |
| `stages`, `json` | Các bước nhiệm vụ đánh số có bản dịch và JSON bất kỳ. |

Kiểu không nhận diện được mở dưới dạng văn bản.

## Công cụ dùng lược đồ

Trình chỉnh sửa dữ liệu (`schema_data_editor`) liệt kê các loại và mục của mod, dựng trường và cho chọn tài nguyên thật. Lưu ghi JSON và tệp ngôn ngữ đã đổi, xóa bộ nhớ đệm và cập nhật chỉ mục.

Bảng lệnh (`schema_palette`) tạo dòng DSL từ biểu mẫu, kiểm tra rồi chèn vào kịch bản. Trình sửa vật phẩm và nhân vật hiện trường bổ sung của mod khác. Bộ kiểm tra tìm tham số thiếu hoặc lạ, kiểm tra giá trị, tham chiếu và điều kiện.

## Sửa dữ liệu của mod khác

Trình chỉnh sửa có thể hiện mục từ các phụ thuộc. Thay đổi ghi trường đã sửa vào `patches/<kind>/<mod>.json`. Đặt lại một trường hay cả mục để trở về giá trị kế thừa. Các trường ngoài biểu mẫu vẫn được giữ. Xem [Bản vá thực thể](../patches/).

Đổi tên cho xem trước thay đổi trong mod được chọn và tham chiếu từ mod khác. Xác nhận chỉ ghi mod đang chọn. Hoàn tác khôi phục tệp trước đó. Tệp lưu và ID vị trí RPG có quy tắc chuyển đổi riêng.
