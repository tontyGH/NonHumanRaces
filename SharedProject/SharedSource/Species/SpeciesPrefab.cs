using Barotrauma;
using Barotrauma.Plugins;

namespace NonHumanRaces;

public sealed class SpeciesPrefab : Barotrauma.Prefab {
    public static readonly PrefabCollection<SpeciesPrefab> Prefabs = [];

    public SpeciesPrefab(ContentFile file, ContentXElement element) : base(file, element.GetAttributeIdentifier("identifier", Identifier.Empty)) {
        foreach(var configElement in element.Elements()) {
            Identifier identifier = configElement.NameAsIdentifier();
            if(ISpeciesConfig.Configs.TryGetValue(identifier, out var speciesConfig)) {
                speciesConfig.ApplyConfig(this, configElement);
                if(speciesConfig.Deprecated) {
                    string? reason = speciesConfig.DeprecatedReason;
                    NHRPlugin.Logger.Warn($"{identifier} is marked as obsolete", reason is not null ? $"\"{reason}\"" : "");
                }
                continue;
            }
            NHRPlugin.Logger.Log($"Missing config handler for element {identifier}");
        }
    }

    public override void Dispose() { }
}