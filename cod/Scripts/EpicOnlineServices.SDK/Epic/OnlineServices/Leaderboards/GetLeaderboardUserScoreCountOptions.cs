using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct GetLeaderboardUserScoreCountOptions
	{
		public Utf8String StatName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
