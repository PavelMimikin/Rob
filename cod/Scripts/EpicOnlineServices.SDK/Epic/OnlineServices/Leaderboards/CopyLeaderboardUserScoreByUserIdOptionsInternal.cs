using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct CopyLeaderboardUserScoreByUserIdOptionsInternal : ISettable<CopyLeaderboardUserScoreByUserIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private IntPtr m_StatName;

		public void Set(ref CopyLeaderboardUserScoreByUserIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
