using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct LeaderboardUserScore
	{
		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }

		public int Score
		{
			[IsReadOnly]
			get;
			set; }
	}
}
