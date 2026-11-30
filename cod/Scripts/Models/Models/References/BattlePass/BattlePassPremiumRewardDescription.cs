using System;
using System.Runtime.CompilerServices;
using Framework.Replication.EnumItem;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using References.Attributes;

namespace Models.References.BattlePass
{
	[BinarySerializable]
	public class BattlePassPremiumRewardDescription
	{
		[CompilerGenerated]
		private readonly int _003CPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoinsPrice_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CCryptoCoins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterBodyDescription> _003CBodySkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFBodyDescription> _003CFBodySkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterBagDescription> _003CBagSkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterMaskDescription> _003CMaskSkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterKeychainDescription> _003CKeychainSkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponSkinDescription> _003CWeaponSkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<EmotionDescription> _003CEmotionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarDescription> _003CCarFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterDescription> _003CHelicopterFunc_003Ek__BackingField;

		public int Price
		{
			[CompilerGenerated]
			get
			{
				return _003CPrice_003Ek__BackingField;
			}
		}

		public int CryptoCoinsPrice
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoinsPrice_003Ek__BackingField;
			}
		}

		public int CryptoCoins
		{
			[CompilerGenerated]
			get
			{
				return _003CCryptoCoins_003Ek__BackingField;
			}
		}

		public bool IsCryptoCoins
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterBodyDescription> BodySkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBodySkinFunc_003Ek__BackingField;
			}
		}

		public CharacterBodyDescription BodySkin
		{
			get
			{
				return null;
			}
		}

		public bool IsBodySkin
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterFBodyDescription> FBodySkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CFBodySkinFunc_003Ek__BackingField;
			}
		}

		public CharacterFBodyDescription FBodySkin
		{
			get
			{
				return null;
			}
		}

		public bool IsFBodySkin
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterBagDescription> BagSkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBagSkinFunc_003Ek__BackingField;
			}
		}

		public CharacterBagDescription BagSkin
		{
			get
			{
				return null;
			}
		}

		public bool IsBagSkin
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterMaskDescription> MaskSkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CMaskSkinFunc_003Ek__BackingField;
			}
		}

		public CharacterMaskDescription MaskSkin
		{
			get
			{
				return null;
			}
		}

		public bool IsMaskSkin
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterKeychainDescription> KeychainSkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CKeychainSkinFunc_003Ek__BackingField;
			}
		}

		public CharacterKeychainDescription KeychainSkin
		{
			get
			{
				return null;
			}
		}

		public bool IsKeychainSkin
		{
			get
			{
				return false;
			}
		}

		public Func<WeaponSkinDescription> WeaponSkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkinFunc_003Ek__BackingField;
			}
		}

		public WeaponSkinDescription WeaponSkin
		{
			get
			{
				return null;
			}
		}

		public bool IsWeaponSkin
		{
			get
			{
				return false;
			}
		}

		public Func<EmotionDescription> EmotionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionFunc_003Ek__BackingField;
			}
		}

		public EmotionDescription Emotion
		{
			get
			{
				return null;
			}
		}

		public bool IsEmotion
		{
			get
			{
				return false;
			}
		}

		public Func<CarDescription> CarFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCarFunc_003Ek__BackingField;
			}
		}

		public CarDescription Car
		{
			get
			{
				return null;
			}
		}

		public bool IsCar
		{
			get
			{
				return false;
			}
		}

		public Func<HelicopterDescription> HelicopterFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterFunc_003Ek__BackingField;
			}
		}

		public HelicopterDescription Helicopter
		{
			get
			{
				return null;
			}
		}

		public bool IsHelicopter
		{
			get
			{
				return false;
			}
		}

		public BattlePassPremiumRewardDescription(int price, int cryptoCoinsPrice, int cryptoCoins, Func<CharacterBodyDescription> bodySkinFunc, Func<CharacterFBodyDescription> fBodySkinFunc, Func<CharacterBagDescription> bagSkinFunc, Func<CharacterMaskDescription> maskSkinFunc, Func<CharacterKeychainDescription> keychainSkinFunc, Func<WeaponSkinDescription> weaponSkinFunc, Func<EmotionDescription> emotionFunc, Func<CarDescription> carFunc, Func<HelicopterDescription> helicopterFunc)
		{
		}

		public IEnumItem GetSkin()
		{
			return null;
		}

		public IEnumItem GetSkin(CharacterSexDescription sex)
		{
			return null;
		}

		public bool ContainsSkin(IEnumItem skin)
		{
			return false;
		}

		private static BattlePassPremiumRewardDescription New(int price, int cryptoCoinsPrice, int cryptoCoins, CharacterBodyDescription bodySkin, CharacterFBodyDescription fBodySkin, CharacterBagDescription bagSkin, CharacterMaskDescription maskSkin, CharacterKeychainDescription keychainSkin, WeaponSkinDescription weaponSkin, EmotionDescription emotion, CarDescription car, HelicopterDescription helicopter)
		{
			return null;
		}

		public static BattlePassPremiumRewardDescription Free<TItem>(TItem item)
		{
			return null;
		}

		public static BattlePassPremiumRewardDescription Free(CharacterBodyDescription bodySkin, CharacterFBodyDescription fBodySkin)
		{
			return null;
		}

		public static BattlePassPremiumRewardDescription Paid(int price, int cryptoCoinsPrice, CharacterBodyDescription bodySkin, CharacterFBodyDescription fBodySkin)
		{
			return null;
		}

		public static BattlePassPremiumRewardDescription Paid<TItem>(int price, int cryptoCoinsPrice, TItem item)
		{
			return null;
		}
	}
}
