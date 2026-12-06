using System.Reflection;
using Barotrauma;
using Barotrauma.Plugins;
using HarmonyLib;
using HarmonyLib.Tools;

namespace NonHumanRaces.Patches;

[HarmonyPatch]
internal static class AfflictionPrefabTargetSpeciesPatch {
    static MethodBase TargetMethod() => AccessTools.PropertyGetter(typeof(AfflictionPrefab), nameof(AfflictionPrefab.TargetSpecies));
    static Dictionary<int, Identifier[]> prefabCodes = [];

    static void Postfix(AfflictionPrefab __instance, ref Identifier[] __result) {
        if(__result.Contains(SpeciesPrefab.DefaultSpeciesName)) {
            if(!prefabCodes.TryGetValue(__instance.GetHashCode(), out var speciesIdentifiers)) {
                speciesIdentifiers = InjectSpecies(__instance, ref __result);
                prefabCodes.Add(__instance.GetHashCode(), speciesIdentifiers);
            }
            __result = speciesIdentifiers;
        }
    }

    static Identifier[] InjectSpecies(AfflictionPrefab instance, ref Identifier[] toInject) {
        DebugLogger.Get(nameof(AfflictionPrefabTargetSpeciesPatch)).Notice($"Appending species into {instance.Identifier}");
        // TODO, this should not be using DisplaySpecies
        return [..toInject, ..SpeciesPrefab.DisplaySpecies.Select(prefab => prefab.Identifier)];
    }
}