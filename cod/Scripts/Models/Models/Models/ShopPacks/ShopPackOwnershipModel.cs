using System.Runtime.CompilerServices;
using Models.Models.Coins;
using Models.Models.OwnedItemsModel;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.ShopPack;
using Models.References.Weapon;

namespace Models.Models.ShopPacks
{
	public class ShopPackOwnershipModel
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

		[CompilerGenerated]
		private readonly CoinsModel _003CCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<ShopPackDescription> _003CPurchasedPacks_003Ek__BackingField;

		public CoinsModel CryptoCoins
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoins_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<ShopPackDescription> PurchasedPacks
		{
			[CompilerGenerated]
			get
			{
				return _003CPurchasedPacks_003Ek__BackingField;
			}
		}

		public ShopPackOwnershipModel(IOwnedItemsModel<CharacterBodyDescription> bodySkins, IOwnedItemsModel<CharacterFBodyDescription> fBodySkins, IOwnedItemsModel<CharacterBagDescription> bagSkins, IOwnedItemsModel<CharacterMaskDescription> maskSkins, IOwnedItemsModel<CharacterKeychainDescription> keychainSkins, IOwnedItemsModel<WeaponSkinDescription> weaponSkins, IOwnedItemsModel<EmotionDescription> emotions, IOwnedItemsModel<CarDescription> cars, IOwnedItemsModel<HelicopterDescription> helicopters, CoinsModel cryptoCoins, IOwnedItemsModel<ShopPackDescription> purchasedPacks)
		{
		}

		public bool Contains(ShopPackItemDescription item)
		{
			return false;
		}

		public void Add(ShopPackItemDescription item)
		{
		}
	}
}
