using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Game.Global.UI.SkinCenter;
using Models.Models.CustomizationModel;
using Models.Models.Tattoos;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Game.Global.SkinCenter.UI.Models;

public class SkinCenterShopPackPreviewCustomizationModel : ICustomizationModel, ISexModel
{
	private readonly SkinCenterDialogModel _dialogModel;

	private readonly SkinCenterShopPackPreviewModel _previewModel;

	private readonly ICustomizationModel _source;

	public CharacterSexDescription Sex => null;

	public CharacterBodyDescription Body => null;

	public CharacterFBodyDescription FBody => null;

	public CharacterBagDescription Bag => null;

	public CharacterMaskDescription Mask => null;

	public CharacterKeychainDescription Keychain => null;

	public CharacterBeardDescription Beard => null;

	public CharacterHairDescription Hair => null;

	public CharacterHeadDescription Head => null;

	public CharacterHairColorDescription HairColor => null;

	public CharacterHairColorDescription HairExtraColor => null;

	public CharacterHairColorDescription EyebrowsColor => null;

	public CharacterHairColorDescription BeardColor => null;

	public CharacterHairColorDescription BeardExtraColor => null;

	public CharacterSkinColorDescription SkinColor => null;

	public CharacterEyeColorDescription EyeColor => null;

	public CharacterMarkDescription Mark => null;

	public TattooDescription Tattoo => null;

	public int TattooGrade => 0;

	public CharacterFHairDescription FHair => null;

	public CharacterFHeadDescription FHead => null;

	public CharacterHairColorDescription FHairColor => null;

	public CharacterHairColorDescription FHairExtraColor => null;

	public CharacterHairColorDescription FEyebrowsColor => null;

	public CharacterSkinColorDescription FSkinColor => null;

	public CharacterBagDescription FBag => null;

	public CharacterMaskDescription FMask => null;

	public CharacterKeychainDescription FKeychain => null;

	public CharacterEyeColorDescription FEyeColor => null;

	public CharacterFMakeupDescription FMakeup => null;

	public CharacterFMakeupEyeColorDescription FMakeupEyeColor => null;

	public CharacterFMakeupLipColorDescription FMakeupLipColor => null;

	public CharacterFMarkDescription FMark => null;

	public TattooDescription FTattoo => null;

	public int FTattooGrade => 0;

	public bool IsShowMaskEnabled => false;

	public SkinCenterShopPackPreviewCustomizationModel(SkinCenterDialogModel dialogModel, SkinCenterShopPackPreviewModel previewModel, ICustomizationModel source)
	{
	}

	public void SetDefault(CharacterSexDescription sexDescription)
	{
	}

	public void Set(CustomizationInfo info, TattoosModel tattoosModel)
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

	private bool TryGetPreviewItem<T>(CharacterTabDescription characterTab, ReadOnlyEnum<T> descriptions, out T value) where T : class, IEnumItem
	{
		value = null;
		return false;
	}
}
