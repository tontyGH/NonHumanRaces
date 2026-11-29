using Barotrauma;
using Barotrauma.Plugins;

namespace NonHumanRaces;

public sealed class SpeciesPrefab : Barotrauma.Prefab {
    public static readonly PrefabCollection<SpeciesPrefab> Prefabs = [];

    internal static readonly DebugLogger Logger = DebugLogger.Get("Prefabs");

    public readonly CharacterPrefab Character;

    public SpeciesPrefab(ContentFile file, ContentXElement element) : base(file, element.GetAttributeIdentifier("identifier", Identifier.Empty)) {
        Character = CharacterPrefab.FindBySpeciesName(Identifier) ?? throw new ArgumentException("Could not find species " + Identifier);

        foreach(var configElement in element.Elements()) {
            Identifier identifier = configElement.NameAsIdentifier();
            if(ISpeciesConfig.Configs.TryGetValue(identifier, out var speciesConfig)) {
                speciesConfig.ApplyConfig(this, configElement);
                if(speciesConfig.Deprecated) {
                    string? reason = speciesConfig.DeprecatedReason;
                    Logger.Warn($"{identifier} is marked as obsolete", reason is not null ? $"\"{reason}\"" : "");
                }
                continue;
            }
            Logger.Log($"Missing config handler for element {identifier}");
        }
    }

    public override void Dispose() { }
}