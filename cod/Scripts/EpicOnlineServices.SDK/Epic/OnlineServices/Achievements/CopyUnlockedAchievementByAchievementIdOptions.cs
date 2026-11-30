using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyUnlockedAchievementByAchievementIdOptions
	{
		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String AchievementId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
