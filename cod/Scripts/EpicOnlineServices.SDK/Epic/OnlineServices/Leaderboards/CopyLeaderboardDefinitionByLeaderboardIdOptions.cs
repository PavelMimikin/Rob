using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct CopyLeaderboardDefinitionByLeaderboardIdOptions
	{
		public Utf8String LeaderboardId
		{
			[IsReadOnly]
			get;
			set; }
	}
}
