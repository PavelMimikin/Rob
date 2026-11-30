using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Game.Global.UI.SkinCenter;
using Models.Models.CustomizationModel;
using Models.Models.Tattoos;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Game.Global.SkinCenter.UI.Models
{
	public class SkinCenterShopPackPreviewCustomizationModel : ICustomizationModel, ISexModel
	{
		private readonly SkinCenterDialogModel _dialogModel;

		private readonly SkinCenterShopPackPreviewModel _previewModel;

		private readonly ICustomizationModel _source;

		public CharacterSexDescription Sex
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

		public CharacterFBodyDescription FBody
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

		public CharacterKeychainDescription Keychain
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

		public CharacterKeychainDescription FKeychain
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
}
