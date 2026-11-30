using System;
using System.Runtime.CompilerServices;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using References.Attributes;

namespace Models.References.GlobalProgression
{
	[BinarySerializable]
	public class ImprisonmentAwardItemDescription
	{
		[CompilerGenerated]
		private readonly int _003CTattooGrade_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterBodyDescription> _003CBodySkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterFBodyDescription> _003CFBodySkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterBagDescription> _003CBagSkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterMaskDescription> _003CMaskSkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CharacterKeychainDescription> _003CKeychainSkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<WeaponSkinDescription> _003CWeaponSkinFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<EmotionDescription> _003CEmotionFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<CarDescription> _003CCarFunc_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Func<HelicopterDescription> _003CHelicopterFunc_003Ek__BackingField;

		public int TattooGrade
		{
			[CompilerGenerated]
			get
			{
				return _003CTattooGrade_003Ek__BackingField;
			}
		}

		public bool IsTattoo
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterBodyDescription> BodySkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBodySkinFunc_003Ek__BackingField;
			}
		}

		public CharacterBodyDescription BodySkin
		{
			get
			{
				return null;
			}
		}

		public bool IsBodySkin
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterFBodyDescription> FBodySkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CFBodySkinFunc_003Ek__BackingField;
			}
		}

		public CharacterFBodyDescription FBodySkin
		{
			get
			{
				return null;
			}
		}

		public bool IsFBodySkin
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterBagDescription> BagSkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CBagSkinFunc_003Ek__BackingField;
			}
		}

		public CharacterBagDescription BagSkin
		{
			get
			{
				return null;
			}
		}

		public bool IsBagSkin
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterMaskDescription> MaskSkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CMaskSkinFunc_003Ek__BackingField;
			}
		}

		public CharacterMaskDescription MaskSkin
		{
			get
			{
				return null;
			}
		}

		public bool IsMaskSkin
		{
			get
			{
				return false;
			}
		}

		public Func<CharacterKeychainDescription> KeychainSkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CKeychainSkinFunc_003Ek__BackingField;
			}
		}

		public CharacterKeychainDescription KeychainSkin
		{
			get
			{
				return null;
			}
		}

		public bool IsKeychainSkin
		{
			get
			{
				return false;
			}
		}

		public Func<WeaponSkinDescription> WeaponSkinFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkinFunc_003Ek__BackingField;
			}
		}

		public WeaponSkinDescription WeaponSkin
		{
			get
			{
				return null;
			}
		}

		public bool IsWeaponSkin
		{
			get
			{
				return false;
			}
		}

		public Func<EmotionDescription> EmotionFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionFunc_003Ek__BackingField;
			}
		}

		public EmotionDescription Emotion
		{
			get
			{
				return null;
			}
		}

		public bool IsEmotion
		{
			get
			{
				return false;
			}
		}

		public Func<CarDescription> CarFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CCarFunc_003Ek__BackingField;
			}
		}

		public CarDescription Car
		{
			get
			{
				return null;
			}
		}

		public bool IsCar
		{
			get
			{
				return false;
			}
		}

		public Func<HelicopterDescription> HelicopterFunc
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterFunc_003Ek__BackingField;
			}
		}

		public HelicopterDescription Helicopter
		{
			get
			{
				return null;
			}
		}

		public bool IsHelicopter
		{
			get
			{
				return false;
			}
		}

		public ImprisonmentAwardItemDescription(int tattooGrade = -1, Func<CharacterBodyDescription> bodySkinFunc = null, Func<CharacterFBodyDescription> fBodySkinFunc = null, Func<CharacterBagDescription> bagSkinFunc = null, Func<CharacterMaskDescription> maskSkinFunc = null, Func<CharacterKeychainDescription> keychainSkinFunc = null, Func<WeaponSkinDescription> weaponSkinFunc = null, Func<EmotionDescription> emotionFunc = null, Func<CarDescription> carFunc = null, Func<HelicopterDescription> helicopterFunc = null)
		{
		}

		public static ImprisonmentAwardItemDescription New<TSkin>(TSkin skin)
		{
			return null;
		}
	}
}
