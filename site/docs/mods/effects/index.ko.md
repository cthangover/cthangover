# 효과와 환경 프로필

`effects_base`는 씬 효과와 지속형 환경 효과를 제공합니다. 시나리오의 `effect <id>`가 `effects/`에서 효과 씬을 불러옵니다. 환경 효과는 방출기 데이터가 있는 `atmosphere` 엔터티로 정의하고 지도 전체나 칠한 셀에 적용합니다.

## 프로필 예제

```json
{
  "Kind": "atmosphere",
  "Items": [{
    "Id": "my_game/ash", "Name": "my_game/ash/name",
    "Emitters": [{
      "Type": "particles", "Shape": "flake", "Count": 80,
      "Color": "#a0a0a070", "Velocity": [0.1, 0.02, -0.4],
      "Height": [0.1, 5], "Size": [0.5, 1.2], "Sway": 0.2, "Seed": 17
    }]
  }]
}
```

프로필을 `atmospheres/`에 둡니다. 지도의 `Atmosphere`는 지도 전체의 프로필을 선택하고, `Effects` 목록은 `Cells` 마스크가 있는 추가 프로필을 지정할 수 있습니다. RPG 지도 편집기의 효과 도구로 마스크를 칠하거나 지웁니다. 효과 편집기에서 프로필을 조정하고 선택한 채로 지도 편집기를 열 수 있습니다. 마지막 셀을 지우면 배치도 제거됩니다. 모델 v2에서 마스크를 지원합니다.

`particles`는 `flake`, `leaf`, `glow`, `dust`, `streak`를 지원합니다. `Velocity`는 초당 XYZ 월드 단위이며 Z 양의 방향은 위입니다. `Height`는 월드 단위 범위, `Size`는 픽셀 반경 범위입니다. `Pulse`는 주기적인 흐려짐을, `Trail`은 궤적의 지속 시간을 제어합니다. 검증은 방출기당 0~512개, 프로필당 최대 2048개를 허용합니다. `ripples`는 이름이 있는 `Region`에 투영한 고리를 그립니다. 타일 호스트는 `water` 영역을 제공합니다. 영역이 없으면 그리지 않습니다. 시각 효과의 난수는 게임 플레이와 독립적입니다.

## 확장과 호스팅

`effects_base`에 의존하는 모드에서 `IAtmosphereEmitterFactory`를 구현합니다. `Id`는 JSON의 `Type`과 대응합니다. `Create`는 사용자 지정 `ExtraFields`를 포함하는 `AtmosphereEmitterInfo`를 받고 `IAtmosphereEmitter`를 반환합니다. `Advance`는 프레임마다 한 번 갱신하고 `Draw`는 컨텍스트 투영으로 그립니다. `Dispose`는 소유 자원을 해제합니다. 모드 파이프라인은 팩터리를 등록·해제하며 중복되거나 알 수 없는 형식, 유효하지 않은 범위를 보고합니다.

RPG 지도 밖에서는 `AtmosphereView`를 만들고 경계 및 `Func<Vector3, Vector2>` 투영과 함께 `Configure(profileId, context)`를 호출한 뒤 프레임마다 `Advance(delta)`를 호출합니다. 직접 해제하기 전에는 `Release()`를 호출합니다. 트리에서 나갈 때도 자원이 해제됩니다. 환경 엔진은 RPG 없이 사용할 수 있습니다. 씬을 나가거나 렌더러 및 프로필을 바꿀 때 소유 방출기가 해제됩니다. 호환되는 기하 변경은 애니메이션 상태를 유지합니다.

구현은 `mods/effects_base/src/Atmosphere/`, `mods/effects_editor/`, 환경 효과 스키마 및 `mods/rpg/src/Model/RpgMap.cs`에 있습니다.
