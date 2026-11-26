# Avatares de diálogo

Los retratos de diálogo se colocan con `first=` a la izquierda y `second=` a la derecha. Suelen corresponder al jugador y a su interlocutor.

Para grupos de ajustes predefinidos y composición con PNG transparentes, consulta [Avatares lógicos y capas PNG](layers.md). Esa API funciona aparte de los retratos de diálogo.

## Estructura de directorios

```filestree
avatars/
└── {character_name}/
    └── {expression}.png
```

## Ejemplo del juego: Murakami

Archivos de `mods/cthangover_murakami/avatars/murakami/`.

```filestree
murakami/
├── normal_1.png      # neutral expression
├── normal_2.png      # neutral variant
├── fear_1.png        # scared
└── fear_2.png        # terrified
```

El catálogo de constantes `Avatars.cs` también incluye `murakami/normal_3`. Las expresiones se indican como `<character>/<expression>` sin `.png` en `first=` y `second=`.

## Uso en guiones

El retrato se indica en una línea `text`.

```scenario
text "- Help me..." key=murakami/help second=murakami/fear_1
text "- What are you doing here alone?" key=murakami/alone first=marao/think
```

- `first=` muestra al interlocutor de la izquierda, normalmente el jugador.
- `second=` muestra al de la derecha, normalmente un PNJ.
- Usa `{character}/{expression}` sin `.png`.

## Añadir un conjunto de retratos

1. Crea `avatars/{character_name}/` en el mod.
2. Añade un PNG por expresión.
3. `Image` en el JSON del personaje indica su imagen del panel. Cada línea de diálogo indica sus propios retratos.

   ```jsonc
   {
     "Id": "Murakami",                                        // Unique character identifier
     "Image": "characters/player/murakami"                    // Base path to character textures
   }
   ```

4. Usa `first=murakami/normal_1` o `second=murakami/fear_1`.

## Varios personajes

Todos los personajes usan la misma convención de nombres.

```filestree
avatars/
├── marao/
│   ├── sad.png
│   ├── smile.png
│   └── think.png
└── murakami/
    ├── normal_1.png
    ├── normal_2.png
    ├── fear_1.png
    └── fear_2.png
```

Los archivos y las constantes pueden diferir. `Avatars.cs` incluye `angry`, `what` y `relax` de Marao y `normal_3` de Murakami. La expresión `sad` de Marao solo está en disco. Comprueba el directorio `avatars/` del mod.

## Formato

- PNG con transparencia.
- Elige el tamaño apropiado para el diálogo. Se admiten imágenes rectangulares sin restricción de potencia de dos.
- Usa minúsculas y guiones bajos, como `fear_1` o `very_happy`.
- El motor resuelve la referencia sin extensión a `avatars/{character}/{expression}.png`.
