# 모드 설정

모드는 게임의 모드 설정 탭에 조작 항목을 추가할 수 있습니다. 왼쪽에는 설정을 제공하는 모드가 표시됩니다. 모드를 고르면 오른쪽에 설정이 나타납니다.

## 설정 구현

모드에 `IModSettings` 구현을 하나 만들고, 매니페스트의 `sources`에 해당 C# 파일을 넣습니다. 엔진은 어셈블리를 로드할 때 구현을 찾습니다.

- `GetDefinitions()`는 표시 순서대로 행의 정의를 제공합니다.
- `WriteValues(DataBlob blob)`는 메뉴에서 조작 항목을 채울 수 있게 현재 값을 씁니다.
- `ReadValues(DataBlob blob)`는 파일이나 수정된 조작 항목의 값을 적용합니다. 첫 실행을 위해 모드 필드를 기본값으로 초기화합니다.

다음 예시는 슬라이더와 스위치를 추가합니다.

```csharp
using System.Collections.Generic;
using Cthangover.Core.Mods;
using Cthangover.Core.Settings;

public class MyModSettings : IModSettings
{
    private float _explosionRadius = 1.5f;
    private bool _debugMode;

    public IReadOnlyList<ModSettingDefinition> GetDefinitions()
    {
        return new List<ModSettingDefinition>
        {
            new()
            {
                Key = "explosion_radius",
                Name = "mymod/explosion_radius",
                Type = SettingType.Slider,
                DefaultValue = "1.5",
                Min = 0.5f,
                Max = 10f,
                Step = 0.5f
            },
            new()
            {
                Key = "debug_mode",
                Name = "mymod/debug_mode",
                Type = SettingType.Bool,
                DefaultValue = "false"
            }
        };
    }

    public void WriteValues(DataBlob blob)
    {
        blob.SetFloat("explosion_radius", _explosionRadius);
        blob.SetBool("debug_mode", _debugMode);
    }

    public void ReadValues(DataBlob blob)
    {
        _explosionRadius = blob.GetFloat("explosion_radius", 1.5f);
        _debugMode = blob.GetBool("debug_mode", false);
    }
}
```

![슬라이더와 스위치 예시](/docs/mods/settings/mod_example.png)

## 조작 항목과 번역

| 유형 | Godot 컨트롤 | 옵션 |
|---|---|---|
| `Bool` | `CheckButton` | 스위치. |
| `Integer` | `SpinBox` | 정수. |
| `Float` | `SpinBox` | 소수. |
| `String` | `LineEdit` | 텍스트. |
| `Enum` | `OptionButton` | `Options`는 저장 값과 현지화 키를 연결합니다. |
| `Slider` | `HSlider` | `Min`, `Max`, `Step`은 범위와 변화량을 정합니다. |
| `Action` | `Button` | `ActionText`는 버튼 문구입니다. `ConfirmText`로 확인 메시지를 추가할 수 있습니다. |

설정에는 고정된 `Key`와 현지화 키 `Name`이 있습니다. `DefaultValue`는 화면에서 사용하는 대체 값입니다. 모드의 `locale/` 파일에 `Name`, 드롭다운 항목, 버튼 문구의 번역을 추가합니다. 아래 목록의 기본 내부 값은 `normal`입니다.

```csharp
new ModSettingDefinition
{
    Key = "difficulty",
    Name = "mymod/difficulty",
    Type = SettingType.Enum,
    DefaultValue = "normal",
    Options = new Dictionary<string, string>
    {
        { "easy",   "mymod/diff_easy" },
        { "normal", "mymod/diff_normal" },
        { "hard",   "mymod/diff_hard" }
    }
}
```

![드롭다운 목록 예시](/docs/mods/settings/mod_example_enum.png)

`Action` 행은 `IModSettingsActions.RunAction(string key)`도 구현해 결과 문구를 반환합니다. 버튼은 명령을 실행하며 값을 저장하지 않습니다.

## 저장 및 초기화

- 시작하거나 컬렉션을 바꾸면 레지스트리가 저장된 설정을 읽습니다. 항목을 수정하면 현재 값을 저장하고 `ReadValues`를 즉시 호출합니다.
- 값은 `user://mod_settings/{modId}.json`에 JSON으로 저장됩니다. 파일에는 키와 값이 들어갑니다. 로드된 `DataBlob`은 `Version = 1`로 시작합니다. 기존 키를 유지하고 새 키를 읽을 때 대체 값을 지정합니다.
- 초기화는 설정 파일을 지우고 모드의 현재 값으로 패널을 다시 만듭니다. 플레이어가 값을 바꾸거나 모드가 초기값으로 다시 로드될 때까지 실행 중인 인스턴스는 현재 값을 유지합니다.

- [모드 매니페스트와 소스 파일](../configs/)
- [현지화](../locale/)
