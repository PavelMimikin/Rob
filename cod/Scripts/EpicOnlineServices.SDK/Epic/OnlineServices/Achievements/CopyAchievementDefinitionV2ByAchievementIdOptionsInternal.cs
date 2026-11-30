using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct CopyAchievementDefinitionV2ByAchievementIdOptionsInternal : ISettable<CopyAchievementDefinitionV2ByAchievementIdOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_AchievementId;

		public void Set(ref CopyAchievementDefinitionV2ByAchievementIdOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
