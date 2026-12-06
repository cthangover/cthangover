# DebugHost

`DebugHost` chuyển lệnh JSON tới trò chơi đang chạy. Lệnh chạy tuần tự trên luồng Godot, kể cả khi cây cảnh tạm dừng. Client dòng lệnh và bộ điều hợp MCP dùng cùng bộ điều phối.

## Kết nối client dòng lệnh hoặc MCP

Khởi chạy game với `--development-control` sau `--`, hoặc bật `development_control` trong `config/mod_config.json`. Mỗi tiến trình có kênh tên cục bộ dành cho cùng người dùng. `--no-development-control` chặn kết nối ngoài. Để xuất tệp tìm kiếm, đặt `development_discovery`, ví dụ `user://dev_host.json`. Thay PID trong ví dụ bằng PID Godot.

```shell
godot --path . -- --development-control
python3 -B DebugClient/dev_control.py --pid 12345 status
```

Để dùng MCP, thêm `debug_client` vào bộ mod hoặc truyền `--with-mods=debug_client` sau `--`. Cấu hình client MCP với Python 3 và đường dẫn tuyệt đối đến `DebugClient/mcp_stdio.py`. Game và bộ điều hợp chạy cùng người dùng trên cùng hệ điều hành, dùng chung `TMPDIR` trong Linux. Nếu có nhiều game, thêm `--pid`.

## Tìm lệnh và theo dõi yêu cầu

| Lệnh | Công dụng |
|---|---|
| `status`, `commands`, `describe` | Xác định tiến trình hoặc liệt kê hợp đồng lệnh. Bản mod cũng có thể thêm lệnh. |
| `diagnose`, `errors.pull` | Đọc chẩn đoán khởi động và các trang lỗi. Dùng `next` làm `since` ở lần tiếp theo. |
| `inspect`, `node.inspect` | Kiểm tra nút, tài nguyên hoặc dữ liệu đã đăng ký. Dùng `list_properties=true` với `node.inspect` để liệt kê tên và kiểu thuộc tính. |
| `args.read`, `args.catalog`, `args.set` | Đọc hoặc sửa đối số đang có hiệu lực. |
| `memory.stats`, `memory.inspect` | Đọc chỉ số và bản xem trước bộ nhớ đã đăng ký. |
| `settings.read`, `settings.apply`, `settings.restore` | Đọc, áp dụng hoặc phục hồi thiết lập màn hình. |
| `scene.switch`, `assets.refresh`, `mod.attach`, `mod.reload` | Đổi cảnh, làm mới tài nguyên, gắn mod hoặc nạp lại mod. |
| `operation.status` | Tra lệnh đã theo dõi bằng `operation_id`. |

Gửi UUID `operation_id` cho thao tác thay đổi. Nếu mất kết nối, tra `operation.status` với cùng UUID trước khi gửi lại. `--connect-timeout` chỉ áp dụng khi mở kênh. Phản hồi tiếp nhận có thể chỉ báo đã xếp hàng. Xác minh hoàn thành qua kết quả hoặc đầu ra thử nghiệm. `--pid PID raw -` đọc JSON từ stdin. Dạng đối số vị trí riêng là `PID -`.

## Kiểm tra cảnh đang chạy

Dùng `inspect` với `area=node` và bộ lọc `query` hoặc `type` để tìm đường dẫn. Truyền `path` và `property` cho `node.set`, `node.tween`, `node.sine`, `node.motion.stop`. Vectơ 3D theo `[x, y, z]`. Chuyển động mới thay chuyển động cũ của cùng thuộc tính. Sóng sin lấy giá trị hiện tại làm tâm, lệnh dừng giữ nguyên giá trị. Kiểm tra bằng `node.inspect`.

| Lệnh | Công dụng |
|---|---|
| `node.set` | `property="scale"`, `value=[1.5,1.5,1.5]` |
| `node.tween` | `property="rotation_degrees"`, `value=[-15,40,0]`, `duration_s=6` |
| `node.sine` | `property="position"`, `amplitude=[0,0.2,0]`, `period_s=4` |
| `node.motion.stop` | `property="position"` |

