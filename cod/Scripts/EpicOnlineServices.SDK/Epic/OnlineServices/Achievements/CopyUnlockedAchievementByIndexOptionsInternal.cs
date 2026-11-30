using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct CopyUnlockedAchievementByIndexOptionsInternal : ISettable<CopyUnlockedAchievementByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		private uint m_AchievementIndex;

		public void Set(ref CopyUnlockedAchievementByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
