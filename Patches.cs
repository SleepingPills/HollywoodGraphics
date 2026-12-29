using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using RenderStackStructure.Core;
using RenderStackStructure.DetailsStructure;
using SPTushonka.Reflection.Patching;

namespace HollywoodGraphics;

public class GraphicsRaidInitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TarkovApplication), nameof(TarkovApplication.LocalGameMatching));
    }

    [PatchPrefix]
    // ReSharper disable once InconsistentNaming
    public static void Prefix(TarkovApplication __instance)
    {
        try
        {
            Plugin.LogDebug("Running raid initialization");
            var mapName = __instance._raidSettings.LocationId.ToLower();
            Plugin.GraphicsConfig.SetCurrentMap(mapName);

            var overrides = Plugin.GraphicsConfig.Current;
            Plugin.LogDebug($"Graphics overrides map: {mapName} - {overrides.Name} enabled: {overrides.LodEnabled.Value}");
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError($"Raid initialization failed, using the default map settings: {e}");
        }
    }
}

/// <summary>
/// Replaces the 4.1 GPUInstancer patch. The details feature is created once per level and reads the density from its
/// profile at that moment only, so the density is scaled on the profile just for the duration of the creation.
/// </summary>
public class TerrainDetailOverridePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DetailsProfile), nameof(DetailsProfile.CreateInternal));
    }

    [PatchPrefix]
    // ReSharper disable InconsistentNaming
    public static void Prefix(DetailsProfile __instance, out float __state)
    {
        __state = -1f;

        try
        {
            __state = TerrainDetail.ScaleDensity(__instance, Plugin.GraphicsConfig.Current);
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError($"Terrain detail density override failed: {e}");
        }
    }

    [PatchPostfix]
    public static void Postfix(DetailsProfile __instance, Details __result, float __state)
    {
        try
        {
            TerrainDetail.RestoreDensity(__instance, __state);
            TerrainDetail.OnFeatureCreated(__result, Plugin.GraphicsConfig.Current);
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError($"Terrain detail distance override failed: {e}");
        }
    }
    // ReSharper restore InconsistentNaming
}

/// <summary>
/// Every camera (player, scopes, shadows) gets its own details renderer with its own maximum draw distance.
/// </summary>
public class TerrainDetailRendererPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Details), nameof(Details.CreateRenderer));
    }

    [PatchPostfix]
    // ReSharper disable once InconsistentNaming
    public static void Postfix(IFeatureRenderer __result)
    {
        try
        {
            if (__result is Il2CppObjectBase renderer)
            {
                TerrainDetail.OnRendererCreated(renderer.TryCast<DetailsRenderer>(), Plugin.GraphicsConfig.Current);
            }
        }
        catch (Exception e)
        {
            Plugin.LogSource.LogError($"Terrain detail renderer override failed: {e}");
        }
    }
}
