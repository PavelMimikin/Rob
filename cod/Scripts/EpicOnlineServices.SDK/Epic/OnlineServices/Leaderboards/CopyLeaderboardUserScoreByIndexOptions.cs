using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct CopyLeaderboardUserScoreByIndexOptions
	{
		public uint LeaderboardUserScoreIndex
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String StatName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
