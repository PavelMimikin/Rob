using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.Models.Tattoos;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Models.Models.CustomizationModel
{
	public class CustomizationModel : ICustomizationModel, ISexModel
	{
		private readonly CustomizationData _customizationData;

		public CharacterSexDescription Sex
		{
			get
			{
				return null;
			}
		}

		public CharacterBeardDescription Beard
		{
			get
			{
				return null;
			}
		}

		public CharacterBodyDescription Body
		{
			get
			{
				return null;
			}
		}

		public CharacterHairDescription Hair
		{
			get
			{
				return null;
			}
		}

		public CharacterHeadDescription Head
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorDescription HairColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorDescription HairExtraColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorDescription EyebrowsColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorDescription BeardColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorDescription BeardExtraColor
		{
			get
			{
				return null;
			}
		}

		public CharacterSkinColorDescription SkinColor
		{
			get
			{
				return null;
			}
		}

		public CharacterBagDescription Bag
		{
			get
			{
				return null;
			}
		}

		public CharacterMaskDescription Mask
		{
			get
			{
				return null;
			}
		}

		public CharacterEyeColorDescription EyeColor
		{
			get
			{
				return null;
			}
		}

		public CharacterMarkDescription Mark
		{
			get
			{
				return null;
			}
		}

		public CharacterKeychainDescription Keychain
		{
			get
			{
				return null;
			}
		}

		public TattooDescription Tattoo
		{
			get
			{
				return null;
			}
		}

		public int TattooGrade
		{
			get
			{
				return 0;
			}
		}

		public CharacterFBodyDescription FBody
		{
			get
			{
				return null;
			}
		}

		public CharacterFHairDescription FHair
		{
			get
			{
				return null;
			}
		}

		public CharacterFHeadDescription FHead
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorDescription FHairColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorDescription FHairExtraColor
		{
			get
			{
				return null;
			}
		}

		public CharacterHairColorDescription FEyebrowsColor
		{
			get
			{
				return null;
			}
		}

		public CharacterSkinColorDescription FSkinColor
		{
			get
			{
				return null;
			}
		}

		public CharacterBagDescription FBag
		{
			get
			{
				return null;
			}
		}

		public CharacterMaskDescription FMask
		{
			get
			{
				return null;
			}
		}

		public CharacterEyeColorDescription FEyeColor
		{
			get
			{
				return null;
			}
		}

		public CharacterFMakeupDescription FMakeup
		{
			get
			{
				return null;
			}
		}

		public CharacterFMakeupEyeColorDescription FMakeupEyeColor
		{
			get
			{
				return null;
			}
		}

		public CharacterFMakeupLipColorDescription FMakeupLipColor
		{
			get
			{
				return null;
			}
		}

		public CharacterFMarkDescription FMark
		{
			get
			{
				return null;
			}
		}

		public CharacterKeychainDescription FKeychain
		{
			get
			{
				return null;
			}
		}

		public TattooDescription FTattoo
		{
			get
			{
				return null;
			}
		}

		public int FTattooGrade
		{
			get
			{
				return 0;
			}
		}

		public bool IsShowMaskEnabled
		{
			get
			{
				return false;
			}
		}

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
}
