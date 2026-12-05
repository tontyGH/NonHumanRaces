using System.Xml.Linq;
using Barotrauma;
using Barotrauma.Debugging;
using HarmonyLib;
using Microsoft.Xna.Framework;
using MoonSharp.Interpreter;
using NonHumanRaces;
using NonHumanRaces.Configuration;

namespace LuaExtension;
public sealed class Extension : IDependency<NHRPlugin> {
    static List<Identifier> registered = [];
    private static DebugLogger Logger = null!;

    public void Init(NHRPlugin plugin, DebugLogger logger) {
        try {
            Logger = logger;
            Logger.Notice("Patching...");
            UserData.RegisterType(typeof(ExtensionProxy));
            LuaEventHandler.Patch();
            LuaEventHandler.ReloadAllPackagesEvent += Reset;
        }
        catch(Exception e) {
            DebugConsoleCore.ThrowError("Failed to patch LuaExtension", e);
        }
    }

    static void Reset() {
        Logger.Notice("Dumping species...");
        foreach(Identifier ident in registered) {
            if(SpeciesPrefab.Prefabs.TryGet(ident, out var species)) {
                species.Dispose();
                SpeciesPrefab.Prefabs.Remove(species);
            }
        }
    }

    public void Dispose() {
        try {
            Logger.Notice("Unpatching...");
                
            Reset();
            LuaEventHandler.Unpatch();
            UserData.UnregisterType(typeof(ExtensionProxy), true);
        }
        catch(Exception e) {
            DebugConsoleCore.ThrowError("Failed to unpatch LuaExtension", e);
        }
        finally {    
           Logger = null!;
        }
    }

    static class ExtensionProxy {
        public static void RegisterSpecies(Identifier speciesName, Dictionary<string, object> config) {
            if(SpeciesPrefab.Prefabs.ContainsKey(speciesName)) {
                throw new InvalidOperationException($"Tried to register {speciesName} as a species twice");
            }
            XElement mockElement = new("species");
            mockElement.SetAttribute("identifier", speciesName);

            if(config.TryGetValue("uses_default_husk", out var value) && !(bool)value) {
                mockElement.Add(new XElement(nameof(DisableDefaultAffliction)));
            }

            if(!CharacterPrefab.Prefabs.TryGet(speciesName, out var character)) {
                throw new InvalidOperationException($"{speciesName} does not have a character prefab");
            }

            SpeciesPrefab.Prefabs.Add(new SpeciesPrefab(character.ContentFile, new(character.ContentPackage, mockElement)), false);
            DebugConsoleCore.NewMessage($"{speciesName} was registered using the legacy Lua interface. Mods should instead use species content files.", Color.Yellow);

            registered.Add(speciesName);
        }
    }

    /// <summary>
    /// Instance dedicated to handling LuaCs events.
    /// </summary>
    private static class LuaEventHandler {
        internal const string PatchCategory = "__FLEXIBLELUAPATCHES";
        private static Harmony Harmony = null!;

        public delegate void EventAction();
        public static event EventAction? ReloadAllPackagesEvent;

        internal static void Patch() {
            Harmony = new(PatchCategory);

            Harmony.Patch(
                original: AccessTools.PropertySetter(typeof(LuaCsSetup), nameof(LuaCsSetup.CurrentRunState)), 
                postfix: new HarmonyMethod(typeof(LuaEventHandler), nameof(__OnLuaRunStateChanged))
            );
        }

        internal static void Unpatch() {
            ReloadAllPackagesEvent = null;

            Harmony.UnpatchSelf();
            Harmony = null!;
        }

        private static void __OnLuaRunStateChanged() {
            if(LuaCsSetup.Instance.CurrentRunState <= RunState.Unloaded) {
                ReloadAllPackagesEvent?.Invoke();
            }
        }
    }
}