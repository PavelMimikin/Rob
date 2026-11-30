using System.Collections.Generic;
using Framework.Replication.EnumItem;
using Models.Models.OwnedItemsModel;
using Models.References.Achievement;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Models.Models.Achievement
{
	public class AchievementAwardsModel
	{
		private readonly IOwnedItemsModel<CarDescription> _cars;

		private readonly IOwnedItemsModel<HelicopterDescription> _helicopters;

		private readonly IOwnedItemsModel<WeaponSkinDescription> _weaponSkins;

		private readonly IOwnedItemsModel<EmotionDescription> _emotions;

		private readonly IOwnedItemsModel<CharacterBodyDescription> _bodySkins;

		private readonly IOwnedItemsModel<CharacterFBodyDescription> _fBodySkins;

		private readonly IOwnedItemsModel<CharacterBagDescription> _bagSkins;

		private readonly IOwnedItemsModel<CharacterMaskDescription> _maskSkins;

		private readonly IOwnedItemsModel<CharacterKeychainDescription> _keychains;

		public AchievementAwardsModel(IOwnedItemsModel<CarDescription> cars, IOwnedItemsModel<HelicopterDescription> helicopters, IOwnedItemsModel<WeaponSkinDescription> weaponSkins, IOwnedItemsModel<EmotionDescription> emotions, IOwnedItemsModel<CharacterBodyDescription> bodySkins, IOwnedItemsModel<CharacterFBodyDescription> fBodySkins, IOwnedItemsModel<CharacterBagDescription> bagSkins, IOwnedItemsModel<CharacterMaskDescription> maskSkins, IOwnedItemsModel<CharacterKeychainDescription> keychains)
		{
		}

		public List<IEnumItem> Award(AchievementDescription achievement)
		{
			return null;
		}

		private void AwardCollection<T>(IReadOnlyList<T> items, IOwnedItemsModel<T> ownedItemsModel, List<IEnumItem> grantedSkins) where T : IEnumItem
		{
		}
	}
}
