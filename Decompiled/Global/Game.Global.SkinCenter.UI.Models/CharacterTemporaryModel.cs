using Game.Global.PlayerPrefsFile;
using Game.Global.UI.SkinCenter;
using Models.Models.CustomizationModel;
using Models.Models.Tattoos;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Game.Global.SkinCenter.UI.Models;

public class CharacterTemporaryModel : ICustomizationModel, ISexModel
{
	private readonly SkinCenterModel _skinCenterModel;

	public readonly CharacterTemporaryVersionModel VersionModel;

	public bool IsActive { get; set; }

	public TemporaryEnumValue<CharacterSexDescription> SexData { get; }

	public TemporaryEnumValue<CharacterBeardDescription> BeardData { get; }

	public TemporaryEnumValue<CharacterBodyDescription> BodyData { get; }

	public TemporaryEnumValue<CharacterHairDescription> HairData { get; }

	public TemporaryEnumValue<CharacterHeadDescription> HeadData { get; }

	public TemporaryEnumValue<CharacterHairColorDescription> HairColorData { get; }

	public TemporaryEnumValue<CharacterHairColorDescription> HairExtraColorData { get; }

	public TemporaryEnumValue<CharacterHairColorDescription> EyebrowsColorData { get; }

	public TemporaryEnumValue<CharacterHairColorDescription> BeardColorData { get; }

	public TemporaryEnumValue<CharacterHairColorDescription> BeardExtraColorData { get; }

	public TemporaryEnumValue<CharacterSkinColorDescription> SkinColorData { get; }

	public TemporaryEnumValue<CharacterBagDescription> BagData { get; }

	public TemporaryEnumValue<CharacterMaskDescription> MaskData { get; }

	public TemporaryEnumValue<CharacterEyeColorDescription> EyeColorData { get; }

	public TemporaryEnumValue<CharacterMarkDescription> MarkData { get; }

	public TemporaryEnumValue<CharacterKeychainDescription> KeychainData { get; }

	public TemporaryEnumValue<TattooDescription> TattooData { get; }

	public TemporaryEnumValue<CharacterFBodyDescription> FBodyData { get; }

	public TemporaryEnumValue<CharacterFHairDescription> FHairData { get; }

	public TemporaryEnumValue<CharacterFHeadDescription> FHeadData { get; }

	public TemporaryEnumValue<CharacterHairColorDescription> FHairColorData { get; }

	public TemporaryEnumValue<CharacterHairColorDescription> FHairExtraColorData { get; }

	public TemporaryEnumValue<CharacterHairColorDescription> FEyebrowsColorData { get; }

	public TemporaryEnumValue<CharacterSkinColorDescription> FSkinColorData { get; }

	public TemporaryEnumValue<CharacterBagDescription> FBagData { get; }

	public TemporaryEnumValue<CharacterMaskDescription> FMaskData { get; }

	public TemporaryEnumValue<CharacterEyeColorDescription> FEyeColorData { get; }

	public TemporaryEnumValue<CharacterFMakeupDescription> FMakeupData { get; }

	public TemporaryEnumValue<CharacterFMakeupEyeColorDescription> FMakeupEyeColorData { get; }

	public TemporaryEnumValue<CharacterFMakeupLipColorDescription> FMakeupLipColorData { get; }

	public TemporaryEnumValue<CharacterFMarkDescription> FMarkData { get; }

	public TemporaryEnumValue<CharacterKeychainDescription> FKeychainData { get; }

	public TemporaryEnumValue<TattooDescription> FTattooData { get; }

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

	public CharacterTemporaryModel(SkinCenterModel skinCenterModel, CharacterTemporaryVersionModel versionModel, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel)
	{
	}

	private int GetRequiredImprisonmentYears(CharacterFBodyDescription arg)
	{
		return 0;
	}

	private int GetRequiredImprisonmentYears(CharacterKeychainDescription arg)
	{
		return 0;
	}

	private int GetRequiredImprisonmentYears(CharacterMaskDescription arg)
	{
		return 0;
	}

	private int GetRequiredImprisonmentYears(CharacterBagDescription arg)
	{
		return 0;
	}

	private int GetRequiredImprisonmentYears(CharacterBodyDescription arg)
	{
		return 0;
	}

	private int GetCryptoPriceToBuy(CharacterBodyDescription description)
	{
		return 0;
	}

	private int GetCryptoPriceToBuy(CharacterFBodyDescription description)
	{
		return 0;
	}

	private int GetCryptoPriceToBuy(CharacterBagDescription description)
	{
		return 0;
	}

	private int GetCryptoPriceToBuy(CharacterMaskDescription description)
	{
		return 0;
	}

	private int GetCryptoPriceToBuy(CharacterKeychainDescription description)
	{
		return 0;
	}

	private bool GetIsOwned(CharacterBodyDescription description)
	{
		return false;
	}

	private bool GetIsOwned(CharacterFBodyDescription description)
	{
		return false;
	}

	private bool GetIsOwned(CharacterBagDescription description)
	{
		return false;
	}

	private bool GetIsOwned(CharacterMaskDescription description)
	{
		return false;
	}

	private bool GetIsOwned(CharacterKeychainDescription description)
	{
		return false;
	}

	private bool GetIsOwned(TattooDescription description)
	{
		return false;
	}

	private (int, int) GetParts(TattooDescription description)
	{
		return default;
	}

	private static int GetEmptyCryptoPriceToBy<T>(T value)
	{
		return 0;
	}

	private static bool GetAlwaysOwned<T>(T value)
	{
		return false;
	}

	private static (int, int) GetEmptyParts<T>(T value)
	{
		return default;
	}

	private static int GetNoImprisonmentRequirement<T>(T value)
	{
		return 0;
	}

	public int GetCharacterHashCode()
	{
		return 0;
	}

	public void SetDefault(CharacterSexDescription sexDescription)
	{
	}

	public void Set(CustomizationInfo info, TattoosModel tattoosModel)
	{
	}

	private void Set(CustomizationInfo info)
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

	public void SetTattoo(TattooDescription description, int grade)
	{
	}

	public void Clear()
	{
	}
}
