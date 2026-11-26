# 제작 작업대

`crafting`은 재료를 제품으로 바꾸는 작업대를 추가합니다. `items_base`의 `recipe` 종류를 사용하고 `craft_station`을 추가합니다. 작업대에 등록된 레시피는 처음부터 이용할 수 있습니다. 요리에는 별도의 화면과 레시피 접근 규칙이 있습니다.

```json
{
  "Kind": "craft_station",
  "Items": [{
    "Id": "my_game/workbench", "Name": "my_game/workbench/name",
    "Recipes": ["my_game/salve"]
  }]
}
```

작업대는 `stations/`에 넣고 레시피는 `recipes/`에 정의합니다.

```json
{
  "Kind": "recipe",
  "Items": [{
    "Id": "my_game/salve", "Name": "my_game/salve/name",
    "Description": "my_game/salve/description", "Time": 5,
    "Input": [{"Id": "rpg_plus/mushroom", "Count": 2}],
    "Output": [{"Id": "rpg_plus/salve", "Count": 1}]
  }]
}
```

예시는 `crafting`과 재료 및 제품을 정의한 `rpg_plus_game`에 의존합니다. 이름과 설명은 현지화 키입니다. `Time`은 게임 시간으로 경과하는 분을 정합니다.

```scenario
action craft.open station=my_game/workbench
end
```

창에는 레시피, 보유 재료와 필요량, 제작 결과가 표시됩니다. 전체 레시피가 유효하고 재료가 충분할 때 제작할 수 있습니다. 재료를 빼기 전에 모든 아이템과 양의 수량을 확인합니다. 제작을 눌러야 재료가 소모됩니다. 창이 열려 있으면 이동할 수 없고 Esc로 닫습니다.

결과물은 `items_base`가 저장하는 일반 인벤토리 아이템입니다. 작업대에 별도의 인벤토리나 저장 슬롯은 없습니다. 데이터 편집기는 `crafting`이 제공하는 스키마로 작업대와 레시피를 편집합니다.

구현은 `mods/crafting/src/`, 스키마는 `mods/crafting/schemas/crafting.json`에 있습니다. `woodland` 테스트 모음은 재료 수집부터 제작까지 확인합니다.
