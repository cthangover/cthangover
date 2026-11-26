# Misiones

`quests_base` añade un diario y guarda el estado, la etapa numérica y las etiquetas de cada misión. Los guiones pueden cambiar esos valores y consultarlos en condiciones.

## Definiciones y diario

Un archivo `Kind: quest` coloca las definiciones en `Items`. Usa un `Id` estable, una clave de localización en `Name` y un objeto opcional `StatusToDescription` que asocia números de etapa con claves de descripción. El ejemplo viene de `mods/cthangover_game/quests/quests.json`.

```json
{
  "Kind": "quest",
  "Items": [
    {
      "Id": "AwakeningQuest",
      "Name": "quest/awakening",
      "StatusToDescription": {
        "0": "quest/awakening/0",
        "1": "quest/awakening/1",
        "2": "quest/awakening/2",
        "3": "quest/awakening/3",
        "4": "quest/awakening/4",
        "5": "quest/awakening/5"
      }
    },
    {
      "Id": "OldHouseQuest",
      "Name": "quest/old_house"
    }
  ]
}
```

Pon las traducciones en los archivos `locale/` del mod. El diario oculta las misiones `NotStarted`, muestra la etapa actual y tacha las anteriores. Una misión sin descripciones, como `OldHouseQuest`, también puede aparecer.

## Estado y etapa

`QuestBase.Status` usa `NotStarted` (`0`) para misiones inactivas, `Progress` (`1`) para activas y `End` (`2`) para completadas. `quest.set_status` acepta esos nombres sin distinguir mayúsculas. La etapa es otro entero en `QuestData.Status` y se cambia con `quest.set_data_status level=N`. Cada orden cambia su propio campo.

```scenario
action quest.set_status quest_id=AwakeningQuest status=Progress
action quest.set_data_status quest_id=AwakeningQuest level=3
action quest.set_status quest_id=AwakeningQuest status=End
action quest.set_status quest_id=OldHouseQuest status=Progress
action quest.send_notification quest_id=OldHouseQuest
```

Estas órdenes proceden del prólogo de Cthangover. La acción de aviso muestra el mensaje traducido de actualización del diario y conserva el estado de la misión.

## Etiquetas, condiciones y combates

Usa `quest.add_tag` y `quest.remove_tag` con `quest_id` y `tag`. Las etiquetas del diario se traducen mediante `{Name}/tag/{tag}`, por ejemplo `quest/meeting/murakami/tag/wolf_battle`.

Esta condición se usa en `mods/cthangover_murakami/scenarios/murakami/meeting/murakami_meeting_after_battle.scenario`. Comprueba que exista la etiqueta del lobo y todavía falte la etiqueta del jefe.

```scenario
scene: town_entry
priority: 20
condition: MeetingMurakamiQuest.hasTag("wolf_battle") && MeetingMurakamiQuest.notHasTag("boss_battle")
---
action battle.init scene=town_entry enemies=wolf_2,werewolf_girl_1 quest_id=MeetingMurakamiQuest new_tag=boss_battle
switch_scene Battle
end
```

La integración de misiones con `turn_battle_base` aplica `new_tag` al ganar si `battle.init` tiene `quest_id`. El ejemplo también cambia a `Battle` para iniciar el combate.

## Eventos y partidas guardadas

| Evento | Datos |
|---|---|
| `quest_status_changed` | `quest_id`, `old_status`, `new_status` |
| `quest_tag_changed` | `quest_id`, `tag`, `added` |

El evento de estado se publica cuando el estado cambia. `new_status` recoge el texto entregado al servicio, así que compáralo sin distinguir mayúsculas. El evento de etiqueta también se publica solo si hay cambios. Las acciones que intentan modificar un ID desconocido se registran y se omiten.

`quests_base` guarda el estado, la etapa y las etiquetas en el bloque `Quests`. La fábrica los restaura por ID. Retiene las misiones ausentes en `Unresolved` y las vuelve a guardar para recuperarlas cuando regrese su mod. Una partida nueva reinicia las misiones. En C#, usa `IQuestService.Exists(id)` si el `Get(id)` directo podría lanzar una excepción.

- [Condiciones de guion](../scenes/scenarios/dsl/conditions/)
- [Bus de eventos](../events/)
