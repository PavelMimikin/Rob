using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct QueryLeaderboardRanksOptions
	{
		public Utf8String LeaderboardId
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
