using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct CopyUnlockedAchievementByAchievementIdOptionsInternal : ISettable<CopyUnlockedAchievementByAchievementIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private IntPtr m_AchievementId;

		public void Set(ref CopyUnlockedAchievementByAchievementIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
