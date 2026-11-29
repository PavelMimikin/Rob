using Models.Models.CustomizationModel;
using Models.Models.Tattoos;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockCustomizationModel : ICustomizationModel, ISexModel
{
	private readonly ICustomizationModel _currentCustomization;

	public CharacterSexDescription Sex => null;

	public CharacterBeardDescription Beard => null;

	public CharacterBodyDescription Body => null;

	public CharacterHairDescription Hair { get; private set; }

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

	public TattooDescription Tattoo { get; private set; }

	public int TattooGrade { get; private set; }

	public CharacterFBodyDescription FBody => null;

	public CharacterFHairDescription FHair { get; private set; }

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

	public TattooDescription FTattoo { get; private set; }

	public int FTattooGrade { get; private set; }

	public bool IsShowMaskEnabled => false;

	public TattooUnlockCustomizationModel(ICustomizationModel currentCustomization)
	{
	}

	public void SetDefault(CharacterSexDescription sexDescription)
	{
	}

	public void Set(CustomizationInfo info, TattoosModel tattoosModel)
	{
	}

	public void HideHair()
	{
	}

	public void SetTattoo(TattooDescription description, int grade)
	{
	}

	public void Clear()
	{
	}

	public void UpdateTattooGrades(TattoosModel tattoosModel)
	{
	}

	public CustomizationInfo GetInfo()
	{
		return null;
	}

	public void ChangeShowMask()
	{
	}
}
