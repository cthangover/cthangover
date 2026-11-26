# Mod セーブ API

通常の Mod ソース内で、Mod ごとに公開クラス `IModSaveable` を一つ実装します。`ModAssemblyLoader.RegisterAssembly(assembly, modId)` が `ModSaveableConsumer` を呼び、`ModSaveableRegistry` にハンドラーを登録します。

## ハンドラーの実装要件

```csharp
namespace ExampleMod
{
    using Cthangover.Core.Mods;
    using Cthangover.Core.Settings;

    public class CounterSave : IModSaveable
    {
        public static int Visits { get; set; }

        public void OnSave(ModSlot slot)
        {
            // ModId, ModName and ModVersion are already populated.
            slot.Data["Visits"] = new DataBlob(1, Visits);
        }

        public bool OnLoad(ModSlot slot, out string errorMessage)
        {
            errorMessage = null;
            if (slot?.Data == null || !slot.Data.TryGetValue("Visits", out var blob))
                return true;
            if (blob.Version != 1)
            {
                errorMessage = "Unsupported Visits blob version";
                return false;
            }
            Visits = blob.ReadJson<int>();
            return true;
        }

        public void OnJoinedExistingGame()
        {
            // Optional: supply starter state when no slot was restored.
        }
    }
}
```

`CollectSaveData()` は `OnSave` を呼ぶ前に `ModId`、`ModName`、`ModVersion` を記入します。ハンドラーは `MinCoreVersion`、任意の `CustomData` を指定し、`Data` に書き込みます。通常の保存で `OnSave` が例外を発生させるとログに記録され、新しいスロットは省かれます。全状態が必要な再ロードのチェックポイントでは処理が失敗します。

`DispatchLoad(modData, failedModIds)` は互換スロットを `OnLoad` に渡します。`false` または例外の場合、元のスロットを `LoadFailed` として保持します。他の互換スロットは読み込まれます。既定の `OnLoad` は旧式の `OnLoadVoid` を呼ぶため、少なくとも一方を実装します。移行は Mod 内で行い、ハンドラーの呼び出し順に依存しないようにします。

復元後、`NotifyJoined(restoredModIds)` は休眠または拒否されたスロットも含め、復元データのない Mod で `OnJoinedExistingGame()` を呼びます。ニューゲームのリセット処理は別に実装します。`OnJoinedExistingGame()` の既定実装は何もしません。

## データブロックと移行

`TryGetValue` で欠けているキーを処理し、読み取る前に `blob.Version` を確認します。論理ブロック単位でバージョンを付け、ロード時に旧 DTO を変換し、保存時は現行版だけを書きます。変換できない場合は理由を付けて `false` を返します。ブロックごとに一つの書き込み形式を選びます。JSON 全体の書き込みとキー単位の書き込みは互いを上書きします。

- JSON は `new DataBlob(2, data)` と `ReadJson<T>()`。
- キーと値は `SetInt`/`GetInt`、`SetFloat`/`GetFloat`、`SetString`/`GetString`、`SetBool`/`GetBool`。 キーごとの書き込み後は `GetBytes()` を呼んで内容をバイト列に反映し、ブロックをスロットに入れます。
- バイナリは `new DataBlob(bytes)` または `SetBytes`/`GetBytes`。

## セーブ一覧の API

| SaveService のメンバー | 用途 |
| --- | --- |
| `SaveDirectory`, `Path` | 起動中ゲームの Godot セーブディレクトリとファイルシステム上のパス。 |
| `Save(fileName)`, `Load(fileName)` | 起動中ゲームの論理スロットへ保存または読み込み。 |
| `BuildPackage(saveId)`, `ApplyPackage(package, sourceName)` | メモリ上でセーブパッケージを構築または適用。 |
| `GameDirectory(gameId)` | 指定したゲームのセーブディレクトリを取得。 |
| `ListSaves(gameId)` | ゲームのすべてのセーブとプレビューを取得。 |
| `GetSaveSlots(slotCount)` | 空スロットを含む従来のグリッドを生成。 |
| `ListGamesWithSaves()` | セーブのあるゲームを列挙。 |
| `NextSlotName(gameId)` | 次に使える論理スロット名を取得。 |
| `ReadPackage(gameId, fileName)` | 適用せずパッケージを読み込み。 |
| `BackupSave(gameId, fileName)` | セーブをバックアップ。 |
| `CopyGameSaves(fromGameId, toGameId)` | 別のゲームにコピーして保存済みゲーム ID を更新。 |
| `LastLoadDormancy` | 直近の読み込みでのスロット分類を参照。 |
| `PurgeDormantData()` | セーブとセッションから休眠スロットを削除。 |
| `DeleteSave(fileName)` | 起動中ゲームのスロットの JSON と PNG を削除。 |

ゲームごとのデータは `user://saves/<game_id>/` にあります。ゲームを指定しない場合は `user://saves/` を使います。ID とスロット名はファイル名として使えるよう変換されます。

## プレビューとサムネイル

`RuntimeSerializer.ReadSlotPreview(metadata)` はコアスロットの `CustomData` から `CurrentSceneName`、`GameTime`、`CharacterCount` を読みます。`SaveSlotInfo` にはゲームの識別情報と保存時の Mod 構成も含まれます。[データモデル](data-model.md)を参照してください。

`SaveScreenshotService.CaptureAndSave(fileName)` は現在の背景テクスチャを 320×180 PNG に縮小して JSON と同じ場所に保存します。背景がなければ単色になります。`LoadScreenshot(fileName)` は起動中ゲームから、`LoadScreenshotFromPath(path)` は指定パスから PNG を読みます。ファイルがないか読めない場合は `null` を返します。
