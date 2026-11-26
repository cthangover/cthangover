# Danh sách phát JSON

Tham khảo định dạng cấu hình danh sách phát nhạc.

## Lược đồ đầy đủ

```jsonc
{
  "Scene": "scene_name",                // Scene name this playlist targets ("default" = fallback for any scene)
  "Musics": [
    {
      "MusicType": "Force | Combat | Ambient",  // Category: Ambient (explore), Combat (battle), Force (transient)
      "MusicNames": ["track1", "track2", "..."]   // Track IDs relative to music/ without extensions
    }
  ]
}
```

Hệ thống chọn ngẫu nhiên bài tiếp theo. Mã điều khiển hiệu ứng mờ dần. Danh sách không có tùy chọn phát ngẫu nhiên riêng.

## Các trường

| Trường | Kiểu | Mô tả |
| --- | --- | --- |
| `Scene` | `string` | Tên cảnh áp dụng. Dùng `"default"` khi cảnh không có danh sách chứa bài. |
| `MusicType` | `string` | `Ambient` là khám phá, `Combat` là chiến đấu, `Force` là cưỡng bức phát tạm thời. Tuyến cảnh chọn loại nhạc. `turn_battle_base` đăng ký tuyến chiến đấu. Cảnh thường dùng `Ambient`. |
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
  "name": "town_tavern"    // Scene ID — playlists with "Scene": "town_tavern" apply here
}
```

`defaultAmbient` phát lặp âm thanh môi trường bằng `AudioService.PlayAmbient`.

Lệnh `music <id>` phát một bài cụ thể.

## Cách đổi danh sách

1. Khi vào cảnh, `PlaylistFactory.CreatePlaylist(sceneName)` chọn danh sách của cảnh hoặc `"default"`. Cảnh thường bắt đầu với `Ambient`.
2. `SceneRouteRegistry` xác định loại nhạc. `turn_battle_base` đăng ký tuyến `Battle` với `Combat`. Khi quay lại cảnh dùng `Ambient`.
3. Đổi cảnh sẽ đổi danh sách, mã điều khiển hiệu ứng mờ dần.
4. Với cùng cảnh và `MusicType`, danh sách không rỗng cuối cùng mà `PlaylistFactory` đọc sẽ thay danh sách trước đó.

Bản nhạc được chọn ngẫu nhiên từ nhóm đang phát.

Loại nhạc gồm `Force`, `Combat`, `Ambient`. Bus trong `MixerType` là `Sounds`, `Musics`, `Ambient`. Nhạc phát qua `Musics`.
