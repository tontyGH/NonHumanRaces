using System.Reflection;
using Barotrauma;
using HarmonyLib;

namespace NonHumanRaces.Patches;
[HarmonyPatch]
internal static class CharacterIsHumanPatch {
    public static MethodBase TargetMethod() => AccessTools.PropertyGetter(typeof(Character), nameof(Character.IsHuman));

    public static bool Prefix(Character __instance, ref bool __result) {
        __result = SpeciesPrefab.IsIdentifierHuman(__instance.SpeciesName);
        return false;
    }
}