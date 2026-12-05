using System.Runtime.CompilerServices;
using Barotrauma;
using Barotrauma.Extensions;
using Barotrauma.Plugins;
using HarmonyLib;
using Microsoft.Xna.Framework;
using NonHumanRaces.Configuration;

[assembly: IgnoresAccessChecksTo("BarotraumaCore")]
[assembly: IgnoresAccessChecksTo("Barotrauma")]
[assembly: IgnoresAccessChecksTo("DedicatedServer")]

namespace NonHumanRaces;
public sealed partial class NHRPlugin : IBarotraumaPlugin {
    internal const string NetworkingPatches = "Networking";

    internal static readonly DebugLogger Logger = DebugLogger.Get(null!);
    private static IHarmonyProvider _harmonyProvider = null!;
    internal static IHarmonyProvider HarmonyProvider => _harmonyProvider ??= PluginServiceProvider.GetService<IHarmonyProvider>();
    internal static Harmony Harmony => HarmonyProvider.GetHarmony();

    private static IContentPackageRetrievalService? _contentPackageRetrievalService;
    internal static IContentPackageRetrievalService ContentPackageRetrievalService => _contentPackageRetrievalService ??= PluginServiceProvider.GetService<IContentPackageRetrievalService>();

    public void Init() {
        PluginServiceProvider.GetService<IContentFileRegistrar>().RegisterContentFile<SpeciesFile>();
        Harmony.PatchAll();
        MountDependencies();
        InitProjectSpecific();

        Logger.Warn("Plugin loaded");
    }

    public partial void InitProjectSpecific();
    public void OnContentLoaded() {
        
    }

    public partial void DisposeProjectSpecific();
    public void Dispose() { 
        DisposeProjectSpecific();
        UnmountDependencies();

        // dump our configs
        HashSet<int> seen = [];
        foreach(var (_, config) in ISpeciesConfig.Configs) {
            if(seen.Contains(config.GetHashCode()))
                continue;
            seen.Add(config.GetHashCode());
            config.Dispose();
        }
        ISpeciesConfig.Configs.Clear();
        SpeciesPrefab.DisplaySpecies.Clear();

        Logger.Warn("Plugin unloaded"); 
    }
}