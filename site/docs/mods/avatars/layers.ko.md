# 논리 아바타와 PNG 레이어

`avatar_base`는 아바타 정의, 프리셋 그룹과 인스턴스별 상태를 제공합니다. `avatar_layers`는 투명 PNG를 사용하는 `layers` 렌더러를 제공합니다. 이런 API는 C#에서 호출할 수 있습니다. 대화의 `first=`와 `second=`는 여전히 초상화 경로를 사용합니다. 아바타 렌더링과 저장은 직접 연결하세요.

## 정의와 이미지

`avatar_layers>=0.1.0`에 의존하도록 설정합니다. 이미지를 `avatar_layers/<prefix>/`에 넣고 `Kind: avatar` 엔티티를 만듭니다. 파일 예시는 `avatars/hero.json`입니다.

```json
{
  "Kind": "avatar",
  "Items": [{
    "Id": "my_game/hero", "Renderer": "layers",
    "BaseValues": {
      "canvas": {"Width": 512, "Height": 1024},
      "layers/body": {"Image": "hero/body.png", "Order": 0}
    },
    "Groups": {
      "eyes": {
        "Default": "open", "Priority": 100,
        "Presets": {
          "open": {"Values": {"layers/eyes": {"Image": "hero/eyes_open.png", "Order": 10}}},
          "closed": {"Values": {"layers/eyes": {"Image": "hero/eyes_closed.png", "Order": 10}}}
        }
      }
    }
  }]
}
```

이미지는 `avatar_layers/` 기준의 정확한 경로에 `.png`까지 포함해서 지정합니다. 모드 파일 공급자가 ZIP 안의 경로도 찾습니다. 콘텐츠별로 고유한 접두사를 사용하세요.

## 프리셋 합성

그룹마다 프리셋을 하나 선택합니다. `BaseValues`에서 시작해 `Priority` 오름차순으로 적용하고 값이 같으면 그룹 이름의 서수 순서를 따릅니다. 나중 값은 해당 키의 이전 값을 통째로 바꿉니다. 이름은 대소문자를 구분합니다. 빈 프리셋은 값을 추가하지 않으며 `auto`는 일반 이름입니다.

`ApplyPresets`는 변경 전에 모든 쌍을 검사합니다. 알 수 없는 이름은 오류가 발생하며 지정하지 않은 그룹은 기존 선택을 유지합니다. 인스턴스마다 정의 복사본과 선택을 관리합니다. `Resolve()`는 전체 대상 상태를 반환하므로 새 상태에서 빠진 레이어는 제거됩니다.

## 레이어 필드

| 키 또는 필드 | 의미 |
| --- | --- |
| `canvas` | 양의 유한한 `Width`와 `Height`. 기본값은 512×1024입니다. |
| `layers/<id>` `string` | 캔버스를 채울 PNG 경로입니다. 순서는 0입니다. |
| `layers/<id>` `object` | 아래 설정을 사용합니다. |
| `layers/<id>` `null` | 레이어를 숨깁니다. 여기서 `null`은 렌더러가 해석하는 리터럴 값입니다. |
| `Image` | 표시할 레이어에 필요합니다. |
| `Order` | 오름차순으로 그리며 같으면 키 ID의 서수 순서를 따릅니다. |
| `X`, `Y`, `Width`, `Height` | 캔버스 픽셀 단위입니다. 크기가 0이면 해당 캔버스 크기를 사용합니다. |
| `Visible`, `Opacity` | 기본값은 `true`와 `1`입니다. 알파는 0~1입니다. |
| `FlipH`, `FlipV` | 사각형 안에서 이미지를 뒤집습니다. |

알 수 없는 키나 속성, 잘못된 크기는 거부됩니다. 전환 시간이 양수여도 PNG는 즉시 바뀝니다. 눈 깜박임, 스켈레톤 변형, 마스크, 레이어 애니메이션은 내장되어 있지 않습니다.

## 표시와 저장

```csharp
IAvatar avatar = AvatarCatalog.Create("my_game/hero");
IAvatarRenderer renderer = AvatarRenderers.Create(avatar);
host.AddChild(renderer.View);
avatar.ApplyPresets(new Dictionary<string, string> { ["eyes"] = "closed" });
renderer.Apply(avatar.Resolve(), transitionSeconds: 0.15);
AvatarState state = avatar.CaptureState();
// Before freeing the host or unloading the renderer mod:
renderer.Dispose();
```

`Cthangover.Mods.Avatars`를 사용하세요. `AvatarRenderers.Create(avatar)`는 초기 프레임을 적용합니다. 소유 기능이 자체 저장 데이터에 `AvatarState`를 기록하고 `AvatarCatalog.Create(state.AvatarId, state)`로 복원합니다. 저장에 없는 그룹은 기본값을 사용합니다. 아바타 ID가 다르거나 선택을 인식할 수 없으면 오류가 납니다. 삭제된 프리셋은 명시적으로 마이그레이션하세요.

표시 작업은 Godot 메인 스레드에서 수행합니다. 렌더러가 노드와 텍스처를 소유하므로 부모 노드보다 먼저 해제합니다. 시각 검증이 실패하면 이전 프레임이 유지되며, 이미 바꾼 논리 상태는 소유자가 처리합니다. `IAvatarRendererFactory`는 모드 로드 때 등록하고 언로드 때 제거합니다.

구현은 `mods/avatar_base/src/`와 `mods/avatar_layers/src/`에 있습니다. `avatar_layers__contracts`는 렌더링과 리소스 소유를 검증합니다.
