using Models.Data.Achievement;
using Models.References.Achievement;

namespace Models.Models.Achievement
{
	public class AchievementsModel
	{
		private readonly AchievementsData _achievementsData;

		public AchievementsModel(AchievementsData achievementsData)
		{
		}

		public void DiscardProgressOnIncompleteRealmAchievements()
		{
		}

		public void IncProgress(AchievementDescription achievement, int amount, out bool isCompleted)
		{
			isCompleted = default(bool);
		}

		public int GetProgress(AchievementDescription achievement)
		{
			return 0;
		}

		public bool IsCompleted(AchievementDescription achievement)
		{
			return false;
		}

		public void Clear()
		{
		}
	}
}
