using Barotrauma;
using HarmonyLib;
using Microsoft.Xna.Framework;

namespace NonHumanRaces.Patches;

[HarmonyPatch(typeof(StatusEffect), nameof(StatusEffect.IsValidTarget), argumentTypes: [typeof(Character)])]
internal static class StatusEffectIsValidTargetPatch {
    private static bool Prefix(StatusEffect __instance, ref bool __result, Character character) {
        // TODO: this is not a very robust patch and should probably take from the affliction patch
        if(!__instance.TargetIdentifiers?.Contains(SpeciesPrefab.DefaultSpeciesName) ?? false) {
            return true;
        }

        __result = SpeciesPrefab.IsIdentifierHuman(character.SpeciesName);
        return false;
    }
}
