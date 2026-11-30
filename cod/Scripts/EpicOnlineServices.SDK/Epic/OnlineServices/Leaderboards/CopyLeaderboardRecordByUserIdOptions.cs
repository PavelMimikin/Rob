using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct CopyLeaderboardRecordByUserIdOptions
	{
		public ProductUserId UserId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
