# Bộ nhớ và bộ đệm

`ModMemoryService.Shared` báo cáo số liệu heap .NET của toàn bộ tiến trình cùng những kho lưu trữ đăng ký rõ ràng theo tên. Mỗi kho thuộc một thế hệ nạp. Kho của lõi dùng mã chủ sở hữu `__core__`. Sổ đăng ký giữ tham chiếu yếu và gỡ phạm vi khi dỡ mod. Mỗi chủ sở hữu giữ tham chiếu mạnh và chịu trách nhiệm vô hiệu hóa dữ liệu, giải phóng tài nguyên mình sở hữu.

| API | Cách dùng |
|---|---|
| `IStorageMetrics` | Báo số lượng và ước tính chi phí nếu có. `ReadPreview` có thể chuyển các mục thành văn bản độc lập |
| `ICache` | Thêm `Clear()` vào giao ước số liệu cho dữ liệu có thể tạo lại |
| `ModMemoryScope`: `CreateList`, `CreateHashSet`, `CreateDictionary` | Đăng ký bộ sưu tập có thể theo dõi để lưu dữ liệu |
| `ModMemoryScope`: `CreateCache` | Đăng ký bộ đệm dạng từ điển có đếm lượt trúng và trượt. Chủ sở hữu quyết định khi nào cần vô hiệu hóa hoặc xóa |
| `BoundedCache<TKey, TValue>` | Giới hạn bộ đệm theo số mục và loại mục lâu nhất không được dùng trước. Có thể cung cấp hàm gọi lại để giải phóng tài nguyên |
| `Track`, `Untrack` | Đăng ký hoặc gỡ kho tùy chỉnh hay bộ điều hợp triển khai `IStorageMetrics` |

Dùng `ModMemoryService.Shared.For(assembly)` để lấy phạm vi của assembly được nạp qua hệ thống mod. Với công cụ độc lập hoặc phép thử có thể không có phạm vi, dùng `TryFor(assembly)`. Bộ đệm giới hạn kích thước hoặc bộ sưu tập tùy chỉnh có thể xuất số liệu bằng cách tự đăng ký qua `Track`.

## Truy vấn qua DebugHost

```json
{"command":"memory.stats","mod":"__core__","offset":0,"limit":20}
```

Khi không có `mod`, `memory.stats` liệt kê kho của mọi chủ sở hữu. `managed_heap_process` bao quát toàn bộ heap được quản lý dù có lọc danh sách kho theo chủ sở hữu. Số byte của kho là ước tính do kho báo cáo. Bộ sưu tập .NET thông thường chưa đăng ký chỉ xuất hiện trong tổng của tiến trình. Mức sử dụng bộ nhớ native hoặc GPU cần ước tính từ chủ sở hữu. Tổng heap chỉ tính bộ nhớ được quản lý.

```json
{"command":"memory.inspect","mod":"__core__","name":"<name from memory.stats>","limit":10}
```

Dùng `next_offset` trong phản hồi để chuyển trang và truyền `generation` từ `memory.stats` để giới hạn truy vấn vào một thế hệ nạp. Mỗi trang tối đa 100 mục. `entries: null` nghĩa là kho không cung cấp bản xem trước. Bản xem trước có giới hạn và có thể bị cắt. Các lệnh chỉ đọc và dùng số liệu cùng phép chiếu của chính kho.
