using System;
using Framework.Replication.EnumItem;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using References.Attributes;

namespace Models.References.BattlePass;

[BinarySerializable]
public class BattlePassPremiumRewardDescription
{
	public int Price { get; }

	public int CryptoCoinsPrice { get; }

	public int CryptoCoins { get; }

	public bool IsCryptoCoins => false;

	public Func<CharacterBodyDescription> BodySkinFunc { get; }

	public CharacterBodyDescription BodySkin => null;

	public bool IsBodySkin => false;

	public Func<CharacterFBodyDescription> FBodySkinFunc { get; }

	public CharacterFBodyDescription FBodySkin => null;

	public bool IsFBodySkin => false;

	public Func<CharacterBagDescription> BagSkinFunc { get; }

	public CharacterBagDescription BagSkin => null;

	public bool IsBagSkin => false;

	public Func<CharacterMaskDescription> MaskSkinFunc { get; }

	public CharacterMaskDescription MaskSkin => null;

	public bool IsMaskSkin => false;

	public Func<CharacterKeychainDescription> KeychainSkinFunc { get; }

	public CharacterKeychainDescription KeychainSkin => null;

	public bool IsKeychainSkin => false;

	public Func<WeaponSkinDescription> WeaponSkinFunc { get; }

	public WeaponSkinDescription WeaponSkin => null;

	public bool IsWeaponSkin => false;

	public Func<EmotionDescription> EmotionFunc { get; }

	public EmotionDescription Emotion => null;

	public bool IsEmotion => false;

	public Func<CarDescription> CarFunc { get; }

	public CarDescription Car => null;

	public bool IsCar => false;

	public Func<HelicopterDescription> HelicopterFunc { get; }

	public HelicopterDescription Helicopter => null;

	public bool IsHelicopter => false;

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
