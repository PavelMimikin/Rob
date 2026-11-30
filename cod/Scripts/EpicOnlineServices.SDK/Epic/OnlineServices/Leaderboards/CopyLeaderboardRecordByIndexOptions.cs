using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct CopyLeaderboardRecordByIndexOptions
	{
		public uint LeaderboardRecordIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
