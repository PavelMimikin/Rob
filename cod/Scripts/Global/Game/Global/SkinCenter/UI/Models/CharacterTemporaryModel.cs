using System;
using System.Runtime.CompilerServices;
using Game.Global.PlayerPrefsFile;
using Game.Global.UI.SkinCenter;
using Models.Models.CustomizationModel;
using Models.Models.Tattoos;
using Models.References.Character.Customizer;
using Models.References.Tattoo;

namespace Game.Global.SkinCenter.UI.Models
{
	public class CharacterTemporaryModel : ICustomizationModel, ISexModel
	{
		private readonly SkinCenterModel _skinCenterModel;

		public readonly CharacterTemporaryVersionModel VersionModel;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterSexDescription> _003CSexData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterBeardDescription> _003CBeardData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterBodyDescription> _003CBodyData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHairDescription> _003CHairData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHeadDescription> _003CHeadData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHairColorDescription> _003CHairColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHairColorDescription> _003CHairExtraColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHairColorDescription> _003CEyebrowsColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHairColorDescription> _003CBeardColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHairColorDescription> _003CBeardExtraColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterSkinColorDescription> _003CSkinColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterBagDescription> _003CBagData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterMaskDescription> _003CMaskData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterEyeColorDescription> _003CEyeColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterMarkDescription> _003CMarkData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterKeychainDescription> _003CKeychainData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<TattooDescription> _003CTattooData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterFBodyDescription> _003CFBodyData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterFHairDescription> _003CFHairData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterFHeadDescription> _003CFHeadData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHairColorDescription> _003CFHairColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHairColorDescription> _003CFHairExtraColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterHairColorDescription> _003CFEyebrowsColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterSkinColorDescription> _003CFSkinColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterBagDescription> _003CFBagData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterMaskDescription> _003CFMaskData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterEyeColorDescription> _003CFEyeColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterFMakeupDescription> _003CFMakeupData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterFMakeupEyeColorDescription> _003CFMakeupEyeColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterFMakeupLipColorDescription> _003CFMakeupLipColorData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterFMarkDescription> _003CFMarkData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<CharacterKeychainDescription> _003CFKeychainData_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TemporaryEnumValue<TattooDescription> _003CFTattooData_003Ek__BackingField;

		public bool IsActive { get; set; }

		public TemporaryEnumValue<CharacterSexDescription> SexData
		{
			[CompilerGenerated]
			get
			{
				return _003CSexData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterBeardDescription> BeardData
		{
			[CompilerGenerated]
			get
			{
				return _003CBeardData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterBodyDescription> BodyData
		{
			[CompilerGenerated]
			get
			{
				return _003CBodyData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHairDescription> HairData
		{
			[CompilerGenerated]
			get
			{
				return _003CHairData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHeadDescription> HeadData
		{
			[CompilerGenerated]
			get
			{
				return _003CHeadData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHairColorDescription> HairColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CHairColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHairColorDescription> HairExtraColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CHairExtraColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHairColorDescription> EyebrowsColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CEyebrowsColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHairColorDescription> BeardColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CBeardColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHairColorDescription> BeardExtraColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CBeardExtraColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterSkinColorDescription> SkinColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CSkinColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterBagDescription> BagData
		{
			[CompilerGenerated]
			get
			{
				return _003CBagData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterMaskDescription> MaskData
		{
			[CompilerGenerated]
			get
			{
				return _003CMaskData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterEyeColorDescription> EyeColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CEyeColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterMarkDescription> MarkData
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterKeychainDescription> KeychainData
		{
			[CompilerGenerated]
			get
			{
				return _003CKeychainData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<TattooDescription> TattooData
		{
			[CompilerGenerated]
			get
			{
				return _003CTattooData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterFBodyDescription> FBodyData
		{
			[CompilerGenerated]
			get
			{
				return _003CFBodyData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterFHairDescription> FHairData
		{
			[CompilerGenerated]
			get
			{
				return _003CFHairData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterFHeadDescription> FHeadData
		{
			[CompilerGenerated]
			get
			{
				return _003CFHeadData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHairColorDescription> FHairColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CFHairColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHairColorDescription> FHairExtraColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CFHairExtraColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterHairColorDescription> FEyebrowsColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CFEyebrowsColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterSkinColorDescription> FSkinColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CFSkinColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterBagDescription> FBagData
		{
			[CompilerGenerated]
			get
			{
				return _003CFBagData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterMaskDescription> FMaskData
		{
			[CompilerGenerated]
			get
			{
				return _003CFMaskData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterEyeColorDescription> FEyeColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CFEyeColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterFMakeupDescription> FMakeupData
		{
			[CompilerGenerated]
			get
			{
				return _003CFMakeupData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterFMakeupEyeColorDescription> FMakeupEyeColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CFMakeupEyeColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterFMakeupLipColorDescription> FMakeupLipColorData
		{
			[CompilerGenerated]
			get
			{
				return _003CFMakeupLipColorData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterFMarkDescription> FMarkData
		{
			[CompilerGenerated]
			get
			{
				return _003CFMarkData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<CharacterKeychainDescription> FKeychainData
		{
			[CompilerGenerated]
			get
			{
				return _003CFKeychainData_003Ek__BackingField;
			}
		}

		public TemporaryEnumValue<TattooDescription> FTattooData
		{
			[CompilerGenerated]
			get
			{
				return _003CFTattooData_003Ek__BackingField;
			}
		}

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

		private ValueTuple<int, int> GetParts(TattooDescription description)
		{
			return default(ValueTuple<int, int>);
		}

		private static int GetEmptyCryptoPriceToBy<T>(T value)
		{
			return 0;
		}

		private static bool GetAlwaysOwned<T>(T value)
		{
			return false;
		}

		private static ValueTuple<int, int> GetEmptyParts<T>(T value)
		{
			return default(ValueTuple<int, int>);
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
}
