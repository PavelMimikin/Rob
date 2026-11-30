using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyUnlockedAchievementByIndexOptions
	{
		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint AchievementIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
