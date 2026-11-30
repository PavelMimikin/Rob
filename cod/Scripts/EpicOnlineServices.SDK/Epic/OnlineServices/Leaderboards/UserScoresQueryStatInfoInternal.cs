using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct UserScoresQueryStatInfoInternal : ISettable<UserScoresQueryStatInfo>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_StatName;

		private LeaderboardAggregation m_Aggregation;

		public void Set(ref UserScoresQueryStatInfo other)
		{
		}

		public void Dispose()
		{
		}
	}
}
