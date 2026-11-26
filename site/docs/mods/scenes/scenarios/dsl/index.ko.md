# 시나리오 DSL 명령

시나리오는 명령을 순서대로 실행합니다. 로드된 모드가 사용 가능한 명령을 결정합니다. 다음 명령은 `dialog_base`가 제공하며, `stat_checks`의 `check`처럼 다른 모드가 액션이나 명령을 더합니다.

## 선택지, 라벨과 분기

`select` 바로 아래에 `option`을 놓습니다. 빈 줄이나 주석은 선택 블록을 닫습니다. `key=`는 현지화 키이며 따옴표 안의 텍스트가 대체 문구입니다. `select`는 `first=`, `second=` 아바타도 받습니다. `if=`가 거짓이면 항목이 숨겨집니다. 공백이 있으면 `if=...` 전체를 따옴표로 묶습니다. 모두 숨겨지면 다음 명령으로 갑니다.

```scenario
select "What now?" key=choice/prompt
option "Go home" key=choice/home -> :home
option "Explore" key=choice/explore -> :explore
:home
switch_scene home_vestibule
end
:explore
goto target=next
:next
end
```

로컬 `:label`로 이동합니다. 선택지 목적지의 우선순위는 `-> :label`, `goto=label`, 위치 인수 `:label`입니다. `goto`는 화살표나 `target=label`을 씁니다. `when`은 성공하면 화살표로, 실패하면 `else=`로 분기합니다. `wait=true timeout=8`을 쓰면 조건을 기다리고 시간이 지나면 `else=`로 갑니다. `end`는 실행을 끝내고 `empty`는 아무 작업도 하지 않습니다.

## 대화와 임시 값

`text`와 `ptext`는 `key=`, `first=character/expression`, `second=character/expression`, `hide_color=true`, `wait=false`를 지원합니다. `ptext`는 런타임에 `${var}`를 바꿉니다. `title`은 텍스트나 `key=`로 큰 제목을 보여 줍니다. `show_dialog`와 `hide_dialog`는 대화 상자를 전환합니다. 백그라운드 대사는 `who=`, `duration=`, `cue=`도 쓸 수 있습니다.

`set name value`는 현재 대화에 리터럴을 저장합니다. `set name=expression`, `cset name expression`, `cset name=expression`은 `expressions_base`로 숫자를 계산합니다. `flag name value`는 게임 상태를 저장합니다. 오브젝트나 맵 이벤트의 `flag self.done 1`은 해당 인스턴스 범위에 씁니다. 이야기 플래그는 저장되며 기다리던 다른 시나리오를 실행할 수 있습니다.

## 씬, 소리와 효과

| 명령 | 용도 |
|---|---|
| `background` | 확장자 없이 `backgrounds/`에서 이미지를 선택합니다. |
| `background_color` | 16진수나 지원 색상 이름으로 단색 배경을 정합니다. |
| `background_show_hide` | `show` 또는 `hide`로 페이드합니다. `duration=`은 초 단위(기본 1)이고 `wait=true`는 선택 사항입니다. |
| `switch_scene` | 논리 씬이나 `Battle` 같은 등록 경로로 들어갑니다. `speed=` 기본값은 4이고 `hidden=true`는 배경만 표시합니다. |
| `foreground` | 앞에 이미지를 띄웁니다. 빈 문자열로 지웁니다. |
| `effect` | `effects/`의 씬 효과를 ID로 재생합니다. `EffectFactory`는 폴더 모드에서 패킹 씬을 로드합니다. |
| `music`, `music_pause`, `music_play` | `playlists/tavern` 같은 재생 목록을 고르거나 현재 음악을 일시 정지하고 이어서 재생합니다. |
| `sound` | 확장자 없는 리소스 ID로 효과음을 한 번 재생합니다. |
| `light_set` | 한 줄 JSON 배열로 정적 광원을 최대 열 개 설정합니다. 뷰포트 기준 `x`, `y`, 픽셀 단위 `radius`, `influence`, `color`를 쓸 수 있습니다. 인수를 생략하면 지웁니다. |
| `light_use_time` | `true` 또는 `false`로 시간대에 따른 조명을 켜고 끕니다. |
| `delay` | 초 단위로 기다립니다(기본 1). `hidden` 또는 `hidden=true`로 숨기거나 두 번째 인수로 문구를 주고 선택적으로 `key=`를 씁니다. |
| `animation` | 기본 스프라이트에서 `start=`(기본 0), `count=`(기본 1)로 재생하거나 `sprites=`에 쉼표로 구분한 ID를 줍니다. `speed=`는 기본 1이고 `loop=`는 `true`입니다. |

```scenario
background "prolog/villa"
background_show_hide show duration=0.5 wait=true
light_set [{"x":0.43,"y":0.58,"radius":500,"influence":1,"color":"#ffff00"}]
delay 1.5 hidden=true
```

## 상호작용 오브젝트와 알림

`interactive_add id`는 추가, `interactive_remove id`는 제거, `interactive_clear`는 모두 제거합니다. `interactive_set id enabled=false`는 클릭을 끄고 `interactive_set id visible=false`는 숨깁니다. 두 값은 `true`도 받습니다.

`notify "텍스트"`는 알림을 대기열에 넣습니다. `key=`로 번역을 지정합니다. 최대 네 개가 동시에 표시되며 각각 10초 동안 보입니다.

## 파일 포함

`#`로 시작하는 줄은 주석입니다. 단독 줄 `---`는 헤더와 명령을 나눕니다. 새 시나리오의 루트 헤더에 `include_syntax: explicit-v1`을 쓰고 `$include{path}`로 파싱 전에 파일 조각을 가져옵니다. 경로는 현재 파일 기준이며 필요하면 `.json`을 시도합니다. 파일 누락과 순환은 오류입니다. 예전 시나리오는 `${path}`로 파일을 포함합니다. 명시 문법을 쓰면 `${var}`를 런타임 치환에 남길 수 있습니다.

```scenario
scene: home_kitchen
include_syntax: explicit-v1
---
$include{common/ambience.txt}
set player_name Marao
ptext "Welcome, ${player_name}!"
end
```

- [조건](conditions/)
- [수식](../expressions.md)
- [시나리오 액션](../actions/)
- [NPC 백그라운드 시나리오](../background.md)
- [상호작용 오브젝트](../../../interactives/)
- [효과음](../../../sounds/)
