# 씬 배경

씬 로더와 `background` 명령은 배경 이미지와 선택적인 `_depth`, `_albedo` 파일을 찾습니다. 시간대 조명이 켜져 있으면 2D 조명 셰이더가 두 파일을 사용합니다.

## 디렉터리 구조

```filestree
backgrounds/
└── {scene_name}/
    ├── {image_name}.png
    └── {image_name}_depth.png   # optional depth map
```

## 게임 예시: 무라카미와의 만남

`mods/cthangover_murakami/backgrounds/town/meetingmurakami/`의 파일입니다.

```filestree
meetingmurakami/
├── 00002-1920617752.png       # wolf tracks at the door
├── 00002-1920617752_depth.png
├── 00014-1724512349.png       # Murakami at her door
├── 00014-1724512349_depth.png
├── 00024-3950100873.png
├── 00024-3950100873_depth.png
├── 00031-3535505844.png       # werewolf reveal
├── 00031-3535505844_depth.png
├── 00055-1920617752.png
├── 00055-1920617752_depth.png
├── 00078-2783395178.png       # inside, different angle
├── 00078-2783395178_depth.png
├── 00079-2783395178.png       # inside the house
├── 00079-2783395178_depth.png
├── 00136-3647329618.png       # dark room
└── 00136-3647329618_depth.png
```

예시의 각 배경에는 회색조 `_depth.png`가 있습니다. 2D 조명 셰이더는 이 값으로 픽셀마다 빛이 미치는 영향을 조절합니다. `light_set`은 광원의 위치, 반경, 색상과 영향도를 설정합니다.

## 시나리오에서 사용

```scenario
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks

background "town/meetingmurakami/00014-1724512349"
text "- Dear lady!" key=meeting/after_wolf/greeting first=marao/think
```

경로는 `backgrounds/` 기준이며 `.png`를 생략합니다.

## 씬의 기본 배경

씬 정의에서 진입 시 불러올 배경을 지정할 수 있습니다.

```jsonc
{
  "name": "home_kitchen",                                  // Scene identifier
  "defaultBackground": "home/kitchen",                     // Background image loaded when entering the scene
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario" // Fallback when the scene has no candidates
}
```

`priority`는 조건을 충족한 장면 이벤트의 실행 순서를 정합니다. 배경을 바꾸려면 `defaultBackground` 또는 `background`를 사용합니다. 중복 이미지 ID의 선택은 [모드 로드 순서](../load-order/)에 따릅니다.

## 배경 추가

1. 모드에 `backgrounds/{scene}/{name}.png`를 만듭니다.
2. 필요에 따라 회색조 깊이 맵 `{name}_depth.png`를 추가합니다.
3. 시나리오에서 `background "scene/name"`을 사용합니다.
4. 기본 배경으로 지정하려면 씬 JSON의 `defaultBackground`를 설정합니다.

## 배경 생성

프로젝트에서는 Stable Diffusion과 Flux 등을 사용해 배경을 생성합니다.

1. 씬 설명을 작성합니다.
2. 기본 PNG를 생성합니다.
3. 깊이 추정 모델이나 ControlNet으로 깊이 맵을 만듭니다.
4. 두 파일을 해당 디렉터리에 넣습니다.
