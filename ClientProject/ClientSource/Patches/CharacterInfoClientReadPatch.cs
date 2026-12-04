using Barotrauma;
using Barotrauma.Networking;
using HarmonyLib;
using HarmonyLib.Tools;

namespace NonHumanRaces.Patches;

[HarmonyPatch(typeof(CharacterInfo), nameof(CharacterInfo.ClientRead))]
[HarmonyPatchCategory(NHRPlugin.NetworkingPatches)]
internal static class CharacterInfoClientReadPatch {
    public static void Prefix(ref Identifier speciesName, ref IReadMessage inc) {
        speciesName = inc.ReadIdentifier();
    }
}