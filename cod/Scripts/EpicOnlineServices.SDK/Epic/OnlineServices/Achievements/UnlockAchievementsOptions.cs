using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct UnlockAchievementsOptions
	{
		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String[] AchievementIds
		{
			[IsReadOnly]
			get;
			set; }
	}
}
