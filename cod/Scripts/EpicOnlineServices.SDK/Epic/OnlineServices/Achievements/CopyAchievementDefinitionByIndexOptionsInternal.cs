using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct CopyAchievementDefinitionByIndexOptionsInternal : ISettable<CopyAchievementDefinitionByIndexOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_AchievementIndex;

		public void Set(ref CopyAchievementDefinitionByIndexOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
