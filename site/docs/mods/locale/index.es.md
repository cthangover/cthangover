# Localización en los mods

Guarda los textos del juego en archivos `.properties` UTF-8 dentro de `locale/` de tu mod. El juego carga los archivos del idioma seleccionado.

## Archivos y precedencia

El cargador lee `<lang>.properties` y cualquier archivo directamente en `locale/` que termine en `_<lang>.properties`. `scenarios_en.properties` es una convención para el diálogo y sus claves se combinan con las de interfaz. Escribe un `key=value` por línea. Se recortan los espacios de los extremos y las líneas con `#` son comentarios. La separación ocurre en el primer `=`.

Se cargan primero los textos de los paquetes de colecciones, como nombres y descripciones. Después se combinan los textos de los mods activos en orden de carga. Prevalecen los valores posteriores. Para mods instalados sin cargar, el lanzador también lee `mod_<id>_name` y `mod_<id>_desc` si estas claves faltan.

## Nombres de claves

Conserva claves estables. Usa prefijos como `characters/`, `items/`, `rooms/`, `quest/`, `settings/` o `ui/`. Los nombres y descripciones de objetos suelen terminar en `name` y `desc`. Las misiones usan `{quest Name}/tag/{tag}` para marcas del diario. Conserva los marcadores de formato como `{0}` y `{1}` en todas las traducciones.

Estas líneas proceden de `menu_base`, `cthangover_game` y `cooking`.

```properties
settings/language = Language
settings/volume = Volume
characters/player/marao = Marao
mod_cooking_name = Cooking
```

## Claves de diálogo

Guarda los diálogos en `scenarios_<lang>.properties` y referencia la clave con `key=`. En el ejemplo, `cooking/locale/scenarios_en.properties` aporta la opción Cook. El texto del escenario puede servir de alternativa si falta la clave. Un `select ""` sin texto de pregunta no necesita clave.

```properties
rooms/kitchen/opt_cook = Cook
```

```scenario
option "Cook" key=rooms/kitchen/opt_cook -> :cook
```

## Idiomas y API

El menú usa el orden de `LanguageCode.Supported`.

| Idioma | Código |
| --- | --- |
| Ruso | `ru` |
| Inglés | `en` |
| Español | `es` |
| Chino | `zh` |
| Japonés | `ja` |
| Coreano | `ko` |
| Vietnamita | `vi` |

`LocaleLoader.LoadCurrentLanguage()` toma `settings.language` de la colección activa o el ajuste guardado, normaliza `en-US`, `en_us` y `EN` a `en`, y usa `ru` con un aviso si el ajuste no es compatible. `LoadLocale(locale)` construye un `Translation` de Godot, sustituye el recurso de ese idioma y lo activa. Pasa el código exacto si lo llamas directamente.

Desde C#, `GodotTranslationProvider.Instance.Get(key)` devuelve `null` cuando Godot devuelve la clave sin traducir. El código llamador puede usar un texto alternativo. En rutas de interfaz sin alternativa puede aparecer la clave.

Para añadir un idioma, amplía `LanguageCode.Supported` y las claves de `SettingsMenu`. Añade su nombre localizado a `menu_base/locale/languages_<lang>.properties` y las traducciones de tu contenido.

## Validar los archivos

`locale_atlas` revisa los mods instalados, referencias de escenarios y código, textos de colecciones, `.tscn` y codificación. Las traducciones ausentes son avisos. Claves obligatorias no declaradas, codificación inválida y declaraciones contradictorias pueden ser errores. Consulta `report.md` y `report.json` para localizar el origen. El editor escribe en el mod propietario.

```bash
godot --path . -- --locale-atlas --locale-out=res://tests/artifacts/locale_atlas
```
