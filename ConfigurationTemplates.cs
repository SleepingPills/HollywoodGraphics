using BepInEx.Configuration;

namespace HollywoodGraphics;

public static class ConfigurationTemplates
{
    public static void SetJanky(ConfigFile mainConfig)
    {
        // First reset to the defaults
        SetDefaults(mainConfig);

        Plugin.GraphicsConfig.SetMapLodConfig("Customs", true, 5f);
        Plugin.GraphicsConfig.SetMapLodConfig("Interchange", true,  5f);
        Plugin.GraphicsConfig.SetMapLodConfig("Lighthouse", true,  5f);
        Plugin.GraphicsConfig.SetMapLodConfig("Reserve", true,  5f);
        Plugin.GraphicsConfig.SetMapLodConfig("GroundZero", true,  5f);
        Plugin.GraphicsConfig.SetMapLodConfig("Shoreline", true,  5f);
        Plugin.GraphicsConfig.SetMapLodConfig("Woods", true,  5f);
    }

    public static void SetPotato(ConfigFile mainConfig)
    {
        // First reset to the defaults
        SetDefaults(mainConfig);

        Plugin.GraphicsConfig.SetMapLodConfig("Customs");
        Plugin.GraphicsConfig.SetMapLodConfig("Interchange");
        Plugin.GraphicsConfig.SetMapLodConfig("Lighthouse");
        Plugin.GraphicsConfig.SetMapLodConfig("Reserve");
        Plugin.GraphicsConfig.SetMapLodConfig("GroundZero");
        Plugin.GraphicsConfig.SetMapLodConfig("Shoreline");
        Plugin.GraphicsConfig.SetMapLodConfig("Woods");
    }
    
    public static void SetDefaults(ConfigFile mainConfig)
    {
        foreach (var pair in mainConfig)
        {
            pair.Value.BoxedValue = pair.Value.DefaultValue;
        }
    }
}