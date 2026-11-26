# 模组配置 — mod_config.json

`ModConfig` 在运行时读取 `res://config/mod_config.json`，配置程序集复用、模组诊断、目录来源和资源发现。

## 配置示例

```json
{
  "use_assembly_cache": true,
  "development_control": false,
  "development_discovery": null,
  "catalog_ignore_patterns": [".*", "bin", "obj"],
  "catalog_urls": [],
  "catalog_token_files": {},
  "run_mod_tests": false,
  "mod_test_exclude": [],
  "texture_extensions": [".png", ".jpg", ".jpeg"],
  "shader_extensions": [".gdshader", ".gdshaderinclude"],
  "texture_groups": ["ui", "backgrounds", "avatars", "icons", "items", "cards", "effects", "skills"],
  "cache": {
    "root": "user://mod_cache/",
    "max_sizes": {
      "avatars": 64, "backgrounds": 64, "items": 64, "ui/icons": 64,
      "ui": 64, "music": 64, "sounds": 64, "effects": 64,
      "actions": 128, "characters": 128, "recipes": 128
    }
  }
}
```

## 编译、诊断与测试

| 字段 | 含义 |
| --- | --- |
| `use_assembly_cache` | 跨进程复用匹配的编译程序集。默认为 `true`。设置为 `false` 时，当前进程仍可复用自己已经加载的产物。 |
| `development_control` | 为同一用户启用本地 DebugHost。命令行覆盖见[启动参数](/docs/core/launch-arguments)。 |
| `development_discovery` | 发现文档路径。使用 `user://` 或 `res://`。缺失或空白时不发布。非空路径无效时使用 `res://dev_host.json`。运行中的安装必须能够写入该路径。参见 [DebugHost](/docs/core/debug-host)。 |
| `run_mod_tests` | 从配置启用模组单元测试。默认为 `false`。`--run-tests` 可为本次运行启用。 |
| `mod_test_exclude` | 不参与单元测试的模组 ID。 |

## 目录来源

| 字段 | 含义 |
| --- | --- |
| `catalog_ignore_patterns` | 计算 `install_sha256` 时按路径组件应用的模式。代码默认排除以点开头的条目（`.*`）。随附文件还排除 `bin` 和 `obj`。 |
| `catalog_urls` | JSON 目录 URL。多个目录按模组 ID 合并，保留最高版本元数据并合并下载记录。 |
| `catalog_token_files` | 精确的目录 URL 与令牌文件路径的映射。参见[私有目录来源](../catalog/)。 |

首次保存来源列表时，模组管理器创建 `user://catalog_servers.json`。此后启用的 URL 和令牌路径来自此配置，即使显式保存空列表也如此。

## 资源和缓存

| 字段 | 含义 |
| --- | --- |
| `texture_extensions` | 用于识别纹理的文件扩展名。 |
| `texture_groups` | `TextureResolver` 扫描的模组顶层目录。随附列表有 `cards`，对应位置在代码默认列表中为 `characters`。 |
| `shader_extensions` | 着色器及包含文件的扩展名。 |
| `audio_extensions` | JSON 支持此属性，当前 `ModConfig.Load` 保留代码中 `.ogg`、`.wav` 的顺序。 |
| `cache.root` | 提取的着色器、目录图标等资源的磁盘缓存路径。程序集缓存使用独立路径。 |
| `cache.max_sizes` | 各工厂 LRU 缓存的条目上限。缺失或负数使用工厂默认值。代码的默认映射为空，示例展示随附覆盖项。 |

`TextureResolver` 使用模组文件提供器公开的文件，包括文件夹和归档。工厂通过各自的缓存加载文件。参见[资源提供器](/docs/resources/providers/)。
