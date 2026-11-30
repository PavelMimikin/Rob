using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct LogPlayerDespawnOptionsInternal : ISettable<LogPlayerDespawnOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_DespawnedPlayerHandle;

		public void Set(ref LogPlayerDespawnOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
