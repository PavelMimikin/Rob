using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct CopyPlayerAchievementByAchievementIdOptionsInternal : ISettable<CopyPlayerAchievementByAchievementIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private IntPtr m_AchievementId;

		private IntPtr m_LocalUserId;

		public void Set(ref CopyPlayerAchievementByAchievementIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
