using System.Reflection;
using Barotrauma;
using Barotrauma.Plugins;
using HarmonyLib;
using HarmonyLib.Tools;

namespace NonHumanRaces.Patches;

[HarmonyPatch]
internal static class AfflictionPrefabTargetSpeciesPatch {
    static MethodBase TargetMethod() => AccessTools.PropertyGetter(typeof(AfflictionPrefab), nameof(AfflictionPrefab.TargetSpecies));

    // FIXME: Hacky solution to Lua mods getting dropped due to race conditions
    // This needs to be cached in a way that allows Lua mods to inject themselves on-the-fly.
    static void Postfix(AfflictionPrefab __instance, ref Identifier[] __result) {
        if(__result.Contains(SpeciesPrefab.DefaultSpeciesName)) {
            // FIXME: DisplaySpecies is not the correct list for this
            __result = [..__result, ..SpeciesPrefab.DisplaySpecies.Select(prefab => prefab.Identifier)];
        }
    }
}