# 화면 설정

`GameConfig`는 `config/game_config.json`에서 설치 기본값을 읽습니다. `SettingsData`는 `user://settings.json`에서 장치 프로필을 불러옵니다. 프로필이 없거나 형식이 잘못되면 기본값을 사용합니다. 저장할 때는 임시 파일을 완전히 기록한 뒤 프로필을 교체합니다.

| 설정 | 효과 |
|---|---|
| `WindowMode`, `CurrentScreen`, `ResolutionWidth`, `ResolutionHeight` | 창 모드와 모니터를 선택합니다. 너비와 높이는 창 모드에 적용됩니다 |
| `VsyncEnabled`, `MaxFps` | 수직 동기화와 프레임 제한을 지정합니다. `MaxFps = 0`이면 제한이 없습니다 |
| `RenderScale3D` | `Viewport.Scaling3DScale`을 덮어씁니다. 값이 없거나 `null`이면 프로젝트의 `rendering/scaling_3d/scale`을 사용합니다 |

`DisplaySettingsService.Apply`는 3D 스케일을 포함한 전체 프로필을 적용합니다. 스케일은 내부 3D 렌더링 해상도를 바꾸며 성능이 낮은 장치에서 GPU 부하를 줄일 수 있습니다. Godot은 이 값을 뷰포트의 3D 렌더링에 적용합니다. 창 크기와 2D UI 배치에는 각각 별도 설정이 있습니다.

## 실행 중 설정 확인 및 변경

`settings.read`는 현재 프로세스의 실제 값을 `effective`로, 사용자 프로필의 값을 `profile`로 반환합니다. `settings.apply`는 `preset: "low_power"`와 `values` 중 하나 또는 둘 다 받습니다. `values`에 지정한 필드는 프리셋의 해당 필드를 덮어씁니다.

| `values` 필드 | 허용 값 |
|---|---|
| `max_fps` | 0부터 1000까지의 정수 |
| `vsync_enabled` | 불리언 |
| `render_scale_3d` | 0.25부터 1.0까지의 숫자 |

`low_power` 프리셋은 프레임 속도를 30 FPS, 3D 스케일을 0.75로 제한합니다. 기존 제한이 더 낮으면 그 값을 유지합니다. 기본적으로 실행 중인 값만 변경합니다. `persist: true`를 보내면 프로필에도 저장합니다. 응답의 `restore_id`를 `settings.restore`에 넘기면 변경을 되돌릴 수 있습니다. 헤드리스 모드에서는 수직 동기화를 사용할 수 없습니다.

```json
{"command":"settings.apply","values":{"max_fps":30,"render_scale_3d":0.75}}
```
