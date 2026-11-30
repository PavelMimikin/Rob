using System;
using System.Runtime.CompilerServices;
using Models.References.Tattoo;
using References.Attributes;

namespace Models.References.Character.Customizer
{
	[BinarySerializable]
	public class CustomizationConfig
	{
		public const int MaxVersionValue = 3;

		[CompilerGenerated]
		private readonly Func<CharacterSexDescription> _003CDefaultSexFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterBeardDescription> _003CDefaultBeardFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterBodyDescription> _003CDefaultBodyFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterHairDescription> _003CDefaultHairFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterHeadDescription> _003CDefaultHeadFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterHairColorDescription> _003CDefaultHairColorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterSkinColorDescription> _003CDefaultSkinColorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterBagDescription> _003CDefaultBagFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterMaskDescription> _003CDefaultMaskFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterEyeColorDescription> _003CDefaultEyeColorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterMarkDescription> _003CDefaultMarkFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterKeychainDescription> _003CDefaultKeychainFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TattooDescription> _003CDefaultTattooFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFBodyDescription> _003CDefaultFBodyFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFHairDescription> _003CDefaultFHairFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFHeadDescription> _003CDefaultFHeadFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterHairColorDescription> _003CDefaultFHairColorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterSkinColorDescription> _003CDefaultFSkinColorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterBagDescription> _003CDefaultFBagFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterEyeColorDescription> _003CDefaultFEyeColorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFMakeupDescription> _003CDefaultFMakeupFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFMakeupEyeColorDescription> _003CDefaultFMakeupEyeColorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFMakeupLipColorDescription> _003CDefaultFMakeupLipColorFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFMarkDescription> _003CDefaultFMarkFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterKeychainDescription> _003CDefaultFKeychainFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<TattooDescription> _003CDefaultFTattooFunc_003Ek__BackingField;

