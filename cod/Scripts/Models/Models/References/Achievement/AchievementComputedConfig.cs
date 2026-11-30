using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Identified;
using Models.Models;
using Models.References.Car;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Helicopter;
using Models.References.Weapon;

namespace Models.References.Achievement
{
	public class AchievementComputedConfig
	{
		private readonly Dictionary<IIdentified, AchievementDescription> _achievementsByRewards;

		[CompilerGenerated]
		private readonly int _003CMaxRequirementInAchievement_003Ek__BackingField;

		public int MaxRequirementInAchievement
		{
			[CompilerGenerated]
			get
			{
				return _003CMaxRequirementInAchievement_003Ek__BackingField;
			}
		}

		public AchievementComputedConfig(global::Models.Models.References references)
		{
		}

		public bool TryGetAchievementToUnlock(CarDescription reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		public bool TryGetAchievementToUnlock(HelicopterDescription reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		public bool TryGetAchievementToUnlock(WeaponSkinDescription reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		public bool TryGetAchievementToUnlock(EmotionDescription reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		public bool TryGetAchievementToUnlock(CharacterBodyDescription reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		public bool TryGetAchievementToUnlock(CharacterFBodyDescription reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		public bool TryGetAchievementToUnlock(CharacterBagDescription reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		public bool TryGetAchievementToUnlock(CharacterMaskDescription reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		public bool TryGetAchievementToUnlock(CharacterKeychainDescription reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		private bool TryGetAchievementToUnlockReward(IIdentified reward, out AchievementDescription achievement)
		{
			achievement = null;
			return false;
		}

		private void AddRewards<T>(IReadOnlyList<T> rewards, AchievementDescription achievement) where T : IIdentified
		{
		}
	}
}
