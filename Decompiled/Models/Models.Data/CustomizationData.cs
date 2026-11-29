using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Models.Data;

public class CustomizationData : CompositeData
{
	public IPrimitiveData<CharacterSexDescription> Sex { get; }

	public IPrimitiveData<CharacterBeardDescription> Beard { get; }

	public IPrimitiveData<CharacterBodyDescription> Body { get; }

	public IPrimitiveData<CharacterHairDescription> Hair { get; }

	public IPrimitiveData<CharacterHeadDescription> Head { get; }

	public IPrimitiveData<CharacterHairColorDescription> HairColor { get; }

	public IPrimitiveData<CharacterHairColorDescription> HairExtraColor { get; }

	public IPrimitiveData<CharacterHairColorDescription> EyebrowsColor { get; }

	public IPrimitiveData<CharacterHairColorDescription> BeardColor { get; }

	public IPrimitiveData<CharacterHairColorDescription> BeardExtraColor { get; }

	public IPrimitiveData<CharacterSkinColorDescription> SkinColor { get; }

	public IPrimitiveData<CharacterBagDescription> Bag { get; }

	public IPrimitiveData<CharacterMaskDescription> Mask { get; }

	public IPrimitiveData<CharacterEyeColorDescription> EyeColor { get; }

	public IPrimitiveData<CharacterMarkDescription> Mark { get; }

	public IPrimitiveData<CharacterKeychainDescription> Keychain { get; }

	public IPrimitiveData<TattooDescription> Tattoo { get; }

	public IPrimitiveData<int> TattooGrade { get; }

	public IPrimitiveData<CharacterFBodyDescription> FBody { get; }

	public IPrimitiveData<CharacterFHairDescription> FHair { get; }

	public IPrimitiveData<CharacterFHeadDescription> FHead { get; }

	public IPrimitiveData<CharacterHairColorDescription> FHairColor { get; }

	public IPrimitiveData<CharacterHairColorDescription> FHairExtraColor { get; }

	public IPrimitiveData<CharacterHairColorDescription> FEyebrowsColor { get; }

	public IPrimitiveData<CharacterSkinColorDescription> FSkinColor { get; }

	public IPrimitiveData<CharacterBagDescription> FBag { get; }

	public IPrimitiveData<CharacterMaskDescription> FMask { get; }

	public IPrimitiveData<CharacterEyeColorDescription> FEyeColor { get; }

	public IPrimitiveData<CharacterFMakeupDescription> FMakeup { get; }

	public IPrimitiveData<CharacterFMakeupEyeColorDescription> FMakeupEyeColor { get; }

	public IPrimitiveData<CharacterFMakeupLipColorDescription> FMakeupLipColor { get; }

	public IPrimitiveData<CharacterFMarkDescription> FMark { get; }

	public IPrimitiveData<CharacterKeychainDescription> FKeychain { get; }

	public IPrimitiveData<TattooDescription> FTattoo { get; }

	public IPrimitiveData<int> FTattooGrade { get; }

	public IPrimitiveData<bool> IsShowMaskEnabled { get; }
}
