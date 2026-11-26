# Código fuente C# en mods

Cthangover compila el código C# de los mods en ejecución con Roslyn. Una colección puede añadir mecánicas, interfaz, núcleos de combate y comandos de guion. Un mod también puede contener solo datos y recursos.

## Un mod C# mínimo

Crea `src/ExampleMod.cs` en el mod y usa este `manifest.json`. Un patrón de `sources` como `src/**/*.cs` incluye archivos bajo `src`. Usa `depends` para las API de otros mods y `references` para las DLL gestionadas que incluye tu mod.

```json
{
  "id": "example_mod",
  "name": "Example Mod",
  "version": "0.1.0",
  "sources": ["src/ExampleMod.cs"]
}
```

```csharp
using Cthangover.Core.Mods;
using Cthangover.Core.Utils;

public sealed class ExampleMod : IModInitializer
{
    public void OnModLoaded(string modId) { }

    public void OnModResourcesReady()
    {
        GameLogger.Log("EXAMPLE_MOD", "Resources ready", LogLevel.Message);
    }
}
```

`OnModLoaded(modId)` avisa de la carga de un mod, incluidos otros de la colección. Usa `OnModResourcesReady()` para trabajar con los recursos ya cargados. Si guardas recursos o suscripciones, implementa los métodos de descarga descritos en la guía de integraciones.

## Compilación y registro

El cargador reúne el código fuente, resuelve referencias, ejecuta Roslyn y carga el ensamblado resultante. `ModAssemblyLoader.RegisterAssembly` lo distribuye mediante `AssemblyConsumerRegistry`. Tanto el núcleo como los mods instalados ofrecen consumidores. Estos son algunos contratos habituales.

| Contrato | Qué añade |
|---|---|
| `IScenarioAction`, `IScenarioCommandStrategy` | Una acción de guion `action` o un comando propio del DSL. |
| `[SceneEvent]` | Registra un evento de escena que implementa `IExecutableEvent`. |
| `IModInitializer`, `IModSaveable`, `IModSettings` | Notificaciones de carga, datos guardados y ajustes del mod. |
| `IToolProvider`, `IToolBoxButton` | Una ventana de herramienta o un botón de la barra del juego. |
| `IModAssetResolver`, `ISectionParser`, `IPropertyResolver` | Un resolutor de recursos o componente del cargador TSCN. |
| `IItemAction`, `IBattleCore` | Una acción de objeto o un núcleo de combate por turnos si los mods correspondientes están presentes. |

Por ejemplo, `mods/card_battle/src/CardBattleCore.cs` expone `card_battle` en `IBattleCore.Id`. Lo registra `BattleCoreConsumer` de `turn_battle_base`. Un registro de mod puede usar `ModTypeConsumer<T>` para recibir los ensamblados ya cargados y las notificaciones de descarga.

## Scripts en escenas de Godot

`ScriptTypeRegistry` asocia rutas de scripts de `.tscn` con subclases concretas de `Godot.Node` en los ensamblados registrados. Haz coincidir el nombre de archivo con el de clase. La búsqueda usa rutas normalizadas sin distinguir mayúsculas, en orden de mods, y puede recurrir al nombre de clase. El inicio y la recarga registran estas asociaciones desde el ensamblado y su código fuente.

Cuando está disponible `Godot.SourceGenerators.dll`, el compilador ejecuta los generadores de Godot para clases `partial`. Esto habilita las vinculaciones de `_Ready` y `_Process`. Si falta el generador, se registra un aviso. Los mods con `ui_base` pueden usar `ModNode`, `InputHandlerNode` y `ModWidget` como clases base que reenvían eventos.

Añade el nodo al padre antes de asignar `GlobalPosition` para que la asignación use su transformación. En controles construidos en ejecución también puedes suscribirte al evento `GuiInput`.

## Diagnóstico

Usa `GameLogger` para escribir en el registro. Busca los errores de Roslyn y avisos de los generadores en `MODS_COMPILE`. Si falla la compilación, sus clases C# quedan indisponibles. Los datos aún pueden cargarse, pero las funciones que usen esas clases pueden fallar.

- [Manifiesto y patrones de fuente](../configs/)
- [Integraciones y recarga](integrations.md)
- [Carga TSCN en ejecución](../scenes/tscn-runtime/)
- [Envoltorios de interfaz](../wrappers/)
- [Ajustes de mods](../settings/)
