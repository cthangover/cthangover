# 独自のツールを作る

`tools_base>=0.1.0` と `ui_base>=0.1.0` に依存し、新しい `.cs` を `sources` に含めます。3つのクラスを別ファイルに定義します。ツールのウィンドウはゲーム内ツールバーから開きます。

## 1. プロバイダー — `IToolProvider`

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

## 2. ウィンドウの基底クラス `ToolWindow`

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

## 3. ツールバーのボタン — `IToolBoxButton`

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

## 4. 翻訳キーを追加する

Modの `locale/ui_en.properties` に追加します。

```properties
tools/my_tool/title = My Custom Tool
tools/my_tool/close = Close
```

## 登録の確認

| 手順 | 作業 |
| --- | --- |
| 1 | 一意の `Id` を持つ `IToolProvider` を作ります。 |
| 2 | `ToolWindow` を継承し、`CreateFillContainer` と `CreateToolbar` でUIを作ります。 |
| 3 | ツールバーに `IToolBoxButton` を追加します。 |
| 4 | `locale/ui_en.properties` に翻訳キーを追加します。 |
| 5 | `manifest.json` の `sources` に新しい `.cs` を含めます。 |

アセンブリ読み込み時にプロバイダーとボタンをリフレクションで検出します。

## 共通の翻訳キー

| キー | 用途 |
| --- | --- |
| `tools/unsaved_title` | 未保存の変更を確認するダイアログの見出し |
| `tools/unsaved_text` | 未保存の変更を確認するダイアログの本文 |

各ツールの `tools/<tool_id>/...` は、そのModの言語ファイルに記述します。

## 関連項目

- [Mod内のC#](../src/) — コンパイルと起動。
- [シーン](../scenes/) — シーンのライフサイクルとツールの接続。
- [操作対象](../interactives/) — `interactive_editor` が作る定義。
- [ローカライズ](../locale/) — ツール画面の `.properties`。
