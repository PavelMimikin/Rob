using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct QueryLeaderboardDefinitionsOptionsInternal : ISettable<QueryLeaderboardDefinitionsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private long m_StartTime;

		private long m_EndTime;

		private IntPtr m_LocalUserId;

		public void Set(ref QueryLeaderboardDefinitionsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
