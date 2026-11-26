# スキャナー — `IModScanner`

スキャナーはソースのルートを特定し、Modの候補を列挙します。`IModScanner` は、診断用の `Name` と利用可能かを判定する `IsCanProvide(url)` を備えた `IModDiscoveryProvider` を拡張します。

```csharp
public interface IModScanner : IModDiscoveryProvider
{
    IEnumerable<ModSourceRoot> GetRoots();
    IEnumerable<DiscoveredModEntry> Discover(string rootUrl);
}
```

`ModSourceRoot` は `Url` と `Priority` を持ちます。`DiscoveredModEntry` の `Url` はローダーに渡され、`EntryName` は診断と代替IDの決定に使われます。

## 組み込みスキャナー

| スキャナー | ランタイムのルート | 優先度 |
|---|---|---|
| `UserDataModScanner` | `user://mods/` の絶対パス | 0 |
| `GameDirModScanner` | プロジェクト内またはエクスポートしたゲームの隣にある `mods/` と、存在する場合は `mods_private/` | 1 |

ランタイムでは、テスト実行コンテキストがあるか `--test-fixtures` が指定されたとき、既存の `tests/fixtures/mods/` も `GameDirModScanner` が優先度1で追加します。

Godotの外では、ゲームディレクトリのスキャナーは優先度0の相対パスを返します。ユーザーディレクトリのスキャナーは `user://mods/` をそのまま返します。利用できるのは実在するディレクトリです。

## スキャナーが実行されるタイミング

`ModBootPipeline.PreparePaths` はGodotスレッドで各スキャナーのルートを集めます。`DiscoverAndCompile` は `IsCanProvide` を確認し、利用可能なルートを提供したスキャナーの `Discover` を呼び出します。ディレクトリスキャナーは直下の項目を列挙します。隠し項目を飛ばし、残りのURLを[ローダーレジストリ](../discovery-registry/)に渡します。起動処理を実行せずに利用可能なルートを参照するには `ModRoots.ResolveModsRoots()` を使います。
