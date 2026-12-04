using System.Reflection;
using System.Reflection.Emit;
using Barotrauma;
using Barotrauma.Networking;
using HarmonyLib;

namespace NonHumanRaces.Patches;

[HarmonyPatch(typeof(GameServer), nameof(GameServer.UpdateCharacterInfo))]
[HarmonyPatchCategory(NHRPlugin.NetworkingPatches)]
internal static class GameServerUpdateCharacterInfoPatch {
    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator) {
        var codes = new List<CodeInstruction>(instructions);
        LocalBuilder speciesName = generator.DeclareLocal(typeof(Identifier));

        #region Reading SpeciesName

        int readIndex = codes.FindIndex(ci =>
            ci.opcode == OpCodes.Call &&
            ci.operand is MethodInfo method &&
            method.Name == nameof(INetSerializableStruct.Read) &&
            method.IsGenericMethod &&
            method.GetGenericArguments()[0] == typeof(NetCharacterInfo)
        );
        if(readIndex < 0) {
            throw new InvalidOperationException($"{nameof(GameServerUpdateCharacterInfoPatch)} could not find netinfo read call");
        }
        codes.InsertRange(readIndex + 2, [
            CodeInstruction.LoadArgument(1),

            new CodeInstruction(OpCodes.Callvirt,
                AccessTools.Method(typeof(IReadMessage), nameof(IReadMessage.ReadIdentifier))
            ),

            CodeInstruction.StoreLocal(speciesName.LocalIndex)
        ]);

        #endregion

        #region Overriding HumanSpeciesName

        int speciesIndex = codes.FindIndex(ci =>
            ci.opcode == OpCodes.Ldsfld &&
            ci.operand is FieldInfo field &&
            field.Name == nameof(CharacterPrefab.HumanSpeciesName)
        );
        if(speciesIndex < 0) {
            throw new InvalidOperationException($"{nameof(GameServerUpdateCharacterInfoPatch)} could not find {nameof(CharacterPrefab.HumanSpeciesName)} loadfield");
        }
        codes[speciesIndex].opcode = OpCodes.Ldloc;
        codes[speciesIndex].operand = speciesName;

        #endregion

        return codes;
    }

    static void DoThing(IReadMessage message) {
        Identifier speciesName = "".ToIdentifier();

        speciesName = message.ReadIdentifier();
    }
}