# 内存与缓存

`ModMemoryService.Shared` 报告整个进程的 .NET 堆指标，也报告主动注册的具名存储。每个存储属于一个加载代次。内核存储的所有者 ID 为 `__core__`。注册表持有弱引用，并在卸载时移除作用域。各所有者保留自己的强引用，并负责使数据失效和释放资源。

| API | 用途 |
|---|---|
| `IStorageMetrics` | 报告数量和可选的成本估计。`ReadPreview` 可以将条目转换成独立的文本 |
| `ICache` | 为可重新构建的数据在指标接口上增加 `Clear()` |
| `ModMemoryScope`: `CreateList`, `CreateHashSet`, `CreateDictionary` | 注册用于保留数据的可观察集合 |
| `ModMemoryScope`: `CreateCache` | 注册带命中和未命中计数的字典缓存。所有者决定何时使它失效或清空 |
| `BoundedCache<TKey, TValue>` | 按条目数限制缓存并优先淘汰最久未使用的条目。可选回调用于释放资源 |
| `Track`, `Untrack` | 注册或移除实现 `IStorageMetrics` 的自定义存储或适配器 |

对模组加载流程加载的程序集，使用 `ModMemoryService.Shared.For(assembly)` 获取作用域。独立工具和测试中的程序集可能没有作用域，这时使用 `TryFor(assembly)`。有限容量缓存或自定义集合可以通过 `Track` 注册实例来发布指标。

## 通过 DebugHost 查询

```json
{"command":"memory.stats","mod":"__core__","offset":0,"limit":20}
```

未指定 `mod` 时，`memory.stats` 列出所有所有者的存储。即使按所有者过滤存储，`managed_heap_process` 仍表示整个托管堆。存储的字节数由该存储估算。普通未注册的 .NET 集合只反映在进程总量中。原生或 GPU 用量需要所有者提供估算，托管堆总量只包括托管内存。

```json
{"command":"memory.inspect","mod":"__core__","name":"<name from memory.stats>","limit":10}
```

使用响应中的 `next_offset` 分页，并传入 `memory.stats` 返回的 `generation` 将查询限定到特定加载代次。每页最多 100 条。`entries: null` 表示存储不提供预览。预览有长度限制，可能截断。这些命令是只读的，使用存储自己的指标和条目转换逻辑。
