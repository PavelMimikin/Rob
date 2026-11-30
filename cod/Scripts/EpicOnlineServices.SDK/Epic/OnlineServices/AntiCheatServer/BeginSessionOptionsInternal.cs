using System;

namespace Epic.OnlineServices.AntiCheatServer
{
	internal struct BeginSessionOptionsInternal : ISettable<BeginSessionOptions>, IDisposable
	{
		private int m_ApiVersion;

		private uint m_RegisterTimeoutSeconds;

		private IntPtr m_ServerName;

		private int m_EnableGameplayData;

		private IntPtr m_LocalUserId;

		public void Set(ref BeginSessionOptions other)
		{
		}

		public void Dispose()
		{
		}
	}
}
