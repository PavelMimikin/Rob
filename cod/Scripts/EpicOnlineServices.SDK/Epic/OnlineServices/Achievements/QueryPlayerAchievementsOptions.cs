using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Achievements
{
	public struct QueryPlayerAchievementsOptions
	{
		public ProductUserId TargetUserId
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
