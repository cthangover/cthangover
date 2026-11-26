# Efectos y perfiles de ambiente

`effects_base` proporciona efectos de escena y ambiente continuo. `effect <id>` carga una escena de `effects/`. El ambiente se define en una entidad `atmosphere` con datos de emisores. El perfil puede abarcar todo el mapa o un conjunto de casillas pintadas.

## Ejemplo de perfil

```json
{
  "Kind": "atmosphere",
  "Items": [{
    "Id": "my_game/ash", "Name": "my_game/ash/name",
    "Emitters": [{
      "Type": "particles", "Shape": "flake", "Count": 80,
      "Color": "#a0a0a070", "Velocity": [0.1, 0.02, -0.4],
      "Height": [0.1, 5], "Size": [0.5, 1.2], "Sway": 0.2, "Seed": 17
    }]
  }]
}
```

Guarda los perfiles en `atmospheres/`. `Atmosphere` selecciona un perfil para todo el mapa. `Effects` agrega perfiles con máscaras `Cells` opcionales. La herramienta Efectos del editor de mapas RPG pinta y borra máscaras. El editor de efectos cambia parámetros y abre el editor de mapas con el perfil seleccionado. Borrar la última casilla elimina esa colocación. El modelo v2 admite máscaras.

`particles` admite `flake`, `leaf`, `glow`, `dust` y `streak`. `Velocity` usa unidades del mundo por segundo en XYZ, con Z positiva hacia arriba. `Height` es un rango en unidades del mundo y `Size` un rango de radios en píxeles. `Pulse` varía la opacidad periódicamente y `Trail` fija la duración de la estela. Se admiten de 0 a 512 partículas por emisor y hasta 2048 por perfil. `ripples` dibuja anillos en un `Region` con nombre. El mapa de teselas proporciona `water`. Si falta la región, no se dibuja nada. La aleatoriedad visual es independiente de la jugabilidad.

## Extensión e integración

Implementa `IAtmosphereEmitterFactory` en un mod que dependa de `effects_base`. Su `Id` corresponde al `Type` en JSON. `Create` recibe `AtmosphereEmitterInfo`, incluidos los `ExtraFields`, y devuelve un `IAtmosphereEmitter`. `Advance` actualiza una vez por fotograma del host y `Draw` dibuja con la proyección del contexto. `Dispose` libera recursos propios. El sistema de mods registra y retira las fábricas. Registra tipos duplicados o desconocidos y rangos inválidos.

Fuera de un mapa RPG, crea un `AtmosphereView`. Llama a `Configure(profileId, context)` con los límites y una proyección `Func<Vector3, Vector2>`, y a `Advance(delta)` en cada fotograma. Llama a `Release()` antes de liberarlo manualmente. Salir del árbol también libera recursos. El motor de ambiente funciona sin el RPG. La salida de escena, el cambio de renderizador o un cambio de perfil liberan los emisores. Los cambios de geometría compatibles conservan la animación.

Implementación en `mods/effects_base/src/Atmosphere/`, `mods/effects_editor/`, el esquema de ambiente y `mods/rpg/src/Model/RpgMap.cs`.
