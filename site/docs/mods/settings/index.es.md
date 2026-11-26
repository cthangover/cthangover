# Ajustes de mods

Los mods pueden añadir controles a la pestaña Ajustes de mods del juego. A la izquierda aparecen los mods con ajustes. Selecciona uno para ver sus controles a la derecha.

## Implementar los ajustes

Incluye una implementación de `IModSettings` en el mod y añade su archivo C# a `sources` en el manifiesto. El motor la detecta al cargar el ensamblado.

- `GetDefinitions()` proporciona las filas en el orden en que se muestran.
- `WriteValues(DataBlob blob)` escribe los valores actuales para rellenar los controles.
- `ReadValues(DataBlob blob)` aplica los valores del disco o de un control editado. Inicializa los campos del mod con valores por defecto para el primer inicio.

Este ejemplo ofrece un deslizador y un interruptor.

```csharp
using System.Collections.Generic;
using Cthangover.Core.Mods;
using Cthangover.Core.Settings;

public class MyModSettings : IModSettings
{
    private float _explosionRadius = 1.5f;
    private bool _debugMode;

    public IReadOnlyList<ModSettingDefinition> GetDefinitions()
    {
        return new List<ModSettingDefinition>
        {
            new()
            {
                Key = "explosion_radius",
                Name = "mymod/explosion_radius",
                Type = SettingType.Slider,
                DefaultValue = "1.5",
                Min = 0.5f,
                Max = 10f,
                Step = 0.5f
            },
            new()
            {
                Key = "debug_mode",
                Name = "mymod/debug_mode",
                Type = SettingType.Bool,
                DefaultValue = "false"
            }
        };
    }

    public void WriteValues(DataBlob blob)
    {
        blob.SetFloat("explosion_radius", _explosionRadius);
        blob.SetBool("debug_mode", _debugMode);
    }

    public void ReadValues(DataBlob blob)
    {
        _explosionRadius = blob.GetFloat("explosion_radius", 1.5f);
        _debugMode = blob.GetBool("debug_mode", false);
    }
}
```

![Ejemplo de deslizador e interruptor](/docs/mods/settings/mod_example.png)

## Controles y traducción

| Tipo | Control de Godot | Opciones |
|---|---|---|
| `Bool` | `CheckButton` | Interruptor. |
| `Integer` | `SpinBox` | Números enteros. |
| `Float` | `SpinBox` | Decimales. |
| `String` | `LineEdit` | Texto. |
| `Enum` | `OptionButton` | `Options` asocia cada valor guardado con una clave de traducción. |
| `Slider` | `HSlider` | `Min`, `Max` y `Step` fijan el intervalo y el incremento. |
| `Action` | `Button` | `ActionText` define el texto del botón. `ConfirmText` añade una confirmación opcional. |

Cada ajuste tiene un `Key` estable y una clave de traducción `Name`. Usa `DefaultValue` como valor de respaldo en la interfaz. Traduce `Name`, las etiquetas de la lista y los textos de botones en los archivos `locale/` del mod. En este ejemplo, el valor interno por defecto de la lista es `normal`.

```csharp
new ModSettingDefinition
{
    Key = "difficulty",
    Name = "mymod/difficulty",
    Type = SettingType.Enum,
    DefaultValue = "normal",
    Options = new Dictionary<string, string>
    {
        { "easy",   "mymod/diff_easy" },
        { "normal", "mymod/diff_normal" },
        { "hard",   "mymod/diff_hard" }
    }
}
```

![Ejemplo de lista desplegable](/docs/mods/settings/mod_example_enum.png)

Para una fila de tipo `Action`, implementa también `IModSettingsActions.RunAction(string key)` y devuelve el mensaje de resultado. El botón ejecuta una orden sin guardar un valor.

## Guardado y restablecimiento

- Al iniciar y al cambiar de colección, el registro carga los ajustes guardados. Una edición guarda los controles y llama de inmediato a `ReadValues`.
- Los valores se guardan en JSON en `user://mod_settings/{modId}.json`. El archivo conserva los pares clave-valor. Al cargarse, `DataBlob` comienza con `Version = 1`. Mantén las claves existentes y usa valores de respaldo al leer claves nuevas.
- Restablecer elimina el archivo y reconstruye el panel con los valores actuales del mod. La instancia activa los conserva hasta que el jugador los cambie o se vuelva a cargar el mod con sus valores iniciales.

- [Manifiesto y archivos fuente del mod](../configs/)
- [Localización](../locale/)
