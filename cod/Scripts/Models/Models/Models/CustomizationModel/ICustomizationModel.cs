using Models.Models.Tattoos;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Models.Models.CustomizationModel
{
	public interface ICustomizationModel : ISexModel
	{
		CharacterBeardDescription Beard { get; }

		CharacterBodyDescription Body { get; }

		CharacterHairDescription Hair { get; }

		CharacterHeadDescription Head { get; }

		CharacterHairColorDescription HairColor { get; }

		CharacterHairColorDescription HairExtraColor { get; }

		CharacterHairColorDescription EyebrowsColor { get; }

		CharacterHairColorDescription BeardColor { get; }

		CharacterHairColorDescription BeardExtraColor { get; }

		CharacterSkinColorDescription SkinColor { get; }

		CharacterBagDescription Bag { get; }

		CharacterMaskDescription Mask { get; }

		CharacterEyeColorDescription EyeColor { get; }

		CharacterMarkDescription Mark { get; }

		CharacterKeychainDescription Keychain { get; }

		TattooDescription Tattoo { get; }

		int TattooGrade { get; }

		CharacterFBodyDescription FBody { get; }

		CharacterFHairDescription FHair { get; }

		CharacterFHeadDescription FHead { get; }

		CharacterHairColorDescription FHairColor { get; }

		CharacterHairColorDescription FHairExtraColor { get; }

		CharacterHairColorDescription FEyebrowsColor { get; }

		CharacterSkinColorDescription FSkinColor { get; }

		CharacterBagDescription FBag { get; }

		CharacterMaskDescription FMask { get; }

		CharacterEyeColorDescription FEyeColor { get; }

		CharacterFMakeupDescription FMakeup { get; }

		CharacterFMakeupEyeColorDescription FMakeupEyeColor { get; }

		CharacterFMakeupLipColorDescription FMakeupLipColor { get; }

		CharacterFMarkDescription FMark { get; }

		CharacterKeychainDescription FKeychain { get; }

		TattooDescription FTattoo { get; }

		int FTattooGrade { get; }

		bool IsShowMaskEnabled { get; }

		void SetDefault(CharacterSexDescription sexDescription);

		void Set(CustomizationInfo info, TattoosModel tattoosModel);

		void UpdateTattooGrades(TattoosModel tattoosModel);

		CustomizationInfo GetInfo();

		void ChangeShowMask();

		void SetTattoo(TattooDescription description, int grade);

		void Clear();
	}
}