Trong địa điểm 3D hỗ trợ, F7 bật camera tự do. Dùng chuột để nhìn và WASD để bay. Space/Ctrl lên xuống, Shift tăng tốc, Alt thả con trỏ. F7 hoặc Esc phục hồi góc nhìn cũ.

## Đo nhiều phương án trong một tiến trình

Khi có `perf_overlay`, đặt lại mẫu bằng `perf.configure` rồi đọc với `perf.read`. Để thử thiết lập màn hình tạm, tắt `persist`, lấy `restore_id` từ `settings.apply` và dùng `settings.restore` sau khi đo. Giữ cùng seed, đường đi, đồ họa cơ sở, thời gian làm nóng và thời lượng lấy mẫu. Dùng tiến trình riêng để đo khởi động lạnh. Với các bộ kiểm thử đầy đủ trên Windows, dùng hướng dẫn hostserver của môi trường phát triển.

```powershell
$gamePid = 12345
py -3 -B DebugClient/dev_control.py --pid $gamePid --connect-timeout 45 status
@{ provider = 'perf_overlay'; command = 'perf.configure'; enabled = $true; overlay = $false; reset = $true; operation_id = [guid]::NewGuid().ToString() } |
    ConvertTo-Json -Compress | py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
'{"provider":"perf_overlay","command":"perf.read"}' |
    py -3 -B DebugClient/dev_control.py --pid $gamePid raw -
```

Ví dụ, bộ thử chiến đấu Ognishchanin cung cấp `battle.status` và `battle.profile` qua `ognishchanin_game__battle_profile`, có thể lên lịch nhiều phương án trong một tiến trình Godot. So `process_id` và `scene_host_id` trong báo cáo để kiểm tra dùng lại tiến trình và đặt lại cảnh. `result.scheduled` đếm ca đã xếp hàng. Thử nghiệm va chạm đầu tiên có lỗi đánh mở màn nên kết quả chưa dùng được để so sánh.

<a id="repeated-location-preparation-after-editing-textures"></a>

## Làm mới tài nguyên và thay công cụ

Khi tệp texture thay đổi, bộ theo dõi hiển thị nút nạp lại trong hai phút. Bấm nút hoặc nhấn `Ctrl+Shift+R` để áp dụng thay đổi. So `MODS_RELOAD`, thể hiện cảnh và bộ đếm khung. DebugHost có thể sẵn sàng trong lúc cảnh vẫn đang chuẩn bị. `terrain.species.refresh` nhận ID `world` và `species`, đọc lại tài nguyên đã lưu và chỉ thay loài đó. Kiểm tra `updated_sessions` cũng như ID cảnh và địa hình giữ nguyên. Có thể kiểm tra khung thực tế được hiển thị và cửa sổ riêng với bộ đếm Godot.

### Cập nhật địa hình và thực vật trực tiếp

Các lệnh đọc lại tệp đã lưu khi địa điểm đã chơi được. Khi công thức cây hoặc atlas thay đổi, gọi `assets.refresh` trước khi áp dụng lại hồ sơ phân bố. Phản hồi có `elapsed_ms`.

