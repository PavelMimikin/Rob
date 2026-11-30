using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct CopyPlayerAchievementByIndexOptions
	{
		public ProductUserId TargetUserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint AchievementIndex
		{
			[IsReadOnly]
			get;
			set; }

		public ProductUserId LocalUserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
