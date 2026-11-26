# 将模组打包为 ZIP

可以用 `.zip` 文件分发模组。开发时使用文件夹更方便，可以直接改动单个文件并在游戏中重新加载。

## 压缩包结构

将 `manifest.json` 和模组目录放到压缩包的根目录。在清单中设置稳定的 `id`。如果没有该值，`ZipModLoader` 会从归档文件名推导 ID，因此改名可能改变模组 ID。

```filestree
my_mod.zip/
├── manifest.json
├── src/
│   └── MyCode.cs
├── scenarios/
│   └── my_scene.scenario
├── items/
│   └── rations.json
├── backgrounds/
│   └── my_bg.png
└── locale/
    └── en.properties
```

## 创建压缩包

在模组目录的上一级执行以下命令。它直接打包 `my_mod/` 的内容。

```bash
(cd my_mod && zip -r ../my_mod_v0.1.0.zip .)
```

从 Python 打包时，将模组文件夹作为归档的根目录。

```python
import shutil

shutil.make_archive("my_mod_v0.1.0", "zip", root_dir="my_mod")
```

## 发现和加载

`UserDataModScanner` 和 `GameDirModScanner` 在模组根目录内查找归档和文件夹。`ZipModLoader` 识别 `.zip` 文件，`ZipModFileProvider` 建立区分大小写的路径索引。文件条目按需读取。内核使用与文件夹模组相同的流程读取清单、发现资源和编译代码。参见[资源加载器](../../resources/loaders/)。

## 测试打包后的模组

将压缩包放入 `mods/`，把原始文件夹移出扫描范围，启动游戏并查看日志。仓库中的压缩包示例位于 `tests/fixtures/mods/test_mod.zip`。

若多个候选具有相同的模组 ID，`ModDiscoveryService` 首先比较根目录优先级。优先级相同时，使用较高的 `version`。如果版本也相同，则保留先发现的候选。打包格式不影响选择。

## 清单中的版本

使用 `1.2.0` 这样的版本号跟踪发行版，并让加载器能够比较 ID 相同的模组。

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "1.2.0",
  "author": "you",
  "description": "..."
}
```

## 归档中的资源

改动后重新打包并重启游戏进行测试。开发和对单个文件执行重新加载时，请使用文件夹。归档内的文件调用 `GetFileSystemPath()` 会返回 `null`。着色器解析器等需要文件系统路径的解析器，可以把这些资源提取到模组缓存。归档的条目越多，建立索引所需的时间和内存越多。
