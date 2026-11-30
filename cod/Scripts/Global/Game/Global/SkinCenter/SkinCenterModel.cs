using System.Runtime.CompilerServices;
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

namespace Game.Global.SkinCenter
{
	public class SkinCenterModel
	{
		[CompilerGenerated]
		private readonly ICustomizationModel _003CCustomization_003Ek__BackingField;

		[CompilerGenerated]
		private readonly EmotionSlotsModel _003CEmotionSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly WeaponSkinsModel _003CWeaponSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly PlayerVehiclesModel _003CVehicle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TattoosModel _003CTattoo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterBodyDescription> _003COwnedBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterFBodyDescription> _003COwnedFBodies_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterBagDescription> _003COwnedBags_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterMaskDescription> _003COwnedMasks_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<CharacterKeychainDescription> _003COwnedKeychains_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<EmotionDescription> _003COwnedEmotions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IOwnedItemsModel<WeaponSkinDescription> _003COwnedWeapons_003Ek__BackingField;

		public ICustomizationModel Customization
		{
			[CompilerGenerated]
			get
			{
				return _003CCustomization_003Ek__BackingField;
			}
		}

		public EmotionSlotsModel EmotionSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionSlots_003Ek__BackingField;
			}
		}

		public WeaponSkinsModel WeaponSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkins_003Ek__BackingField;
			}
		}

		public PlayerVehiclesModel Vehicle
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicle_003Ek__BackingField;
			}
		}

		public TattoosModel Tattoo
		{
			[CompilerGenerated]
			get
			{
				return _003CTattoo_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterBodyDescription> OwnedBodies
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedBodies_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterFBodyDescription> OwnedFBodies
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedFBodies_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterBagDescription> OwnedBags
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedBags_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterMaskDescription> OwnedMasks
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedMasks_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<CharacterKeychainDescription> OwnedKeychains
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedKeychains_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<EmotionDescription> OwnedEmotions
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedEmotions_003Ek__BackingField;
			}
		}

		public IOwnedItemsModel<WeaponSkinDescription> OwnedWeapons
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedWeapons_003Ek__BackingField;
			}
		}

		public SkinCenterModel(CustomizationData customization, OwnedCharacterSkinsData ownedCharacterSkins, EmotionsData emotions, WeaponSkinsData weaponSkins, PlayerVehiclesData vehicles, TattoosData tattoosData)
		{
		}

		public SkinCenterModel(ICustomizationModel customization, EmotionSlotsModel emotions, WeaponSkinsModel weaponSkins, PlayerVehiclesModel vehicles, TattoosModel tattoo, IOwnedItemsModel<CharacterBodyDescription> ownedBodies, IOwnedItemsModel<CharacterFBodyDescription> ownedFBodies, IOwnedItemsModel<CharacterBagDescription> ownedBags, IOwnedItemsModel<CharacterMaskDescription> ownedMasks, IOwnedItemsModel<CharacterKeychainDescription> ownedKeychains, IOwnedItemsModel<EmotionDescription> ownedEmotions, IOwnedItemsModel<WeaponSkinDescription> ownedWeapons)
		{
		}
	}
}
