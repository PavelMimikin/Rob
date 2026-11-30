using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct GetPlayerAchievementCountOptions
	{
		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
