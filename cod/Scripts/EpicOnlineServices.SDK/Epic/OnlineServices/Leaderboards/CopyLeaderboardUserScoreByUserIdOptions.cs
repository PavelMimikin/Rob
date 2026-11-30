using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct CopyLeaderboardUserScoreByUserIdOptions
	{
		public ProductUserId UserId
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
