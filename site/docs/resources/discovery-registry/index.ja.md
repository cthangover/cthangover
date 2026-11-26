# 検出レジストリ — `ModDiscoveryRegistry`

レジストリはリフレクションで `IModScanner` と `IModLoader` の具象実装を見つけます。`Initialize()` は初期化時に利用できるアセンブリを調べ、複数回呼び出せます。後から読み込まれた実装は `RegisterAssembly(assembly)` で登録され、アンロード時に `UnregisterAssembly(assembly)` で取り除かれます。

| API | 動作 |
| --- | --- |
| `Scanners`, `Loaders` | 登録順のスレッドセーフなスナップショットを返す |
| `FindScanner(url)`, `FindLoader(url)` | 対象のスナップショットを逆順にたどる。`IsCanProvide` がURLを受け付ける最初の方式を返す。見つからなければ `null` |
| `RegisterAssembly(assembly)` | 指定したアセンブリからスキャナーとローダーを見つける |
| `UnregisterAssembly(assembly)` | そのアセンブリが提供した方式を取り除く |

## 起動時の検索

`ModBootPipeline.PreparePaths` は各スキャナーからルートを取得し、そのルートを提供したスキャナーへの参照を保持します。起動時には各ルートをそのスキャナーで処理し、項目ごとに `FindLoader` を呼びます。後から登録した方式は以降の検索で利用されます。起動に使うルートの一覧はパス準備時に確定します。

ローダーの順序は1つの項目をどう開くかを決めます。ソースの優先度とバージョンは同じIDの候補のどれを採用するかを決めます。選択規則は[リソース](/docs/resources/)を参照してください。
