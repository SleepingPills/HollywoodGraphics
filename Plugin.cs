using System.Diagnostics.CodeAnalysis;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace HollywoodGraphics;

[BepInPlugin("com.janky.hollywoodgraphics", "Janky-HollywoodGraphics", HollywoodGraphicsVersion)]
[BepInDependency("com.sptushonka.core")]
// Loaded first when present, so the conflict check in Load() sees it regardless of the plugin order
[BepInDependency(AmandsGraphicsGuid, BepInDependency.DependencyFlags.SoftDependency)]
[SuppressMessage("ReSharper", "HeapView.ObjectAllocation.Evident")]
[SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
public class Plugin : BasePlugin
{
    public const string MajorMinorVersion = "3.0";
    public const string HollywoodGraphicsVersion = $"{MajorMinorVersion}.0";

    private const string AmandsGraphicsGuid = "com.Amanda.Graphics";

    internal static ManualLogSource LogSource;

    public static GraphicsConfig GraphicsConfig;
    private static ConfigEntry<bool> _loggingEnabled;
    private static bool _amandsDetected;

    public override void Load()
    {
        LogSource = Log;

        if (IL2CPPChainloader.Instance.Plugins.ContainsKey(AmandsGraphicsGuid))
        {
            LogSource.LogInfo("Amand's Graphics Mod detected, disabling HollywoodGraphics!");
            _amandsDetected = true;
        }

        SetupConfig();

        // Versioning
        var key = new ConfigDefinition("99. Internal", "ConfigVersion");
        var description = new ConfigDescription(
            "Do not modify.",
            null,
            new ConfigurationManagerAttributes { Order = 0, IsAdvanced = true }
        );

        // Stub entry that will get whatever value is there without accidentally hiding it by a default
        var versionConfig = Config.Bind(key, "", description);

        if (versionConfig is not { Value: MajorMinorVersion })
        {
            Config.Clear();
            File.WriteAllText(Config.ConfigFilePath, "");
            Config.Reload();

            SetupConfig();

            LogSource.LogInfo($"Configuration reset for version {MajorMinorVersion}.");
        }
        else
        {
            // We have to remove the stub entry so that we can replace it with the real one below
            Config.Remove(key);
        }

        versionConfig = Config.Bind(key, MajorMinorVersion, description);
        versionConfig.Value = MajorMinorVersion;

        // Patches
        if (!_amandsDetected)
        {
            new GraphicsRaidInitPatch().Enable();
            new TerrainDetailOverridePatch().Enable();
            new TerrainDetailRendererPatch().Enable();

            ModulePatch.Summarise("HollywoodGraphics");
        }

        LogSource.LogInfo($"HollywoodGraphics loaded (debug logging {(_loggingEnabled.Value ? "enabled" : "disabled")})");
    }

    /// <summary>
    /// Informational logging that is only written when "Enable Debug Logging" is turned on. Warnings and errors
    /// always go through <see cref="LogSource"/> directly.
    /// </summary>
    internal static void LogDebug(string message)
    {
        if (_loggingEnabled is { Value: true })
        {
            LogSource.LogInfo(message);
        }
    }

    private static void LoadTemplateDrawer(ConfigEntryBase entry)
    {
        if (_amandsDetected)
        {
            GUILayout.TextArea("Amand's Graphics mod detected, HollywoodGraphics disabled!");
        }
        else
        {
            if (GUILayout.Button("Janky's Special"))
            {
                ConfigurationTemplates.SetJanky(entry.ConfigFile);
            }

            if (GUILayout.Button("Potato"))
            {
                ConfigurationTemplates.SetPotato(entry.ConfigFile);
            }

            if (GUILayout.Button("Defaults"))
            {
                ConfigurationTemplates.SetDefaults(entry.ConfigFile);
            }
        }
    }

    private void SetupConfig()
    {
        const string general = "00. General";
        const string debug = "98. Debug";

        /*
         * General
         */
        Config.Bind(general, "Load Template (RESTART)", "", new ConfigDescription(
            "Use a preset template for the settings. Requires restarting the game to ensure all the settings take effect.",
            null,
            new ConfigurationManagerAttributes { Order = 1, CustomDrawer = LoadTemplateDrawer }
        ));

        /*
         * Graphics
         */
        GraphicsConfig = new GraphicsConfig(Config);

        // Turn everything readonly if Amand's is detected to avoid conflicts
        if (_amandsDetected)
        {
            foreach (var pair in Config)
            {
                foreach (var configTag in pair.Value.Description.Tags)
                {
                    if (configTag is ConfigurationManagerAttributes configAttrs)
                    {
                        configAttrs.ReadOnly = true;
                    }
                }
            }
        }

        /*
         * Deboog
         */
        _loggingEnabled = Config.Bind(debug, "Enable Debug Logging (RESTART)", false, new ConfigDescription(
            "Duh. Requires restarting the game to take effect.",
            null,
            new ConfigurationManagerAttributes { Order = 1 }
        ));
    }
}
