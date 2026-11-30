using Models.Models.Coins;
using Models.Models.OwnedItemsModel;
using Models.References.BattlePass;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Models.Models.BattlePass
{
	public class BattlePassAwardsModel
	{
		private readonly IOwnedItemsModel<CharacterBodyDescription> _bodySkins;

		private readonly IOwnedItemsModel<CharacterFBodyDescription> _fBodySkins;

		private readonly IOwnedItemsModel<CharacterBagDescription> _bagSkins;

		private readonly IOwnedItemsModel<CharacterMaskDescription> _maskSkins;

		private readonly IOwnedItemsModel<CharacterKeychainDescription> _keychainSkins;

		private readonly IOwnedItemsModel<WeaponSkinDescription> _weaponSkins;

		private readonly IOwnedItemsModel<EmotionDescription> _emotions;

		private readonly IOwnedItemsModel<CarDescription> _cars;

		private readonly IOwnedItemsModel<HelicopterDescription> _helicopters;

		private readonly CoinsModel _cryptoCoins;

		public BattlePassAwardsModel(IOwnedItemsModel<CharacterBodyDescription> bodySkins, IOwnedItemsModel<CharacterFBodyDescription> fBodySkins, IOwnedItemsModel<CharacterBagDescription> bagSkins, IOwnedItemsModel<CharacterMaskDescription> maskSkins, IOwnedItemsModel<CharacterKeychainDescription> keychainSkins, IOwnedItemsModel<WeaponSkinDescription> weaponSkins, IOwnedItemsModel<EmotionDescription> emotions, IOwnedItemsModel<CarDescription> cars, IOwnedItemsModel<HelicopterDescription> helicopters, CoinsModel cryptoCoins)
		{
		}

		public void Award(BattlePassPremiumRewardDescription reward)
		{
		}

		private void AwardBodySkins(BattlePassPremiumRewardDescription reward)
		{
		}

		public bool IsRewardSkinsOwned(BattlePassPremiumRewardDescription reward)
		{
			return false;
		}

		private bool IsBodySkinsOwned(BattlePassPremiumRewardDescription reward)
		{
			return false;
		}
	}
}
