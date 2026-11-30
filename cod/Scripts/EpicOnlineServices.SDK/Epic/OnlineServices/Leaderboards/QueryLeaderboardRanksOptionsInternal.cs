using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct QueryLeaderboardRanksOptionsInternal : ISettable<QueryLeaderboardRanksOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LeaderboardId;

		private IntPtr m_LocalUserId;

		public void Set(ref QueryLeaderboardRanksOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
