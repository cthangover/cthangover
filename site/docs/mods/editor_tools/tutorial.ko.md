# 사용자 도구 만들기

`tools_base>=0.1.0`, `ui_base>=0.1.0` 의존성을 선언하고 새 `.cs` 파일을 `sources`에 넣습니다. 세 클래스를 별도 파일에 작성합니다. 도구 창은 게임 내 도구 모음에서 엽니다.

## 1. 공급자 — `IToolProvider`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolProvider : IToolProvider
    {
        public string Id => "my_tool";
        public string LocaleKey => "tools/my_tool/title";
        public Window CreateWindow() => new MyToolWindow();

    }
}
```

## 2. 창의 기반 클래스 `ToolWindow`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public partial class MyToolWindow : ToolWindow
    {
        public MyToolWindow() : base("tools/my_tool/title")
        {
            var root = CreateFillContainer();
            AddChild(root);

            var toolbar = CreateToolbar();
            root.AddChild(toolbar);

            var closeBtn = new Button { Text = TranslationServer.Translate("tools/my_tool/close") };
            closeBtn.Pressed += () => QueueFree();
            toolbar.AddChild(closeBtn);
        }
    }
}
```

## 3. 도구 모음 버튼 — `IToolBoxButton`

```csharp
namespace MyMod
{
    using Cthangover.Core.UI.Tool;
    using Cthangover.Mods.Interface.Tool;
    using Godot;
    public class MyToolBoxButton : IToolBoxButton
    {
        public string ToolId => "my_tool";
        public string IconPath => "";
        public string LocaleKey => "tools/my_tool/title";
        public bool IsVisible() => true;
    }
}
```

## 4. 현지화 키 추가

모드의 `locale/ui_en.properties`에 추가합니다.

```properties
tools/my_tool/title = My Custom Tool
tools/my_tool/close = Close
```

## 등록 확인

| 단계 | 작업 |
| --- | --- |
| 1 | 고유한 `Id`를 가진 `IToolProvider` 구현을 만듭니다. |
| 2 | `ToolWindow`를 상속하고 `CreateFillContainer`, `CreateToolbar`로 UI를 구성합니다. |
| 3 | 도구 모음에 `IToolBoxButton`을 추가합니다. |
| 4 | `locale/ui_en.properties`에 현지화 키를 추가합니다. |
| 5 | `manifest.json`의 `sources`에 새 `.cs`가 포함됐는지 확인합니다. |

어셈블리를 로드할 때 엔진이 리플렉션으로 공급자와 버튼을 찾습니다.

## 공통 현지화 키

| 키 | 용도 |
| --- | --- |
| `tools/unsaved_title` | 저장하지 않은 변경 확인 창 제목 |
| `tools/unsaved_text` | 저장하지 않은 변경 확인 창 내용 |

`tools/<tool_id>/...` 키는 해당 도구 모드의 언어 파일에 둡니다.

## 관련 문서

- [모드의 C#](../src/) — 컴파일과 시작.
- [씬](../scenes/) — 수명 주기와 도구 연결.
- [상호작용 개체](../interactives/) — `interactive_editor`가 만드는 정의.
- [현지화](../locale/) — 도구 UI의 `.properties` 파일.
