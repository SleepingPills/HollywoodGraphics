using System;
using Il2CppInterop.Runtime.InteropTypes;
using RenderStackStructure.Core;
using RenderStackStructure.DetailsStructure;

namespace HollywoodGraphics;

/// <summary>
/// Per map draw distance override for the RenderStack details feature, which draws the terrain detail (grass, debris,
/// small rocks) in 5.0 and replaces the GPUInstancer detail manager the 4.1 version of the mod patched.
///
/// Nothing runs per frame: the values are written when the game creates the objects that hold them and when one of
/// the settings changes. Everything is derived from the unmodified profile, so nothing accumulates between raids.
///
/// The density is not touched: the game can only thin out what is baked into a map, never add to it.
/// </summary>
internal static class TerrainDetail
{
    /// <summary>
    /// The details feature of a level has just been created: widen the radius in which the details are streamed in
    /// around the player to match the draw distance.
    /// </summary>
    public static void OnFeatureCreated(Details details, MapConfig map)
    {
        if (details == null || !IsScaled(map))
            return;

        SetUploadRadius(details, map.DetailDistance.Value);

        Plugin.LogDebug($"Terrain detail distance: {map.Name} scale: {map.DetailDistance.Value}");
    }

    /// <summary>
    /// A camera has just been given its details renderer. The game has set its maximum draw distance from the profile
    /// at this point, and never writes it again.
    /// </summary>
    public static void OnRendererCreated(DetailsRenderer renderer, MapConfig map)
    {
        if (renderer == null || !IsScaled(map))
            return;

        renderer._maxDrawDistance *= map.DetailDistance.Value;
    }

    /// <summary>
    /// A distance setting of the current map was changed: update the details of the level that is loaded, if any.
    /// </summary>
    public static void ReapplyDistance(MapConfig map)
    {
        try
        {
            var details = FindDetails();

            if (details == null)
                return;

            var profile = details._Profile_k__BackingField;

            if (profile == null)
                return;

            var scale = map.LodEnabled.Value ? map.DetailDistance.Value : 1f;

            SetUploadRadius(details, scale);

            var renderers = details._renderers;
            var cameras = renderers?.Count ?? 0;

            for (var i = 0; i < cameras; i++)
            {
                var renderer = renderers[i];

                if (renderer != null)
                {
                    renderer._maxDrawDistance = profile.GetMaxDrawDistance(renderer.CameraType) * scale;
                }
            }

            // Writing the values is not enough on a level that is already running:
            // - the details that are further out only get streamed in once the player has moved a few meters,
            //   unless the residency is told to scan again
            // - every camera has its draw distance baked into a culling request, which the game only rebuilds when
            //   the command version of the resources changes (it bumps it the same way when the buffers get resized)
            var residency = details._residency;

            if (residency != null)
            {
                residency._scanDirty = true;
            }

            var resources = details._resources;

            if (resources != null)
            {
                resources._CommandVersion_k__BackingField++;
            }

            Plugin.LogDebug($"Terrain detail distance: {map.Name} scale: {scale} cameras: {cameras}");
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError($"Terrain detail distance update failed: {e}");
        }
    }

    // ReSharper disable once CompareOfFloatsByEqualityOperator
    private static bool IsScaled(MapConfig map) => map.LodEnabled.Value && map.DetailDistance.Value != 1f;

    private static void SetUploadRadius(Details details, float scale)
    {
        var profile = details._Profile_k__BackingField;
        var residency = details._residency;

        if (profile != null && residency != null)
        {
            residency._uploadRadius = profile.UploadRadius * scale;
        }
    }

    private static Details FindDetails()
    {
        var features = RenderStackInstance._instance?._features?._features;

        if (features == null)
            return null;

        for (var i = 0; i < features.Count; i++)
        {
            if (features[i] is Il2CppObjectBase feature && feature.TryCast<Details>() is { } details)
                return details;
        }

        return null;
    }
}
