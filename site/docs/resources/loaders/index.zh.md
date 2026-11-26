# 加载器 — `IModLoader`

加载器打开扫描器发现的单个条目。`IsCanProvide(url)` 判断加载器是否识别该条目。`CreateProvider` 打开存储并返回 [`IModFileProvider`](../providers/)。发现流程负责提供器的生命周期，在候选项被跳过或替换时释放它。

```csharp
public interface IModLoader : IModDiscoveryProvider
{
    IModFileProvider CreateProvider(string url, string modName);
    string GetFallbackModId(string url, string entryName);
}
```

| 内置加载器 | 识别的条目 | 备用 ID |
| --- | --- | --- |
| `FolderModLoader` | 已有目录 | 目录名称 |
| `ZipModLoader` | 扩展名为 `.zip`，不区分大小写，已有目录除外 | 去掉扩展名的文件名 |
| `SevenZipModLoader` | 扩展名为 `.7z`，不区分大小写，已有目录除外 | 去掉扩展名的文件名 |

只有在可读取的 `manifest.json` 缺少 `id` 时才使用备用 ID。名为 `example.zip` 的目录仍由目录加载器打开。ZIP 和 7z 加载器可从用户的 `user://archive_passwords.json` 读取已保存的密码。运行时内置压缩包支持，无需单独安装 7-Zip。

多个加载器匹配时的选择规则见[发现注册表](../discovery-registry/)。
