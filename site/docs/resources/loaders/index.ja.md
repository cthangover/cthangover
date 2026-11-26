# ローダー — `IModLoader`

ローダーはスキャナーが見つけた1つの項目を開きます。`IsCanProvide(url)` で対応する項目か判断します。`CreateProvider` はストレージを開いて [`IModFileProvider`](../providers/) を返します。検出処理がプロバイダーを所有し、候補が除外または置換されたときに解放します。

```csharp
public interface IModLoader : IModDiscoveryProvider
{
    IModFileProvider CreateProvider(string url, string modName);
    string GetFallbackModId(string url, string entryName);
}
```

| 組み込みローダー | 対応する項目 | 代替ID |
| --- | --- | --- |
| `FolderModLoader` | 既存のディレクトリ | ディレクトリ名 |
| `ZipModLoader` | 大文字小文字を区別しない `.zip` 拡張子（既存のディレクトリを除く） | 拡張子を除いたファイル名 |
| `SevenZipModLoader` | 大文字小文字を区別しない `.7z` 拡張子（既存のディレクトリを除く） | 拡張子を除いたファイル名 |

読み取れる `manifest.json` に `id` がない場合に代替IDを使います。`example.zip` というディレクトリはディレクトリ用ローダーで開きます。ZIPと7zのローダーは `user://archive_passwords.json` に保存されたパスワードを使用できます。アーカイブ対応はランタイムに組み込まれているため、7-Zipを別途導入する必要はありません。

複数のローダーが該当する場合の選択方法は[検出レジストリ](../discovery-registry/)を参照してください。
