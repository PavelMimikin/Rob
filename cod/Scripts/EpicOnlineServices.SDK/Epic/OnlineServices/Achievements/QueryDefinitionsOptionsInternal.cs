using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct QueryDefinitionsOptionsInternal : ISettable<QueryDefinitionsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_EpicUserId_DEPRECATED;

		private IntPtr m_HiddenAchievementIds_DEPRECATED;

		private uint m_HiddenAchievementsCount_DEPRECATED;

		public void Set(ref QueryDefinitionsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
