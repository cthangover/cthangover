# バージョン管理と互換性

## 旧セーブ形式

読み込みには `ModData` 内の `__core__` が必要です。このスロットがない旧 `SaveData` 形式には変換ツールが必要です。旧 `Characters`/`BattleSet`、`Inventory`/`Recipes`、`Quests` ブロックも `__core__` から自動移行されません。各機能は個別の Mod スロットを読み、データがなければ初期値を使います。

## バージョンの比較方法

`VersionHelper.Compare` は文字列の前後の空白を除き、ドットで分割して短い方を `0` で補います。両方とも `int` に変換できる箇所は数値比較し、その他は `String.CompareOrdinal` で比較します。最初に異なる箇所で結果が決まります。空のバージョンは `0.0.0.0` として比較します。

| 例 | 結果 |
| --- | --- |
| `1.0` と `1.0.0` | ゼロで補うと等しくなります。 |
| `2.9` < `2.10` | 異なる箇所を数値で比較します。 |
| `1b.2.0` | 文字が含まれる異なる箇所は序数比較します。 |
| `v2` > `v10`, `Enigma1.5`, `alpha-1` | 接頭辞、コードネーム、ラベルも序数比較します。 |

## 読み込み条件

スロットの `ModMetadata.ModVersion` とロード済み Mod の `IModInfo.Version` を比較します。Mod にバージョン指定がなければ `0.0.0` を使用します。スロットに保存時のバージョンがなければ Mod のバージョン比較を省略します。

| 条件 | 結果 |
| --- | --- |
| Mod が存在しないか無効です。 | 休眠理由は `NotLoaded` です。 |
| セーブ側の Mod バージョンの方が新しいです。 | 休眠理由は `Downgrade` です。 |
| `MinCoreVersion` が現在より新しいコアを要求しています。 | 休眠理由は `CoreTooOld` です。 |
| 上記の検査に合格しました。 | `OnLoad` に渡します。 |
| Mod がデータを拒否したか、ロードハンドラーで例外が発生しました。 | 休眠理由は `LoadFailed` です。 |

検査に合格したスロットは、古いバージョンのデータも含めて Mod に渡されます。移行は `OnLoad` で処理します。休眠スロットは次のセーブに引き継がれ、互換 Mod が戻れば復元でき、セーブ設定から明示的に削除できます。データが復元されなかった新しい Mod は、初期値が設定された後に `OnJoinedExistingGame()` を受け取ります。[セーブシステム](index.md)を参照してください。

## Mod の改名

`id` は固定にしてください。ID を変更する場合は、`manifest.json` の `legacy_save_id` に旧 ID を指定します。旧 ID がロード済みコレクションに存在せず、宣言する Mod が一つだけの場合に有効です。現在の ID のスロットが既にあれば、休眠状態でも優先されます。

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "0.1.0",
  "legacy_save_id": "old_mod_id",
  "sources": ["src/**/*.cs"]
}
```

## Mod 作者向けのルール

- `manifest.json` では `0.1.0` のような数値バージョンを使います。値は `ModManifest.Version` → `IModInfo.Version` → `ModMetadata.ModVersion` の順に渡されます。
- Mod ごとに `IModSaveable` を一つ実装します。コアは `ModId`、`ModName`、`ModVersion` を設定します。Mod は `MinCoreVersion`、任意の `CustomData`、`Data` を設定します。
- `bool OnLoad(ModSlot, out string)` を実装し、読み込み失敗を明示的に報告します。従来の `OnLoadVoid` は例外で失敗を知らせます。
- `DataBlob` ごとにバージョンを付け、欠けているキーには初期値を使い、Mod の状態が処理順に依存しないようにします。
