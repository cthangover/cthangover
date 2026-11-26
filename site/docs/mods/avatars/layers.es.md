# Avatares lógicos y capas PNG

`avatar_base` define avatares, grupos de ajustes y estado por instancia. `avatar_layers` aporta el renderizador `layers` para PNG transparentes. Puedes llamar a estas API desde C#. `first=` y `second=` siguen aceptando rutas a retratos en los diálogos. Integra el renderizador y el guardado explícitamente.

## Definición e imágenes

Declara la dependencia `avatar_layers>=0.1.0`. Pon las imágenes en `avatar_layers/<prefix>/` y crea una entidad `Kind: avatar`, por ejemplo en `avatars/hero.json`.

```json
{
  "Kind": "avatar",
  "Items": [{
    "Id": "my_game/hero", "Renderer": "layers",
    "BaseValues": {
      "canvas": {"Width": 512, "Height": 1024},
      "layers/body": {"Image": "hero/body.png", "Order": 0}
    },
    "Groups": {
      "eyes": {
        "Default": "open", "Priority": 100,
        "Presets": {
          "open": {"Values": {"layers/eyes": {"Image": "hero/eyes_open.png", "Order": 10}}},
          "closed": {"Values": {"layers/eyes": {"Image": "hero/eyes_closed.png", "Order": 10}}}
        }
      }
    }
  }]
}
```

Usa rutas exactas con `.png` relativas a `avatar_layers/`. Los proveedores de archivos de mods resuelven estas rutas, incluso dentro de ZIP. Elige un prefijo propio de tu contenido.

## Composición de ajustes

Se elige un ajuste por grupo. Los grupos se aplican sobre `BaseValues` por `Priority` ascendente y, si coincide, por el nombre con comparación ordinal. Cada valor nuevo sustituye por completo el anterior de esa clave. Los nombres distinguen mayúsculas de minúsculas. Un ajuste vacío no aporta valores y `auto` es un nombre normal.

`ApplyPresets` valida todos los pares antes de hacer cambios. Los nombres desconocidos provocan errores. Los grupos no mencionados mantienen su elección. Cada instancia tiene su copia de la definición y de las selecciones. `Resolve()` devuelve un estado completo, así que al actualizar se retiran las capas ausentes.

## Campos de las capas

| Clave o campo | Significado |
| --- | --- |
| `canvas` | `Width` y `Height` positivos y finitos. El valor inicial es 512×1024. |
| `layers/<id>` `string` | Ruta al PNG que llena el lienzo. Orden 0. |
| `layers/<id>` `object` | Ajustes de las filas siguientes. |
| `layers/<id>` `null` | Oculta la capa. Aquí `null` es un valor literal que interpreta el renderizador. |
| `Image` | Obligatorio para una capa visible. |
| `Order` | Se dibuja en orden ascendente. Los empates se resuelven por ID de clave con comparación ordinal. |
| `X`, `Y`, `Width`, `Height` | Píxeles del lienzo. Un tamaño cero toma la dimensión correspondiente del lienzo. |
| `Visible`, `Opacity` | Valores iniciales `true` y `1`. Alfa entre 0 y 1. |
| `FlipH`, `FlipV` | Refleja la imagen en su rectángulo. |

Las claves y propiedades desconocidas y las dimensiones inválidas se rechazan. La imagen cambia al instante incluso con una duración de transición positiva. No hay parpadeo, deformación por esqueleto, máscaras ni animación por capa integrados.

## Alojamiento y guardado

```csharp
IAvatar avatar = AvatarCatalog.Create("my_game/hero");
IAvatarRenderer renderer = AvatarRenderers.Create(avatar);
host.AddChild(renderer.View);
avatar.ApplyPresets(new Dictionary<string, string> { ["eyes"] = "closed" });
renderer.Apply(avatar.Resolve(), transitionSeconds: 0.15);
AvatarState state = avatar.CaptureState();
// Before freeing the host or unloading the renderer mod:
renderer.Dispose();
```

Usa `Cthangover.Mods.Avatars`. `AvatarRenderers.Create(avatar)` aplica el primer fotograma. El propietario serializa `AvatarState` en sus propios datos y lo restaura con `AvatarCatalog.Create(state.AvatarId, state)`. Los grupos ausentes toman sus valores iniciales. Un ID de avatar que no coincide o una selección desconocida produce un error. Migra de forma explícita los ajustes eliminados.

Opera sobre elementos visuales en el hilo principal de Godot. Libera el renderizador antes que su nodo padre, ya que posee sus nodos y texturas. Si falla la validación visual se conserva el fotograma anterior. El propietario gestiona por separado los cambios lógicos que ya aplicó. `IAvatarRendererFactory` se registra al cargar el mod y se elimina al descargarlo.

La implementación vive en `mods/avatar_base/src/` y `mods/avatar_layers/src/`. `avatar_layers__contracts` comprueba el renderizado y la propiedad de los recursos.
