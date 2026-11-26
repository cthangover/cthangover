# 상점과 거래

`trading`은 `shop` 엔터티와 `trade.open` 동작을 추가합니다. 화폐는 일반 인벤토리 아이템입니다. 기본값은 이 모드가 제공하는 `money/coin`입니다. 상점 재고는 무제한이며 따로 저장되지 않습니다. 플레이어가 판 아이템이 판매 목록에 추가되지는 않습니다.

상점 정의를 `shops/`에 넣고 `trading`과 상품을 정의한 모드에 대한 의존성을 선언합니다.

```json
{
  "Kind": "shop",
  "Items": [{
    "Id": "my_game/merchant", "Name": "my_game/merchant/name",
    "Currency": "money/coin",
    "Sells": [{"Item": "rpg_plus/elixir", "Price": 10}],
    "Buys": [{"Item": "rpg_plus/branches", "Price": 1}]
  }]
}
```

`Name`은 현지화 키입니다. `Sells`는 플레이어가 살 수 있는 품목, `Buys`는 상인이 사들이는 품목입니다. 단가는 양의 정수이며 1보다 작은 가격은 무시합니다. 예시 품목은 `rpg_plus_game`에 있습니다.

```scenario
action trade.open shop=my_game/merchant
end
```

거래 창 왼쪽에는 상점 상품, 오른쪽에는 플레이어 가방이 있습니다. 품목을 고르고 슬라이더, −/+, 또는 모두 버튼으로 수량을 정한 뒤 구매나 판매를 누릅니다. 구매는 가진 화폐, 판매는 가방의 수량으로 제한됩니다. 상인은 매입 목록에 있는 물건만 삽니다. 거래 중에는 움직일 수 없고 Esc로 창을 닫습니다.

RPG Plus는 `mods/rpg_plus_game/shops/village_merchant.json`에 `rpg_plus/village_merchant`를 정의합니다. 상점을 확장하려면 해당 모드에 의존성을 두고 `patches/shop/<your_mod>.json`을 사용하세요. 상품에는 선언된 병합 키가 없습니다. 상품 하나를 변경하려면 다음과 같이 명시적인 연산을 사용합니다. `"Sells$add": {"$key": "Item", "$items": [{"Item": "rpg_plus/elixir", "Price": 12}]}`. 일반 `$add`는 목록 끝에 추가합니다. [배열 패치](../patches/arrays-and-identity.md)를 참조하세요.

인벤토리 변경은 `items_base` 저장 슬롯에 기록됩니다. 데이터 편집기와 명령 팔레트는 `mods/trading/schemas/trading.json`을 사용합니다. 구현은 `mods/trading/src/`에 있습니다.
