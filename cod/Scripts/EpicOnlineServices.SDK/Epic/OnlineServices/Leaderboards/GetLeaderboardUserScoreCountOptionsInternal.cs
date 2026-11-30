using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct GetLeaderboardUserScoreCountOptionsInternal : ISettable<GetLeaderboardUserScoreCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_StatName;

		public void Set(ref GetLeaderboardUserScoreCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
