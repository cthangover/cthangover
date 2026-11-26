![cthangover 로고](/img/logo.png)

# 문서

커널과 모드 개발을 위한 안내서, 코드 예제, 설정 참고 자료입니다.

## 커널

`Core/`의 C# 커널은 게임을 시작하고 런타임에 어셈블리를 컴파일하며 리소스를 조회합니다. 씬, 저장, 이벤트, UI의 기반도 제공합니다. Godot 4.6.3 .NET에서 .NET 10을 사용합니다. 컬렉션은 게임 시스템과 시작 씬을 지정합니다.

| 주제 | 내용 |
| --- | --- |
| [커널 개요](core/) | 빌드, 부팅, 다시 로드 및 컴파일 캐시 |
| [실행 인수](core/launch-arguments.md) | 형식이 있는 인수와 런타임의 적용 값 |
| [DebugHost](core/debug-host.md) | 로컬 명령 전송, 진단 및 실행 결과 |
| [메모리와 캐시](core/memory.md) | 관찰 가능한 저장소와 힙 지표 |
| [화면 설정](core/display-settings.md) | 화면 프로필과 3D 렌더링 스케일 |
| [리소스 검색](resources/) | 스캐너, 로더, 공급자 |

## 엔진 모드와 게임

게임은 엔진 모드(`*_base`)에서 필요한 구성 요소를 선택합니다. 2D 셸 `shell2d_base`, 대화와 시나리오 DSL `dialog_base`, 캐릭터, 아이템, 퀘스트, 스킬, 세계 지도, 시간과 조명, `card_battle` 및 `ff_battle` 턴제 전투, 타일 월드 `rpg`, UI와 메뉴가 포함됩니다.

게임은 자체 콘텐츠와 선택한 메커니즘을 묶은 [컬렉션](mods/collections/)입니다. 런처는 한 프로세스 안에서 게임 컬렉션을 전환할 수 있습니다. 표에는 네 가지 예가 나와 있습니다.

| 게임 | 콘텐츠 모드 | 게임 플레이 |
| --- | --- | --- |
| `cthangover` | `cthangover_game`, `cthangover_murakami` | 캐릭터, 퀘스트, 아이템, 요리와 턴제 전투가 있는 비주얼 노벨 |
| `rpg_plus` | `rpg_plus_game`, `village_pack`, `classic_rpg_pack` | RPG Maker 스타일의 게임입니다. 프롤로그에서 직업을 선택하고 WASD로 이동하며 E/F로 상호작용합니다. [능력치, 판정 및 장비](mods/stats/), 수식 스킬, 지도 편집기와 [데이터 편집기](mods/schemas/)를 제공합니다. |
| `junior_reaper_paper_grief` | `junior_reaper_paper_grief` | 실내에서 마우스를 조작하는 등각 투영 수사 게임으로, 지도 이벤트와 여러 NPC의 배경 대화가 있습니다. |
| `novel_template` | `my_novel_game`, `town_pack` | 새로운 이야기를 시작하는 데 사용할 수 있는 짧은 비주얼 노벨 |

| 계층 | 위치 | 역할 |
| --- | --- | --- |
| 커널 | `Core/` | 모드, 데이터, 씬, 저장, 이벤트, UI를 위한 공통 서비스 |
| 엔진 모드 | `mods/<subject>_base` 및 메커니즘 | 셸, 대화, 캐릭터, 전투, 타일 월드, 메뉴 |
| 게임 | `collections/<game>` | 게임의 메커니즘과 시작 씬 |
| 콘텐츠 모드 | `mods/<game>_game`, `mods/<theme>_pack` | 씬, 지도, 시나리오, 캐릭터, 그림, 텍스트 |

커널은 여러 장르에서 쓸 수 있는 공통 서비스를 제공합니다. 다른 모드가 필요하면 `depends`에 선언합니다. [모드 매니페스트](mods/configs/)를 참고하세요.

## 모드 리소스와 데이터

| 주제 | 내용 |
| --- | --- |
| [아바타](mods/avatars/) | 대화 초상화 및 [PNG 레이어 아바타](mods/avatars/layers.md) |
| [배경](mods/backgrounds/) | 씬 배경 이미지와 깊이 맵 |
| [캐릭터](mods/characters/) | 캐릭터 JSON 정의와 능력치 |
| [상호작용 개체](mods/interactives/) | 클릭 영역과 동작을 갖춘 씬 개체 |
| [아이템](mods/items/) | 소모품, 재료, 레시피 |
| [속성 패치](mods/patches/) | 패치로 다른 모드의 엔터티 확장 |
| [스킬](mods/skills/) | 스킬 카드 시스템 |
| [효과음](mods/sounds/) | 효과음 정의 |
| [셰이더](mods/shaders/) | 사용자 지정 셰이더 효과 |

## 모드 구성

