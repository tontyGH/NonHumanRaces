using Barotrauma;
using FlexibleAppearanceMenu;
namespace NonHumanRaces;

public partial class NHRPlugin {
    public partial void InitProjectSpecific() {
        var bundle = MenuSettings.AddBundle("NonHumanRaces");
        bundle.AddListSetting(
            "Species".ToIdentifier(),
            -100, // this should be pretty early on 
            SpeciesPrefab.DisplaySpecies,
            isSelected: (prefab, info, instance, _) => info.SpeciesName == prefab.Identifier,
            onSelected: (prefab, info, instance, _) => {
                // Singleplayer needs special handling to work
                if(Screen.Selected is MainMenuScreen mainMenu) {
                    // TODO
                    return false;
                }
                // We can assume we're on a server then
                GameMain.Client.CharacterInfo = new CharacterInfo(prefab.Identifier); 
                return true;
            },
            getSprite: GetSpriteFromPrefab
        );
    }

    public partial void DisposeProjectSpecific() {
        
    }

    Sprite GetSpriteFromPrefab(SpeciesPrefab prefab) {
        var infoPrefab = prefab.CharacterInfo;
        var displayHead = infoPrefab.Heads.First();

        var ragParams = prefab.RagdollParams;
        var headElement = prefab.RagdollParams.MainElement.Elements()
            .FirstOrDefault((element) => element.GetAttributeIdentifier("type", Identifier.Empty) == "head".ToIdentifier())
            ?? throw new InvalidOperationException("Species has no head element on their ragdoll?");

        var headSpriteElement = headElement.GetChildElement("sprite") ?? headElement.GetChildElement("deformablesprite") ?? throw new InvalidOperationException("Head ragdoll element has no sprite");
        var spritePathWithTags = headSpriteElement.GetAttributeContentPath("texture") ?? throw new InvalidOperationException("Head sprite element has no texture");
        var spritePath = infoPrefab.ReplaceVars(spritePathWithTags.FullPath, displayHead);

        return new Sprite(headSpriteElement, "", spritePath);
    }
}