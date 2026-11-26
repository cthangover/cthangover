# Рекрутинг после победы

Необязательный мод `recruiting` ведёт список побеждённых противников, которые могут вступить в группу игрока. Мод предоставляет панель рекрутов, хранит их данные и реагирует на `CharactersDefeatedEvent` в шине событий.

## Правила рекрутинга

На экране победы `turn_battle_base` публикует `characters_defeated` со значением `battle` в `source` и ID побеждённых шаблонов в `character_ids`. То же типизированное событие могут публиковать другие игровые системы. Обработчик сначала переносит итоговое здоровье рекрутов из боевой группы в их записи.

Обработчик пропускает отсутствующие шаблоны, шаблоны с `RecruitmentChance` не больше ноля и уже набранных противников. После выполнения всех условий результат броска от 1 до 100 должен быть не выше `RecruitmentChance`. Например, у `werewolf_girl_1` в `cthangover_game` указан шанс 50.

Встроенное условие `enslave` проверяет, есть ли у игрока умение `slave_master`. Оно обращается к общему `SkillData` текущей игры. Для броска используется шанс из шаблона персонажа.

## Рекруты и группа

У `Recruit` есть ID экземпляра `ID`, ID шаблона `CharacterID` и набор `Properties`. `RecruitingData.Instance.Add(id, characterID)` возвращает прежнюю запись, если такой шаблон уже есть. Новая запись получает `Health = 10` и вызывает `ConfigureRecruit`.

На панели рекрутов добавление в группу создаёт или переиспользует запись персонажа и включает его в боевой состав. `RecruitPartyBridge` синхронизирует здоровье между записью и списком рекрутов. При выходе из боевого состава запись и прогресс сохраняются. Удаление рекрута из списка убирает его из группы и удаляет запись.

`NutritionBehaviour` хранит `FullnessTime`. Если с последнего кормления прошло больше `24 * 4 * 60` игровых тиков, рекрут теряет по одному очку здоровья за тик, пока здоровье выше нуля.

## Свои условия и поведение

В другом моде укажите `recruiting>=0.1.0` в `depends`. Реализуйте `IRecruitCondition` для дополнительного условия и `IRecruitBehaviour` для инициализации, периодических обновлений и очистки. `RecruitConditionConsumer` и `RecruitBehaviourConsumer` регистрируют реализации при загрузке и снимают регистрацию при выгрузке. Должны выполниться все условия. Каждый обработчик поведения получает всех рекрутов.

```csharp
public interface IRecruitCondition
{
    string Id { get; }
    bool CanRecruit(Character enemy, RuntimeData runtime);
}

public interface IRecruitBehaviour
{
    string Id { get; }
    void ConfigureRecruit(Recruit recruit, RuntimeData runtime);
    void OnTick(Recruit recruit, RuntimeData runtime, long currentTick);
    void OnRemove(Recruit recruit, RuntimeData runtime);
}
```

## Сохранение и сюжетные персонажи

Мод записывает `Recruits` в слот `recruiting`. Загрузка заменяет список сохранёнными записями и восстанавливает их свойства без повторного `ConfigureRecruit`. Новая игра очищает список.

Чтобы сюжетный персонаж вступил в группу, используйте `party.add` из `characters_base`. Пример взят из сценария Мураками. Уведомление выводит сообщение. Эти команды работают с сюжетным составом группы.

```scenario
action party.add id=Murakami
action character.send_notification type=Murakami
```

- [Персонажи](../characters/)
- [Умения](../skills/)
- [События модов](../events/)
- [Данные сохранения](../save/data-model.md)
