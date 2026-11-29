using Barotrauma;
using Barotrauma.Plugins;
using HarmonyLib;
using Microsoft.Xna.Framework;

namespace NonHumanRaces;

public sealed partial class NHRPlugin : IBarotraumaPlugin {
    private static readonly DebugLogger Logger = DebugLogger.Get(null!);
    private static IHarmonyProvider _harmonyProvider = null!;
    internal static IHarmonyProvider HarmonyProvider => _harmonyProvider ??= PluginServiceProvider.GetService<IHarmonyProvider>();
    internal static Harmony Harmony => HarmonyProvider.GetHarmony();

    public void Init() {
        InitProjectSpecific();

        Logger.Warn("Plugin loaded");
    }

    public partial void InitProjectSpecific();
    public void OnContentLoaded() {
        
    }

    public partial void DisposeProjectSpecific();
    public void Dispose() { 
        DisposeProjectSpecific();

        Logger.Warn("Plugin unloaded", Color.Red); 
    }
}