# HollywoodGraphics

Per map terrain detail override for SPT 5.0: how far grass, debris and small rocks are drawn.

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

`Load Template` sets all maps at once.

## What changed from the 4.1 version

SPT 5.0 runs on a new rendering pipeline (RenderStack), which replaced GPUInstancer for the terrain detail. The mod
scales the draw distance when the game creates the detail system for a level and when a camera is set up for it.
Nothing runs per frame.

The detail density setting is gone: the 5.0 system can only thin out what is baked into a map, not add to it.

The bloom, ambient occlusion, motion blur and environment light flare features of the 4.1 version were not ported.
