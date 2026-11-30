using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct CopyLeaderboardDefinitionByLeaderboardIdOptionsInternal : ISettable<CopyLeaderboardDefinitionByLeaderboardIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LeaderboardId;

		public void Set(ref CopyLeaderboardDefinitionByLeaderboardIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
