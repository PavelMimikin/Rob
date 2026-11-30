using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct QueryLeaderboardUserScoresOptionsInternal : ISettable<QueryLeaderboardUserScoresOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserIds;

		private uint m_UserIdsCount;

		private IntPtr m_StatInfo;

		private uint m_StatInfoCount;

		private long m_StartTime;

		private long m_EndTime;

		private IntPtr m_LocalUserId;

		public void Set(ref QueryLeaderboardUserScoresOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
