using System;
using Models.References.Tattoo;
using References.Attributes;

namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CustomizationConfig
{
	public const int MaxVersionValue = 3;

	public Func<CharacterSexDescription> DefaultSexFunc { get; }

	public CharacterSexDescription DefaultSex => null;

	public Func<CharacterBeardDescription> DefaultBeardFunc { get; }

	public CharacterBeardDescription DefaultBeard => null;

	public Func<CharacterBodyDescription> DefaultBodyFunc { get; }

	public CharacterBodyDescription DefaultBody => null;

	public Func<CharacterHairDescription> DefaultHairFunc { get; }

	public CharacterHairDescription DefaultHair => null;

	public Func<CharacterHeadDescription> DefaultHeadFunc { get; }

	public CharacterHeadDescription DefaultHead => null;

	public Func<CharacterHairColorDescription> DefaultHairColorFunc { get; }

	public CharacterHairColorDescription DefaultHairColor => null;

	public Func<CharacterSkinColorDescription> DefaultSkinColorFunc { get; }

	public CharacterSkinColorDescription DefaultSkinColor => null;

	public Func<CharacterBagDescription> DefaultBagFunc { get; }

	public CharacterBagDescription DefaultBag => null;

	public Func<CharacterMaskDescription> DefaultMaskFunc { get; }

	public CharacterMaskDescription DefaultMask => null;

	public Func<CharacterEyeColorDescription> DefaultEyeColorFunc { get; }

	public CharacterEyeColorDescription DefaultEyeColor => null;

	public Func<CharacterMarkDescription> DefaultMarkFunc { get; }

	public CharacterMarkDescription DefaultMark => null;

	public Func<CharacterKeychainDescription> DefaultKeychainFunc { get; }

	public CharacterKeychainDescription DefaultKeychain => null;

	public Func<TattooDescription> DefaultTattooFunc { get; }

	public TattooDescription DefaultTattoo => null;

	public Func<CharacterFBodyDescription> DefaultFBodyFunc { get; }

	public CharacterFBodyDescription DefaultFBody => null;

	public Func<CharacterFHairDescription> DefaultFHairFunc { get; }

	public CharacterFHairDescription DefaultFHair => null;

	public Func<CharacterFHeadDescription> DefaultFHeadFunc { get; }

	public CharacterFHeadDescription DefaultFHead => null;

	public Func<CharacterHairColorDescription> DefaultFHairColorFunc { get; }

	public CharacterHairColorDescription DefaultFHairColor => null;

	public Func<CharacterSkinColorDescription> DefaultFSkinColorFunc { get; }

	public CharacterSkinColorDescription DefaultFSkinColor => null;

	public Func<CharacterBagDescription> DefaultFBagFunc { get; }

	public CharacterBagDescription DefaultFBag => null;

	public Func<CharacterEyeColorDescription> DefaultFEyeColorFunc { get; }

	public CharacterEyeColorDescription DefaultFEyeColor => null;

	public Func<CharacterFMakeupDescription> DefaultFMakeupFunc { get; }

	public CharacterFMakeupDescription DefaultFMakeup => null;

	public Func<CharacterFMakeupEyeColorDescription> DefaultFMakeupEyeColorFunc { get; }

	public CharacterFMakeupEyeColorDescription DefaultFMakeupEyeColor => null;

	public Func<CharacterFMakeupLipColorDescription> DefaultFMakeupLipColorFunc { get; }

	public CharacterFMakeupLipColorDescription DefaultFMakeupLipColor => null;

	public Func<CharacterFMarkDescription> DefaultFMarkFunc { get; }

	public CharacterFMarkDescription DefaultFMark => null;

	public Func<CharacterKeychainDescription> DefaultFKeychainFunc { get; }

	public CharacterKeychainDescription DefaultFKeychain => null;

	public Func<TattooDescription> DefaultFTattooFunc { get; }

	public TattooDescription DefaultFTattoo => null;

	public CustomizationConfig(Func<CharacterSexDescription> defaultSexFunc, Func<CharacterBeardDescription> defaultBeardFunc, Func<CharacterBodyDescription> defaultBodyFunc, Func<CharacterHairDescription> defaultHairFunc, Func<CharacterHeadDescription> defaultHeadFunc, Func<CharacterHairColorDescription> defaultHairColorFunc, Func<CharacterSkinColorDescription> defaultSkinColorFunc, Func<CharacterBagDescription> defaultBagFunc, Func<CharacterMaskDescription> defaultMaskFunc, Func<CharacterEyeColorDescription> defaultEyeColorFunc, Func<CharacterMarkDescription> defaultMarkFunc, Func<CharacterKeychainDescription> defaultKeychainFunc, Func<TattooDescription> defaultTattooFunc, Func<CharacterFBodyDescription> defaultFBodyFunc, Func<CharacterFHairDescription> defaultFHairFunc, Func<CharacterFHeadDescription> defaultFHeadFunc, Func<CharacterHairColorDescription> defaultFHairColorFunc, Func<CharacterSkinColorDescription> defaultFSkinColorFunc, Func<CharacterBagDescription> defaultFBagFunc, Func<CharacterEyeColorDescription> defaultFEyeColorFunc, Func<CharacterFMakeupDescription> defaultFMakeupFunc, Func<CharacterFMakeupEyeColorDescription> defaultFMakeupEyeColorFunc, Func<CharacterFMakeupLipColorDescription> defaultFMakeupLipColorFunc, Func<CharacterFMarkDescription> defaultFMarkFunc, Func<CharacterKeychainDescription> defaultFKeychainFunc, Func<TattooDescription> defaultFTattooFunc)
	{
	}
}
