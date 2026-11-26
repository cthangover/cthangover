# 모드 설정 — mod_config.json

`ModConfig`는 실행 중 `res://config/mod_config.json`을 읽습니다. 어셈블리 재사용, 진단, 카탈로그 소스와 리소스 검색을 설정합니다.

## 설정 예제

```json
{
  "use_assembly_cache": true,
  "development_control": false,
  "development_discovery": null,
  "catalog_ignore_patterns": [".*", "bin", "obj"],
  "catalog_urls": [],
  "catalog_token_files": {},
  "run_mod_tests": false,
  "mod_test_exclude": [],
  "texture_extensions": [".png", ".jpg", ".jpeg"],
  "shader_extensions": [".gdshader", ".gdshaderinclude"],
  "texture_groups": ["ui", "backgrounds", "avatars", "icons", "items", "cards", "effects", "skills"],
  "cache": {
    "root": "user://mod_cache/",
    "max_sizes": {
      "avatars": 64, "backgrounds": 64, "items": 64, "ui/icons": 64,
      "ui": 64, "music": 64, "sounds": 64, "effects": 64,
      "actions": 128, "characters": 128, "recipes": 128
    }
  }
}
```

## 컴파일, 진단과 테스트

| 필드 | 의미 |
| --- | --- |
| `use_assembly_cache` | 일치하는 컴파일 어셈블리를 다음 실행에서 재사용합니다. 기본값은 `true`입니다. `false`여도 현재 프로세스가 이미 로드한 결과는 재사용할 수 있습니다. |
| `development_control` | 같은 사용자용 로컬 DebugHost를 켭니다. 명령줄 재정의는 [실행 인자](/docs/core/launch-arguments)를 참조하세요. |
| `development_discovery` | 검색 문서 경로입니다. `user://` 또는 `res://`를 사용하세요. 값이 없거나 비어 있으면 게시하지 않습니다. 비어 있지 않은 잘못된 경로는 `res://dev_host.json`을 사용합니다. 실행 중인 설치에서 쓰기 가능해야 합니다. [DebugHost](/docs/core/debug-host)를 참조하세요. |
| `run_mod_tests` | 설정에서 모드 단위 테스트를 켭니다. 기본값은 `false`입니다. `--run-tests`로 이번 실행에 켤 수 있습니다. |
| `mod_test_exclude` | 단위 테스트 실행에서 제외할 모드 ID입니다. |

## 카탈로그 소스

| 필드 | 의미 |
| --- | --- |
| `catalog_ignore_patterns` | `install_sha256` 계산 시 경로 구성 요소에 적용하는 패턴입니다. 코드 기본값은 점으로 시작하는 항목(`.*`)을 제외합니다. 배포 파일은 `bin`, `obj`도 제외합니다. |
| `catalog_urls` | JSON 카탈로그 URL입니다. 모드 ID별로 병합하며 가장 높은 버전의 메타데이터와 합쳐진 다운로드 항목을 사용합니다. |
| `catalog_token_files` | 정확한 카탈로그 URL을 토큰 파일 경로에 연결합니다. [비공개 카탈로그 소스](../catalog/)를 참조하세요. |

소스 목록을 처음 저장하면 모드 관리자가 `user://catalog_servers.json`을 만듭니다. 이후에는 빈 목록을 저장한 경우를 포함해 활성 URL과 토큰 경로를 이 프로필에서 읽습니다.

## 리소스와 캐시

| 필드 | 의미 |
| --- | --- |
| `texture_extensions` | 텍스처로 처리할 파일 확장자입니다. |
| `texture_groups` | `TextureResolver`가 살피는 모드 최상위 디렉터리입니다. 배포 목록의 `cards` 자리에는 코드 기본값에서 `characters`가 있습니다. |
| `shader_extensions` | 셰이더와 포함 파일의 확장자입니다. |
| `audio_extensions` | JSON 속성은 있으며 현재 `ModConfig.Load`는 코드의 `.ogg`, `.wav` 순서를 유지합니다. |
| `cache.root` | 추출한 셰이더, 카탈로그 아이콘 등의 디스크 캐시 경로입니다. 어셈블리 캐시에는 별도 경로가 있습니다. |
| `cache.max_sizes` | 팩터리별 LRU 캐시 항목 수입니다. 값이 없거나 음수이면 팩터리 기본값을 사용합니다. 코드의 기본 매핑은 비어 있으며 예제는 배포 덮어쓰기 값입니다. |

`TextureResolver`는 폴더와 아카이브 등 모드 공급자가 제공하는 파일을 사용합니다. 팩터리는 각자 캐시로 이 파일을 로드합니다. [리소스 공급자](/docs/resources/providers/)를 참조하세요.
