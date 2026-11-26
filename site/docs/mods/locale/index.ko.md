# 모드 현지화

게임 문자열은 모드의 `locale/` 디렉터리에 UTF-8 `.properties` 파일로 저장합니다. 게임은 선택한 언어의 파일을 로드합니다.

## 파일과 우선순위

로더는 `locale/` 바로 아래의 `<lang>.properties`와 `_<lang>.properties`로 끝나는 파일을 읽습니다. `scenarios_en.properties`는 대화용 이름 규칙이며 키는 UI 키와 합쳐집니다. 줄마다 `key=value` 하나를 적습니다. 앞뒤 공백은 제거되고 `#`로 시작하는 줄은 주석입니다. 첫 `=`에서 나눕니다.

게임 이름과 설명 등 컬렉션 패키지 문자열을 먼저 읽습니다. 그 뒤 활성 모드의 문자열을 로드 순서대로 합치며 나중 값이 우선합니다. 설치만 된 모드의 `mod_<id>_name`과 `mod_<id>_desc`도 키가 비어 있으면 런처가 읽습니다.

## 키 이름

고정 키를 쓰세요. 콘텐츠별로 `characters/`, `items/`, `rooms/`, `quest/`, `settings/`, `ui/` 같은 접두사를 사용할 수 있습니다. 아이템 이름과 설명은 보통 `name`과 `desc`로 끝납니다. 퀘스트 일지 표식은 `{quest Name}/tag/{tag}`를 사용합니다. `{0}`, `{1}` 같은 서식 자리표시자는 번역에 유지하세요.

다음은 `menu_base`, `cthangover_game`, `cooking` 언어 파일의 예시입니다.

```properties
settings/language = Language
settings/volume = Volume
characters/player/marao = Marao
mod_cooking_name = Cooking
```

## 대화 키

시나리오 문장을 `scenarios_<lang>.properties`에 넣고 `key=`에서 참조합니다. 예제의 Cook 선택지는 `cooking/locale/scenarios_en.properties`에서 가져옵니다. 키가 없으면 시나리오 텍스트를 대체 문장으로 쓸 수 있습니다. 질문이 없는 빈 `select ""`에는 키가 필요 없습니다.

```properties
rooms/kitchen/opt_cook = Cook
```

```scenario
option "Cook" key=rooms/kitchen/opt_cook -> :cook
```

## 언어와 API

설정 메뉴는 `LanguageCode.Supported` 순서를 따릅니다.

| 언어 | 코드 |
| --- | --- |
| 러시아어 | `ru` |
| 영어 | `en` |
| 스페인어 | `es` |
| 중국어 | `zh` |
| 일본어 | `ja` |
| 한국어 | `ko` |
| 베트남어 | `vi` |

`LocaleLoader.LoadCurrentLanguage()`는 활성 컬렉션의 `settings.language`나 저장한 설정을 읽고 `en-US`, `en_us`, `EN`을 `en`으로 정규화합니다. 지원하지 않는 값은 경고를 남기고 `ru`를 사용합니다. `LoadLocale(locale)`는 Godot `Translation`을 생성하고 해당 언어 리소스를 교체해 활성화합니다. 직접 호출할 때는 정확한 코드를 전달하세요.

C#의 `GodotTranslationProvider.Instance.Get(key)`는 Godot가 번역되지 않은 키를 그대로 돌려주면 `null`을 반환합니다. 호출자가 대체 문장을 쓸 수 있습니다. 대체 문장이 없는 UI에는 키가 보일 수 있습니다.

언어를 추가하려면 `LanguageCode.Supported`와 `SettingsMenu`의 언어 키를 확장하고 `menu_base/locale/languages_<lang>.properties`에 현지화된 표시 이름을 추가한 뒤 콘텐츠를 번역하세요.

## 파일 검증

`locale_atlas`는 설치된 모드, 시나리오와 코드 참조, 컬렉션 텍스트, `.tscn` 및 인코딩을 검사합니다. 번역 누락은 경고입니다. 선언되지 않은 필수 키, 잘못된 인코딩, 선언 충돌은 오류가 될 수 있습니다. `report.md`와 `report.json`에서 위치를 확인하세요. 번역 편집기는 변경 사항을 소유 모드에 기록합니다.

```bash
godot --path . -- --locale-atlas --locale-out=res://tests/artifacts/locale_atlas
```
