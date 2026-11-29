using Models.Data;
using Models.Data.Vehicle;
using Models.Models.CustomizationModel;
using Models.Models.EmotionSlots;
using Models.Models.OwnedItemsModel;
using Models.Models.PlayerVehicles;
using Models.Models.Tattoos;
using Models.Models.WeaponSkins;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Weapon;

namespace Game.Global.SkinCenter;

public class SkinCenterModel
{
	public ICustomizationModel Customization { get; }

	public EmotionSlotsModel EmotionSlots { get; }

	public WeaponSkinsModel WeaponSkins { get; }

	public PlayerVehiclesModel Vehicle { get; }

	public TattoosModel Tattoo { get; }

	public IOwnedItemsModel<CharacterBodyDescription> OwnedBodies { get; }

	public IOwnedItemsModel<CharacterFBodyDescription> OwnedFBodies { get; }

	public IOwnedItemsModel<CharacterBagDescription> OwnedBags { get; }

	public IOwnedItemsModel<CharacterMaskDescription> OwnedMasks { get; }

	public IOwnedItemsModel<CharacterKeychainDescription> OwnedKeychains { get; }

	public IOwnedItemsModel<EmotionDescription> OwnedEmotions { get; }

	public IOwnedItemsModel<WeaponSkinDescription> OwnedWeapons { get; }

	public SkinCenterModel(CustomizationData customization, OwnedCharacterSkinsData ownedCharacterSkins, EmotionsData emotions, WeaponSkinsData weaponSkins, PlayerVehiclesData vehicles, TattoosData tattoosData)
	{
	}

	public SkinCenterModel(ICustomizationModel customization, EmotionSlotsModel emotions, WeaponSkinsModel weaponSkins, PlayerVehiclesModel vehicles, TattoosModel tattoo, IOwnedItemsModel<CharacterBodyDescription> ownedBodies, IOwnedItemsModel<CharacterFBodyDescription> ownedFBodies, IOwnedItemsModel<CharacterBagDescription> ownedBags, IOwnedItemsModel<CharacterMaskDescription> ownedMasks, IOwnedItemsModel<CharacterKeychainDescription> ownedKeychains, IOwnedItemsModel<EmotionDescription> ownedEmotions, IOwnedItemsModel<WeaponSkinDescription> ownedWeapons)
	{
	}
}
