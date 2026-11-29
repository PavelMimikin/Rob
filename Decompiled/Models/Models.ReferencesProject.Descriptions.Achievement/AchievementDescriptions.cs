using System.Collections.Generic;
using Framework.Replication.Enum;
using Models.References.Achievement;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Models.ReferencesProject.Descriptions.Achievement;

public static class AchievementDescriptions
{
	private static readonly Enum<AchievementDescription> _enum;

	public static ReadOnlyEnum<AchievementDescription> Enum => null;

	public static AchievementDescription In60Seconds { get; }

	public static AchievementDescription GoldDigger { get; }

	public static AchievementDescription UnarmedLaw { get; }

	public static AchievementDescription DontTouch { get; }

	private static AchievementDescription New(string id, int amountRequired, bool discardedOnRealmLeave, bool isSharedWithPartyMembers, IReadOnlyList<CarDescription> carRewards, IReadOnlyList<HelicopterDescription> helicopterRewards, IReadOnlyList<WeaponSkinDescription> weaponSkinRewards, IReadOnlyList<EmotionDescription> emotionRewards, IReadOnlyList<CharacterBodyDescription> bodyRewards, IReadOnlyList<CharacterFBodyDescription> fBodyRewards, IReadOnlyList<CharacterBagDescription> bagRewards, IReadOnlyList<CharacterMaskDescription> maskRewards, IReadOnlyList<CharacterKeychainDescription> keychainRewards)
	{
		return null;
	}

	private static AchievementDescription New(string id, bool isSharedWithPartyMembers, IReadOnlyList<CarDescription> carRewards, IReadOnlyList<HelicopterDescription> helicopterRewards, IReadOnlyList<WeaponSkinDescription> weaponSkinRewards, IReadOnlyList<EmotionDescription> emotionRewards, IReadOnlyList<CharacterBodyDescription> bodyRewards, IReadOnlyList<CharacterFBodyDescription> fBodyRewards, IReadOnlyList<CharacterBagDescription> bagRewards, IReadOnlyList<CharacterMaskDescription> maskRewards, IReadOnlyList<CharacterKeychainDescription> keychainRewards)
	{
		return null;
	}
}
