using Barotrauma;
using Barotrauma.Plugins;
using NonHumanRaces.Configuration;
using NonHumanRaces.Patches;

namespace NonHumanRaces;

public sealed class SpeciesPrefab : Prefab {
    internal static readonly DebugLogger Logger = DebugLogger.Get("Prefabs");
    public static readonly List<SpeciesPrefab> DisplaySpecies = [];
    public static readonly PrefabCollection<SpeciesPrefab> Prefabs;

    public static SpeciesPrefab DefaultSpeciesPrefab => Prefabs[CharacterPrefab.HumanSpeciesName];
    public static Identifier DefaultSpeciesName => DefaultSpeciesPrefab.Identifier;
    public static CharacterPrefab DefaultSpeciesCharacter => DefaultSpeciesPrefab.Character; 

    static SpeciesPrefab() {
        Prefabs = new(
            onAdd: (prefab, isOverride) => {if(!isOverride) {DisplaySpecies.Add(prefab);}},
            onRemove: (prefab) => DisplaySpecies.Remove(prefab),
            onAddOverrideFile: null,
            onRemoveOverrideFile: null,
            onSort: () => {
                DisplaySpecies.Sort((a, b) => {
                    if(a == DefaultSpeciesPrefab) {
                        return -1;
                    }
                    if(b == DefaultSpeciesPrefab) {
                        return 1;
                    }
                    return a.Identifier.CompareTo(b);
                });
            }
        );
    }

    public CharacterPrefab Character { get; private set; }
    public RagdollParams RagdollParams { get; private set; }
    public readonly bool IsHuman = true;
    public CharacterInfoPrefab CharacterInfo => Character.CharacterInfoPrefab;

    public SpeciesPrefab(ContentFile file, ContentXElement element) : base(file, element.GetAttributeIdentifier("identifier", Identifier.Empty)) {
        Character = CharacterPrefab.FindBySpeciesName(Identifier) ?? throw new ArgumentException("Could not find species " + Identifier);
        if(Character.ConfigElement.GetAttributeBool("Humanoid", true)) {
            RagdollParams = RagdollParams.GetDefaultRagdollParams<HumanRagdollParams>(Identifier, Character.ConfigElement, Character.ConfigElement.ContentPackage);
        }
        else {
            RagdollParams = RagdollParams.GetDefaultRagdollParams<FishRagdollParams>(Identifier, Character.ConfigElement, Character.ConfigElement.ContentPackage);
        }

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
            Logger.Warn($"Missing config handler for element {identifier}");
        }

        AfflictionPrefabTargetSpeciesPatch.InjectIdentifier(Identifier);
    }

    public override void Dispose() {
        Character = null!;
        RagdollParams = null!;
    }

    /// <summary>
    /// If the given identifier has been registered.
    /// Does not necessarily mean that they are human.
    /// </summary>
    public static bool IsIdentifierRegistered(Identifier speciesName) {
        return Prefabs.ContainsKey(speciesName);
    }

    public static bool IsIdentifierHuman(Identifier speciesName) {
        return Prefabs.TryGet(speciesName, out var prefab) && prefab.IsHuman;
    }
}