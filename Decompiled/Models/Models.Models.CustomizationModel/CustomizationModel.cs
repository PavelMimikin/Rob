using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.Tattoos;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Models.Models.CustomizationModel;

public class CustomizationModel : ICustomizationModel, ISexModel
{
	private readonly CustomizationData _customizationData;

	public CharacterSexDescription Sex => null;

	public CharacterBeardDescription Beard => null;

	public CharacterBodyDescription Body => null;

	public CharacterHairDescription Hair => null;

	public CharacterHeadDescription Head => null;

	public CharacterHairColorDescription HairColor => null;

	public CharacterHairColorDescription HairExtraColor => null;

	public CharacterHairColorDescription EyebrowsColor => null;

	public CharacterHairColorDescription BeardColor => null;

	public CharacterHairColorDescription BeardExtraColor => null;

	public CharacterSkinColorDescription SkinColor => null;

	public CharacterBagDescription Bag => null;

	public CharacterMaskDescription Mask => null;

	public CharacterEyeColorDescription EyeColor => null;

	public CharacterMarkDescription Mark => null;

	public CharacterKeychainDescription Keychain => null;

	public TattooDescription Tattoo => null;

	public int TattooGrade => 0;

	public CharacterFBodyDescription FBody => null;

	public CharacterFHairDescription FHair => null;

	public CharacterFHeadDescription FHead => null;

	public CharacterHairColorDescription FHairColor => null;

	public CharacterHairColorDescription FHairExtraColor => null;

	public CharacterHairColorDescription FEyebrowsColor => null;

	public CharacterSkinColorDescription FSkinColor => null;

	public CharacterBagDescription FBag => null;

	public CharacterMaskDescription FMask => null;

	public CharacterEyeColorDescription FEyeColor => null;

	public CharacterFMakeupDescription FMakeup => null;

	public CharacterFMakeupEyeColorDescription FMakeupEyeColor => null;

	public CharacterFMakeupLipColorDescription FMakeupLipColor => null;

	public CharacterFMarkDescription FMark => null;

	public CharacterKeychainDescription FKeychain => null;

	public TattooDescription FTattoo => null;

	public int FTattooGrade => 0;

	public bool IsShowMaskEnabled => false;

	public CustomizationModel(CustomizationData customizationData)
	{
	}

	public void SetDefault(CharacterSexDescription sexDescription)
	{
	}

	public void Set(CustomizationInfo info, TattoosModel tattoosModel)
	{
	}

	private void Set(CharacterSexDescription sex, CharacterBeardDescription beard, CharacterBodyDescription body, CharacterHairDescription hair, CharacterHeadDescription head, CharacterHairColorDescription hairColor, CharacterHairColorDescription hairExtraColor, CharacterHairColorDescription eyebrowsColor, CharacterHairColorDescription beardColor, CharacterHairColorDescription beardExtraColor, CharacterSkinColorDescription skinColor, CharacterBagDescription bag, CharacterMaskDescription mask, CharacterEyeColorDescription eyeColor, CharacterMarkDescription mark, CharacterKeychainDescription keychain, TattooDescription tattoo, int tattooGrade, CharacterFBodyDescription fBody, CharacterFHairDescription fHair, CharacterFHeadDescription fHead, CharacterHairColorDescription fHairColor, CharacterHairColorDescription fHairExtraColor, CharacterHairColorDescription fEyebrowsColor, CharacterSkinColorDescription fSkinColor, CharacterBagDescription fBag, CharacterEyeColorDescription fEyeColor, CharacterFMakeupDescription fMakeup, CharacterFMakeupEyeColorDescription fMakeupEyeColor, CharacterFMakeupLipColorDescription fMakeupLipColor, CharacterFMarkDescription fMark, CharacterKeychainDescription fKeychain, CharacterMaskDescription fMask, TattooDescription fTattoo, int fTattooGrade)
	{
	}

	public void UpdateTattooGrades(TattoosModel tattoosModel)
	{
	}

	private void UpdateTattooGrade(TattoosModel tattoosModel, IPrimitiveData<TattooDescription> tattooData, IPrimitiveData<int> tattooGradeData)
	{
	}

	private int GetTattooGrade(TattoosModel tattoosModel, TattooDescription tattooDescription)
	{
		return 0;
	}

	public CustomizationInfo GetInfo()
	{
		return null;
	}

	public void ChangeShowMask()
	{
	}

	public void SetTattoo(TattooDescription description, int grade)
	{
	}

	public void Clear()
	{
	}
}
