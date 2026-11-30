using System;

namespace Epic.OnlineServices.Achievements
{
	internal struct GetPlayerAchievementCountOptionsInternal : ISettable<GetPlayerAchievementCountOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_UserId;

		public void Set(ref GetPlayerAchievementCountOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
