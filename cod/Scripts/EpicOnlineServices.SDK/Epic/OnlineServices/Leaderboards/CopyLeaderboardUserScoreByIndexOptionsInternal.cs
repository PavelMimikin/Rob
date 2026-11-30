using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct CopyLeaderboardUserScoreByIndexOptionsInternal : ISettable<CopyLeaderboardUserScoreByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_LeaderboardUserScoreIndex;

		private IntPtr m_StatName;

		public void Set(ref CopyLeaderboardUserScoreByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
