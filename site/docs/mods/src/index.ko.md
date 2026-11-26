# 모드의 C# 소스 코드

Cthangover는 Roslyn으로 모드의 C# 코드를 런타임에 컴파일합니다. 컬렉션에 게임 기능, UI, 전투 코어와 시나리오 명령을 추가할 수 있습니다. 데이터와 리소스만 담은 모드도 만들 수 있습니다.

## 최소 C# 모드

모드에 `src/ExampleMod.cs`를 만들고 다음 `manifest.json`을 사용합니다. `sources`의 `src/**/*.cs`는 `src` 아래의 파일을 포함합니다. 다른 모드의 API에는 `depends`, 모드가 포함한 관리형 DLL에는 `references`를 지정합니다.

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "sources": ["src/ExampleMod.cs"]
}
```

```csharp
using Cthangover.Core.Mods;
using Cthangover.Core.Utils;

public sealed class ExampleMod : IModInitializer
{
    public void OnModLoaded(string modId) { }

    public void OnModResourcesReady()
    {
        GameLogger.Log("EXAMPLE_MOD", "Resources ready", LogLevel.Message);
    }
}
```

`OnModLoaded(modId)`는 컬렉션의 다른 모드를 포함해 모드가 로드됐음을 알립니다. 모든 리소스가 필요한 작업은 `OnModResourcesReady()`를 사용합니다. 리소스나 구독을 유지하는 모드는 통합 가이드의 언로드 처리를 구현합니다.

## 컴파일과 등록

로더가 소스를 모아 참조를 해석하고 Roslyn으로 컴파일한 뒤 어셈블리를 로드합니다. `ModAssemblyLoader.RegisterAssembly`는 `AssemblyConsumerRegistry`를 통해 전달합니다. 코어와 설치된 모드 모두 등록 처리기를 제공할 수 있습니다. 다음은 자주 쓰는 형식입니다.

| 계약 | 추가하는 기능 |
|---|---|
| `IScenarioAction`, `IScenarioCommandStrategy` | 시나리오 `action` 또는 별도의 DSL 명령입니다. |
| `[SceneEvent]` | `IExecutableEvent`를 구현하는 씬 이벤트를 등록합니다. |
| `IModInitializer`, `IModSaveable`, `IModSettings` | 모드 로드 콜백, 저장 데이터, 설정입니다. |
| `IToolProvider`, `IToolBoxButton` | 도구 창 또는 게임 도구 모음 버튼입니다. |
| `IModAssetResolver`, `ISectionParser`, `IPropertyResolver` | 모드 리소스 해석기 또는 TSCN 로더의 구성 요소입니다. |
| `IItemAction`, `IBattleCore` | 관련 엔진 모드가 있을 때 아이템 사용 처리나 턴제 전투 코어를 추가합니다. |

예를 들어 `mods/card_battle/src/CardBattleCore.cs`는 `IBattleCore.Id`로 `card_battle`을 제공하고 `turn_battle_base`의 `BattleCoreConsumer`가 등록합니다. 모드 자체 레지스트리는 `ModTypeConsumer<T>`로 이미 로드된 어셈블리와 언로드 알림을 받을 수 있습니다.

## Godot 씬 스크립트

`ScriptTypeRegistry`는 `.tscn` 스크립트 경로를 등록된 어셈블리 안의 구체적인 `Godot.Node` 하위 클래스에 연결합니다. 파일명과 클래스명을 맞춥니다. 모드 순서에 따라 대소문자를 구분하지 않는 정규화 경로를 검색하며 클래스명으로도 찾을 수 있습니다. 시작과 다시 로드할 때 어셈블리와 소스에서 매핑을 등록합니다.

`Godot.SourceGenerators.dll`을 사용할 수 있으면 런타임 컴파일러는 `partial` 클래스에 Godot 소스 생성기를 실행해 `_Ready`, `_Process` 등의 바인딩을 생성합니다. 생성기가 없으면 경고를 기록합니다. `ui_base`를 쓰는 모드는 `ModNode`, `InputHandlerNode`, `ModWidget`을 이벤트 전달용 기본 클래스로 사용할 수 있습니다.

`GlobalPosition`을 지정하기 전에 노드를 부모에게 붙여 부모 변환을 반영합니다. 런타임에 만든 컨트롤은 `GuiInput` 이벤트를 구독해 입력을 처리할 수 있습니다.

## 진단

`GameLogger`로 게임 로그를 기록합니다. Roslyn 진단과 소스 생성기 경고는 `MODS_COMPILE`에 표시됩니다. 컴파일에 실패한 모드의 C# 타입은 쓸 수 없습니다. 데이터 파일은 로드될 수 있지만 해당 타입을 쓰는 기능은 실패할 수 있습니다.

- [매니페스트와 소스 패턴](../configs/)
- [통합과 다시 로드](integrations.md)
- [런타임 TSCN 로드](../scenes/tscn-runtime/)
- [UI 래퍼](../wrappers/)
- [모드 설정](../settings/)
