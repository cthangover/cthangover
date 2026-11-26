# 资源与可扩展的模组基础设施

内核将发现模组与访问文件分开。扫描器在来源中找出条目，加载器打开条目，文件提供器向内核的其他部分提供其中的文件。

```text
ModBootPipeline → IModScanner → IModLoader → IModFileProvider → ModRegistry
```

| 层 | 接口约定 | 内核内置实现 |
|---|---|---|
| [扫描器](scanners/) | `IModScanner` | 用户目录和游戏目录 |
| [加载器](loaders/) | `IModLoader` | 目录、ZIP 和 7z |
| [文件提供器](providers/) | `IModFileProvider` | 访问目录和压缩包，并可访问其中的子目录 |
| [发现注册表](discovery-registry/) | `ModDiscoveryRegistry` | 注册与策略查找 |

## 优先级规则

`ModDiscoveryRegistry.FindLoader` 优先尝试最后注册且匹配的加载器，以确定如何打开条目。两个条目 ID 相同时，发现流程根据来源优先级选择。数值越小越优先。优先级相同则选较新的版本，版本也相同则保留先发现的条目。

发现流程检查每个条目是否有可读取的 `manifest.json`。如果清单有效但缺少 `id`，可以从条目名推导 ID。无效的清单、被跳过或被替换的候选项都会记录到 `MODS_REGISTRY`。
