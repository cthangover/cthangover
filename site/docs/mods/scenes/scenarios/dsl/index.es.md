# Comandos del DSL de guion

Un guion ejecuta los comandos en orden. Los mods cargados determinan los comandos disponibles. `dialog_base` aporta los siguientes, y otros mods añaden acciones o comandos como `check` de `stat_checks`.

## Elecciones, etiquetas y ramas

Coloca las líneas `option` justo después de `select`. Una línea vacía o comentario cierra la elección. `key=` indica una traducción y el texto entre comillas sirve de respaldo. `select` también acepta los avatares `first=` y `second=`. Un `if=` falso oculta la opción. Si hay espacios, pon todo el argumento `if=...` entre comillas. Si todas las opciones están ocultas, el guion continúa.

```scenario
select "What now?" key=choice/prompt
option "Go home" key=choice/home -> :home
option "Explore" key=choice/explore -> :explore
:home
switch_scene home_vestibule
end
:explore
goto target=next
:next
end
```

Usa una `:label` local. Una opción admite `-> :label`, `goto=label` o `:label` posicional, en ese orden de prioridad. `goto` usa la flecha o `target=label`. `when` evalúa una condición, toma la flecha al cumplirse y `else=` si falla. Con `wait=true timeout=8` espera hasta cumplirse o toma `else=` al vencer el plazo. `end` termina la ejecución. `empty` no hace nada.

## Diálogo y valores temporales

`text` y `ptext` admiten `key=`, `first=character/expression`, `second=character/expression`, `hide_color=true` y `wait=false`. `ptext` sustituye `${var}` en ejecución. `title` muestra un título grande con texto o `key=`. `show_dialog` y `hide_dialog` controlan el cuadro. El diálogo de fondo admite `who=`, `duration=` y `cue=`.

`set name value` guarda un literal durante el diálogo actual. `set name=expression`, `cset name expression` y `cset name=expression` calculan números con `expressions_base`. `flag name value` guarda estado del juego. En una interacción o evento, `flag self.done 1` corresponde a esa instancia. Las banderas se guardan y pueden activar guiones que esperan su cambio.

## Escenas, sonido y efectos

| Comando | Uso |
|---|---|
| `background` | Selecciona una imagen de `backgrounds/` por ruta sin extensión. |
| `background_color` | Fija un color sólido con un código hexadecimal o nombre admitido. |
| `background_show_hide` | Muestra u oculta el fondo con `show` o `hide`, `duration=` en segundos (1 por defecto) y `wait=true` opcional. |
| `switch_scene` | Entra en una escena lógica o ruta como `Battle`. `speed=` vale 4 por defecto y `hidden=true` solo muestra el fondo. |
| `foreground` | Coloca una imagen de primer plano. Una cadena vacía la quita. |
| `effect` | Reproduce un efecto de `effects/` por ID. `EffectFactory` carga estas escenas empaquetadas de mods en carpetas. |
| `music`, `music_pause`, `music_play` | Selecciona una lista como `playlists/tavern`, pausa la pista o la reanuda. |
| `sound` | Reproduce un sonido una vez por ID de recurso sin extensión. |
| `light_set` | Define hasta diez luces estáticas en un JSON de una línea. Cada entrada admite `x`, `y` respecto a la vista, `radius` en píxeles, `influence` y `color`. Sin argumentos las borra. |
| `light_use_time` | Usa `true` o `false` para activar o desactivar la iluminación según la hora. |
| `delay` | Espera segundos (1 por defecto). Usa `hidden` o `hidden=true` para ocultar, o un texto como segundo argumento con `key=` opcional. |
| `animation` | Reproduce fotogramas desde una base con `start=` (0) y `count=` (1), o desde `sprites=` con ID separados por comas. `speed=` vale 1 y `loop=` vale `true` por defecto. |

```scenario
background "prolog/villa"
background_show_hide show duration=0.5 wait=true
light_set [{"x":0.43,"y":0.58,"radius":500,"influence":1,"color":"#ffff00"}]
delay 1.5 hidden=true
```

## Objetos interactivos y avisos

`interactive_add id` añade el objeto, `interactive_remove id` lo quita e `interactive_clear` los quita todos. `interactive_set id enabled=false` desactiva clics y `interactive_set id visible=false` lo oculta. Ambos campos admiten `true`.

`notify "Texto"` pone un aviso en cola. `key=` puede aportar el texto traducido. Se ven hasta cuatro a la vez, durante diez segundos por aviso.

## Incluir archivos

Una línea con `#` es un comentario. `---` en su propia línea separa cabecera y comandos. En guiones nuevos usa `include_syntax: explicit-v1` en la cabecera principal y `$include{path}` para insertar texto antes del análisis. La ruta es relativa al archivo actual. Se prueba `.json` si hace falta. Un archivo que falta o un ciclo produce error. Los guiones antiguos usan `${path}` para incluir. La forma explícita conserva `${var}` para sustituir en ejecución.

```scenario
scene: home_kitchen
include_syntax: explicit-v1
---
$include{common/ambience.txt}
set player_name Marao
ptext "Welcome, ${player_name}!"
end
```

- [Condiciones](conditions/)
- [Expresiones](../expressions.md)
- [Acciones de guion](../actions/)
- [Guiones de fondo de NPC](../background.md)
- [Objetos interactivos](../../../interactives/)
- [Sonidos](../../../sounds/)
