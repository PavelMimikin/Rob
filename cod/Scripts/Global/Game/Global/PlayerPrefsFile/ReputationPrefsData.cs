using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Set;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Game.Global.PlayerPrefsFile
{
	public class ReputationPrefsData : CompositeData
	{
		[CompilerGenerated]
		private readonly SetData<int> _003CTattoo_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterBodyDescription> _003CBodySkin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterFBodyDescription> _003CFBodySkin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterBagDescription> _003CBagSkin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterMaskDescription> _003CMaskSkin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterKeychainDescription> _003CKeychainSkin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<WeaponSkinDescription> _003CWeaponSkin_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<EmotionDescription> _003CEmotion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CarDescription> _003CCar_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<HelicopterDescription> _003CHelicopter_003Ek__BackingField;

		public SetData<int> Tattoo
		{
			[CompilerGenerated]
			get
			{
				return _003CTattoo_003Ek__BackingField;
			}
		}

		public SetData<CharacterBodyDescription> BodySkin
		{
			[CompilerGenerated]
			get
			{
				return _003CBodySkin_003Ek__BackingField;
			}
		}

		public SetData<CharacterFBodyDescription> FBodySkin
		{
			[CompilerGenerated]
			get
			{
				return _003CFBodySkin_003Ek__BackingField;
			}
		}

		public SetData<CharacterBagDescription> BagSkin
		{
			[CompilerGenerated]
			get
			{
				return _003CBagSkin_003Ek__BackingField;
			}
		}

		public SetData<CharacterMaskDescription> MaskSkin
		{
			[CompilerGenerated]
			get
			{
				return _003CMaskSkin_003Ek__BackingField;
			}
		}

		public SetData<CharacterKeychainDescription> KeychainSkin
		{
			[CompilerGenerated]
			get
			{
				return _003CKeychainSkin_003Ek__BackingField;
			}
		}

		public SetData<WeaponSkinDescription> WeaponSkin
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkin_003Ek__BackingField;
			}
		}

		public SetData<EmotionDescription> Emotion
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotion_003Ek__BackingField;
			}
		}

		public SetData<CarDescription> Car
		{
			[CompilerGenerated]
			get
			{
				return _003CCar_003Ek__BackingField;
			}
		}

		public SetData<HelicopterDescription> Helicopter
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopter_003Ek__BackingField;
			}
		}
	}
}
