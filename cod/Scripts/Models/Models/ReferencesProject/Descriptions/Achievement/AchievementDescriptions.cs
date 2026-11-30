using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Enum;
using Models.References.Achievement;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Achievement
{
	public static class AchievementDescriptions
	{
		private static readonly Enum<AchievementDescription> _enum;

		[CompilerGenerated]
		private static readonly AchievementDescription _003CIn60Seconds_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AchievementDescription _003CGoldDigger_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AchievementDescription _003CUnarmedLaw_003Ek__BackingField;

		[CompilerGenerated]
		private static readonly AchievementDescription _003CDontTouch_003Ek__BackingField;

		public static ReadOnlyEnum<AchievementDescription> Enum
		{
			get
			{
				return null;
			}
		}

		public static AchievementDescription In60Seconds
		{
			[CompilerGenerated]
			get
			{
				return _003CIn60Seconds_003Ek__BackingField;
			}
		}

		public static AchievementDescription GoldDigger
		{
			[CompilerGenerated]
			get
			{
				return _003CGoldDigger_003Ek__BackingField;
			}
		}

		public static AchievementDescription UnarmedLaw
		{
			[CompilerGenerated]
			get
			{
				return _003CUnarmedLaw_003Ek__BackingField;
			}
		}

		public static AchievementDescription DontTouch
		{
			[CompilerGenerated]
			get
			{
				return _003CDontTouch_003Ek__BackingField;
			}
		}

		private static AchievementDescription New(string id, int amountRequired, bool discardedOnRealmLeave, bool isSharedWithPartyMembers, IReadOnlyList<CarDescription> carRewards, IReadOnlyList<HelicopterDescription> helicopterRewards, IReadOnlyList<WeaponSkinDescription> weaponSkinRewards, IReadOnlyList<EmotionDescription> emotionRewards, IReadOnlyList<CharacterBodyDescription> bodyRewards, IReadOnlyList<CharacterFBodyDescription> fBodyRewards, IReadOnlyList<CharacterBagDescription> bagRewards, IReadOnlyList<CharacterMaskDescription> maskRewards, IReadOnlyList<CharacterKeychainDescription> keychainRewards)
		{
			return null;
		}

		private static AchievementDescription New(string id, bool isSharedWithPartyMembers, IReadOnlyList<CarDescription> carRewards, IReadOnlyList<HelicopterDescription> helicopterRewards, IReadOnlyList<WeaponSkinDescription> weaponSkinRewards, IReadOnlyList<EmotionDescription> emotionRewards, IReadOnlyList<CharacterBodyDescription> bodyRewards, IReadOnlyList<CharacterFBodyDescription> fBodyRewards, IReadOnlyList<CharacterBagDescription> bagRewards, IReadOnlyList<CharacterMaskDescription> maskRewards, IReadOnlyList<CharacterKeychainDescription> keychainRewards)
		{
			return null;
		}
	}
}
