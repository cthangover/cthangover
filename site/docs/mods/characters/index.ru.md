# Персонажи и карточки действий

Мод `characters_base` загружает шаблоны персонажей, карточки действий, портреты и данные группы. Используйте стабильный ID, чтобы ссылаться на персонажа из сценария, карты и боя.

## Определения персонажей

В JSON-файле с `Kind: character` поместите шаблоны в `Items`. Загрузчик находит файл по типу сущности. Более поздний мод может переопределить ID. Ниже `wolf_1` из `cthangover_game`.

```json
{
  "Kind": "character",
  "Items": [
    {
      "Id": "wolf_1",
      "Name": "characters/enemies/wolf",
      "Image": "characters/enemies/wolf_1",
      "Behaviour": "base",
      "Level": 1,
      "Point": 1,
      "Health": 15,
      "Defence": 0,
      "Attack": 4,
      "Exp": 5,
      "RecruitmentChance": 0,
      "Actions": [
        "physics/attack",
        "physics/defence"
      ],
      "Loot": [
        {
          "ItemId": "food/wolf_meat",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        },
        {
          "ItemId": "resource/branches",
          "MinCount": 1,
          "MaxCount": 1,
          "Probability": 100
        }
      ]
    }
  ]
}
```

| Поле | Назначение |
|---|---|
| `Id`, `Name` | Уникальный ID и ключ перевода имени. |
| `Image` | ID портрета в группе текстур `characters`. |
| `Behaviour`, `Level` | ID поведения, например `base`, и начальный уровень. |
| `Health`, `Defence`, `Attack`, `Point` | Начальные здоровье, защита, атака и очки действия. Здоровье и очки имеют минимум 1. |
| `Exp` | Значение опыта. Для противников определяет награду за победу. |
| `RecruitmentChance` | Вероятность, которую использует необязательная система рекрутинга. |
| `Actions` | ID доступных карточек действий. Неизвестные ID пропускаются. |
| `Loot` | Добыча с полями `ItemId`, `MinCount`, `MaxCount` и `Probability`. Массив добычи объединяется по ID предмета. |

## Изображения и дополнительные данные

В `Image` префикс `characters/` можно указать, а расширение — опустить. Для портретов в диалогах используются отдельные определения аватаров. Для ходьбы в RPG задайте в `Charset` ID из `charsets/`. Без явного чарсета RPG может найти подходящий по пути портрета.

Дополнительные поля шаблона импортируются в `CharacterAttributes.Properties`. Простые значения сохраняют тип, массивы и объекты хранятся как JSON-текст. `stats_base` может читать `Stats` и `Traits`, а другие системы — свои поля.

## Карточки действий

Каждый ID в `Actions` ссылается на отдельную сущность `Kind: action`. `Type` задаёт цель. `ToSelf` означает самого персонажа, `ToAlias` — союзника, `ToEnemy` — противника. Встроенная `physics/attack` взята из `characters_base`.

```json
{
  "Kind": "action",
  "Items": [
    {
      "Id": "physics/attack",
      "Name": "characters/action/physics_attack/name",
      "Description": "characters/action/physics_attack/description",
      "Image": "characters/actions/physics_attack",
      "Type": "ToEnemy",
      "Values": [
        "RequiredPoint=1",
        "Attack=1.0",
        "AttackType=Physics"
      ]
    }
  ]
}
```

В `Values` используются строки `Key=Value`. Фабрика делит строку по первому `=`. Обработчики читают поддерживаемые поля. Карточки `Passive` задают для игровой логики флаги вроде `IgnoreArmor=true`. Карточки `Active` можно использовать с панели персонажа. Задержка отслеживается в свойствах `ActiveCooldown` и `LastUsed`.

## Данные в рантайме и группа

`CharacterFactory.Get(id)` возвращает `null` для неизвестного шаблона. При успехе копирует персонажа и его `CharacterAttributes`. `Character.Copy()` сохраняет общие списки действий и добычи, поэтому обращайтесь с ними как с данными шаблона. Отдельный вызов `ActionCharacterFactory.Get(id)` возвращает копию карточки.

`Attribute.Value` — текущее значение, а `BaseValue` — начальное значение для расчёта долей вроде `Percent`. Присваивание `Value` вызывает `OnChange`, даже если значение прежнее. Подписки у копий независимы. Боевой обработчик возвращает результат и изменения характеристик в `ChangedAttributes`.

`CharacterData` хранит записи группы и боевой состав. Чтобы принять сюжетного спутника, используйте `action party.add id=Murakami` при наличии её мода. Редактор персонажей позволяет задать переводы имени, портрет, чарсет, боевые характеристики и карточки.

- [Аватары](../avatars/)
- [RPG-карты](../rpg/)
- [Характеристики и экипировка](../stats/)
- [Бои](../battle/)
- [Инструменты разработчика](../editor_tools/)
