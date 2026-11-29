using System;
using Framework.Replication.EnumItem;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using References.Attributes;

namespace Models.References.ShopPack;

[BinarySerializable]
public class ShopPackItemDescription
{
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

	public int CompensationCryptoCoins => 0;

	public bool IsRepeatable => false;

	public ShopPackItemDescription(int cryptoCoins, Func<CharacterBodyDescription> bodySkinFunc, Func<CharacterFBodyDescription> fBodySkinFunc, Func<CharacterBagDescription> bagSkinFunc, Func<CharacterMaskDescription> maskSkinFunc, Func<CharacterKeychainDescription> keychainSkinFunc, Func<WeaponSkinDescription> weaponSkinFunc, Func<EmotionDescription> emotionFunc, Func<CarDescription> carFunc, Func<HelicopterDescription> helicopterFunc)
	{
	}

	public IEnumItem GetSkin()
	{
		return null;
	}

	public static ShopPackItemDescription New<TItem>(TItem item)
	{
		return null;
	}
}
