using Models.Models.CustomizationModel;
using Models.Models.Tattoos;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockCustomizationModel : ICustomizationModel, ISexModel
	{
		private readonly ICustomizationModel _currentCustomization;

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

		public CharacterHairDescription Hair { get; private set; }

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

		public TattooDescription Tattoo { get; private set; }

		public int TattooGrade { get; private set; }

		public CharacterFBodyDescription FBody
		{
			get
			{
				return null;
			}
		}

		public CharacterFHairDescription FHair { get; private set; }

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

		public TattooDescription FTattoo { get; private set; }

		public int FTattooGrade { get; private set; }

		public bool IsShowMaskEnabled
		{
			get
			{
				return false;
			}
		}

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
}
