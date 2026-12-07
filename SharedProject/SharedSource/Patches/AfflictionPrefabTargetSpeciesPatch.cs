using System.Diagnostics.CodeAnalysis;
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
    static bool GetterPrefix(AfflictionPrefab __instance, ref Identifier[] __result) {
        if(ignored.Contains(__instance.GetHashCode())) {
            return true;
        }

        var existingSet = GetPrefabCache(__instance);
        if(existingSet is null) {
            if(!TryCreatePrefabCache(__instance, out existingSet)) {
                return true;
            }
            Logger.Notice($"Initialized {__instance.Identifier}");
        }

        __result = [.. existingSet];
        return false;
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(AfflictionPrefab), nameof(AfflictionPrefab.TargetSpecies), MethodType.Setter)]
    static void SetterPostfix(AfflictionPrefab __instance, Identifier[] value) {
        ignored.Remove(__instance.GetHashCode());

        if(TryCreatePrefabCache(__instance, out _)) {
            Logger.Notice($"Re-Initialized {__instance.Identifier}");
        }
    }

    static HashSet<Identifier>? GetPrefabCache(AfflictionPrefab prefab) {
       return prefabs.FirstOrNull((keyval) => keyval.Key.TryGetTarget(out var target) && target == prefab)?.Value; 
    }

    static bool TryCreatePrefabCache(AfflictionPrefab prefab, [NotNullWhen(true)] out HashSet<Identifier>? newSet) {
        var backingField = Traverse.Create(prefab).Field("<TargetSpecies>k__BackingField").GetValue<Identifier[]>();
        if(!backingField.Contains(SpeciesPrefab.DefaultSpeciesName)) {
            Logger.Notice($"Ignoring {prefab.Identifier}");
            ignored.Add(prefab.GetHashCode());
            newSet = null;
            return false;
        }
        
        newSet = [..backingField];
        foreach(var species in SpeciesPrefab.Prefabs) {
            // TODO disable optionally
            newSet.Add(species.Identifier);
        }
        prefabs.Add(new WeakReference<AfflictionPrefab>(prefab), newSet);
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