# リソースと拡張可能なMod基盤

カーネルはModの検出とファイルへのアクセスを分けています。スキャナーがソース内の項目を見つけ、ローダーが開き、プロバイダーがそのファイルをカーネルに提供します。

```text
ModBootPipeline → IModScanner → IModLoader → IModFileProvider → ModRegistry
```

| 層 | インターフェース | カーネルの組み込み実装 |
|---|---|---|
| [スキャナー](scanners/) | `IModScanner` | ユーザー別ディレクトリとゲームディレクトリ |
| [ローダー](loaders/) | `IModLoader` | ディレクトリ、ZIP、7z |
| [プロバイダー](providers/) | `IModFileProvider` | ディレクトリ、アーカイブ、そのサブディレクトリへのアクセス |
| [検出レジストリ](discovery-registry/) | `ModDiscoveryRegistry` | 登録と方式の検索 |

## 優先順位

`ModDiscoveryRegistry.FindLoader` は一致するローダーのうち最後に登録されたものを先に試し、項目の開き方を決めます。同じIDの項目が複数見つかった場合、検出処理ではソースの優先度を比較します。数値が小さい方が優先され、同じ優先度なら新しいバージョンを選びます。バージョンも同じなら先に検出した候補が残ります。

検出時には各項目に読み取り可能な `manifest.json` があるかを確認します。有効なマニフェストに `id` がなければ、項目名からIDを求められます。無効なマニフェストや候補の除外・置換は `MODS_REGISTRY` ログで確認できます。
