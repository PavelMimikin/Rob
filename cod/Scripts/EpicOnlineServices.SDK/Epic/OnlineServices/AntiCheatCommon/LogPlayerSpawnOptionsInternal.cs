using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	internal struct LogPlayerSpawnOptionsInternal : ISettable<LogPlayerSpawnOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_SpawnedPlayerHandle;

		private uint m_TeamId;

		private uint m_CharacterId;

		public void Set(ref LogPlayerSpawnOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
