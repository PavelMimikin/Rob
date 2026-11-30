using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Framework.Replication.EnumItem;
using Models.References.Character.Customizer;

namespace Game.Global.UI.SkinCenter
{
	public class CharacterTabDescription : EnumItem
	{
		private static readonly Enum<CharacterTabDescription> _enum;

		[CompilerGenerated]
		private readonly SkinCenterCharacterType _003CType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterSexDescription _003CSexDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SkinCenterCameraType _003CCameraType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly bool _003CHasInfoView_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterColorTabDescription _003CPrimaryColor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterColorTabDescription _003CSecondaryColor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterColorTabDescription _003CTertiaryColor_003Ek__BackingField;

		public static readonly CharacterTabDescription Head;

		public static readonly CharacterTabDescription Hair;

		public static readonly CharacterTabDescription Beard;

		public static readonly CharacterTabDescription Mark;

		public static readonly CharacterTabDescription Tattoo;

		public static readonly CharacterTabDescription Body;

		public static readonly CharacterTabDescription Mask;

		public static readonly CharacterTabDescription Bag;

		public static readonly CharacterTabDescription Keychain;

		public static readonly CharacterTabDescription FHead;

		public static readonly CharacterTabDescription FHair;

		public static readonly CharacterTabDescription FMakeup;

		public static readonly CharacterTabDescription FMark;

		public static readonly CharacterTabDescription FTattoo;

		public static readonly CharacterTabDescription FBody;

		public static readonly CharacterTabDescription FMask;

		public static readonly CharacterTabDescription FBag;

		public static readonly CharacterTabDescription FKeychain;

		public static readonly Dictionary<CharacterTabDescription, CharacterTabDescription> GenderPairs;

		public static ReadOnlyEnum<CharacterTabDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public SkinCenterCharacterType Type
		{
			[CompilerGenerated]
			get
			{
				return _003CType_003Ek__BackingField;
			}
		}

		public CharacterSexDescription SexDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CSexDescription_003Ek__BackingField;
			}
		}

		public SkinCenterCameraType CameraType
		{
			[CompilerGenerated]
			get
			{
				return _003CCameraType_003Ek__BackingField;
			}
		}

		public bool HasInfoView
		{
			[CompilerGenerated]
			get
			{
				return _003CHasInfoView_003Ek__BackingField;
			}
		}

		public CharacterColorTabDescription PrimaryColor
		{
			[CompilerGenerated]
			get
			{
				return _003CPrimaryColor_003Ek__BackingField;
			}
		}

		public CharacterColorTabDescription SecondaryColor
		{
			[CompilerGenerated]
			get
			{
				return _003CSecondaryColor_003Ek__BackingField;
			}
		}

		public CharacterColorTabDescription TertiaryColor
		{
			[CompilerGenerated]
			get
			{
				return _003CTertiaryColor_003Ek__BackingField;
			}
		}

		public bool HasColor
		{
			get
			{
				return false;
			}
		}

		private CharacterTabDescription(string id, SkinCenterCharacterType type, CharacterSexDescription sexDescription, SkinCenterCameraType cameraType, bool hasInfoView, CharacterColorTabDescription primaryColor = null, CharacterColorTabDescription secondaryColor = null, CharacterColorTabDescription tertiaryColor = null)
			: base(null, 0)
		{
		}
	}
}
