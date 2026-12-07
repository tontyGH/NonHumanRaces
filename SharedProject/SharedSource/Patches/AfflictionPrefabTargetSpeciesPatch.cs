using System.Reflection;
using System.Runtime.CompilerServices;
using Barotrauma;
using Barotrauma.Extensions;
using HarmonyLib;

namespace NonHumanRaces.Patches;

[HarmonyPatch]
internal static class AfflictionPrefabTargetSpeciesPatch {
    static DebugLogger Logger = DebugLogger.Get("AfflictionPrefabs");

    static Dictionary<WeakReference<AfflictionPrefab>, HashSet<Identifier>> prefabs = [];
    static HashSet<int> ignored = [];

    static bool DoThing { [MethodImpl(MethodImplOptions.NoInlining)] get; set; }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(AfflictionPrefab), nameof(AfflictionPrefab.TargetSpecies), MethodType.Getter)]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool GetterPrefix(AfflictionPrefab __instance, ref Identifier[] __result) {
        if(ignored.Contains(__instance.GetHashCode())) {
            return true;
        }

        var existingSet = prefabs.FirstOrNull((keyval) => keyval.Key.TryGetTarget(out var target) && target == __instance)?.Value;
        if(existingSet is null) {
            var backingField = Traverse.Create(__instance).Field("<TargetSpecies>k__BackingField").GetValue<Identifier[]>();
            if(!backingField.Contains(SpeciesPrefab.DefaultSpeciesName)) {
                Logger.Notice($"Ignoring {__instance.Identifier}");
                ignored.Add(__instance.GetHashCode());
                return true;
            }
            
            Logger.Notice($"Initializing {__instance.Identifier}");
            existingSet = [..backingField];
            foreach(var species in SpeciesPrefab.Prefabs) {
                // TODO disable optionally
                existingSet.Add(species.Identifier);
            }
            prefabs.Add(new WeakReference<AfflictionPrefab>(__instance), existingSet);
        }

        __result = [.. existingSet];
        return false;
    }
    
    [HarmonyPrefix]
    [HarmonyPatch(typeof(AfflictionPrefab), nameof(AfflictionPrefab.TargetSpecies), MethodType.Setter)]
    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool SetterPrefix(AfflictionPrefab __instance, Identifier[] value) {
        // TODO
        return true;
    }

    public static void InjectIdentifier(Identifier speciesName) {
        foreach(var (key, val) in prefabs) {
            if(key.TryGetTarget(out var target) && val.Add(speciesName)) {
                Logger.Warn($"Retroactive injection of {speciesName} to {target.Identifier}");
            }
        }
    }
}


// Without this, LuaCs's patch will inline the getter for TargetSpecies and cause the above patch to not work 
[HarmonyPatch(typeof(CharacterHealth), nameof(CharacterHealth.AddLimbAffliction), [typeof(CharacterHealth.LimbHealth), typeof(Limb), typeof(Affliction), typeof(bool), typeof(bool)])]
file static class CharacterHealthAddLimbAfflictionPatch {
    static void Prefix() {}
}