| Lệnh | Tham số và kết quả |
|---|---|
| `terrain.cover.refresh` | Bắt buộc `world`, tùy chọn `species`. Đọc lại phối hợp sinh cảnh và bản đồ đất, nước, vùng loại trừ, gồm cả bãi cát trong kênh lam. Giữ bộ đệm của ô có vị trí giống nhau. Xây lại hồ sơ khi bảng mẫu hoặc quy tắc thay đổi. Trả `updated_sessions`, `refreshed_profiles`, `replaced_cells`. |
| `terrain.material.refresh` | Bắt buộc `world`. Đọc lại kết cấu và tham số vật liệu, gắn lại `rebound_patches` mảng địa hình. Giữ lưới và va chạm. Chủ sở hữu phải gắn lại vật liệu ngoài dùng chung. |
| `terrain.species.refresh` | Bắt buộc `world` và `species`. `model` chọn biến thể một lưới tương thích đang nạp hoặc mẫu cấp atlas, đồng thời giữ bộ đệm vị trí. Trả `updated_sessions`, `refreshed_profiles`, `replaced_cells`, `rebound_groups`. |
| `water.presentation.refresh` | Bắt buộc `location`. Thay các vùng nước và vật liệu, giữ đồng hồ nước. Trả `replaced_bodies` và `water_time`. Vật đỡ nổi và thể tích khô dùng `mod.reload` kèm điểm kiểm tra. |
| `aquatic.placement.refresh` | Bắt buộc `location`. Chuẩn bị rồi thay các cụm thực vật thủy sinh đã đổi. Trả `replaced_patches`, `resident_patches`, `resident_instances`. |
| `graphics3d.presets.refresh` | Tùy chọn `preset`. Đọc và áp dụng tạm cấu hình. Khoảng cách cỏ lấy từ `terrain_base/definitions/grass_bands.json`. Trả `preset` và `effective_terrain_values`. |

```jsonl
{"provider":"terrain_base","command":"terrain.cover.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.material.refresh","world":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"command":"assets.refresh","mod":"temperate_plants_pack","path":"models3d/temperate_plants/cornflower.plant","operation_id":"<UUID>"}
{"provider":"terrain_base","command":"terrain.species.refresh","world":"ognishchanin/wilderness","species":"ognishchanin/wilderness/biome_flowers","model":"temperate_plants/cornflower","operation_id":"<UUID>"}
{"provider":"water3d_base","command":"water.presentation.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"vegetation3d_base__water","command":"aquatic.placement.refresh","location":"ognishchanin/wilderness","operation_id":"<UUID>"}
{"provider":"graphics3d_base","command":"graphics3d.presets.refresh","preset":"graphics3d/high","operation_id":"<UUID>"}
```

Đo lúc vào địa điểm bằng cách rời đi rồi quay lại với `scene.switch` trong cùng tiến trình. Chờ chơi được và kiểm tra khung tiếp tục chạy. Với assembly sở hữu nút cảnh, dùng `mod.reload` và `checkpoint=true`. Kiểm tra `applied`, `elapsed_ms`, rò rỉ và trạng thái sau khôi phục.

Để kiểm tra bờ hoặc đồng cỏ, dùng [công thức góc nhìn có tên](terrain-review.md). Một lệnh `script.run` chờ ổn định, chụp qua `ViewportCapture` và trả số liệu khung hình.

[Đo tuyến hoang dã](wilderness-route.md) dùng cùng PID để đo lúc vào lại, ba mức chất lượng và thời gian khung.

Giữ `ui_base` hoạt động khi thay công cụ hỗ trợ `IToolDraftState`. Chạy `tool.draft.suspend`, nạp lại mod công cụ, rồi gọi `tool.draft.reopen` với `capture_id` nhận được. Mỗi yêu cầu dùng UUID mới. Thư mục tạm `cthangover-tool-drafts` lưu JSON và tệp đính kèm. `tool.draft.capture` chụp cửa sổ mở, `tool.draft.inspect` đọc bản chụp và `tool.draft.restore` áp vào cửa sổ đang có.

```jsonl
{"provider":"ui_base","command":"tool.draft.suspend","path":"<window path>","tool":"vegetation3d_editor","operation_id":"<UUID>"}
{"command":"mod.reload","mod":"vegetation3d_editor","checkpoint":false,"operation_id":"<UUID>"}
{"provider":"ui_base","command":"tool.draft.reopen","capture_id":"<capture_id>","operation_id":"<UUID>"}
```

