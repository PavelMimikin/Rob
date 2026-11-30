using System.Runtime.CompilerServices;

namespace Epic.OnlineServices.Leaderboards
{
	public struct CopyLeaderboardDefinitionByIndexOptions
	{
		public uint LeaderboardIndex
		{
			[IsReadOnly]
			get;
			set; }
	}
}
