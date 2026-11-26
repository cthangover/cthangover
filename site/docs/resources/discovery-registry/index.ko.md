# 검색 레지스트리 — `ModDiscoveryRegistry`

레지스트리는 리플렉션으로 `IModScanner`와 `IModLoader`의 구체 구현을 찾습니다. `Initialize()`는 초기화할 때 사용할 수 있는 어셈블리를 검색하며 여러 번 호출할 수 있습니다. 나중에 로드된 어셈블리의 구현은 `RegisterAssembly(assembly)`로 등록하고 언로드할 때 `UnregisterAssembly(assembly)`로 제거합니다.

| API | 동작 |
| --- | --- |
| `Scanners`, `Loaders` | 등록 순서대로 스레드 안전한 스냅샷을 반환합니다 |
| `FindScanner(url)`, `FindLoader(url)` | 해당 스냅샷을 등록 역순으로 훑습니다. `IsCanProvide`가 URL을 받아들이는 첫 전략을 반환하며 없으면 `null`을 반환합니다 |
| `RegisterAssembly(assembly)` | 지정한 어셈블리 안의 스캐너와 로더를 찾습니다 |
| `UnregisterAssembly(assembly)` | 해당 어셈블리가 소유하는 전략을 제거합니다 |

## 부팅 중 조회

`ModBootPipeline.PreparePaths`는 각 스캐너의 루트를 수집하고 해당 루트를 제공한 스캐너의 참조를 보관합니다. 부팅 시 루트마다 해당 스캐너를 실행하고 각 항목에 대해 `FindLoader`를 호출합니다. 나중에 등록된 전략은 이후 조회에서 사용됩니다. 부팅에 사용할 루트 목록은 경로 준비 단계에서 확정됩니다.

로더 순서는 항목 하나를 여는 방식을 정합니다. 소스의 우선순위와 버전은 같은 ID를 가진 후보 중 어떤 것을 사용할지 정합니다. 선택 규칙은 [리소스](/docs/resources/)를 참조하세요.
