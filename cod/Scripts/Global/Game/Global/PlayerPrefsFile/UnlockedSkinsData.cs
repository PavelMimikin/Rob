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
	public class UnlockedSkinsData : CompositeData
	{
		[CompilerGenerated]
		private readonly SetData<CarDescription> _003CCarsUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<HelicopterDescription> _003CHelicoptersUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<WeaponSkinDescription> _003CWeaponSkinsUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<EmotionDescription> _003CEmotionsUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterBodyDescription> _003CBodySkinsUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterFBodyDescription> _003CFBodySkinsUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterBagDescription> _003CBagSkinsUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterMaskDescription> _003CMaskSkinsUnlocked_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<CharacterKeychainDescription> _003CKeychainsUnlocked_003Ek__BackingField;

		public SetData<CarDescription> CarsUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CCarsUnlocked_003Ek__BackingField;
			}
		}

		public SetData<HelicopterDescription> HelicoptersUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicoptersUnlocked_003Ek__BackingField;
			}
		}

		public SetData<WeaponSkinDescription> WeaponSkinsUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkinsUnlocked_003Ek__BackingField;
			}
		}

		public SetData<EmotionDescription> EmotionsUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotionsUnlocked_003Ek__BackingField;
			}
		}

		public SetData<CharacterBodyDescription> BodySkinsUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CBodySkinsUnlocked_003Ek__BackingField;
			}
		}

		public SetData<CharacterFBodyDescription> FBodySkinsUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CFBodySkinsUnlocked_003Ek__BackingField;
			}
		}

		public SetData<CharacterBagDescription> BagSkinsUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CBagSkinsUnlocked_003Ek__BackingField;
			}
		}

		public SetData<CharacterMaskDescription> MaskSkinsUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CMaskSkinsUnlocked_003Ek__BackingField;
			}
		}

		public SetData<CharacterKeychainDescription> KeychainsUnlocked
		{
			[CompilerGenerated]
			get
			{
				return _003CKeychainsUnlocked_003Ek__BackingField;
			}
		}
	}
}
