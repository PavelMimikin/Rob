using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct LeaderboardRecord
	{
		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public uint Rank
		{
			[IsReadOnly]
			get;
			set; }

		public int Score
		{
			[IsReadOnly]
			get;
			set; }

		public Utf8String UserDisplayName
		{
			[IsReadOnly]
			get;
			set; }
	}
}
