using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct CopyAchievementDefinitionByAchievementIdOptionsInternal : ISettable<CopyAchievementDefinitionByAchievementIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AchievementId;

		public void Set(ref CopyAchievementDefinitionByAchievementIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