| 주제 | 내용 |
| --- | --- |
| [모드 매니페스트](mods/configs/) | `manifest.json` 참고 자료 |
| [게임 설정](mods/configs/game_config) | 게임 기본값 |
| [모드 설정](mods/configs/mod_config) | 캐시 및 파일 검색 |
| [카탈로그와 네트워크](mods/catalog/) | 온라인 카탈로그의 형식, 병합, 내보내기 |
| [컬렉션](mods/collections/) | 게임, 도구 모음, 메커니즘, 의존성 |

## 시나리오와 DSL

| 주제 | 내용 |
| --- | --- |
| [씬](mods/scenes/) | 씬 정의와 수명 주기 |
| [런타임 TSCN 씬](mods/scenes/tscn-runtime/) | 런타임에 모드의 Godot `.tscn` 로드 |
| [시나리오](mods/scenes/scenarios/) | `.scenario` 형식과 메타데이터 |
| [시나리오 동작](mods/scenes/scenarios/actions/) | `action` 명령 참고 자료 |
| [DSL 명령](mods/scenes/scenarios/dsl/) | 기본 명령과 모드 명령 |
| [조건](mods/scenes/scenarios/dsl/conditions/) | 플래그, 퀘스트 및 선택 메커니즘의 공통 조건 |
| [표현식](mods/scenes/scenarios/expressions.md) | 수치 할당, 난수 함수, 엄격한 대화 변수 |
| [배경 시나리오](mods/scenes/scenarios/background.md) | 동시 NPC 대화, 공간 조건, 반응, 패치, 디버깅 |

## 게임 시스템

| 주제 | 내용 |
| --- | --- |
| [RPG 월드](mods/rpg/) | 지도, 개체, 배치, 투영, 동료 및 선택 전투 |
| [지도 이벤트](mods/rpg/events.md) | 보이지 않는 상호작용 영역, 인라인 스크립트, 지역 플래그 |
| [능력치와 장비](mods/stats/) | 직업, 판정, 장비, 수식, 캐릭터 시트 |
| [제작](mods/crafting/) | 작업대, 레시피, 재료 교환 |
| [거래](mods/trading/) | 상점, 화폐, 구매 및 판매 |
| [효과](mods/effects/) | 씬 효과, 환경 방출기, 지도 마스크 |
| [전투](mods/battle/) | 전투 구조 및 사용자 지정 전투 모드 |
| [퀘스트](mods/quests/) | 퀘스트 정의와 진행 |
| [상태 효과](mods/status_effects/) | 강화, 약화, 기절 |
| [시간](mods/time/) | 게임 시계, 낮과 밤 및 조명 |
| [지도와 이동 구역](mods/map/) | 세계 지도, 이동, 명령, 편집기 |
| [영입](mods/recruiting/) | 캐릭터가 플레이어 편이 되는 방식 |
| [저장](mods/save/) | 데이터 모델과 저장 및 불러오기 |
| [모드 환경설정](mods/settings/) | 게임 내 메뉴의 모드별 설정 |

## 오디오

| 주제 | 내용 |
| --- | --- |
| [음악과 재생 목록](mods/musics/) | 배경 음악 및 재생 목록 구성 |
| [재생 목록 형식](mods/musics/playlists/) | JSON 스키마 |

## 모드 개발

| 주제 | 내용 |
| --- | --- |
| [실행과 테스트](mods/testing/) | 게임 선택, 개발 옵션, 테스트, 진단 아틀라스 |
| [연동과 다시 로드](mods/src/integrations.md) | 조건부 모드 연동, 어셈블리 처리 및 핫 리로드 |
| [번들 모듈](mods/modules/) | 하위 시스템, 메커니즘, 도구, 콘텐츠 |
| [C# 소스](mods/src/) | Roslyn 컴파일과 인터페이스 |
| [모드의 GDScript](mods/src/gdscript/) | 동작, 조건, 전투, 아이템 및 수명 주기 |
| [개발 도구](mods/editor_tools/) | 편집 창과 도구 모음 |
| [현지화](mods/locale/) | 언어 리소스 |
| [UI 템플릿](mods/wrappers/) | UI 래퍼 시스템 |
| [씬 이벤트](mods/metadata/) | `[SceneEvent]` 특성 |
| [ZIP 배포](mods/zip/) | 모드 패키징과 게시 |

## 모드 소스

| 주제 | 내용 |
| --- | --- |
| [리소스 개요](resources/) | 스캐너 → 로더 → 공급자 |
| [공급자](resources/providers/) | 디렉터리와 아카이브용 `IModFileProvider` |
| [스캐너](resources/scanners/) | 사용자·게임 디렉터리와 기타 소스용 `IModScanner` |
| [로더](resources/loaders/) | 디렉터리, ZIP, 7z용 `IModLoader` |
| [검색 레지스트리](resources/discovery-registry/) | `ModDiscoveryRegistry`의 등록과 역순 조회 |
