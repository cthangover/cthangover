# Biểu thức số và biến hội thoại

`expressions_base` cung cấp bộ phân tích chung cho hội thoại, lược đồ và chỉ số. Tiểu thuyết hình ảnh cũng dùng được phép tính.

```scenario
include_syntax: explicit-v1
---
set money=rnd(3,5)
cset total "1+2+${money}"
ptext "You found ${money} coins."
action item.add id=money/coin count=${money}
end
```

Trong tệp `.scenario`, `include_syntax: explicit-v1` giữ `${money}` làm biến lúc chạy. Hành động cuối cũng cần `items_base` và nội dung định nghĩa vật phẩm. Giá trị ngẫu nhiên chỉ được tính một lần rồi dùng lại trong bản dịch `ptext` và tham số hành động.

| Phép gán | Kết quả |
| --- | --- |
| `set name value` | Chuỗi nguyên văn |
| `set name=expression` | Số đã tính |
| `cset name expression` / `cset name=expression` | Số đã tính |
| `set name = value` | Dùng `set name=value` để tính |

Dùng ngoặc kép cho biểu thức có dấu cách. Tên phân biệt hoa thường. Biến thuộc lượt chạy hiện tại. Dùng `flag` cho trạng thái lâu dài mà điều kiện cần đọc. Mỗi lượt chạy nền đồng thời có từ điển riêng.

## Cú pháp và lỗi

Dùng dấu chấm cho số thập phân. Phép toán gồm `+ - * / % ^`, ngoặc và dấu một ngôi. So sánh dùng `< <= > >= == !=`. Giá trị logic là 0 hoặc 1, có thể kết hợp bằng `! && ||`. Trong phép gán hội thoại nghiêm ngặt, `condition ? yes : no` và `if(condition, yes, no)` chỉ tính nhánh đã chọn. Nhân trước cộng, lũy thừa kết hợp từ phải, và `-2^2` bằng −4.

Các hàm gồm `min`, `max`, `abs`, `floor`, `ceil`, `round`, `sqrt`, `clamp`, `rnd`, `rand`, `chance`. `rnd(a,b)` cần hai giới hạn nguyên `Int32` đúng thứ tự và gồm cả hai đầu. `rand` giữ cách cũ, sắp thứ tự và làm tròn hai biên vào trong. `chance(p)` dùng phần trăm. Làm tròn kết quả thập phân trước khi chuyển cho hành động chỉ nhận số nguyên.

Biến chưa định nghĩa hoặc không phải số, chia cho 0, đối số không hợp lệ hay kết quả không hữu hạn đều dừng hội thoại trước hành động phụ thuộc. Chẩn đoán có tệp và dòng, giá trị cũ được giữ. `${name}` đọc giá trị số mà không đưa cú pháp vào biểu thức. Trình xác thực và bảng lệnh kiểm tra cú pháp mà không tiêu thụ số ngẫu nhiên.

Công thức chỉ số giữ hành vi cũ: biến không rõ hoặc chia cho 0 cho kết quả 0. Phép gán hội thoại kiểm tra chặt hơn dù dùng cùng cú pháp.

## Mở rộng ngôn ngữ

Mod phụ thuộc `expressions_base` có thể tạo lớp công khai không đối số cho `IExpressionFunctionStrategy`, `IExpressionBinaryStrategy` hoặc `IExpressionUnaryStrategy`. Hàm khai báo tên và khoảng số đối số (`MaxArguments = -1` là không giới hạn), dùng `context.Value` và `context.Random`. Toán tử khai báo ký hiệu và mức ưu tiên 1–100. Toán tử hai ngôi có thể kết hợp từ phải. Tên thuộc về lượt đăng ký đầu tiên. Gỡ mod sẽ gỡ chiến lược và vô hiệu hóa bộ đệm phân tích.

API `Cthangover.Mods.Stats.Formulas` tương thích với mã nguồn cũ. Xem triển khai và ví dụ ở `mods/expressions_base/src/` và hướng dẫn kèm mod.
