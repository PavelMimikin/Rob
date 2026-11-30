using System.Runtime.CompilerServices;
using Game.Global.PlayerPrefsFile;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.UI.Models;
using Models.References.Car;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;
using Models.Utils.Collections;

namespace Game.Global.UI.SkinCenter
{
	public class SkinCenterTemporaryModel
	{
		[CompilerGenerated]
		private readonly CharacterTemporaryModel _003CCharacter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CharacterTemporaryVersionModel _003CCharacterVersion_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<CharacterTabDescription, ITemporaryIdentified> _003CCharacterSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<CharacterColorTabDescription, ITemporaryIdentified> _003CCharacterColors_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<CarSlotDescription, TemporaryEnumValue<CarDescription>> _003CCarSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<HelicopterSlotDescription, TemporaryEnumValue<HelicopterDescription>> _003CHelicopterSkins_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<EmotionSlotDescription, TemporaryEnumValue<EmotionDescription>> _003CEmotions_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnlyDictionaryNonAlloc<WeaponBaseDescription, TemporaryEnumValue<WeaponSkinDescription>> _003CWeaponSkins_003Ek__BackingField;

		public CharacterTemporaryModel Character
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacter_003Ek__BackingField;
			}
		}

		public CharacterTemporaryVersionModel CharacterVersion
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterVersion_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<CharacterTabDescription, ITemporaryIdentified> CharacterSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterSkins_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<CharacterColorTabDescription, ITemporaryIdentified> CharacterColors
		{
			[CompilerGenerated]
			get
			{
				return _003CCharacterColors_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<CarSlotDescription, TemporaryEnumValue<CarDescription>> CarSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CCarSkins_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<HelicopterSlotDescription, TemporaryEnumValue<HelicopterDescription>> HelicopterSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopterSkins_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<EmotionSlotDescription, TemporaryEnumValue<EmotionDescription>> Emotions
		{
			[CompilerGenerated]
			get
			{
				return _003CEmotions_003Ek__BackingField;
			}
		}

		public ReadOnlyDictionaryNonAlloc<WeaponBaseDescription, TemporaryEnumValue<WeaponSkinDescription>> WeaponSkins
		{
			[CompilerGenerated]
			get
			{
				return _003CWeaponSkins_003Ek__BackingField;
			}
		}

		public SkinCenterTemporaryModel(SkinCenterModel skinCenterModel, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel)
		{
		}

		public bool HasChanges()
		{
			return false;
		}

		public bool HasVehicleChanges()
		{
			return false;
		}

		public bool HasCarChanges()
		{
			return false;
		}

		public bool HasHelicopterChanges()
		{
			return false;
		}

		public bool HasCharacterChanges()
		{
			return false;
		}

		public bool HasEmotionsChanges()
		{
			return false;
		}

		public bool HasWeaponChanges()
		{
			return false;
		}

		public void RejectCanNotApplyValues()
		{
		}
	}
}