Kiểm tra `mapping_complete`, `unmapped` và `preview_succeeded`. Yêu cầu đã hoàn thành vẫn có thể trả trường chưa ánh xạ, giá trị gốc và lý do. Mở lại sẽ làm mới bản địa hóa trước khi tạo cửa sổ. Trong kiểm tra trình sửa hoa, assembly của trình sửa và bộ sinh đã đổi còn PID và ID cảnh giữ nguyên. Bản chụp tạm giữ bản nháp. Lưu tài liệu riêng để ghi thay đổi vào mod.

## Chạy C# đáng tin cậy một lần

`script.run` cần `--allow-debug-scripts` trong đối số khởi động và đang có hiệu lực. `--no-development-control` chặn lệnh. Dùng lớp công khai `IDebugRuntimeScript` trong `source` tối đa 32 KiB, có thể khai báo tham chiếu trong `mods` và đặt `timeout_ms` từ 100 đến 30000, mặc định 5000. Phản hồi gồm JSON độc lập, chẩn đoán và trạng thái dỡ assembly. Mã chạy với quyền của game, nên dùng nguồn đáng tin cậy có kiểm tra yêu cầu hủy.

- [Đối số khởi động](launch-arguments.md)
- [Chỉ số bộ nhớ](memory.md)
- [Thiết lập màn hình](display-settings.md)
- [Cấu hình mod](../mods/configs/mod_config.md)
- [Công cụ phát triển](../mods/editor_tools/)

`terrain.cover.sample` nhận `world`, tọa độ địa hình `x`, `z` và `size` tùy chọn (tối đa 100 m), rồi trả về số lượng và các phân vị tỷ lệ cho từng mô hình. `composition` cho phép kiểm tra một cấu hình khác mà không đổi cảnh.

## Tải lại và hủy dữ liệu chưa lưu

Chỉ thực hiện khi có sự đồng ý rõ ràng của con người cho chính yêu cầu này. Tác nhân không được tự bật cờ. Giá trị boolean JSON tùy chọn `destroy_unsaved_data_and_accept_loss` chỉ được đọc từ yêu cầu `mod.reload` hiện tại. Chỉ dùng khi thay thế cảnh đang chơi và không kết hợp với `checkpoint=true`. Bỏ qua hoặc dùng `false` để giữ hành vi từ chối cũ.

Trò chơi đặt lại trạng thái chưa lưu rồi vào lại cảnh logic hoặc điểm vào nếu cảnh đã bị xóa. Các tệp lưu được giữ nguyên. Phản hồi chứa `lost`, còn MCP có thêm `human_consent_warning`. Kiểm tra khả năng điều khiển riêng.

```json
{"command":"mod.reload","mod":"terrain_base","destroy_unsaved_data_and_accept_loss":true,"operation_id":"<UUID>"}
```

## Truyền trạng thái tương thích trong bộ nhớ

Dùng `transfer_live_state: true` với `mod.reload`, không dùng điểm kiểm tra hoặc cờ hủy. Mỗi mod cần khai báo một lần khóa phiên bản `Cthangover.LiveSceneTransfer` trong `AssemblyMetadata`, giống nhau ở hai bản. Phiên bản không tương thích giữ nguyên cảnh.

Lõi truyền tối đa 128 MiB JSON mà không ghi tệp. Chủ sở hữu dùng `IModSaveable` và `ModLiveSceneTransfer.IsTransferring` để lưu trạng thái máy quay hay địa hình nếu cần. Phản hồi có `transferred_state_owners`.

```json
{"command":"mod.reload","mod":"my_state_provider","transfer_live_state":true,"operation_id":"<UUID>"}
```

Trong khu Wilderness của Ognishchanin, dùng `mod: "ognishchanin_game"` khi máy quay quỹ đạo đang hoạt động. Trò chơi giữ góc, độ thu phóng và thiết lập ống kính, kiểm tra chữ ký dữ liệu địa hình và chuẩn bị góc nhìn sau màn hình tải. Thoát chế độ bay tự do hoặc chụp ảnh và chờ khu vực sẵn sàng điều khiển.
