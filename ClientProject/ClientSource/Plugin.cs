using System.Reflection;
using Barotrauma;
using Microsoft.Xna.Framework;
using AppearanceMenu = Barotrauma.CharacterInfo.AppearanceCustomizationMenu;
using FlexibleAppearanceMenu;
using Barotrauma.Networking;
using FlexibleAppearanceMenu.Settings;
namespace NonHumanRaces;

public partial class NHRPlugin {
    private static FieldInfo appearanceMenuCharInfoField = 
        typeof(AppearanceMenu).GetField(nameof(AppearanceMenu.CharacterInfo), BindingFlags.Instance | BindingFlags.Public)!;

    public SettingsBundle bundle = null!;

    public partial void InitProjectSpecific() {
        bundle = MenuSettings.AddBundle("NonHumanRaces");
        bundle.AddListSetting(
            "Species".ToIdentifier(),
            -100, // this should be pretty early on 
            SpeciesPrefab.DisplaySpecies,
            isSelected: (prefab, info, instance, _) => info.SpeciesName == prefab.Identifier,
            onSelected: (prefab, info, instance, _) => {
                var name = GameMain.IsMultiplayer ? GameMain.Client.Name : "";
                var newInfo = new CharacterInfo(prefab.Identifier, name: name, jobOrJobPrefab: info.Job);
                ReplaceInfoOfMenu(newInfo, instance);
                return true;
            },
            getSprite: GetSpriteFromPrefab
        );
    }

    public partial void DisposeProjectSpecific() {
        bundle.Dispose();
        bundle = null!;
        // FIXME: this is a hardref source for FAM, not sure how to rectify this
        if(Screen.Selected is MainMenuScreen mainMenu && mainMenu.campaignSetupUI is not null) {
            mainMenu.CreateCampaignSetupUI();
        } 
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

    static void ReplaceInfoOfMenu(CharacterInfo info, AppearanceMenu instance) { 
        appearanceMenuCharInfoField.SetValue(instance, info);
        if(Screen.Selected is MainMenuScreen) {
            var parent = instance.parentComponent;
            var charLayout = (GUILayoutGroup)parent.Parent;

            var icon = charLayout.GetChild<GUICustomComponent>();
            var iconIndex = charLayout.GetChildIndex(icon);
            charLayout.RemoveChild(icon);

            info.CreateIcon(new(new Vector2(1f, 0.275f), charLayout.RectTransform));
            charLayout.GetChild<GUICustomComponent>().RectTransform.RepositionChildInHierarchy(iconIndex);

            var name = charLayout.GetChild<GUITextBox>();
            var nameIndex = charLayout.GetChildIndex(name);
            charLayout.RemoveChild(name);

            GUITextBox newName = new(new(new Vector2(1.0f, 0.1f), charLayout.RectTransform))
            {
                OverflowClip = true,
                MaxTextLength = Client.MaxNameLength,
                Text = info.Name,
                UserData = "random",  
            };
            newName.RectTransform.RepositionChildInHierarchy(nameIndex);

            newName.OnDeselected += (sender, key) => {
                if(string.IsNullOrWhiteSpace(sender.Text)) {
                    info.Name = info.GetRandomName(Rand.RandSync.Unsynced);
                    sender.UserData = "random";
                }
                else {
                    info.Rename(sender.Text);
                    sender.UserData = "user";
                }

                sender.Text = info.Name;
            };
            newName.OnEnterPressed += (sender, text) => {
                sender.Deselect();
                return false;
            };

            instance.OnHeadSwitch = menu => {
                if(newName.UserData is "random") {
                    info.Name = info.GetRandomName(Rand.RandSync.Unsynced);
                    newName.Text = info.Name;
                    newName.UserData = "random";
                }

                SinglePlayerCampaignSetupUI.StealRandomizeButton(menu, charLayout.GetChild<GUIFrame>());
            };
            instance.RecreateFrameContents();
            charLayout.ForceLayoutRecalculation();
        }
        else {
            GameMain.Client.CharacterInfo = info;
            if(Screen.Selected is NetLobbyScreen netLobbyScreen) {
                netLobbyScreen.UpdatePlayerFrame(GameMain.Client.CharacterInfo, netLobbyScreen.CharacterNameBox.Enabled);
            }
        }
    }
}