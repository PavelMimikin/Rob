using Models.Models.OwnedItemsModel;
using Models.Models.Tattoos;
using Models.References.Character.Customizer;

namespace Models.Models.CustomizationModel
{
	public static class CustomizationRules
	{
		public static bool Validate(CustomizationInfo oldInfo, CustomizationInfo newInfo, IOwnedItemsModel<CharacterBodyDescription> ownedCharacterBodiesSkins, IOwnedItemsModel<CharacterFBodyDescription> ownedCharacterFBodiesSkins, IOwnedItemsModel<CharacterBagDescription> ownedCharacterBagsSkins, IOwnedItemsModel<CharacterMaskDescription> ownedCharacterMasksSkins, IOwnedItemsModel<CharacterKeychainDescription> ownedCharacterKeychainsSkins, TattoosModel tattoos)
		{
			return false;
		}

		private static bool CanInteractWithSkin(bool isHidden)
		{
			return false;
		}
	}
}
