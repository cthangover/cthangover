# 리소스와 확장 가능한 모드 기반

커널은 모드 검색과 파일 접근을 분리합니다. 스캐너가 소스에서 항목을 찾고, 로더가 항목을 열며, 공급자가 나머지 커널에 파일을 제공합니다.

```text
ModBootPipeline → IModScanner → IModLoader → IModFileProvider → ModRegistry
```

| 계층 | 인터페이스 | 커널 내장 구현 |
|---|---|---|
| [스캐너](scanners/) | `IModScanner` | 사용자 디렉터리와 게임 디렉터리 |
| [로더](loaders/) | `IModLoader` | 디렉터리, ZIP 및 7z |
| [공급자](providers/) | `IModFileProvider` | 디렉터리와 아카이브 접근 및 하위 디렉터리 보기 |
| [검색 레지스트리](discovery-registry/) | `ModDiscoveryRegistry` | 등록 및 전략 조회 |

## 우선순위 결정

`ModDiscoveryRegistry.FindLoader`는 조건에 맞는 로더 중 마지막으로 등록한 것을 먼저 시도합니다. 이 순서에 따라 항목을 여는 방법이 결정됩니다. ID가 같은 항목이 둘 이상이면 소스의 우선순위를 비교합니다. 숫자가 작은 쪽이 우선하며, 같은 우선순위에서는 최신 버전을 선택합니다. 버전도 같으면 먼저 찾은 항목을 유지합니다.

검색 과정에서 각 항목의 `manifest.json`을 읽을 수 있는지 확인합니다. 유효한 매니페스트에서 `id`가 빠진 경우 항목 이름에서 ID를 얻을 수 있습니다. 잘못된 매니페스트와 건너뛰거나 교체한 후보는 `MODS_REGISTRY` 로그에서 확인할 수 있습니다.
