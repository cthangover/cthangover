# MOD の C# ソースコード

Cthangover は Roslyn で MOD の C# コードを実行時にコンパイルします。コレクションで仕組み、UI、戦闘コア、シナリオコマンドを追加できます。データと素材のみの MOD も作れます。

## 最小の C# MOD

MOD に `src/ExampleMod.cs` を作り、次の `manifest.json` を使います。`sources` の `src/**/*.cs` は `src` 以下を含みます。別の MOD の API には `depends`、同梱するマネージド DLL には `references` を指定します。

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

`OnModLoaded(modId)` は、コレクション内の他の MOD を含む読み込みを通知します。全リソースが必要な処理は `OnModResourcesReady()` に書きます。リソースや購読を保持する MOD では、統合ガイドのアンロード処理も実装します。

## コンパイルと登録

ローダーはソースを集めて参照を解決し、Roslyn を実行して結果のアセンブリを読み込みます。`ModAssemblyLoader.RegisterAssembly` は `AssemblyConsumerRegistry` を通して配信します。コアと組み込み済みの MOD の両方が登録処理を提供できます。代表的な契約を以下に示します。

| 契約 | 追加内容 |
|---|---|
| `IScenarioAction`, `IScenarioCommandStrategy` | シナリオの `action` または専用 DSL コマンド。 |
| `[SceneEvent]` | `IExecutableEvent` を実装するシーンイベントを登録します。 |
| `IModInitializer`, `IModSaveable`, `IModSettings` | MOD の読み込み処理、セーブデータ、設定。 |
| `IToolProvider`, `IToolBoxButton` | ツールウィンドウまたはゲームのツールバーボタン。 |
| `IModAssetResolver`, `ISectionParser`, `IPropertyResolver` | MOD リソースの解決処理または TSCN ローダーの部品。 |
| `IItemAction`, `IBattleCore` | 対応する MOD が入っている場合に、アイテム使用処理やターン制戦闘コア。 |

例えば `mods/card_battle/src/CardBattleCore.cs` の `IBattleCore.Id` は `card_battle` で、`turn_battle_base` の `BattleCoreConsumer` が登録します。MOD 独自のレジストリは `ModTypeConsumer<T>` で、既存アセンブリとアンロード通知も受け取れます。

## Godot シーンのスクリプト

`ScriptTypeRegistry` は `.tscn` のスクリプトパスを、登録済みアセンブリの具象 `Godot.Node` サブクラスに対応させます。ファイル名をクラス名とそろえます。MOD 順に正規化したパスを大文字小文字を区別せず探し、クラス名でも探せます。起動と再読み込み時に、アセンブリとソースから登録します。

`Godot.SourceGenerators.dll` が利用できる場合、ランタイムコンパイラーが `partial` クラス向けに Godot のソースジェネレーターを実行し、`_Ready` や `_Process` のバインディングを生成します。使えない場合は警告がログに出ます。`ui_base` の MOD は `ModNode`、`InputHandlerNode`、`ModWidget` をイベント転送の基底にできます。

`GlobalPosition` を設定する前に、ノードを親に追加して親の変換を反映させます。ランタイムで組み立てたコントロールは `GuiInput` イベントで入力を扱うこともできます。

## 診断

`GameLogger` でゲームログに書き込みます。Roslyn の診断とソースジェネレーターの警告は `MODS_COMPILE` に記録されます。コンパイルに失敗した MOD の C# 型は利用できません。データは読める場合もありますが、その型を使う機能は失敗することがあります。

- [マニフェストとソースのパターン](../configs/)
- [統合と再読み込み](integrations.md)
- [ランタイムの TSCN 読み込み](../scenes/tscn-runtime/)
- [UI ラッパー](../wrappers/)
- [MOD 設定](../settings/)
