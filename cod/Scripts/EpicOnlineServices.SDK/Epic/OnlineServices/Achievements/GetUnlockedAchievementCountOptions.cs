using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct GetUnlockedAchievementCountOptions
	{
		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
