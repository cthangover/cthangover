# Esquemas para edición y validación

Pon un esquema JSON en `schemas/` de tu mod. `schema_base` combina descripciones de acciones, comandos y tipos de entidad. `schema_tools` genera campos de editor con ellas. También las usan el validador y el atlas de recursos.

## Ejemplos de mods del motor

Los extractos describen `stat.add` de `stats_base`, `check` de `stat_checks` y campos que `equipment` añade a `item`. Registra la acción o el comando normalmente y usa el mismo ID en el esquema.

```json
{
  "Actions": [{
    "Id": "stat.add",
    "Name": "stats/schema/stats/add",
    "Params": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "value", "Type": "number", "Default": "1" },
      { "Key": "who", "Type": "who" }
    ]
  }],
  "Commands": [{
    "Id": "check",
    "Arrow": "checks/schema/checks/arrow_success",
    "Positional": [
      { "Key": "stat", "Type": "ref", "Kind": "stat", "Required": true },
      { "Key": "difficulty", "Type": "int", "Required": true }
    ],
    "Params": [{ "Key": "else", "Type": "label" }, { "Key": "dice", "Type": "text" }]
  }],
  "Kinds": [{
    "Kind": "item",
    "Fields": [
      { "Key": "Equip", "Type": "pick", "Kind": "equip_slot", "From": "Accepts" },
      { "Key": "Traits", "Type": "list", "Of": [
        { "Key": "Stat", "Type": "ref", "Kind": "stat", "Required": true },
        { "Key": "Add", "Type": "number" }
      ] }
    ]
  }]
}
```

## Campos y combinación

Una entrada de `Actions` o `Commands` con el mismo `Id` sustituye a la anterior completa en orden de carga. Una entrada de `Kinds` combina `Fields` por `Key` sin distinguir mayúsculas. Un mod puede añadir campos a un tipo de otro mod.

`Name` y `Description` contienen claves de idioma. `Required` indica valores obligatorios. `Default` da el valor inicial del formulario. Usa el mismo que el controlador en ejecución.

| Tipo | Opciones o propósito |
| --- | --- |
| `text`, `locale` | Texto simple y clave con traducciones. |
| `int`, `number`, `bool` | Entero, decimal y booleano. |
| `choice` | `Options` enumera valores permitidos. La validación también acepta índices desde cero. |
| `ref`, `ref_list` | Referencia o lista de referencias a entidades de `Kind`. |
| `who`, `scene`, `picture`, `flag`, `label` | Personaje, escena, recurso del grupo `Group`, marca o etiqueta de guion. |
| `formula`, `condition` | Fórmula numérica o condición compartida. |
| `list`, `map` | Modelo de elementos en `Of`, o mapa con claves de `Kind`. |
| `pick` | Recoge un campo `From` de entidades `Kind`, por ejemplo `Accepts` de ranuras de equipo. El valor elegido es independiente del ID de entidad. |
| `stages`, `json` | Etapas numeradas traducibles y JSON libre. |

Los tipos desconocidos se muestran como texto.

## Herramientas que usan esquemas

El editor de datos (`schema_data_editor`) lista tipos y entradas del mod, crea campos y ofrece selectores de recursos reales. Guardar escribe JSON y archivos de idioma modificados, limpia cachés y actualiza el índice.

La paleta (`schema_palette`) crea una línea DSL desde un formulario, la comprueba y la inserta en el escenario. Los editores de objetos y personajes muestran campos adicionales de otros mods. El validador comprueba parámetros ausentes o desconocidos, valores, referencias y condiciones.

## Editar datos de otro mod

El editor puede mostrar entradas de dependencias. Al modificarlas, escribe campos cambiados en `patches/<kind>/<mod>.json`. Restaura un campo o el registro entero para volver a lo heredado. Se conservan campos desconocidos por el formulario. Consulta [Parches de entidades](../patches/).

El cambio de nombre muestra los cambios del mod elegido y las referencias de otros mods. Al confirmar solo se modifica el mod elegido. Deshacer restaura los archivos previos. Los guardados y los ID de colocación RPG tienen sus propias reglas de migración.
