# Nhạc và danh sách phát

Đặt bản `.ogg` (Vorbis) hoặc `.wav` trong `music/` của mod. ID là đường dẫn tính từ `music/` bỏ phần mở rộng. Ví dụ `music/tavern/theme.ogg` có ID `tavern/theme`.

## Tệp danh sách phát

Thêm JSON trong `music/playlists/`. Đặt `Scene` thành ID cảnh logic hoặc `default` cho danh sách dự phòng. Ghi ID bản nhạc vào `MusicNames` theo từng `MusicType`. Ví dụ là một phần danh sách mặc định của `music_pack`.

```json
{
  "Scene": "default",
  "Musics": [
    { "MusicType": "Ambient", "MusicNames": ["Abyssal Void", "Airborne Melody"] },
    { "MusicType": "Combat", "MusicNames": ["Aura of Decay", "Circuit Dreams II"] }
  ]
}
```

`PlaylistFactory.CreatePlaylist(sceneName)` dùng danh sách của cảnh nếu có bản nhạc. Nếu trống thì dùng `default`. Trong cảnh đã chọn, danh sách không rỗng đọc sau cùng cho một `MusicType` thay danh sách trước đó. Xem [Định dạng danh sách phát](playlists/).

Cảnh thông thường dùng `Ambient`. Tuyến cảnh có thể chọn loại khác qua `SceneRouteRegistry`. `turn_battle_base` đăng ký `Battle` với `Combat`. Khi khởi tạo danh sách khác, trình phát đặt lại kiểu `Force` trước đó thành `Ambient`. Trình phát chọn ngẫu nhiên và tránh lặp ngay nếu có bài khác.

## Lệnh kịch bản

`music <id>` phát một bài nhạc nền và giữ lựa chọn danh sách của cảnh. `music_pause` tạm dừng, `music_play` tiếp tục. Ví dụ dùng bài từ `music_pack`.

```scenario
music "Abyssal Void"
music_pause
music_play
```

`defaultAmbient` của cảnh đặt âm thanh lặp riêng từ `sounds/`. Ví dụ `"defaultAmbient": "locations/wind"` dùng `AudioService.PlayAmbient`. Nhạc được chọn theo tên và tuyến cảnh.

## API trình phát nhạc `MusicPlayerBehaviour`

`Cthangover.Mods.Audio.MusicPlayerBehaviour`

| Thành viên | Hành vi |
| --- | --- |
| `IsCanAutoPlay` | Cho phép tự chọn bài và phát khi đổi cảnh. |
| `EnabledAutoPlay()` | Bật tự phát, dừng bài đang phát rồi phát lại bài gần nhất từ đầu nếu có. |
| `DisabledAutoPlay()` | Lưu vị trí hiện tại, tắt tự phát và dừng bài. |
| `UpdateMusicType(scene)` | Cập nhật danh sách và nhóm theo tên cảnh hoặc `GodotSceneType`. |
| `PlayMusic(name[, stream][, isLooped])` | Phát theo tên hoặc từ `AudioStream` được truyền vào. Hiện chưa dùng `isLooped`. |
| `PauseMusic()` / `StopMusic()` | Tạm dừng hoặc dừng bài hiện tại. Dùng `PlayMusic()` để phát luồng đã giữ. |
| `FadeMusic()` | Chờ 1 giây, giảm âm lượng trong 6 giây rồi dừng và khôi phục âm lượng. |
| `NextSound()` | Chọn bài khác từ nhóm đang phát. |

Khi hết trận, trình phát cố khôi phục bài nhạc nền đã lưu. Nếu vị trí đã lưu hơn 0,5 giây và `OggPacketParser` cắt được luồng Ogg, bài phát từ vị trí tương ứng. Nếu không cắt được, bài phát từ đầu.