		public Func<CharacterSexDescription> DefaultSexFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultSexFunc_003Ek__BackingField;
			}
		}

		public CharacterSexDescription DefaultSex
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterBeardDescription> DefaultBeardFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultBeardFunc_003Ek__BackingField;
			}
		}

		public CharacterBeardDescription DefaultBeard
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterBodyDescription> DefaultBodyFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultBodyFunc_003Ek__BackingField;
			}
		}

		public CharacterBodyDescription DefaultBody
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterHairDescription> DefaultHairFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultHairFunc_003Ek__BackingField;
			}
		}

		public CharacterHairDescription DefaultHair
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterHeadDescription> DefaultHeadFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultHeadFunc_003Ek__BackingField;
			}
		}

		public CharacterHeadDescription DefaultHead
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterHairColorDescription> DefaultHairColorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultHairColorFunc_003Ek__BackingField;
			}
		}

		public CharacterHairColorDescription DefaultHairColor
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterSkinColorDescription> DefaultSkinColorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultSkinColorFunc_003Ek__BackingField;
			}
		}

		public CharacterSkinColorDescription DefaultSkinColor
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterBagDescription> DefaultBagFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultBagFunc_003Ek__BackingField;
			}
		}

		public CharacterBagDescription DefaultBag
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterMaskDescription> DefaultMaskFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultMaskFunc_003Ek__BackingField;
			}
		}

		public CharacterMaskDescription DefaultMask
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterEyeColorDescription> DefaultEyeColorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultEyeColorFunc_003Ek__BackingField;
			}
		}

		public CharacterEyeColorDescription DefaultEyeColor
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterMarkDescription> DefaultMarkFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultMarkFunc_003Ek__BackingField;
			}
		}

		public CharacterMarkDescription DefaultMark
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterKeychainDescription> DefaultKeychainFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultKeychainFunc_003Ek__BackingField;
			}
		}

		public CharacterKeychainDescription DefaultKeychain
		{
			get
			{
				return null;
			}
		}

		public Func<TattooDescription> DefaultTattooFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultTattooFunc_003Ek__BackingField;
			}
		}

		public TattooDescription DefaultTattoo
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterFBodyDescription> DefaultFBodyFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFBodyFunc_003Ek__BackingField;
			}
		}

		public CharacterFBodyDescription DefaultFBody
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterFHairDescription> DefaultFHairFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFHairFunc_003Ek__BackingField;
			}
		}

		public CharacterFHairDescription DefaultFHair
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterFHeadDescription> DefaultFHeadFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFHeadFunc_003Ek__BackingField;
			}
		}

		public CharacterFHeadDescription DefaultFHead
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterHairColorDescription> DefaultFHairColorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFHairColorFunc_003Ek__BackingField;
			}
		}

		public CharacterHairColorDescription DefaultFHairColor
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterSkinColorDescription> DefaultFSkinColorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFSkinColorFunc_003Ek__BackingField;
			}
		}

		public CharacterSkinColorDescription DefaultFSkinColor
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterBagDescription> DefaultFBagFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFBagFunc_003Ek__BackingField;
			}
		}

		public CharacterBagDescription DefaultFBag
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterEyeColorDescription> DefaultFEyeColorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFEyeColorFunc_003Ek__BackingField;
			}
		}

		public CharacterEyeColorDescription DefaultFEyeColor
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterFMakeupDescription> DefaultFMakeupFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFMakeupFunc_003Ek__BackingField;
			}
		}

		public CharacterFMakeupDescription DefaultFMakeup
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterFMakeupEyeColorDescription> DefaultFMakeupEyeColorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFMakeupEyeColorFunc_003Ek__BackingField;
			}
		}

		public CharacterFMakeupEyeColorDescription DefaultFMakeupEyeColor
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterFMakeupLipColorDescription> DefaultFMakeupLipColorFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFMakeupLipColorFunc_003Ek__BackingField;
			}
		}

		public CharacterFMakeupLipColorDescription DefaultFMakeupLipColor
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterFMarkDescription> DefaultFMarkFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFMarkFunc_003Ek__BackingField;
			}
		}

		public CharacterFMarkDescription DefaultFMark
		{
			get
			{
				return null;
			}
		}

		public Func<CharacterKeychainDescription> DefaultFKeychainFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFKeychainFunc_003Ek__BackingField;
			}
		}

		public CharacterKeychainDescription DefaultFKeychain
		{
			get
			{
				return null;
			}
		}

		public Func<TattooDescription> DefaultFTattooFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CDefaultFTattooFunc_003Ek__BackingField;
			}
		}

		public TattooDescription DefaultFTattoo
		{
			get
			{
				return null;
			}
		}

		public CustomizationConfig(Func<CharacterSexDescription> defaultSexFunc, Func<CharacterBeardDescription> defaultBeardFunc, Func<CharacterBodyDescription> defaultBodyFunc, Func<CharacterHairDescription> defaultHairFunc, Func<CharacterHeadDescription> defaultHeadFunc, Func<CharacterHairColorDescription> defaultHairColorFunc, Func<CharacterSkinColorDescription> defaultSkinColorFunc, Func<CharacterBagDescription> defaultBagFunc, Func<CharacterMaskDescription> defaultMaskFunc, Func<CharacterEyeColorDescription> defaultEyeColorFunc, Func<CharacterMarkDescription> defaultMarkFunc, Func<CharacterKeychainDescription> defaultKeychainFunc, Func<TattooDescription> defaultTattooFunc, Func<CharacterFBodyDescription> defaultFBodyFunc, Func<CharacterFHairDescription> defaultFHairFunc, Func<CharacterFHeadDescription> defaultFHeadFunc, Func<CharacterHairColorDescription> defaultFHairColorFunc, Func<CharacterSkinColorDescription> defaultFSkinColorFunc, Func<CharacterBagDescription> defaultFBagFunc, Func<CharacterEyeColorDescription> defaultFEyeColorFunc, Func<CharacterFMakeupDescription> defaultFMakeupFunc, Func<CharacterFMakeupEyeColorDescription> defaultFMakeupEyeColorFunc, Func<CharacterFMakeupLipColorDescription> defaultFMakeupLipColorFunc, Func<CharacterFMarkDescription> defaultFMarkFunc, Func<CharacterKeychainDescription> defaultFKeychainFunc, Func<TattooDescription> defaultFTattooFunc)
		{
		}
	}
}
