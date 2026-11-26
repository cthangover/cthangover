# Hiệu ứng âm thanh

Âm thanh phát một lần ở dạng `.ogg` hoặc `.wav` được xếp theo nhóm và gọi bằng lệnh `sound`.

## Cấu trúc thư mục

```filestree
sounds/
├── battle/           # combat sounds
│   ├── hit.ogg
│   ├── damage.ogg
│   └── stun.ogg
├── locations/        # ambient location sounds
│   ├── door_open.ogg
│   └── fire_crackle.ogg
├── ui/               # interface feedback
│   ├── click.ogg
│   ├── hover.ogg
│   └── notification.ogg
└── record_scratch.ogg
```

## Định dạng tệp

- Bộ nạp thử và giải mã `.ogg` (Vorbis), rồi đến `.wav`. `ModConfig.Load` hiện giữ thứ tự mặc định trong mã khi đọc `config/mod_config.json`.
- Hiệu ứng một lần nên dài khoảng 0,1 đến 5 giây.
- ID là đường dẫn tương đối với `sounds/`, bỏ phần mở rộng. Ví dụ `sounds/ui/click.ogg` → `ui/click`.

## Ví dụ từ `cthangover_game/sounds/`

```filestree
sounds/
├── record_scratch.ogg         # comedic timing effect
├── locations/
│   └── prolog/
│       ├── police.ogg
│       └── police_go_on.ogg
└── ui/
    ├── button.ogg
    ├── click.ogg
    └── new_character.ogg
```

## Ví dụ từ `card_battle/sounds/`

```filestree
sounds/
└── battle/
    ├── card_pick_1.ogg
    ├── card_pick_2.ogg
    ├── card_pick_3.ogg
    ├── card_pick_4.ogg
    ├── card_drop_1.ogg
    ├── card_physics_damage.ogg
    └── card_stun_electro.ogg
```

## Dùng trong kịch bản

```scenario
sound ui/click
text "- ..." key=dialogue_line
sound locations/prolog/police
delay 0.5
sound ui/new_character
```

- `sound` phát qua `SoundType.UI` và kịch bản tiếp tục ngay. Lệnh `sound` tiếp theo thay âm đang phát trên cùng bộ phát.
- Có thể phát đồng thời âm thanh thuộc các loại khác nhau.
- Mỗi loại âm thanh có một bộ phát. Âm mới cùng loại thay âm đang phát.

## Gọi từ C#

`AudioService` trong `audio_base` triển khai `Cthangover.Core.Audio.IAudioService`.

```csharp
var audio = GetNodeOrNull<AudioService>("/root/AudioService");

// Exact id
audio.PlaySound("ui/click", SoundType.UI);

// With random variations: picks "battle/card_pick_1" .. "battle/card_pick_4"
audio.PlaySound("battle/card_pick", 4, SoundType.CardAction);
```

`SoundType` chọn bộ phát. `CardEffect` mới ngắt hiệu ứng trước đó, còn `UI` phát riêng. Các loại gồm `Timed`, `Background`, `Foreground`, `UI`, `Notification`, `CardEffect`, `CardAction`.

### API bổ sung

- `IsMusicPlaying()` báo bộ phát nhạc riêng có đang phát hay không để UI có thể hiển thị trạng thái.
- `LinearToDb(float linear)` đổi biên độ 0–1 sang decibel qua `20 * log10(linear)`, với mức sàn −80 dB.
- `MixerType` phân biệt các bus `Sounds`, `Musics` và `Ambient`. Điều chỉnh bằng `SetVolume(MixerType, float)` và `SetEnabled(MixerType, bool)`.

## Thêm âm thanh

1. Đặt `.ogg` hoặc `.wav` vào `sounds/{category}/`.
2. Gọi `sound category/filename` trong kịch bản, bỏ đuôi tệp.
3. Hệ thống tìm âm thanh khi nạp mod.

## Nhóm âm thanh

Có thể sắp xếp các thư mục con theo nhu cầu.

| Nhóm | Công dụng |
| --- | --- |
| `battle/` | Đòn đánh, đỡ, choáng và chết |
| `locations/` | Cửa, nước, gió và lửa |
| `ui/` | Nhấp, rê chuột và thông báo |
| `music/` | Bản nhạc đặt trong `music/` |

Đặt nhạc trong `music/` và điều khiển bằng `music`, `music_play`, `music_pause`. Để lặp âm thanh địa điểm từ `sounds/`, đặt `defaultAmbient` trong JSON của cảnh. Xem [Nhạc và danh sách phát](../musics/).
