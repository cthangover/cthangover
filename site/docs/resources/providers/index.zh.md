# 文件提供器 — `IModFileProvider`

文件提供器通过相对模组的路径访问单个存储根目录。读取清单、编译源代码和加载资源都使用这一接口。内核支持目录、ZIP 和 7z 提供器。`SubdirModFileProvider` 将访问范围限制在已有提供器的子目录。

| 成员 | 接口约定 |
| --- | --- |
| `Mod`, `RootPath` | 存储标识符和底层文件系统路径（如有） |
| `FileExists(path)` | 检查相对路径上是否有文件 |
| `ListFiles(directory)` | 枚举直接子项。目录名以 `/` 结尾，跳过隐藏条目 |
| `ReadFileText(path)`, `ReadFileBinary(path)` | 将整个文件读取为 UTF-8 文本或字节。文件缺失时返回 `null` |
| `OpenStream(path)` | 打开由调用方负责关闭的流。压缩包文件流可能仅支持向前读取 |
| `GetFileSystemPath(path)` | 如果存在物理路径则返回该路径。压缩包提供器返回 `null` |
| `ResolveIncludePath(includePath, currentPath)` | 相对于源文件解析包含的文件路径 |
| `Dispose()` | 释放提供器以及打开的底层压缩包 |

在释放提供器之前关闭文件流。读取大文件时，如果使用方支持流式处理，可以使用 `OpenStream`。压缩包提供器还实现了 `IModFileSequence.VisitFiles`，可顺序读取多个文件。需要物理路径的使用方必须考虑压缩包中的条目。
