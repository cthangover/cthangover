# 로더 — `IModLoader`

로더는 스캐너가 찾은 항목 하나를 엽니다. `IsCanProvide(url)`은 해당 항목을 인식할 수 있는지 판단합니다. `CreateProvider`는 스토리지를 열고 [`IModFileProvider`](../providers/)를 반환합니다. 검색 과정이 공급자를 소유하며 후보가 건너뛰어지거나 교체되면 공급자를 해제합니다.

```csharp
public interface IModLoader : IModDiscoveryProvider
{
    IModFileProvider CreateProvider(string url, string modName);
    string GetFallbackModId(string url, string entryName);
}
```

| 내장 로더 | 지원하는 항목 | 대체 ID |
| --- | --- | --- |
| `FolderModLoader` | 기존 디렉터리 | 디렉터리 이름 |
| `ZipModLoader` | 대소문자를 구분하지 않는 `.zip` 확장자(기존 디렉터리 제외) | 확장자를 뺀 파일 이름 |
| `SevenZipModLoader` | 대소문자를 구분하지 않는 `.7z` 확장자(기존 디렉터리 제외) | 확장자를 뺀 파일 이름 |

읽을 수 있는 `manifest.json`에서 `id`가 빠졌을 때만 대체 ID를 사용합니다. `example.zip`이라는 디렉터리는 디렉터리 로더가 엽니다. ZIP과 7z 로더는 `user://archive_passwords.json`에 저장된 비밀번호를 사용할 수 있습니다. 런타임에 아카이브 지원이 내장되어 있어 별도로 7-Zip을 설치할 필요가 없습니다.

여러 로더가 일치할 때 선택하는 방법은 [검색 레지스트리](../discovery-registry/)를 참조하세요.
