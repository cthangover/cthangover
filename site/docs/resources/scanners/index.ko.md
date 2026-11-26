# 스캐너 — `IModScanner`

스캐너는 소스 루트를 확인한 후 모드 후보 항목을 나열합니다. `IModScanner`는 진단에 쓰이는 `Name`과 사용 가능 여부를 확인하는 `IsCanProvide(url)`을 제공하는 `IModDiscoveryProvider`를 확장합니다.

```csharp
public interface IModScanner : IModDiscoveryProvider
{
    IEnumerable<ModSourceRoot> GetRoots();
    IEnumerable<DiscoveredModEntry> Discover(string rootUrl);
}
```

`ModSourceRoot`에는 `Url`과 `Priority`가 들어 있습니다. `DiscoveredModEntry`의 `Url`은 로더에 전달되며 `EntryName`은 진단과 대체 ID 결정에 사용됩니다.

## 내장 스캐너

| 스캐너 | 런타임 루트 | 우선순위 |
|---|---|---|
| `UserDataModScanner` | `user://mods/`의 절대 경로 | 0 |
| `GameDirModScanner` | 프로젝트 또는 내보낸 게임 옆의 `mods/`, 그리고 존재하는 경우 `mods_private/` | 1 |

런타임에서 테스트 실행 컨텍스트가 있거나 `--test-fixtures`로 시작한 경우, `GameDirModScanner`는 존재하는 `tests/fixtures/mods/`도 우선순위 1로 추가합니다.

Godot 밖에서 게임 디렉터리 스캐너는 우선순위 0의 상대 경로를 반환합니다. 사용자 디렉터리 스캐너는 `user://mods/`를 그대로 반환합니다. 사용 가능 여부를 확인하려면 실제 디렉터리가 있어야 합니다.

## 실행 시점

`ModBootPipeline.PreparePaths`는 Godot 스레드에서 등록된 모든 스캐너의 루트를 수집합니다. 그다음 `DiscoverAndCompile`이 `IsCanProvide`를 확인한 후 사용 가능한 루트를 제공한 스캐너의 `Discover`를 호출합니다. 디렉터리 스캐너는 바로 아래 항목을 나열합니다. 검색 과정은 숨겨진 항목을 건너뛰고 나머지 URL을 [로더 레지스트리](../discovery-registry/)에 전달합니다. 부팅 없이 현재 사용 가능한 루트를 조회하려면 `ModRoots.ResolveModsRoots()`를 사용하세요.
