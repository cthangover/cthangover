# Orden de carga de mods

El juego o el menú selecciona los candidatos. El descubrimiento elige una instalación por ID de mod, primero por prioridad de raíz y después por versión dentro de la misma prioridad. El orden se aplica al conjunto activo. Consulta [Empaquetado ZIP](../zip/) para instalaciones duplicadas.

## Dependencias y versiones

Declara dependencias en `manifest.json` con `modId[operator][version][?]`.

```json
{
  "id": "my_mod",
  "version": "0.1.0",
  "depends": ["ui_base>=0.1.0", "stats_base^0.1?"]
}
```

| Restricción | Significado |
| --- | --- |
| `ui_base` | Cualquier versión. |
| `ui_base>=1` | Al menos la versión indicada. |
| `ui_base>1` | Mayor que la versión indicada. |
| `ui_base<=2` | Como máximo la versión indicada. |
| `ui_base<2` | Menor que la versión indicada. |
| `ui_base=1.0` | Segmentos exactos tras completar con `0`. `1.0` coincide con `1.0.0`. |
| `ui_base^1.0` | Coincide solo el prefijo. `1.0` admite `1.0.5`, pero no `1.1.0`. |
| `ui_base>=1?` | Opcional si falta del conjunto. Si está presente, debe cumplir la restricción. |

Las comparaciones de rango usan números cuando ambos segmentos son enteros y orden ordinal en los demás casos. `=` y `^` comparan el texto del segmento. Una dependencia obligatoria ausente, inválida o con versión incompatible elimina el mod dependiente. La comprobación se repite para propagar las eliminaciones. Evita los ciclos.

`conflicts_with` aparece en los detalles y el catálogo. El motor permite cargar juntos esos mods.

## Cómo se ordenan los mods

El núcleo calcula la profundidad de dependencia. Un mod sin dependencias activas tiene nivel 0. Con dependencias, va un nivel después de la más profunda. Las dependencias opcionales presentes también cuentan. Dentro del mismo nivel se usa `user://mod_load_order.json` y se ordenan por ID los mods sin posición. La comparación de ID ignora mayúsculas.

```json
["ui_base", "stats_base", "my_mod"]
```

El orden final se guarda como lista de ID. Al cambiar el conjunto se actualizan las incorporaciones y eliminaciones. Dentro de cada nivel, los primeros ID se cargan antes. Mods y colecciones muestra el orden calculado sin controles de reordenación.

## Sustituir recursos

| Recurso | Comportamiento |
| --- | --- |
| `shaders/, backgrounds/, music/` | Un mod posterior puede aportar la misma clave de archivo. |
| `Kind + Id` | Una definición del mismo tipo e ID sustituye la anterior. |
| `locale/*.properties` | Los textos posteriores sustituyen valores de la misma clave. |
| `scenarios/*.scenario` | Los archivos con nombres distintos aportan eventos. La última definición del mismo nombre gana aunque cambie de escena. Los eventos tienen su propio orden `priority` y `after:`. |
| `scenes/*.json` | Las definiciones de la misma escena añaden fondos y combinan campos como `defaultAmbient`, `defaultScenario` y `shell` no vacíos, más `saveAllowed` explícito. |
| `patches/**/*.json` | Los arreglos de parche simples sustituyen el valor. Usa `$add` o `$remove` para editar. Consulta [Operaciones con matrices](../patches/arrays-and-identity.md). |

Para contenido nuevo usa ID y rutas únicos. Para sustituir contenido de otro mod, decláralo en `depends` y usa la misma clave. El atlas avisa de proveedores en conflicto sin dependencias. Los resolutores pueden registrar sustituciones en el log o `ModConflictRegistry`.
