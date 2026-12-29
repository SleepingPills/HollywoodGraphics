using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace HollywoodGraphics;

public class MapConfig(
    string name,
    ConfigEntry<bool> lodEnabled,
    ConfigEntry<float> detailDistance
)
{
    public readonly string Name = name;

    public readonly ConfigEntry<bool> LodEnabled = lodEnabled;
    public readonly ConfigEntry<float> DetailDistance = detailDistance;
}

public class GraphicsConfig
{
    public MapConfig Current;

    private readonly Dictionary<string, MapConfig> _mapConfigs = new();

    private readonly Dictionary<string, string[]> _mapNames = new()
    {
        { "Customs", ["bigmap"] },
        { "FactoryDay", ["factory4_day"] },
        { "FactoryNight", ["factory4_night"] },
        { "Interchange", ["interchange"] },
        { "Laboratory", ["laboratory"] },
        { "Labyrinth", ["labyrinth"] },
        { "Lighthouse", ["lighthouse"] },
        { "Reserve", ["rezervbase"] },
        { "GroundZero", ["sandbox", "sandbox_high"] },
        { "Shoreline", ["shoreline"] },
        { "Streets", ["tarkovstreets"] },
        { "Woods", ["woods"] },
        { "Default", ["default"] }
    };

    public GraphicsConfig(ConfigFile config)
    {
        AddMapConfig(config, "Default", browsable: false);
        AddMapConfig(config, "Customs");
        AddMapConfig(config, "FactoryDay");
        AddMapConfig(config, "FactoryNight");
        AddMapConfig(config, "Interchange");
        AddMapConfig(config, "Laboratory");
        AddMapConfig(config, "Labyrinth");
        AddMapConfig(config, "Lighthouse");
        AddMapConfig(config, "Reserve");
        AddMapConfig(config, "GroundZero");
        AddMapConfig(config, "Shoreline");
        AddMapConfig(config, "Streets");
        AddMapConfig(config, "Woods");

        Current = _mapConfigs["default"];
    }

    public void SetCurrentMap(string map)
    {
        Plugin.LogDebug($"Setting configuration to map {map}");

        if (!_mapConfigs.TryGetValue(map, out Current))
        {
            Plugin.LogDebug($"Map {map} not found in GraphicsConfig using default settings");
            Current = _mapConfigs["default"];
        }
    }

    public void SetMapLodConfig(string map, bool lodEnabled = false, float detailDistance = 1f)
    {
        foreach (var name in _mapNames[map])
        {
            var overrides = _mapConfigs[name];

            overrides.LodEnabled.Value = lodEnabled;
            overrides.DetailDistance.Value = detailDistance;
        }
    }

    private void AddMapConfig(
        ConfigFile config, string map,
        bool lodEnabled = false, float detailDistance = 1f,
        bool browsable = true
    )
    {
        var mapSection = $"04. Map: {map}";

        var overrides = new MapConfig(
            map,
            config.Bind(mapSection, $"{map} Enable LOD", lodEnabled, new ConfigDescription(
                "Toggles whether the LOD settings should be overridden at all.",
                null,
                new ConfigurationManagerAttributes { Order = 3, Browsable = browsable }
            )),
            config.Bind(mapSection, $"{map} Detail Cull", detailDistance, new ConfigDescription(
                "Scales the maximum visible distance for detail like rocks, debris and foliage.",
                new AcceptableValueRange<float>(0.5f, 20f),
                new ConfigurationManagerAttributes { Order = 2, Browsable = browsable}
            ))
        );

        // The draw distance can be changed while in a raid
        overrides.LodEnabled.SettingChanged += OnDetailDistanceChanged;
        overrides.DetailDistance.SettingChanged += OnDetailDistanceChanged;

        foreach (var name in _mapNames[map])
        {
            _mapConfigs[name] = overrides;
        }
    }

    private void OnDetailDistanceChanged(object o, EventArgs e)
    {
        var current = Current;

        if (ReferenceEquals(o, current.LodEnabled) || ReferenceEquals(o, current.DetailDistance))
        {
            TerrainDetail.ReapplyDistance(current);
        }
    }
}
