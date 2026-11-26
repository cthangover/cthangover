# Danh sách phát JSON

Tham khảo định dạng cấu hình danh sách phát nhạc.

## Lược đồ đầy đủ

```jsonc
{
  "Scene": "scene_name",                // Scene name this playlist targets ("default" = fallback for any scene)
  "Musics": [
    {
      "MusicType": "Ambient",  // Category: Ambient (explore), Combat (battle)
      "MusicNames": ["track1", "track2"]   // Track IDs relative to music/ without extensions
    }
  ]
}
```

Khi cần bản nhạc mới, trình phát chọn ngẫu nhiên và tránh lặp lại bài vừa phát nếu còn bài khác. Danh sách không có tùy chọn phát ngẫu nhiên hay giảm âm lượng dần.

## Các trường

| Trường | Kiểu | Mô tả |
| --- | --- | --- |
| `Scene` | `string` | Tên cảnh áp dụng. Dùng `"default"` khi cảnh không có danh sách chứa bài. |
| `MusicType` | `string` | Cảnh thường dùng `Ambient`. Tuyến `Battle` của `turn_battle_base` dùng `Combat`. Kiểu liệt kê còn có `Force`. Các tuyến có sẵn chọn `Ambient` hoặc `Combat`. |
| `MusicNames` | `string[]` | ID bài nhạc tương đối với `music/`, bỏ phần mở rộng. Bộ nạp hỗ trợ `.ogg` và `.wav`. |

## Ví dụ danh sách mặc định

```jsonc
{
  "Scene": "default",               // Scene name; "default" is the fallback playlist
  "Musics": [
    {
      "MusicType": "Ambient",       // Exploration music
      "MusicNames": [
        "Abyssal Void", "Airborne Melody", "Binary Prelude",
        "Cinders of Dawn", "Melancholic Journey",
        "Nebula Pulse Echoes", "Quantum Archive", "Twilight Interlude"
      ]
    },
    {
      "MusicType": "Combat",        // Battle music — auto-switched by engine
      "MusicNames": [
        "Aura of Decay", "Circuit Dreams II", "Crimson Echoes",
        "Crimson Horizon", "Glass Symphony", "Hex Doom Cart",
        "Iron Resonance", "Iron Resonance II", "Luminous Twilight",
        "Rusty Frequencies", "Skull Resonance", "Venom's Embrace",
        "Empty Save Room"
      ]
    }
  ]
}
```

## Nhiều nhóm trong một tệp

Một tệp có thể định nghĩa nhiều nhóm `MusicType`.

```jsonc
// music/playlists/tavern.json — applies to the scene named "tavern"
{
  "Scene": "tavern",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Tavern_Day", "Tavern_Night"] },
    { "MusicType": "Combat", "MusicNames": ["Tavern_Fight_01", "Tavern_Fight_02"] }
  ]
}
```

## Tích hợp với cảnh

Khi vào cảnh, `PlaylistFactory.CreatePlaylist(sceneName)` chọn danh sách có `Scene` trùng hoặc dùng `"default"`.

```jsonc
{
  "name": "tavern"    // Scene ID — playlists with "Scene": "tavern" apply here
}
```

`defaultAmbient` phát lặp âm thanh môi trường bằng `AudioService.PlayAmbient`.

Lệnh `music <id>` phát một bài cụ thể.

## Cách đổi danh sách

1. `PlaylistFactory.CreatePlaylist(sceneName)` tìm nhạc cho cảnh. Nếu không tìm thấy bài nào, hàm dùng `"default"`. Tuyến tùy chỉnh có thể đặt tên dùng để tra cứu qua `musicScene`.
2. `SceneRouteRegistry` xác định loại nhạc. `turn_battle_base` đăng ký tuyến `Battle` với `Combat`. Khi quay lại cảnh dùng `Ambient`.
3. Nếu danh sách mới vẫn có bản nhạc hiện tại trong cùng nhóm, trình phát tiếp tục phát. Khi trận đấu kết thúc, trình phát cố khôi phục bản nhạc nền đã lưu.
4. Với cùng cảnh và `MusicType`, danh sách không rỗng cuối cùng mà `PlaylistFactory` đọc sẽ thay danh sách trước đó.

Bản nhạc được chọn ngẫu nhiên từ nhóm đang phát.

Loại nhạc gồm `Force`, `Combat`, `Ambient`. Bus trong `MixerType` là `Sounds`, `Musics`, `Ambient`. Nhạc phát qua `Musics`.
