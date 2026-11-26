# メモリとキャッシュ

`ModMemoryService.Shared` はプロセス全体の .NET ヒープの指標と、明示的に名前付きで登録されたストアの指標を報告します。各ストアは読み込み世代に属します。カーネルの所有者IDは `__core__` です。レジストリは弱参照を保持し、アンロード時にスコープを取り除きます。各所有者は強参照を持ち、データの無効化やリソースの解放を担当します。

| API | 用途 |
|---|---|
| `IStorageMetrics` | 要素数と必要に応じてコストの見積もりを報告します。`ReadPreview` は項目を独立したテキストに変換できます |
| `ICache` | 再構築可能なデータ用に、指標インターフェースに `Clear()` を追加します |
| `ModMemoryScope`: `CreateList`, `CreateHashSet`, `CreateDictionary` | 保持データ用の監視可能なコレクションを登録します |
| `ModMemoryScope`: `CreateCache` | ヒット数とミス数を記録する辞書キャッシュを登録します。無効化やクリアのタイミングは所有者が決めます |
| `BoundedCache<TKey, TValue>` | キャッシュの要素数を制限し、最も長く使われていない項目から外します。必要に応じて解放用コールバックを指定できます |
| `Track`, `Untrack` | `IStorageMetrics` を実装した独自のストアやアダプターを登録または解除します |

Modのパイプラインで読み込まれたアセンブリのスコープは `ModMemoryService.Shared.For(assembly)` で取得します。スコープがない可能性のある単独ツールやテストでは `TryFor(assembly)` を使います。上限付きキャッシュや独自のコレクションは、`Track` で登録すると指標を公開できます。

## DebugHostで照会する

```json
{"command":"memory.stats","mod":"__core__","offset":0,"limit":20}
```

`mod` を省略すると `memory.stats` は全所有者のストアを一覧表示します。所有者で絞り込んでも `managed_heap_process` はマネージドヒープ全体の値です。ストアのバイト数はストア自身の見積もりです。未登録の .NET コレクションはプロセス全体の値にのみ含まれます。ネイティブやGPUの使用量は所有者による見積もりが必要で、ヒープの合計には含まれません。

```json
{"command":"memory.inspect","mod":"__core__","name":"<name from memory.stats>","limit":10}
```

続きのページには `next_offset` を使います。特定の読み込み世代に限定するには `memory.stats` で得た `generation` も渡します。1ページは最大100件です。`entries: null` はプレビューがないことを示します。プレビューには上限があり、切り詰められる場合があります。コマンドは読み取り専用で、ストアが提供する指標と変換を使います。
