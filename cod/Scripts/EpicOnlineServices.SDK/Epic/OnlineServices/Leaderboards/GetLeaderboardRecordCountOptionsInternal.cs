using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct GetLeaderboardRecordCountOptionsInternal : ISettable<GetLeaderboardRecordCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		public void Set(ref GetLeaderboardRecordCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
