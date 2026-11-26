# 모드를 ZIP으로 패키징

모드를 `.zip` 파일로 배포할 수 있습니다. 개발할 때는 폴더를 사용하면 파일을 하나씩 수정하고 게임에서 다시 불러오기 쉽습니다.

## 아카이브 구조

`manifest.json`과 모드 디렉터리를 ZIP의 루트에 둡니다. 매니페스트에 고정 `id`를 지정하세요. 생략하면 `ZipModLoader`가 아카이브 이름으로 ID를 만들므로 파일 이름을 바꿀 때 모드 ID도 바뀔 수 있습니다.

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

## ZIP 만들기

모드 폴더의 상위 디렉터리에서 다음 명령을 실행하세요. `my_mod/`의 내용을 루트에 바로 넣습니다.

```bash
(cd my_mod && zip -r ../my_mod_v0.1.0.zip .)
```

Python으로 패키징할 때는 모드 폴더를 아카이브의 루트로 넘깁니다.

```python
import shutil

shutil.make_archive("my_mod_v0.1.0", "zip", root_dir="my_mod")
```

## 발견과 로드

`UserDataModScanner`와 `GameDirModScanner`는 모드 루트에서 아카이브와 폴더를 찾습니다. `ZipModLoader`는 `.zip` 파일을 인식하고 `ZipModFileProvider`는 대소문자를 구분해 경로를 색인합니다. 각 항목은 필요할 때 읽습니다. 매니페스트 읽기, 리소스 탐색, 코드 컴파일은 폴더 모드와 같은 절차로 진행됩니다. [리소스 로더](../../resources/loaders/)를 참조하세요.

## 패키징한 모드 확인

ZIP을 `mods/`에 놓고 기존 폴더를 검색 범위 밖으로 옮긴 다음 게임을 시작하고 로그를 확인하세요. 저장소의 `tests/fixtures/mods/test_mod.zip`에 예제가 있습니다.

같은 모드 ID가 여러 개면 `ModDiscoveryService`가 루트 우선순위를 먼저 비교합니다. 우선순위가 같으면 `version`이 높은 항목을 고릅니다. 버전도 같으면 처음 발견한 후보가 유지됩니다. 패키지 형식은 선택에 영향을 주지 않습니다.

## 매니페스트 버전

배포 버전을 추적하고 같은 ID의 모드를 로더가 비교할 수 있도록 `1.2.0`과 같은 버전을 지정하세요.

```json
{
  "id": "my_mod",
  "name": "My Mod",
  "version": "1.2.0",
  "author": "you",
  "description": "..."
}
```

## 아카이브의 리소스

변경한 뒤 다시 패키징하고 게임을 재실행해 확인하세요. 개발 중이거나 개별 파일을 다시 불러올 때는 폴더를 사용합니다. 아카이브 파일에 대한 `GetFileSystemPath()`는 `null`을 반환합니다. 셰이더 리졸버처럼 실제 파일 경로가 필요한 리졸버는 필요한 리소스를 모드 캐시에 풀 수 있습니다. 아카이브 항목이 많을수록 색인에 드는 시간과 메모리가 늘어납니다.
