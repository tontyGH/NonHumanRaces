using Barotrauma.Networking;
using HarmonyLib;

namespace NonHumanRaces.Patches;

[HarmonyPatch(typeof(GameClient), nameof(GameClient.WriteCharacterInfo))]
[HarmonyPatchCategory(NHRPlugin.NetworkingPatches)]
internal static class GameClientWriteCharacterInfoPatch {
    public static void Postfix(GameClient __instance, ref IWriteMessage msg) {
        msg.WriteIdentifier(__instance.CharacterInfo.SpeciesName);
    }
}