# Характеристики, классы, проверки и экипировка

Мод `stats_base` хранит числовые характеристики персонажей. `stat_checks` использует их в сценариях, `equipment` добавляет бонусы экипировки, а `battle_formulas` применяет их в бою. Правила для примеров и RPG Plus находятся в `classic_rpg_pack`.

## Характеристики

В JSON-файле укажите `Kind: stat` и массив `Items`. Ниже заданы базовая сила, вычисляемое здоровье и запас маны, который тратят действия.

```json
{
  "Kind": "stat",
  "Items": [
    { "Id": "str", "Name": "classic/stat/str", "Default": 5, "Min": 1 },
    { "Id": "hp", "Name": "classic/stat/hp", "Formula": "12 + vit * 3 + level * 2", "Min": 1, "Binds": "health" },
    { "Id": "mp", "Name": "classic/stat/mp", "Formula": "int * 2 + level * 2", "Min": 0, "Pool": true }
  ]
}
```

`Binds` переносит итог в боевой атрибут `health`, `attack`, `defence` или `point`. `Group` и `Order` определяют расположение строк в листе персонажа. `Hidden` скрывает строку.

## Классы и модификаторы

Сущность `archetype` задаёт начальные характеристики или формулы, модификаторы и действия, открываемые с ростом уровня. В примере сокращено описание воина из `classic_rpg_pack`.

```json
{
  "Kind": "archetype",
  "Items": [
    {
      "Id": "classic/warrior",
      "Name": "classic/archetype/warrior",
      "Stats": { "str": "7 + level * 2", "vit": "6 + level * 2" },
      "Traits": [{ "Stat": "hp", "Percent": 10 }],
      "Learnings": [{ "Level": 1, "Action": "classic/power_strike" }]
    }
  ]
}
```

Игра последовательно ищет значение в `Stats` персонажа, в `Stats` класса, в `Formula` характеристики и в её `Default`. Затем прибавляет постоянные бонусы и учитывает модификаторы по формуле `(значение + сумма Add и Formula) × (1 + сумма Percent / 100)`. В конце применяются границы `Min` и `Max`. Модификаторы задаются у персонажа, класса или экипировки. Моды могут добавлять их через `ITraitSource`.

Формулы поддерживают арифметику, сравнения, `&&`, `||`, `!`, `cond ? a : b` и функции `min`, `max`, `floor`, `ceil`, `round`, `abs`, `sqrt`, `clamp`, `rand(lo, hi)`, `chance(p)` и `if(c, a, b)`. Деление на ноль и чтение неизвестной переменной дают ноль. Валидатор может указать на неизвестное имя.

## Экипировка

В `equip_slot` список `Accepts` задаёт допустимые типы предметов. У сущности `Kind: item` поле `Equip` задаёт тип, `Traits` начисляет бонусы при экипировке, а `Archetypes` может ограничить использование по классам. Чтобы предмет экипировался из инвентаря, укажите `ItemAction: action/equip`.

```json
{
  "Kind": "equip_slot",
  "Items": [{ "Id": "weapon", "Name": "classic/slot/weapon", "Accepts": ["sword", "staff", "dagger"] }]
}
```

Для зелья задайте `ItemAction: action/stat_up` и `"StatUp": { "str": 1 }`, чтобы оно давало постоянный бонус.

## Боевые действия

Ниже приведены фрагменты сущностей `Kind: action`. В формулах `a.*` относится к действующему персонажу, `b.*` — к цели. Можно читать их характеристики и боевые значения, например `hp`, `hp_max`, `attack`, `defence` и `point`.

```json
{
  "Id": "classic/fireball",
  "Type": "ToEnemy",
  "Values": ["RequiredPoint=1", "Cost=mp:4", "Pierce=1", "Formula=a.mag * 2 + rand(1, 6)"]
}
```

`RequiredPoint=1` тратит одно очко действия. `Cost=mp:4` тратит четыре маны, `Pierce=1` обходит расходуемую защиту, а `Effect=heal` включает лечение. Поля `State`, `StateTurns` и `StateChance` задают эффект состояния, его длительность и вероятность в процентах. Те же определения работают в `card_battle` и `ff_battle`.

## Сценарии

Эти фрагменты используют классические правила и персонажа `rpg_hero` из RPG Plus. `stat.exp` по умолчанию начисляет опыт всей группе. С `give=1` команда `equip.put` сначала выдаёт предмет, затем экипирует его.

```scenario
action stat.archetype id=classic/rogue who=rpg_hero
action stat.add stat=cha value=1 who=rpg_hero
action stat.exp value=20
action equip.put item=classic/dagger who=rpg_hero give=1

check cha 10 who=rpg_hero else=snub -> :gift
when "level(rpg_hero) >= 3" -> :veteran else=rookie
select "choice/prompt"
option "choice/bluff" "if=stat(rpg_hero, cha) >= 6" -> :bluff
option "choice/dagger" "if=equipped(rpg_hero, 'classic/dagger')" -> :threat
option "choice/leave" -> :leave
```

Команда `check` прибавляет бросок и бонус к характеристике и выбирает ветку по порогу сложности. Она записывает `check_value`, `check_roll`, `check_bonus`, `check_total`, `check_dc`, `check_stat` и `check_result`. Параметр `quiet=1` скрывает стандартную строку, а `dice=none` делает проверку без броска. `option` скрывает вариант при ложном `if` и пропускает выбор, когда скрыты все варианты. `stat(...)`, `level(...)`, `archetype(...)` и `equipped(...)` доступны и в других условиях.

## Настройки коллекции и лист персонажа

В разделе `settings` файла `collection.json` параметр `stats.player` задаёт, кто обозначается как `player`. `stats.exp_curve` используется, когда у класса нет `ExpCurve`. `stats.leveling: all` позволяет персонажам без класса повышать уровень. `checks.dice` задаёт бросок для `check`, по умолчанию используется `d20`.

Кнопка с книгой открывает лист персонажа с группой, уровнем, опытом, характеристиками и экипировкой. Мод на C# может добавить секцию через `ISheetSection`. Запустите `--game=rpg_plus --new`, чтобы выбрать класс и пройти проверку харизмы в прологе, а затем продолжить на карте и в бою тем же персонажем. Содержимое игры находится в `mods/rpg_plus_game`.
