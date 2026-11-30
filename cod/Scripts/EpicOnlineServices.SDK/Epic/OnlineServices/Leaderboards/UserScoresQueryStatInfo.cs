using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct UserScoresQueryStatInfo
	{
		public Utf8String StatName
		{
			[IsReadOnly]
			get;
			set; }

		public LeaderboardAggregation Aggregation
		{
			[IsReadOnly]
			get;
			set; }
	}
}
