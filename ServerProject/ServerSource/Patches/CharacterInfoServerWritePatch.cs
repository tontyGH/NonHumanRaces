using Barotrauma;
using Barotrauma.Networking;
using HarmonyLib;

namespace NonHumanRaces.Patches;

[HarmonyPatch(typeof(CharacterInfo), nameof(CharacterInfo.ServerWrite))]
[HarmonyPatchCategory(NHRPlugin.NetworkingPatches)]
internal static class CharacterInfoServerWritePatch {
    public static void Prefix(CharacterInfo __instance, ref IWriteMessage msg) {
        msg.WriteIdentifier(__instance.SpeciesName);
    }
}