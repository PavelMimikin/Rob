using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct UnlockAchievementsOptionsInternal : ISettable<UnlockAchievementsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private IntPtr m_AchievementIds;

		private uint m_AchievementsCount;

		public void Set(ref UnlockAchievementsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
