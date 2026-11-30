using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct QueryPlayerAchievementsOptionsInternal : ISettable<QueryPlayerAchievementsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_TargetUserId;

		private IntPtr m_LocalUserId;

		public void Set(ref QueryPlayerAchievementsOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
