using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct GetUnlockedAchievementCountOptionsInternal : ISettable<GetUnlockedAchievementCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		public void Set(ref GetUnlockedAchievementCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
