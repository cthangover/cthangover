# 파일 공급자 — `IModFileProvider`

파일 공급자는 모드 기준 상대 경로로 하나의 스토리지 루트에 접근할 수 있게 합니다. 매니페스트 읽기, 컴파일, 리소스 로드에 같은 인터페이스를 사용합니다. 커널은 디렉터리, ZIP, 7z 공급자를 지원합니다. `SubdirModFileProvider`는 기존 공급자의 하위 디렉터리로 접근 범위를 제한합니다.

| 멤버 | 동작 |
| --- | --- |
| `Mod`, `RootPath` | 스토리지 식별자와, 존재하는 경우 실제 파일 시스템 경로 |
| `FileExists(path)` | 상대 경로에 파일이 있는지 확인합니다 |
| `ListFiles(directory)` | 바로 아래 항목을 나열합니다. 디렉터리 이름은 `/`로 끝나며 숨김 항목은 제외합니다 |
| `ReadFileText(path)`, `ReadFileBinary(path)` | 전체 파일을 UTF-8 텍스트 또는 바이트로 읽습니다. 파일이 없으면 `null`을 반환합니다 |
| `OpenStream(path)` | 호출자가 닫아야 하는 스트림을 엽니다. 아카이브 파일 스트림은 순방향 읽기만 지원할 수 있습니다 |
| `GetFileSystemPath(path)` | 있으면 실제 경로를 반환합니다. 아카이브 공급자는 `null`을 반환합니다 |
| `ResolveIncludePath(includePath, currentPath)` | 포함할 파일의 경로를 원본 파일 기준으로 확인합니다 |
| `Dispose()` | 공급자와 열려 있는 아카이브를 해제합니다 |

공급자를 해제하기 전에 스트림을 닫으세요. 소비자가 스트림을 지원하는 경우 큰 파일에는 `OpenStream`을 사용하세요. 아카이브 공급자는 여러 파일을 순차적으로 읽는 `IModFileSequence.VisitFiles`도 구현합니다. 실제 파일 경로가 필요한 경우 아카이브 안의 항목을 고려해야 합니다.
