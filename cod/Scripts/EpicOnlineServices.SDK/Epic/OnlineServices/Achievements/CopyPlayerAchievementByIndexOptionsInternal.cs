using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct CopyPlayerAchievementByIndexOptionsInternal : ISettable<CopyPlayerAchievementByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private uint m_AchievementIndex;

		private IntPtr m_LocalUserId;

		public void Set(ref CopyPlayerAchievementByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
