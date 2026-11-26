# 설치 기본값 — game_config.json

`GameConfig`는 `res://config/game_config.json`을 읽어 `SettingsData`에 오디오, 언어, 화면 초기값을 제공합니다. 메뉴에서 바꾼 값은 `user://settings.json`에 저장됩니다. 로거는 설치 설정을 직접 읽습니다.

## 설정 예제

```json
{
  "audio": {
    "sounds_enabled": true,
    "musics_enabled": true,
    "ambient_enabled": true,
    "sounds_volume": 100,
    "musics_volume": 15,
    "ambient_volume": 100
  },
  "language": "en-en",
  "display": {
    "window_mode": 3,
    "resolution_width": 2560,
    "resolution_height": 1440,
    "current_screen": 0,
    "vsync_enabled": false,
    "max_fps": 0
  },
  "logging": {
    "enabled": true,
    "console_enabled": true,
    "minimum_level": "Debug",
    "max_file_size_mb": 10,
    "max_files": 3
  }
}
```

## 오디오

| 필드 | 의미 |
| --- | --- |
| `sounds_enabled`, `musics_enabled`, `ambient_enabled` | 효과음, 음악, 반복 환경음의 스위치입니다. |
| `sounds_volume`, `musics_volume`, `ambient_volume` | 각 채널의 0~100 정수 볼륨입니다. 배포 파일은 100, 15, 100이고 코드 기본값은 100, 5, 5입니다. |

## 언어

`language`는 언어 코드입니다. 배포 값은 `en-en`입니다. 기본 하위 태그를 쓰므로 `en-en`과 `en`은 같은 언어입니다. 활성 컬렉션의 `settings.language`가 저장된 언어보다 우선합니다. 지원하지 않는 코드는 `ru`를 사용합니다.

## 디스플레이

| 필드 | 의미 |
| --- | --- |
| `window_mode` | Godot 창 모드입니다. `0` 창 모드, `1` 최소화, `2` 최대화, `3` 전체 화면, `4` 독점 전체 화면입니다. |
| `resolution_width`, `resolution_height` | 창 크기를 픽셀로 지정합니다. 배포 값은 2560×1440, 코드 기본값은 1920×1080입니다. 전체 화면은 모니터 해상도를 사용합니다. |
| `current_screen` | 0부터 시작하는 모니터 번호입니다. |
| `vsync_enabled` | 수직 동기화입니다. |
| `max_fps` | 초당 프레임 제한입니다. `0`은 제한 없음입니다. |

기본 뷰포트는 1920×1024이며 `canvas_items` 스트레치를 씁니다. 사용자 프로필에서 `RenderScale3D`를 덮어쓸 수 있습니다. [디스플레이 설정](/docs/core/display-settings)을 참조하세요.

## 로그

| 필드 | 의미 |
| --- | --- |
| `enabled` | 로그를 켭니다. 실행 컨텍스트를 지정한 테스트에는 별도 로그가 유지됩니다. |
| `console_enabled` | 콘솔 출력을 추가합니다. |
| `minimum_level` | 최소 수준으로 `Debug`, `Message`, `Warning`, `Error`를 쓸 수 있습니다. 잘못된 값은 `Debug`로 처리합니다. |
| `enabled_categories` | 로거가 목록을 읽습니다. 현재 범주 필터링은 꺼져 있습니다. 배포 파일에는 예전 `LOG_` 이름이 들어 있습니다. |
| `max_file_size_mb`, `max_files` | 파일 하나의 최대 크기(MiB)와 현재 파일을 포함해 출력 대상별로 보관할 파일 수입니다. 기본값은 10과 3이며 각각 최소 1입니다. |

## 로그 파일과 범주

기본 로그는 `user://logs/cthangover.log`입니다. 오류는 `user://logs/cthangover_errors.log`에도 복사됩니다. 일반 실행에서 `--log-file=<path>`로 기본 경로를 바꿀 수 있습니다. 테스트 러너는 격리 실행에 별도 경로를 제공합니다.

범주는 `GameLogger.Log`에 전달하는 문자열입니다. 예를 들어 `CONFIG`는 설정, `MODS_COMPILE`은 컴파일, `MODS_REGISTRY`는 모드 등록, `LANG`은 현지화, `SCENE`은 장면 이동, `BATTLE`은 전투, `SAVE`는 저장 및 불러오기입니다.
