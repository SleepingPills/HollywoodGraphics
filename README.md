# HollywoodGraphics

Per map terrain detail overrides for SPT 5.0: how far and how densely grass, debris and small rocks are drawn.

## Building

Requires the SPT 5.0 dev environment (.NET 10 SDK, the `GameDir` property pointing at the game install).

```powershell
dotnet build HollywoodGraphics.slnx -c Debug
```

The build copies `HollywoodGraphics.dll` to `<GameDir>\BepInEx\plugins\HollywoodGraphics`. Close the game first.

## Settings

Each map has its own section:

- **Enable LOD** turns the overrides for the map on or off.
- **Detail Cull** scales the maximum draw distance of the terrain detail. Applies immediately.
- **Detail Density** scales the density of the terrain detail. Applies on the next raid. The game draws at most what is
  baked into the map, so values above 1 only have an effect where a map thins its detail out.

`Load Template` sets all maps at once.

## What changed from the 4.1 version

SPT 5.0 runs on a new rendering pipeline (RenderStack), which replaced GPUInstancer for the terrain detail. The mod
scales the density when the game creates the detail system for a level and the draw distance when a camera is set up
for it. Nothing runs per frame.

The bloom, ambient occlusion, motion blur and environment light flare features of the 4.1 version were not ported.
