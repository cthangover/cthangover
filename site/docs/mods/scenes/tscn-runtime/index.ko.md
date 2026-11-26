# 런타임에서 TSCN 씬 로드

Cthangover는 모드 폴더나 ZIP에 들어 있는 Godot 4 텍스트 씬을 생성할 수 있습니다. `IModFileProvider`로 파일을 읽고 게임 실행 중 지원하는 노드와 리소스를 구성합니다.

## 파일에서 노드 트리까지

`TscnScenes.LoadAndBuild("scenes/my_scene.tscn")`를 호출합니다. `TscnSceneResolver`는 모드 순서대로 경로를 해석하고 선택한 파일을 `TscnLexer`와 `TscnParser`로 읽은 뒤 패치를 적용합니다. `SceneBuilder`가 리소스와 노드를 만들고 내보낸 노드 참조와 시그널을 연결합니다. 호출할 때마다 캐시한 트리에서 새 인스턴스를 반환합니다.

리소스는 모드 상대 경로로 씁니다. `res://` 및 `res://mods/<mod>/scenes/...` 같은 디스크 경로는 정규화됩니다. 모드가 씬을 제공하지 않으면 네이티브 `PackedScene`을 로드할 수 있습니다. 패치된 네이티브 텍스트 씬은 런타임 빌더를 거칩니다. 사용할 수 있는 바이너리 `.scn`, `.escn`은 네이티브 로더로 처리합니다.

## 씬 문법

아래에는 루트, 스타일을 지정한 버튼, 스크립트가 있습니다. 스크립트 클래스명과 파일명을 맞춥니다.

```ini
[gd_scene format=3]

[ext_resource type="Script" path="src/MyPanel.cs" id="1_script"]

[node name="MyPanel" type="Control"]
script = ExtResource("1_script")

[node name="StartButton" type="Button" parent="."]
text = "Start"
theme_override_font_sizes/font_size = 18

[connection signal="pressed" from="StartButton" to="." method="OnStart"]
```

| 섹션 또는 필드 | 런타임 의미 |
|---|---|
| `[gd_scene]` | Godot 4 텍스트 씬 헤더입니다. `uid`, `load_steps`는 에디터 메타데이터입니다. |
| `[ext_resource]` | 리소스 종류, 경로, 씬 내부 ID입니다. 씬은 재귀적으로 인스턴스화합니다. 내보낸 `PackedScene` 속성에는 패킹한 씬을 넣습니다. |
| `[node]` | 이름이 있는 Godot 타입 또는 `instance=ExtResource(...)`입니다. 부모 경로는 루트 기준입니다. `groups`는 그룹, `node_paths`는 내보낸 참조 바인딩을 지정합니다. |
| `[sub_resource]` | 인라인 리소스입니다. 내장 빌더는 `StyleBoxFlat`, `StyleBoxEmpty`, `ShaderMaterial`, `ImageTexture`, `Gradient`, `GradientTexture1D`, `Curve`, `FontFile`을 포함합니다. |
| `[connection]` | 루트 기준 `from`, 시그널, 메서드를 쓰고 대상을 `to="."`로 지정합니다. `flags`는 선택 사항입니다. 런타임 파서는 루트 대상 연결을 유지합니다. 바인딩, 바인딩 해제 인수는 이 형식 범위 밖입니다. |

속성은 스칼라, 노드 경로, 문자열 이름, 벡터, 사각형, 색, 변환, 패킹 배열, `ExtResource(...)`, `SubResource(...)`를 지원합니다. 파서가 값의 설명을 저장하고 빌더가 Godot 값으로 변환합니다. 특수한 리소스나 속성은 실행 중 확인합니다. 런타임은 Godot 전체 씬 형식의 일부를 구현합니다.

## 스크립트와 진입점

```csharp
using Godot;

public partial class MyPanel : Control
{
    public void OnStart()
    {
        GetNode<Button>("StartButton").Disabled = true;
    }
}
```

컴파일된 C#을 가리키는 `script = ExtResource(...)`는 `ScriptTypeRegistry`를 통해 `Godot.Node` 타입에 연결됩니다. 트리 구성 후 콜백을 쓰려면 루트의 `__entry_point`에 `ITscnSceneEntryPoint` 구현 클래스를 지정합니다. `OnSceneBuilt`는 노드 경로와 시그널이 연결된 뒤 호출됩니다. 캐시된 트리가 복제될 수 있으므로 인스턴스마다 필요한 처리는 노드 생명주기 메서드에 둡니다.

## 빌더 확장

모드에서 `ISectionParser`, `IPropertyResolver`, `ISubResourceBuilder` 또는 `IExtResourceBuilder`를 구현해 확장합니다. 어셈블리 처리기가 모드와 함께 등록하고 해제합니다. 경로 해석과 구성 실패는 `TSCN`, `TSCN_BUILD` 로그에서 확인합니다.

- [씬 패치](../../patches/scenes.md)
- [모드의 C# 소스](../../src/)
- [UI 래퍼](../../wrappers/)
