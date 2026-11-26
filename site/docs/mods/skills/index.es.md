# Habilidades

`skills_base` define habilidades coleccionables. El panel muestra sus cartas, los efectos de la colección y las cartas de acción que otorgan.

## Definición

El ejemplo se incluye en `mods/cthangover_game/characters/skills/slave_master.json`. El cargador de entidades lee archivos JSON con `Kind: skill` y una lista `Items`.

```json
{
  "Kind": "skill",
  "Items": [
    {
      "Id": "slave_master",
      "Name": "characters/skills/slave_master_name",
      "Description": "characters/skills/slave_master",
      "Image": "characters/skills/slave_master",
      "Type": 1,
      "Rare": 3,
      "Effects": [
        { "Key": "characters/skills/effects/recruit", "Value": 10, "Percent": true }
      ]
    }
  ]
}
```

| Campo | Significado |
|---|---|
| `Id` | Identificador único empleado en búsquedas y partidas guardadas. |
| `Name`, `Description` | Claves de localización del nombre y la descripción. |
| `Image` | Ilustración del grupo de recursos `characters/skills`. |
| `Type` | Categoría de la carta: `Active` (`0`), `Passive` (`1`) o `ForCharacter` (`2`). El panel agrupa las cartas según este campo. |
| `Rare` | Rareza que determina el marco: `Common` (`0`), `Uncommon` (`1`), `Rare` (`2`), `Epic` (`3`) o `Legendary` (`4`). |
| `GrantsAction` | ID opcional de la carta de acción que se entrega con la habilidad. |
| `Effects` | Efectos numéricos opcionales de la habilidad adquirida. |

## Efectos de la colección

`SkillEffectAggregator` suma `Value` por cada `Key` entre las habilidades obtenidas. `Key` también identifica la etiqueta en los archivos de traducción. Usa la misma unidad para cada clave: `Percent: true` muestra `%`. La habilidad del ejemplo muestra un `+10%` de probabilidad de reclutamiento. Un sistema de juego puede consultar los totales y aplicarlos.

## Otorgar una habilidad

`SkillService.GrantSkill(id)` busca la definición, guarda la habilidad en `SkillData` y añade `GrantsAction` a la reserva de acciones si se ha indicado. El jugador puede asignar la carta a un personaje en el panel de acciones. Volver a otorgar la misma habilidad deja intacta la reserva. El servicio registra un aviso si el ID se desconoce.

La siguiente acción de guion otorga la habilidad del ejemplo.

```scenario
action character.add_skill skill_id=slave_master
```
