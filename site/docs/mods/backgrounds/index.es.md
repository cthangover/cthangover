# Fondos de escena

El cargador de escenas y el comando `background` buscan la imagen y sus archivos opcionales `_depth` y `_albedo`. El shader de iluminación 2D usa ambos cuando se activa la iluminación según la hora.

## Estructura de directorios

```filestree
backgrounds/
└── {scene_name}/
    ├── {image_name}.png
    └── {image_name}_depth.png   # optional depth map
```

## Ejemplo del juego: encuentro con Murakami

Archivos de `mods/cthangover_murakami/backgrounds/town/meetingmurakami/`.

```filestree
meetingmurakami/
├── 00002-1920617752.png       # wolf tracks at the door
├── 00002-1920617752_depth.png
├── 00014-1724512349.png       # Murakami at her door
├── 00014-1724512349_depth.png
├── 00024-3950100873.png
├── 00024-3950100873_depth.png
├── 00031-3535505844.png       # werewolf reveal
├── 00031-3535505844_depth.png
├── 00055-1920617752.png
├── 00055-1920617752_depth.png
├── 00078-2783395178.png       # inside, different angle
├── 00078-2783395178_depth.png
├── 00079-2783395178.png       # inside the house
├── 00079-2783395178_depth.png
├── 00136-3647329618.png       # dark room
└── 00136-3647329618_depth.png
```

Cada fondo del ejemplo tiene un `_depth.png` en escala de grises. El shader de iluminación 2D usa sus valores para ajustar el efecto de las luces en cada píxel. `light_set` fija sus posiciones, radios, colores e intensidades.

## Uso en guiones

```scenario
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks

background "town/meetingmurakami/00014-1724512349"
text "- Dear lady!" key=meeting/after_wolf/greeting first=marao/think
```

Usa una ruta relativa a `backgrounds/` y omite `.png`.

## Fondo predeterminado de una escena

La definición de la escena puede indicar un fondo que se cargue al entrar.

```jsonc
{
  "name": "home_kitchen",                                  // Scene identifier
  "defaultBackground": "home/kitchen",                     // Background image loaded when entering the scene
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario" // Fallback when the scene has no candidates
}
```

`priority` ordena los eventos de escena que cumplen sus condiciones. Para cambiar el fondo, usa `defaultBackground` o `background`. Los IDs de imagen duplicados siguen el [orden de carga de mods](../load-order/).

## Añadir un fondo

1. Crea `backgrounds/{scene}/{name}.png` en tu mod.
2. Si lo necesitas, añade un mapa de profundidad `{name}_depth.png` en escala de grises.
3. Usa `background "scene/name"` en el guion.
4. Para elegir el fondo predeterminado, asigna `defaultBackground` en el JSON de la escena.

## Generar fondos

El proyecto usa herramientas como Stable Diffusion y Flux para generar fondos.

1. Escribe una descripción de la escena.
2. Genera el PNG base.
3. Obtén el mapa de profundidad con un estimador o ControlNet.
4. Coloca ambos archivos en el directorio correspondiente.
