using System.Collections.Immutable;
using Barotrauma;

namespace NonHumanRaces;

public sealed class SpeciesFile : GenericPrefabFile<SpeciesPrefab> {
    private static readonly HashSet<Identifier> GROUP_IDENTIFIERS = [
        "SpeciesGroup".ToIdentifier(), 
        "SpeciesBundle".ToIdentifier(),
        "SpeciesList".ToIdentifier(),
    ];

    public SpeciesFile(ContentPackage contentPackage, ContentPath path) : base(contentPackage, path) {}

    public override PrefabCollection<SpeciesPrefab> Prefabs => SpeciesPrefab.Prefabs;
    public override SpeciesPrefab CreatePrefab(ContentXElement element) => new(this, element);

    public override bool MatchesPlural(Identifier identifier) => GROUP_IDENTIFIERS.Contains(identifier);
    public override bool MatchesSingular(Identifier identifier) => identifier == "Species";
}