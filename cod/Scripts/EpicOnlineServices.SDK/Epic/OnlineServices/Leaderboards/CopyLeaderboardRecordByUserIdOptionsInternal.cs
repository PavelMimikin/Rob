using System;

namespace Epic.OnlineServices.Leaderboards
{
	internal struct CopyLeaderboardRecordByUserIdOptionsInternal : ISettable<CopyLeaderboardRecordByUserIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		public void Set(ref CopyLeaderboardRecordByUserIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
