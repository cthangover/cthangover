# 씬 패치

모드는 상속 씬 형식의 패치로 지정한 경로의 `.tscn`을 수정할 수 있습니다. 패치에는 변경 사항을 적으며 런타임은 최종 선택된 기본 씬에서 나머지 데이터를 사용합니다. 엔티티 패치는 별도 형식입니다. [엔티티 패치](index.md)

## 패치 만들기

Godot에서 파일 → 새 상속 씬을 선택하고 기본 씬을 고른 뒤 모드의 `patches/scenes/` 아래에 저장합니다. 루트는 `PackedScene`을 인스턴스화하고 그 리소스 경로가 대상을 가리킵니다. `scenes/menu/main_menu.tscn`, `res://scenes/menu/main_menu.tscn`, `res://mods/<mod>/scenes/menu/main_menu.tscn`은 같은 씬을 가리킵니다.

```ini
[gd_scene format=3]

[ext_resource type="PackedScene" path="res://mods/my_mod/scenes/menu/main_menu.tscn" id="1_target"]

[node name="MainMenuScene" instance=ExtResource("1_target")]
```

## 레이어 적용 순서

런타임은 일반 덮어쓰기 순서로 기본 씬을 고르고 모드 로드 순으로 패치를 적용합니다. 모드 내부에서는 파일 경로순입니다. `00-`, `10-` 같은 접두사로 순서를 정할 수 있습니다. 각 레이어는 앞선 결과에 적용됩니다.

예를 들어 `shell2d_base`는 `scenes/ui/base_scene.tscn`을 제공합니다. `dialog_base` 패치는 대화 스크립트를 붙이고 `Scene`의 인덱스 2에 `DialogCanvas`를 삽입합니다. `rpg`는 `dialog_base`에 의존하고 같은 인덱스에 `RpgWorldHost`를 넣으므로 타일 월드는 대화 아래에 놓입니다.

```ini
[gd_scene load_steps=4 format=3]

[ext_resource type="PackedScene" path="res://mods/shell2d_base/scenes/ui/base_scene.tscn" id="1_target"]
[ext_resource type="Script" path="res://mods/dialog_base/src/UI/Executable/ExecutableMainEventChain.cs" id="2_chain"]
[ext_resource type="PackedScene" path="res://scenes/ui/dialog_canvas.tscn" id="3_dialog"]

[node name="BaseScene" instance=ExtResource("1_target")]
script = ExtResource("2_chain")

[node name="DialogCanvas" parent="Scene" index="2" instance=ExtResource("3_dialog")]
```

## 작업

노드 헤더에 `type=`이나 `instance=`가 있으면 노드를 추가합니다. 둘을 생략하면 기존 경로를 덮어씁니다. 경로를 찾지 못하면 로그를 남기고 건너뜁니다. 일반 작업은 Godot에서 작성하고 다른 작업에는 `.tscn`의 예약 메타데이터를 사용합니다.

| 작업 | 문법 |
|---|---|
| 루트 또는 속성을 덮어씁니다. | `key = value` |
| 노드 또는 씬 인스턴스를 추가합니다. | `type=` / `instance=ExtResource(...)` |
| 스크립트, 형제 순서, 노드 그룹을 바꿉니다. | `script`, `index`, `groups` |
| 개별 그룹 이름을 추가하거나 제거합니다. | `metadata/_patch_add_groups` / `metadata/_patch_remove_groups` |
| 내보낸 노드 참조를 다시 연결합니다. | `node_paths` / `NodePath(...)` |
| 노드나 하위 리소스를 제거합니다. | `metadata/_patch_delete = true` |
| 경로 패턴과 일치하는 하위 노드를 제거합니다. | `metadata/_patch_delete_nodes` |
| 키 또는 패턴으로 속성을 제거합니다. | `metadata/_patch_remove` |
| 선택자로 연결을 제거합니다. | `metadata/_patch_remove_connections` |
| 사용하지 않는 외부 리소스를 ID로 제거합니다. | `metadata/_patch_remove_ext_resources` |
| 모든 레이어 뒤 참조가 없는 리소스를 정리합니다. | `metadata/_patch_gc = true` |
| 런타임 진입점을 바꿉니다. | `__entry_point` |

```ini
[node name="TelegramLink" parent="."]
metadata/_patch_delete = true

[node name="LoadBtn" parent="MenuContainer"]
metadata/_patch_remove = PackedStringArray("theme_override_*")
```

노드를 지우면 하위 노드, 관련 연결, 하위 트리를 가리키는 `NodePath` 바인딩도 삭제됩니다. 씬 루트는 유지됩니다. 경로는 루트의 자식부터 씁니다. `*`는 `/`를 포함한 임의 문자열, `?`는 한 글자에 일치합니다. 속성을 제거하면 Godot 기본값을 사용합니다. 배열은 전체를 바꿉니다.

## 연결과 리소스

보통의 `[connection ...]` 섹션으로 연결을 추가합니다. `from`은 `Panel/Button`처럼 루트 기준 경로로 쓰고 대상은 `to="."`로 지정합니다. 런타임 파서는 루트가 대상인 연결을 유지합니다. 빌더는 출발지 시그널과 대상 메서드를 확인합니다. 제거하려면 패치 루트에 `_patch_remove_connections`를 설정합니다. 선택자에는 `signal`과 `from` 또는 `to`가 필요하고 `method`, `flags`도 쓸 수 있습니다. 생략한 필드는 모든 값에 일치합니다.

```ini
[connection signal="pressed" from="MenuContainer/LoadBtn" to="." method="_on_load_pressed"]
```

```ini
[node name="MainMenuScene" instance=ExtResource("1_target")]
metadata/_patch_remove_connections = PackedStringArray(
    "from=MenuContainer/LoadBtn;signal=pressed",
    "to=.;signal=quit"
)
```

종류와 경로가 같은 외부 리소스는 다시 사용합니다. 다른 리소스와 ID가 충돌하면 `_pN` 접미사를 붙이고 참조를 바꿉니다. `_patch_gc`는 전 레이어 적용 후 쓰이지 않는 외부 및 하위 리소스를 한 번 정리합니다.

## 최종 씬 디버깅

Godot 편집기에는 각 상속 씬이 표시됩니다. 여러 모드를 합친 결과는 `ScenePatchDebug.DumpEffective(scene, label)`과 `TSCN` 로그 분류로 확인합니다. 다른 모드가 쓰는 노드 경로는 유지합니다. 패치는 텍스트 `.tscn`을 대상으로 하며, 패치한 네이티브 씬도 런타임 빌더를 거칩니다.
