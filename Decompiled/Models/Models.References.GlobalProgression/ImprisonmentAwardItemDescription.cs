using System;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using References.Attributes;

namespace Models.References.GlobalProgression;

[BinarySerializable]
public class ImprisonmentAwardItemDescription
{
	public int TattooGrade { get; }

	public bool IsTattoo => false;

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

	public ImprisonmentAwardItemDescription(int tattooGrade = -1, Func<CharacterBodyDescription> bodySkinFunc = null, Func<CharacterFBodyDescription> fBodySkinFunc = null, Func<CharacterBagDescription> bagSkinFunc = null, Func<CharacterMaskDescription> maskSkinFunc = null, Func<CharacterKeychainDescription> keychainSkinFunc = null, Func<WeaponSkinDescription> weaponSkinFunc = null, Func<EmotionDescription> emotionFunc = null, Func<CarDescription> carFunc = null, Func<HelicopterDescription> helicopterFunc = null)
	{
	}

	public static ImprisonmentAwardItemDescription New<TSkin>(TSkin skin)
	{
		return null;
	}
}
