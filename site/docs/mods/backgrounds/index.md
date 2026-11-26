# Backgrounds

Scene background images with optional depth maps for parallax and dynamic lighting. The scene loader and the `background` command also look for an optional image with the `_albedo` suffix.

## Directory structure

```filestree
backgrounds/
└── {scene_name}/
    ├── {image_name}.png
    └── {image_name}_depth.png   # optional depth map
```

## Real example — Murakami meeting

From `mods/cthangover_murakami/backgrounds/town/meetingmurakami/`:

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

Each background has a matching `_depth.png` — a grayscale image where brightness encodes the Z-depth of each pixel. The `light_set` command uses it to cast dynamic shadows.

## Usage in scenarios

```scenario
background "town/meetingmurakami/00002-1920617752"
text "[Wolf tracks lead straight to the doorstep]" key=meeting/after_wolf/tracks

background "town/meetingmurakami/00014-1724512349"
text "- Dear lady!" key=meeting/after_wolf/greeting first=marao/think
```

The path is relative to `backgrounds/` — no `.png` extension needed.

## Scene default background

Each scene definition can specify a default background that loads when entering the scene:

```jsonc
{
  "name": "home_kitchen",                                  // Scene identifier
  "defaultBackground": "home/kitchen",                     // Background image loaded when entering the scene
  "defaultScenario": "scenarios/home/home_kitchen_default.scenario" // Fallback when the scene has no candidates
}
```

Scenario `priority` orders eligible scene events. To change a background, set `defaultBackground` or use the `background` command. Duplicate image IDs follow the [mod load order](../load-order/).

## Adding a new background

1. Create `backgrounds/{scene}/{name}.png` in your mod
2. Optionally create a `{name}_depth.png` grayscale depth map
3. Reference in scenario: `background "scene/name"`
4. If you want it as the default, update the scene JSON's `defaultBackground`

## AI-generated backgrounds workflow

The project uses AI-generated (Stable Diffusion / Flux) images for backgrounds. Typical workflow:

1. Generate a scene description prompt
2. Get the base PNG
3. Generate a depth map variant using a depth estimator or ControlNet
4. Place both files in the appropriate folder
